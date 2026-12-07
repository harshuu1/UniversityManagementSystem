import React, { useCallback, useEffect, useState } from 'react';
import { useNavigate, useParams, useSearchParams } from 'react-router-dom';
import * as XLSX from 'xlsx';
import { Download, FileSpreadsheet, Save, UploadCloud, XCircle } from 'lucide-react';
import { http } from '../../api/httpClient';
import { DynamicField } from '../../components/controls/DynamicField';
import { useToast } from '../../contexts/ToastContext';

export const ImportProfileDetailsPage: React.FC = () => {
  const { id } = useParams();
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const { showToast } = useToast();

  const initialId = Number(id || searchParams.get('id') || 0);
  const [profileId, setProfileId] = useState<number>(initialId);
  const [activeTab, setActiveTab] = useState<'summary' | 'import' | 'export' | 'logs'>('summary');

  const [values, setValues] = useState<Record<string, any>>({
    name: '',
    tableId: '',
    selectedFieldIds: [] as number[]
  });
  const [availableFields, setAvailableFields] = useState<any[]>([]);
  const [saving, setSaving] = useState(false);
  const [uploading, setUploading] = useState(false);
  const [logs, setLogs] = useState<any[]>([]);

  useEffect(() => {
    setProfileId(Number(id || searchParams.get('id') || 0));
  }, [id, searchParams]);

  useEffect(() => {
    if (!profileId) return;
    http
      .get<any>(`/tables/import-profiles/${profileId}`)
      .then((res) => {
        if (!res) return;
        const pfIds = Array.isArray(res.profileFields)
          ? res.profileFields.map((f: any) => Number(f.fieldId ?? f.FieldId))
          : [];
        setValues({
          id: res.id ?? profileId,
          name: res.name ?? '',
          tableId: res.tableId ?? '',
          selectedFieldIds: pfIds
        });
      })
      .catch((e: any) => showToast(e?.message || 'Failed loading import profile.', 'error'));
  }, [profileId, showToast]);

  useEffect(() => {
    const tid = Number(values.tableId || 0);
    if (!tid) {
      setAvailableFields([]);
      return;
    }
    http
      .get<any[]>(`/tables/import-profiles/${tid}/fields`)
      .then((rows) => setAvailableFields(Array.isArray(rows) ? rows : []))
      .catch(() => setAvailableFields([]));
  }, [values.tableId]);

  const loadLogs = useCallback(async () => {
    if (!profileId) return;
    try {
      const res = await http.post<any>(`/importers/${profileId}`, {
        take: 100,
        skip: 0,
        page: 1,
        pageSize: 100
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : [];
      setLogs(list);
    } catch {
      setLogs([]);
    }
  }, [profileId]);

  useEffect(() => {
    if (profileId > 0 && activeTab === 'logs') loadLogs();
  }, [profileId, activeTab, loadLogs]);

  const handleSave = async (mode: 'save' | 'continue') => {
    if (!String(values.name || '').trim() || !values.tableId) {
      showToast('Profile Name and Entity Table are required.', 'warning');
      return;
    }
    setSaving(true);
    try {
      const selectedIds: number[] = Array.isArray(values.selectedFieldIds) ? values.selectedFieldIds.map(Number) : [];
      const payload = {
        id: profileId,
        tableId: Number(values.tableId),
        name: String(values.name).trim(),
        profileFields: selectedIds.map((fid, idx) => {
          const match = availableFields.find((f) => Number(f.id ?? f.fieldId ?? f.ID) === fid);
          return {
            profileId,
            fieldId: fid,
            fieldName: match?.name || match?.fieldName || match?.displayName || '',
            tabIndex: idx + 1
          };
        })
      };
      if (profileId > 0) {
        await http.put('/tables/import-profiles', payload);
        showToast('Import Profile updated.', 'success');
        if (mode === 'save') navigate('/ImportProfile/ImportProfileList');
      } else {
        const res = await http.post<any>('/tables/import-profiles', payload);
        const newId = typeof res === 'number' ? res : Number(res?.id ?? res?.ID ?? 0);
        showToast('Import Profile created.', 'success');
        if (mode === 'continue' && newId > 0) {
          setProfileId(newId);
          navigate(`/ImportProfile/ImportProfileDetails/${newId}`, { replace: true });
        } else {
          navigate('/ImportProfile/ImportProfileList');
        }
      }
    } catch (e: any) {
      showToast(e?.message || 'Failed saving import profile.', 'error');
    } finally {
      setSaving(false);
    }
  };

  const handleImportUpload = async (file?: File) => {
    if (!file || !profileId) return;
    setUploading(true);
    try {
      const fd = new FormData();
      fd.append('ProfileId', String(profileId));
      fd.append('FormFile', file);
      await http.post('/tables/import-profiles/field-mappings', fd);
      showToast(`File "${file.name}" uploaded for import.`, 'success');
      setActiveTab('logs');
      loadLogs();
    } catch (e: any) {
      showToast(e?.message || 'Import upload failed.', 'error');
    } finally {
      setUploading(false);
    }
  };

  const handleDownloadTemplate = () => {
    const selectedIds: number[] = Array.isArray(values.selectedFieldIds) ? values.selectedFieldIds.map(Number) : [];
    const headers: Record<string, string> = {};
    const fieldsToUse = selectedIds.length
      ? availableFields.filter((f) => selectedIds.includes(Number(f.id ?? f.fieldId ?? f.ID)))
      : availableFields;
    fieldsToUse.forEach((f) => {
      headers[f.displayName || f.name || f.fieldName || `Field_${f.id}`] = '';
    });
    const ws = XLSX.utils.json_to_sheet([headers]);
    const wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Template');
    XLSX.writeFile(wb, `${values.name || 'ImportTemplate'}.xlsx`);
  };

  return (
    <div className="uko-card p-3 p-md-4">
      <div className="d-flex justify-content-between align-items-center flex-wrap gap-3 mb-3 pb-3" style={{ borderBottom: '1px solid var(--uko-border)' }}>
        <div className="d-flex align-items-center gap-3">
          <div
            className="d-inline-flex align-items-center justify-content-center"
            style={{ width: 38, height: 38, borderRadius: 10, background: 'var(--uko-primary-soft)', color: 'var(--uko-primary)' }}
          >
            <FileSpreadsheet size={18} />
          </div>
          <div>
            <h5 className="fw-bold mb-0">{profileId > 0 ? `Import Profile: ${values.name}` : 'Create Import Profile'}</h5>
            <div style={{ fontSize: '0.78rem', color: 'var(--uko-text-secondary)' }}>
              Map entity columns, download templates, upload Excel files, and inspect import history
            </div>
          </div>
        </div>
      </div>

      <div className="uko-tabs">
        {(['summary', 'import', 'export', 'logs'] as const).map((t) => {
          const locked = t !== 'summary' && profileId === 0;
          return (
            <button
              key={t}
              type="button"
              disabled={locked}
              className={`uko-tab-btn ${activeTab === t ? 'active' : ''}`}
              style={{ opacity: locked ? 0.45 : 1, textTransform: 'capitalize' }}
              onClick={() => !locked && setActiveTab(t)}
            >
              {t}
            </button>
          );
        })}
      </div>

      {activeTab === 'summary' && (
        <div>
          <div className="row g-3">
            <div className="col-12 col-md-6">
              <DynamicField
                field={{ name: 'name', label: 'Profile Name', controlType: 'Nvarchar', required: true }}
                value={values.name}
                onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                alignmentType={2}
              />
            </div>
            <div className="col-12 col-md-6">
              <DynamicField
                field={{
                  name: 'tableId',
                  label: 'Target Entity Table',
                  controlType: 'DropDown',
                  required: true,
                  lookupEndpoint: '/tables',
                  lookupValueField: 'id',
                  lookupTextField: 'name'
                }}
                value={values.tableId}
                onChange={(k, v) => setValues((p) => ({ ...p, [k]: v, selectedFieldIds: [] }))}
                alignmentType={2}
              />
            </div>
            <div className="col-12">
              <DynamicField
                field={{
                  name: 'selectedFieldIds',
                  label: 'Mapped Columns',
                  controlType: 'MultiSelect',
                  options: availableFields.map((f) => ({
                    value: Number(f.id ?? f.fieldId ?? f.ID),
                    label: String(f.displayName || f.name || f.fieldName || '')
                  }))
                }}
                value={values.selectedFieldIds}
                onChange={(_, v) => setValues((p) => ({ ...p, selectedFieldIds: Array.isArray(v) ? v.map(Number) : [] }))}
                alignmentType={2}
              />
            </div>
          </div>

          <div className="d-flex justify-content-end flex-wrap gap-2 mt-4 pt-3" style={{ borderTop: '1px solid var(--uko-border)' }}>
            <button type="button" className="uko-btn-outline" onClick={() => navigate('/ImportProfile/ImportProfileList')}>
              <XCircle size={15} /> Cancel
            </button>
            <button type="button" className="uko-btn-outline" style={{ borderColor: 'var(--uko-primary)', color: 'var(--uko-primary)' }} disabled={saving} onClick={() => handleSave('continue')}>
              Save &amp; Continue
            </button>
            <button type="button" className="uko-btn-primary" disabled={saving} onClick={() => handleSave('save')}>
              <Save size={15} /> {saving ? 'Saving...' : 'Save'}
            </button>
          </div>
        </div>
      )}

      {activeTab === 'import' && profileId > 0 && (
        <label
          htmlFor="imp_excel_upload"
          className="uko-dropzone w-100 d-block py-5"
          onDragOver={(e) => e.preventDefault()}
          onDrop={(e) => {
            e.preventDefault();
            handleImportUpload(e.dataTransfer.files?.[0]);
          }}
        >
          <UploadCloud size={34} style={{ color: 'var(--uko-primary)' }} className="mb-2" />
          <div className="fw-bold" style={{ fontSize: '0.95rem', color: 'var(--uko-primary)' }}>
            {uploading ? 'Uploading and importing...' : 'Drop Excel / CSV file here or click to import'}
          </div>
          <div style={{ fontSize: '0.78rem', color: 'var(--uko-text-muted)' }}>
            Supports .xlsx, .xls, .csv matching mapped profile fields
          </div>
          <input
            id="imp_excel_upload"
            type="file"
            className="d-none"
            accept=".xlsx,.xls,.csv"
            disabled={uploading}
            onChange={(e) => handleImportUpload(e.target.files?.[0])}
          />
        </label>
      )}

      {activeTab === 'export' && profileId > 0 && (
        <div className="uko-card p-4 text-center" style={{ boxShadow: 'none', background: 'var(--uko-surface-alt)' }}>
          <h6 className="fw-bold mb-2">Download Excel Import Template</h6>
          <p className="mb-3" style={{ fontSize: '0.84rem', color: 'var(--uko-text-secondary)' }}>
            Generates an Excel sheet pre-formatted with your selected columns.
          </p>
          <button type="button" className="uko-btn-primary" onClick={handleDownloadTemplate}>
            <Download size={15} /> Download Template (.xlsx)
          </button>
        </div>
      )}

      {activeTab === 'logs' && profileId > 0 && (
        <div className="uko-table-wrap">
          <table className="uko-table">
            <thead>
              <tr>
                <th>ID</th>
                <th>File Name</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              {logs.length === 0 ? (
                <tr>
                  <td colSpan={3} className="text-center py-4" style={{ color: 'var(--uko-text-muted)' }}>
                    No import logs recorded yet.
                  </td>
                </tr>
              ) : (
                logs.map((l, i) => (
                  <tr key={l.id ?? i}>
                    <td>{l.id ?? i + 1}</td>
                    <td>{l.fileName || 'Import Batch'}</td>
                    <td><span className="uko-pill-badge primary">{l.statusName || l.statusId || 'Completed'}</span></td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
};
