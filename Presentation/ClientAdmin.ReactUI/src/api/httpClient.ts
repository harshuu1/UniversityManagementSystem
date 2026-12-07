import { getAppConfig } from '../config/appConfig';

export interface RequestOptions {
  requiresAuth?: boolean;
  headers?: Record<string, string>;
  rawResponse?: boolean;
}

let refreshPromise: Promise<string | null> | null = null;

export function getStoredToken(): string | null {
  return localStorage.getItem('jwtToken');
}

export async function renewJwtToken(): Promise<string | null> {
  if (refreshPromise) return refreshPromise;
  const baseUrl = getAppConfig().apiBaseUrl;
  const oldToken = getStoredToken();
  if (!oldToken) return null;

  refreshPromise = fetch(`${baseUrl}/auth/renew-jwttoken`, {
    method: 'POST',
    credentials: 'include',
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${oldToken}`
    }
  })
    .then(async (res) => {
      if (!res.ok) return null;
      const data = await res.json();
      const newToken = data?.token || data?.accessToken || data?.jwtToken;
      if (newToken) {
        localStorage.setItem('jwtToken', newToken);
        return newToken;
      }
      return null;
    })
    .catch(() => null)
    .finally(() => {
      refreshPromise = null;
    });

  return refreshPromise;
}

async function request<T = any>(
  method: string,
  path: string,
  body?: any,
  opts: RequestOptions = {}
): Promise<T> {
  const { requiresAuth = true, headers = {}, rawResponse = false } = opts;
  const baseUrl = getAppConfig().apiBaseUrl.replace(/\/+$/, '');
  const cleanPath = path.startsWith('http')
    ? path
    : `${baseUrl}${path.startsWith('/') ? path : '/' + path}`;

  const isFormData = typeof FormData !== 'undefined' && body instanceof FormData;
  const buildHeaders = (token: string | null) => {
    const h: Record<string, string> = { ...headers };
    if (!isFormData && body !== undefined && !h['Content-Type']) {
      h['Content-Type'] = 'application/json';
    }
    if (requiresAuth && token) {
      h['Authorization'] = `Bearer ${token}`;
    }
    return h;
  };

  const execute = (token: string | null) =>
    fetch(cleanPath, {
      method,
      credentials: 'include',
      headers: buildHeaders(token),
      body: body === undefined ? undefined : isFormData ? body : JSON.stringify(body)
    });

  let response = await execute(getStoredToken());

  if (response.status === 401 && requiresAuth && !cleanPath.includes('/auth/login')) {
    const renewed = await renewJwtToken();
    if (renewed) {
      response = await execute(renewed);
    } else {
      window.dispatchEvent(new CustomEvent('auth:unauthorized'));
    }
  }

  if (rawResponse) return response as unknown as T;

  const text = await response.text();
  let parsed: any = null;
  if (text) {
    try {
      parsed = JSON.parse(text);
    } catch {
      parsed = text;
    }
  }

  if (!response.ok) {
    const msg =
      (parsed && (parsed.message || parsed.title || parsed.error)) ||
      (typeof parsed === 'string' && parsed) ||
      `Request failed (${response.status})`;
    const err: any = new Error(msg);
    err.status = response.status;
    err.payload = parsed;
    throw err;
  }

  return parsed as T;
}

export const http = {
  get: <T = any>(path: string, opts?: RequestOptions) => request<T>('GET', path, undefined, opts),
  post: <T = any>(path: string, body?: any, opts?: RequestOptions) => request<T>('POST', path, body, opts),
  put: <T = any>(path: string, body?: any, opts?: RequestOptions) => request<T>('PUT', path, body, opts),
  del: <T = any>(path: string, opts?: RequestOptions) => request<T>('DELETE', path, undefined, opts),
  raw: (method: string, path: string, body?: any, opts?: RequestOptions) =>
    request<Response>(method, path, body, { ...opts, rawResponse: true })
};
