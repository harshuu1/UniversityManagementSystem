import { http } from '../api/httpClient';

export interface WorkflowDefinition {
  workflowId?: number;
  currentStatus?: string;
  statuses?: Array<{ id: number; name: string; color?: string }>;
  transitions?: Array<{ id: number; actionName: string; targetStatus: string; requiresComment?: boolean }>;
}

export async function fetchWorkflowByForm(formId: number): Promise<WorkflowDefinition | null> {
  if (!formId) return null;
  try {
    return await http.get<WorkflowDefinition>(`/workflow/by-form/${formId}`);
  } catch {
    return null;
  }
}

export async function fetchWorkflowStatus(formId: number, recordId: number): Promise<any> {
  if (!formId || !recordId) return null;
  try {
    return await http.get(`/workflow/status?formId=${formId}&recordId=${recordId}`);
  } catch {
    return null;
  }
}

export async function triggerWorkflowTransition(payload: {
  formId: number;
  recordId: number;
  actionName: string;
  comment?: string;
}): Promise<any> {
  return http.post('/workflow/transition', payload);
}
