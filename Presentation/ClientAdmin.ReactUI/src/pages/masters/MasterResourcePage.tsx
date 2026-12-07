import React, { useCallback, useEffect, useState } from 'react';
import { useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { FolderKanban } from 'lucide-react';
import { http } from '../../api/httpClient';
import { DataGrid, GridColumnConfig } from '../../components/grid/DataGrid';
import { SearchCriteriaPanel, SearchFilterCriterion } from '../../components/search/SearchCriteriaPanel';
import { FormShell, FormSectionConfig } from '../../components/form/FormShell';
import { DynamicFieldConfig } from '../../components/controls/DynamicField';
import { useToast } from '../../contexts/ToastContext';
import { getAppConfig } from '../../config/appConfig';

export interface MasterModuleConfig {
  key: string;
  title: string;
  subtitle?: string;
  listRoute: string;
  detailsRoute?: string;
  listEndpoint: string;
  listMethod?: 'GET' | 'POST';
  getByIdEndpoint?: string;
  createEndpoint?: string;
  updateEndpoint?: string;
  deleteEndpoint?: string;
  usageEndpoint?: string;
  idField?: string;
  canAdd?: boolean;
  canEdit?: boolean;
  canDelete?: boolean;
  columns: GridColumnConfig[];
  searchFields?: DynamicFieldConfig[];
  formSections?: FormSectionConfig[];
  transformSavePayload?: (values: Record<string, any>, isEdit: boolean) => any;
}

export const MasterListPage: React.FC<{ config: MasterModuleConfig }> = ({ config }) => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const idField = config.idField || 'id';

  const loadData = useCallback(
    async (filters: SearchFilterCriterion[] = []) => {
      setLoading(true);
      try {
        let res: any;
        if ((config.listMethod || 'POST') === 'GET') {
          res = await http.get(config.listEndpoint);
        } else {
          res = await http.post(config.listEndpoint, {
            take: 500,
            skip: 0,
            page: 1,
            pageSize: 500,
            filter: filters.length ? { logic: 'and', filters } : null
          });
        }
        const list = Array.isArray(res)
          ? res
          : Array.isArray(res?.data)
          ? res.data
          : Array.isArray(res?.Data)
          ? res.Data
          : Array.isArray(res?.items)
          ? res.items
          : Array.isArray(res?.Items)
          ? res.Items
          : Array.isArray(res?.result)
          ? res.result
          : [];
        setRows(list);
      } catch (e: any) {
        showToast(e?.message || `Failed to load ${config.title}`, 'error');
        setRows([]);
      } finally {
        setLoading(false);
      }
    },
    [config.listEndpoint, config.listMethod, config.title, showToast]
  );

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleDelete = async (row: any) => {
    const rid = row[idField] ?? row.ID ?? row.Id ?? row.id;
    if (!rid || !config.deleteEndpoint) return;
    if (!window.confirm(`Delete this ${config.title} record?`)) return;
    try {
      if (config.usageEndpoint) {
        const usage = await http.get<any>(config.usageEndpoint.replace('{id}', String(rid))).catch(() => null);
        const refs = Array.isArray(usage) ? usage : usage?.references;
        if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
          showToast('Cannot delete record because it has dependent references.', 'warning');
          return;
        }
      }
      await http.del(config.deleteEndpoint.replace('{id}', String(rid)));
      showToast(`${config.title} deleted successfully.`, 'success');
      loadData();
    } catch (e: any) {
      showToast(e?.message || `Failed to delete ${config.title}`, 'error');
    }
  };

  return (
    <div>
      <div className="uko-card p-3 px-md-4 mb-3 d-flex flex-wrap justify-content-between align-items-center gap-2">
        <div className="d-flex align-items-center gap-3">
          <div
            className="d-inline-flex align-items-center justify-content-center"
            style={{ width: 38, height: 38, borderRadius: 10, background: 'var(--uko-primary-soft)', color: 'var(--uko-primary)' }}
          >
            <FolderKanban size={18} />
          </div>
          <div>
            <h5 className="fw-bold mb-0">{config.title}</h5>
            <div style={{ fontSize: '0.78rem', color: 'var(--uko-text-secondary)' }}>
              {config.subtitle || `Manage system ${config.title.toLowerCase()} records and configurations`}
            </div>
          </div>
        </div>
        <span className="uko-pill-badge primary">{rows.length} records</span>
      </div>

      {config.searchFields && config.searchFields.length > 0 && (
        <SearchCriteriaPanel
          fields={config.searchFields}
          onSearch={(f) => loadData(f)}
          onClear={() => loadData([])}
        />
      )}

      <DataGrid
        columns={config.columns}
        data={rows}
        idField={idField}
        loading={loading}
        canAdd={config.canAdd ?? Boolean(config.detailsRoute)}
        canEdit={config.canEdit ?? Boolean(config.detailsRoute)}
        canDelete={config.canDelete ?? Boolean(config.deleteEndpoint)}
        exportFileName={config.key}
        onAdd={config.detailsRoute ? () => navigate(config.detailsRoute!) : undefined}
        onEdit={
          config.detailsRoute
            ? (row) => {
                const rid = row[idField] ?? row.ID ?? row.Id ?? row.id;
                navigate(`${config.detailsRoute}/${rid}`);
              }
            : undefined
        }
        onDelete={config.deleteEndpoint ? handleDelete : undefined}
      />
    </div>
  );
};

export const MasterDetailsPage: React.FC<{ config: MasterModuleConfig }> = ({ config }) => {
  const { id } = useParams();
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const { showToast } = useToast();
  const cfg = getAppConfig();

  const effectiveId = id || searchParams.get('id') || '';
  const [values, setValues] = useState<Record<string, any>>({});
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    if (!effectiveId || !config.getByIdEndpoint) {
      setValues({});
      return;
    }
    http
      .get<any>(config.getByIdEndpoint.replace('{id}', String(effectiveId)))
      .then((res) => {
        if (res && typeof res === 'object') setValues(res);
      })
      .catch((e: any) => showToast(e?.message || `Could not load ${config.title}`, 'error'));
  }, [effectiveId, config.getByIdEndpoint, config.title, showToast]);

  const sections = config.formSections || [];

  const validate = () => {
    const nextErr: Record<string, string> = {};
    const vKeys = Object.keys(values);
    sections.forEach((sec) => {
      sec.fields.forEach((f) => {
        if (f.required) {
          const exact = values[f.name];
          const ciKey = exact === undefined ? vKeys.find((k) => k.toLowerCase() === f.name.toLowerCase()) : undefined;
          const val = exact !== undefined ? exact : ciKey ? values[ciKey] : undefined;
          if (val === undefined || val === null || val === '') {
            nextErr[f.name] = `${f.label} is required`;
          }
        }
      });
    });
    setErrors(nextErr);
    return Object.keys(nextErr).length === 0;
  };

  const handleSave = async (mode: 'save' | 'continue' | 'reuse') => {
    if (!validate()) return;
    setSaving(true);
    try {
      const isEdit = Boolean(effectiveId);
      const rawPayload = { ...values };
      if (effectiveId) {
        const numId = Number(effectiveId);
        rawPayload[config.idField || 'id'] = numId;
        if (rawPayload.ID === undefined && rawPayload.id === undefined) rawPayload.id = numId;
      }
      const payload = config.transformSavePayload ? config.transformSavePayload(rawPayload, isEdit) : rawPayload;

      if (isEdit && config.updateEndpoint) {
        await http.put(config.updateEndpoint.replace('{id}', String(effectiveId)), payload);
      } else if (config.createEndpoint) {
        await http.post(config.createEndpoint, payload);
      }
      showToast(`${config.title} saved successfully.`, 'success');
      if (mode === 'reuse') {
        setValues({});
        navigate(config.detailsRoute || config.listRoute);
      } else if (mode === 'save') {
        navigate(config.listRoute);
      }
    } catch (e: any) {
      showToast(e?.message || `Error saving ${config.title}`, 'error');
    } finally {
      setSaving(false);
    }
  };

  return (
    <FormShell
      title={`${config.title} Details`}
      tableName={config.key}
      recordId={effectiveId || null}
      sections={sections}
      values={values}
      errors={errors}
      alignmentType={cfg.alignmentType}
      saving={saving}
      onChange={(name, val) => setValues((p) => ({ ...p, [name]: val }))}
      onSave={handleSave}
      onCancel={() => navigate(config.listRoute)}
    />
  );
};
