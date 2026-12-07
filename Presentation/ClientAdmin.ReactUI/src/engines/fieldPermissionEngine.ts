import { http } from '../api/httpClient';

export interface FieldPermissionRule {
  fieldName: string;
  isVisible: boolean;
  isEditable: boolean;
}

export async function fetchCurrentFieldPermissions(formId: number): Promise<Record<string, FieldPermissionRule>> {
  if (!formId) return {};
  try {
    const res = await http.get<any>(`/field-permissions/current?formId=${formId}`);
    const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : [];
    const map: Record<string, FieldPermissionRule> = {};
    list.forEach((item: any) => {
      const name = String(item.fieldName || item.name || '').toLowerCase();
      if (name) {
        map[name] = {
          fieldName: name,
          isVisible: item.isVisible ?? item.canView ?? true,
          isEditable: item.isEditable ?? item.canEdit ?? true
        };
      }
    });
    return map;
  } catch {
    return {};
  }
}
