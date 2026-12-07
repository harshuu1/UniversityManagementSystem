export interface AppConfig {
  apiBaseUrl: string;
  projectName: string;
  projectLogo: string;
  alignmentType: number;
  twoFactorType: number;
  isMultilingual: boolean;
  databaseName: string;
}

const defaultConfig: AppConfig = {
  apiBaseUrl: (import.meta as any).env?.VITE_API_BASE_URL || 'https://localhost:7292',
  projectName: (import.meta as any).env?.VITE_PROJECT_NAME || 'Application',
  projectLogo: (import.meta as any).env?.VITE_PROJECT_LOGO || 'default.png',
  alignmentType: Number((import.meta as any).env?.VITE_ALIGNMENT_TYPE || 1),
  twoFactorType: Number((import.meta as any).env?.VITE_TWO_FACTOR_TYPE || 2),
  isMultilingual: String((import.meta as any).env?.VITE_IS_MULTILINGUAL || 'false') === 'true',
  databaseName: ''
};

let currentConfig: AppConfig = { ...defaultConfig };

export async function loadAppConfig(): Promise<AppConfig> {
  const envApiUrl = String((import.meta as any).env?.VITE_API_BASE_URL || '').trim().replace(/\/+$/, '');
  try {
    const res = await fetch('/app-config.json?t=' + Date.now(), { cache: 'no-store' });
    if (res.ok) {
      const json = await res.json();
      const jsonApiUrl = String(json.apiBaseUrl || '').trim().replace(/\/+$/, '');
      const isJsonLocalhost = /^https?:\/\/(localhost|127\.0\.0\.1)(:\d+)?$/i.test(jsonApiUrl);
      const isEnvLocalhost = /^https?:\/\/(localhost|127\.0\.0\.1)(:\d+)?$/i.test(envApiUrl);
      const resolvedApiUrl =
        envApiUrl && (!jsonApiUrl || (isJsonLocalhost && !isEnvLocalhost))
          ? envApiUrl
          : (jsonApiUrl || defaultConfig.apiBaseUrl);

      currentConfig = {
        ...defaultConfig,
        ...json,
        apiBaseUrl: resolvedApiUrl.replace(/\/+$/, '')
      };
    }
  } catch {
    // Keep env defaults if app-config.json is unreachable
  }
  return currentConfig;
}

export function getAppConfig(): AppConfig {
  return currentConfig;
}
