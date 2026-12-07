import { http } from '../api/httpClient';

export interface AuditLogEntry {
  id?: number;
  action?: string;
  fieldName?: string;
  oldValue?: string;
  newValue?: string;
  changedBy?: string;
  changedDate?: string;
}

export async function fetchAuditLogs(tableName: string, recordId?: number | string): Promise<AuditLogEntry[]> {
  try {
    const qs = new URLSearchParams();
    if (tableName) qs.set('tableName', tableName);
    if (recordId !== undefined && recordId !== null && recordId !== '') qs.set('recordId', String(recordId));
    const res = await http.get<any>(`/audit-logs?${qs.toString()}`);
    return Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : [];
  } catch {
    return [];
  }
}
