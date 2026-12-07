import React, { useEffect, useState } from 'react';
import { FileText, History, Paperclip, Save, UploadCloud, X, XCircle } from 'lucide-react';
import { DynamicField, DynamicFieldConfig } from '../controls/DynamicField';
import { fetchAuditLogs, AuditLogEntry } from '../../engines/auditTrailEngine';
import { fetchWorkflowByForm, fetchWorkflowStatus, triggerWorkflowTransition, WorkflowDefinition } from '../../engines/workflowEngine';
import { fetchCurrentFieldPermissions, FieldPermissionRule } from '../../engines/fieldPermissionEngine';
import { useToast } from '../../contexts/ToastContext';

export interface FormSectionConfig {
  id: string;
  title: string;
  fields: DynamicFieldConfig[];
}

interface FormShellProps {
  title: string;
  tableName: string;
  formId?: number;
  recordId?: number | string | null;
  sections: FormSectionConfig[];
  values: Record<string, any>;
  errors?: Record<string, string>;
  alignmentType?: number;
  saving?: boolean;
  isDocumentEnabled?: boolean;
  documents?: any[];
  onUploadDocument?: (file: File) => Promise<void>;
  onChange: (name: string, value: any) => void;
  onSave: (mode: 'save' | 'continue' | 'reuse') => void;
  onCancel: () => void;
  extraTabs?: Array<{ id: string; title: string; content: React.ReactNode }>;
}

export const FormShell: React.FC<FormShellProps> = ({
  title,
  tableName,
  formId = 0,
  recordId,
  sections,
  values,
  errors = {},
  alignmentType = 2,
  saving = false,
  isDocumentEnabled = false,
  documents = [],
  onUploadDocument,
  onChange,
  onSave,
  onCancel,
  extraTabs = []
}) => {
  const { showToast } = useToast();
  const [activeTab, setActiveTab] = useState<string>(sections[0]?.id || 'main');
  const [fieldPerms, setFieldPerms] = useState<Record<string, FieldPermissionRule>>({});
  const [workflowDef, setWorkflowDef] = useState<WorkflowDefinition | null>(null);
  const [workflowStatus, setWorkflowStatus] = useState<string>('');
  const [showAuditModal, setShowAuditModal] = useState(false);
  const [auditLogs, setAuditLogs] = useState<AuditLogEntry[]>([]);

  useEffect(() => {
    if (sections.length > 0 && !sections.some((s) => s.id === activeTab) && activeTab !== '__documents' && !extraTabs.some((t) => t.id === activeTab)) {
      setActiveTab(sections[0].id);
    }
  }, [sections, extraTabs, activeTab]);

  // Hydrate case-mismatched API DTO keys (e.g. sessioncode -> sessionCode) into parent form state so parent validate() & submit pass cleanly
  useEffect(() => {
    if (!values || typeof values !== 'object') return;
    const keys = Object.keys(values);
    if (keys.length === 0) return;
    sections.forEach((sec) => {
      sec.fields.forEach((fld) => {
        if (values[fld.name] === undefined) {
          const ciKey = keys.find((k) => k.toLowerCase() === fld.name.toLowerCase());
          if (ciKey && values[ciKey] !== undefined) {
            onChange(fld.name, values[ciKey]);
          }
        }
      });
    });
  }, [sections, values, onChange]);

  useEffect(() => {
    if (!formId) return;
    fetchCurrentFieldPermissions(formId).then(setFieldPerms);
    fetchWorkflowByForm(formId).then(setWorkflowDef);
    if (recordId) {
      fetchWorkflowStatus(formId, Number(recordId)).then((s) => {
        if (s?.currentStatus || s?.statusName) setWorkflowStatus(s.currentStatus || s.statusName);
      });
    }
  }, [formId, recordId]);

  const handleOpenAudit = async () => {
    setShowAuditModal(true);
    const logs = await fetchAuditLogs(tableName, recordId ?? undefined);
    setAuditLogs(logs);
  };

  const handleTransition = async (actionName: string) => {
    if (!formId || !recordId) return;
    try {
      await triggerWorkflowTransition({ formId, recordId: Number(recordId), actionName });
      showToast(`Workflow action "${actionName}" applied.`, 'success');
      const s = await fetchWorkflowStatus(formId, Number(recordId));
      if (s?.currentStatus || s?.statusName) setWorkflowStatus(s.currentStatus || s.statusName);
    } catch (e: any) {
      showToast(e?.message || 'Workflow transition failed.', 'error');
    }
  };

  return (
    <div className="uko-card p-3 p-md-4">
      {/* Header matching Uko Form Header */}
      <div className="d-flex justify-content-between align-items-center flex-wrap gap-3 mb-3 pb-3" style={{ borderBottom: '1px solid var(--uko-border)' }}>
        <div className="d-flex align-items-center gap-3">
          <div
            className="d-inline-flex align-items-center justify-content-center flex-shrink-0"
            style={{
              width: 38,
              height: 38,
              borderRadius: 10,
              background: 'var(--uko-primary-soft)',
              color: 'var(--uko-primary)'
            }}
          >
            <FileText size={18} />
          </div>
          <div>
            <h5 className="fw-bold mb-0" style={{ fontSize: '1.08rem', color: 'var(--uko-text)' }}>
              {title}
            </h5>
            {workflowStatus && <span className="uko-pill-badge primary mt-1">Workflow: {workflowStatus}</span>}
          </div>
        </div>

        <div className="d-flex flex-wrap gap-2 align-items-center">
          {workflowDef?.transitions &&
            recordId &&
            workflowDef.transitions.map((tr) => (
              <button
                key={tr.id}
                type="button"
                className="uko-btn-outline"
                style={{ padding: '6px 12px', fontSize: '0.8rem' }}
                onClick={() => handleTransition(tr.actionName)}
              >
                {tr.actionName}
              </button>
            ))}
          {recordId && (
            <button
              type="button"
              className="uko-btn-outline"
              style={{ padding: '6px 12px', fontSize: '0.8rem' }}
              onClick={handleOpenAudit}
            >
              <History size={14} /> Audit Trail
            </button>
          )}
        </div>
      </div>

      {/* Uko Section Tabs */}
      {(sections.length > 1 || extraTabs.length > 0 || isDocumentEnabled) && (
        <div className="uko-tabs">
          {sections.map((sec) => (
            <button
              key={sec.id}
              type="button"
              className={`uko-tab-btn ${activeTab === sec.id ? 'active' : ''}`}
              onClick={() => setActiveTab(sec.id)}
            >
              {sec.title}
            </button>
          ))}
          {extraTabs.map((tab) => (
            <button
              key={tab.id}
              type="button"
              className={`uko-tab-btn ${activeTab === tab.id ? 'active' : ''}`}
              onClick={() => setActiveTab(tab.id)}
            >
              {tab.title}
            </button>
          ))}
          {isDocumentEnabled && (
            <button
              type="button"
              className={`uko-tab-btn ${activeTab === '__documents' ? 'active' : ''}`}
              onClick={() => setActiveTab('__documents')}
            >
              Documents ({documents.length})
            </button>
          )}
        </div>
      )}

      {/* Active Section Fields */}
      <div className="pt-1">
        {sections.map(
          (sec) =>
            activeTab === sec.id && (
              <div key={sec.id} className="row g-3">
                {sec.fields.map((fld) => {
                  const perm = fieldPerms[fld.name.toLowerCase()];
                  const mergedField: DynamicFieldConfig = {
                    ...fld,
                    hidden: fld.hidden || perm?.isVisible === false,
                    readOnly: fld.readOnly || perm?.isEditable === false
                  };
                  const rawKeyMatch =
                    values[fld.name] !== undefined
                      ? fld.name
                      : Object.keys(values).find((k) => k.toLowerCase() === fld.name.toLowerCase());
                  const fieldVal = rawKeyMatch ? values[rawKeyMatch] : values[fld.name];
                  return (
                    <div key={fld.name} className={fld.colSpan === 12 ? 'col-12' : 'col-12 col-md-6'}>
                      <DynamicField
                        field={mergedField}
                        value={fieldVal}
                        allValues={values}
                        onChange={(k, v) => {
                          if (rawKeyMatch && rawKeyMatch !== k) onChange(rawKeyMatch, v);
                          onChange(k, v);
                        }}
                        alignmentType={alignmentType}
                        error={
                          fieldVal !== undefined && fieldVal !== null && fieldVal !== '' && /is required/i.test(errors[fld.name] || '')
                            ? undefined
                            : errors[fld.name]
                        }
                      />
                    </div>
                  );
                })}
              </div>
            )
        )}

        {extraTabs.map((tab) => activeTab === tab.id && <div key={tab.id}>{tab.content}</div>)}

        {isDocumentEnabled && activeTab === '__documents' && (
          <div>
            {onUploadDocument && (
              <label
                htmlFor="form_doc_upload"
                className="uko-dropzone w-100 d-block mb-3"
                onDragOver={(e) => e.preventDefault()}
                onDrop={async (e) => {
                  e.preventDefault();
                  const file = e.dataTransfer.files?.[0];
                  if (file) await onUploadDocument(file);
                }}
              >
                <UploadCloud size={28} style={{ color: 'var(--uko-text-muted)' }} className="mb-1" />
                <div style={{ fontWeight: 600, fontSize: '0.88rem', color: 'var(--uko-primary)' }}>
                  Drop file here or click to upload
                </div>
                <div style={{ fontSize: '0.76rem', color: 'var(--uko-text-muted)' }}>
                  Attach supporting documents directly from your device
                </div>
                <input
                  id="form_doc_upload"
                  type="file"
                  className="d-none"
                  onChange={async (e) => {
                    const file = e.target.files?.[0];
                    if (file) await onUploadDocument(file);
                  }}
                />
              </label>
            )}

            <div className="d-flex flex-column gap-2">
              {documents.length === 0 ? (
                <div className="text-center py-4" style={{ color: 'var(--uko-text-muted)', fontSize: '0.85rem' }}>
                  No documents attached yet.
                </div>
              ) : (
                documents.map((doc, idx) => (
                  <div
                    key={doc.id || idx}
                    className="d-flex justify-content-between align-items-center px-3 py-2"
                    style={{
                      borderRadius: 10,
                      border: '1px solid var(--uko-border)',
                      background: 'var(--uko-surface-alt)'
                    }}
                  >
                    <span className="d-inline-flex align-items-center gap-2" style={{ fontWeight: 500, fontSize: '0.86rem' }}>
                      <Paperclip size={14} style={{ color: 'var(--uko-primary)' }} />
                      {doc.fileName || doc.documentName || doc.name}
                    </span>
                  </div>
                ))
              )}
            </div>
          </div>
        )}
      </div>

      {/* Uko Action Bar */}
      <div
        className="d-flex justify-content-end flex-wrap gap-2 mt-4 pt-3"
        style={{ borderTop: '1px solid var(--uko-border)' }}
      >
        <button type="button" className="uko-btn-outline" onClick={onCancel}>
          <XCircle size={15} /> Cancel
        </button>
        <button
          type="button"
          className="uko-btn-outline"
          disabled={saving}
          onClick={() => onSave('reuse')}
        >
          Save &amp; Reuse
        </button>
        <button
          type="button"
          className="uko-btn-outline"
          style={{ borderColor: 'var(--uko-primary)', color: 'var(--uko-primary)' }}
          disabled={saving}
          onClick={() => onSave('continue')}
        >
          Save &amp; Continue
        </button>
        <button
          type="button"
          className="uko-btn-primary"
          disabled={saving}
          onClick={() => onSave('save')}
        >
          <Save size={15} /> {saving ? 'Saving...' : 'Save'}
        </button>
      </div>

      {/* Audit Trail Modal */}
      {showAuditModal && (
        <div
          style={{
            position: 'fixed',
            inset: 0,
            background: 'rgba(15, 23, 42, 0.45)',
            zIndex: 9998,
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            padding: 16
          }}
          onClick={() => setShowAuditModal(false)}
        >
          <div
            className="uko-card p-3 p-md-4"
            style={{ width: '100%', maxWidth: 780, maxHeight: '82vh', overflowY: 'auto' }}
            onClick={(e) => e.stopPropagation()}
          >
            <div className="d-flex justify-content-between align-items-center mb-3 pb-2" style={{ borderBottom: '1px solid var(--uko-border)' }}>
              <h6 className="fw-bold mb-0">Audit Trail ({tableName} #{recordId})</h6>
              <button
                type="button"
                className="uko-icon-btn"
                style={{ width: 32, height: 32 }}
                onClick={() => setShowAuditModal(false)}
              >
                <X size={15} />
              </button>
            </div>
            <div className="uko-table-wrap">
              <table className="uko-table">
                <thead>
                  <tr>
                    <th>Action</th>
                    <th>Field</th>
                    <th>Old</th>
                    <th>New</th>
                    <th>User</th>
                    <th>Date</th>
                  </tr>
                </thead>
                <tbody>
                  {auditLogs.length === 0 ? (
                    <tr>
                      <td colSpan={6} className="text-center py-4" style={{ color: 'var(--uko-text-muted)' }}>
                        No audit logs found.
                      </td>
                    </tr>
                  ) : (
                    auditLogs.map((l, i) => (
                      <tr key={l.id || i}>
                        <td>
                          <span className="uko-pill-badge primary">{l.action}</span>
                        </td>
                        <td>{l.fieldName}</td>
                        <td>{l.oldValue}</td>
                        <td>{l.newValue}</td>
                        <td>{l.changedBy}</td>
                        <td>{l.changedDate}</td>
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
