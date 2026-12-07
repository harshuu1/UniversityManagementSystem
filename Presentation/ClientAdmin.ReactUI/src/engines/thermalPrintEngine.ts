import { http } from '../api/httpClient';

export async function previewZplLabel(payload: { template?: string; data: Record<string, any> }): Promise<any> {
  return http.post('/thermal-print/preview-zpl', payload);
}

export async function printThermalLabel(payload: { printerId?: number; zpl?: string; data?: Record<string, any> }): Promise<any> {
  return http.post('/thermal-print/print', payload);
}
