import React, { useCallback, useEffect, useState } from 'react';
import { useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { Database, Play, Plus, Save, Trash2, XCircle } from 'lucide-react';
import { http } from '../../api/httpClient';
import { DynamicField } from '../../components/controls/DynamicField';
import { useToast } from '../../contexts/ToastContext';

export const PredefinedQueryDetailsPage: React.FC = () => {
  const { id } = useParams();
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const { showToast } = useToast();

  const initialId = Number(id || searchParams.get('id') || 0);
  const [queryId, setQueryId] = useState<number>(initialId);
  const [activeTab, setActiveTab] = useState<'summary' | 'execute'>('summary');

  const [values, setValues] = useState<Record<string, any>>({
    name: '',
    queryTypeId: '',
    dynamicQuery: '',
    queryDescription: '',
    usageDescription: '',
    pageOffSet: 1,
    pageSize: 50
  });
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  const [params, setParams] = useState<any[]>([]);
  const [newParam, setNewParam] = useState({ paramName: '', fieldType: 1, defaultValue: '', description: '' });
  const [paramValues, setParamValues] = useState<Record<string, string>>({});
  const [testRows, setTestRows] = useState<any[]>([]);
  const [testing, setTesting] = useState(false);

  useEffect(() => {
    setQueryId(Number(id || searchParams.get('id') || 0));
  }, [id, searchParams]);

  const loadParams = useCallback(async (qid: number) => {
    if (!qid) return;
    try {
      const res = await http.get<any[]>(`/predefined-query-parameters/${qid}/parameters`);
      const list = Array.isArray(res) ? res : [];
      setParams(list);
      const pv: Record<string, string> = {};
      list.forEach((p) => {
        if (p.paramName) pv[p.paramName] = p.defaultValue || '';
      });
      setParamValues(pv);
    } catch {
      setParams([]);
    }
  }, []);

  useEffect(() => {
    if (!queryId) return;
    http
      .get<any>(`/predefined-queries/${queryId}`)
      .then((res) => {
        if (res) {
          setValues({
            id: res.id ?? queryId,
            name: res.name ?? '',
            queryTypeId: res.queryTypeId ?? '',
            dynamicQuery: res.dynamicQuery ?? '',
            queryDescription: res.queryDescription ?? '',
            usageDescription: res.usageDescription ?? '',
            pageOffSet: res.pageOffSet ?? 1,
            pageSize: res.pageSize ?? 50
          });
        }
      })
      .catch((e: any) => showToast(e?.message || 'Failed loading query.', 'error'));
    loadParams(queryId);
  }, [queryId, showToast, loadParams]);

  const handleSave = async (mode: 'save' | 'continue') => {
    const errs: Record<string, string> = {};
    if (!String(values.name || '').trim()) errs.name = 'Query Name is required.';
    if (!values.queryTypeId) errs.queryTypeId = 'Query Type is required.';
    if (!String(values.dynamicQuery || '').trim()) errs.dynamicQuery = 'SQL Query is required.';
    setErrors(errs);
    if (Object.keys(errs).length > 0) return;

    setSaving(true);
    try {
      const payload = {
        id: queryId,
        name: String(values.name).trim(),
        queryTypeId: Number(values.queryTypeId),
        dynamicQuery: values.dynamicQuery,
        queryDescription: values.queryDescription || '',
        usageDescription: values.usageDescription || '',
        pageOffSet: Number(values.pageOffSet || 1),
        pageSize: Number(values.pageSize || 50)
      };
      if (queryId > 0) {
        await http.put(`/predefined-queries?id=${queryId}`, payload);
        showToast('Predefined Query updated.', 'success');
        if (mode === 'save') navigate('/PredefinedQuery/PredefinedQueryList');
      } else {
        const res = await http.post<any>('/predefined-query', payload);
        const createdId = typeof res === 'number' ? res : Number(res?.id ?? res?.ID ?? res?.data ?? 0);
        showToast('Predefined Query created.', 'success');
        if (mode === 'continue' && createdId > 0) {
          setQueryId(createdId);
          navigate(`/PredefinedQuery/PredefinedQueryDetails/${createdId}`, { replace: true });
        } else {
          navigate('/PredefinedQuery/PredefinedQueryList');
        }
      }
    } catch (err: any) {
      showToast(err?.message || 'Failed saving predefined query.', 'error');
    } finally {
      setSaving(false);
    }
  };

  const handleAddParam = async () => {
    if (!queryId || !newParam.paramName.trim()) {
      showToast('Parameter name is required.', 'warning');
      return;
    }
    try {
      await http.post('/predefined-query-parameter', {
        predefinedQueriesID: queryId,
        paramName: newParam.paramName.trim(),
        fieldType: Number(newParam.fieldType || 1),
        defaultValue: newParam.defaultValue,
        description: newParam.description
      });
      setNewParam({ paramName: '', fieldType: 1, defaultValue: '', description: '' });
      showToast('Parameter added.', 'success');
      loadParams(queryId);
    } catch (e: any) {
      showToast(e?.message || 'Failed adding parameter.', 'error');
    }
  };

  const handleDeleteParam = async (pid: number) => {
    try {
      await http.del(`/predefined-query-parameters/${pid}`);
      showToast('Parameter deleted.', 'success');
      loadParams(queryId);
    } catch (e: any) {
      showToast(e?.message || 'Failed deleting parameter.', 'error');
    }
  };

  const handleTestExecute = async () => {
    if (!queryId) return;
    setTesting(true);
    try {
      const res = await http.post<any>(`/predefined-queries/${queryId}/test`, {
        parameters: paramValues,
        pageOffset: Number(values.pageOffSet || 1),
        pageSize: Number(values.pageSize || 25)
      });
      const rows = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.rows) ? res.rows : [];
      setTestRows(rows);
      showToast(`Query executed (${rows.length} rows).`, 'success');
    } catch (e: any) {
      showToast(e?.message || 'Query execution failed.', 'error');
    } finally {
      setTesting(false);
    }
  };

  const resultCols = testRows.length > 0 ? Object.keys(testRows[0]) : [];

  return (
    <div className="uko-card p-3 p-md-4">
      <div className="d-flex justify-content-between align-items-center flex-wrap gap-3 mb-3 pb-3" style={{ borderBottom: '1px solid var(--uko-border)' }}>
        <div className="d-flex align-items-center gap-3">
          <div
            className="d-inline-flex align-items-center justify-content-center"
            style={{ width: 38, height: 38, borderRadius: 10, background: 'var(--uko-primary-soft)', color: 'var(--uko-primary)' }}
          >
            <Database size={18} />
          </div>
          <div>
            <h5 className="fw-bold mb-0">{queryId > 0 ? `Query: ${values.name}` : 'Create Predefined Query'}</h5>
            <div style={{ fontSize: '0.78rem', color: 'var(--uko-text-secondary)' }}>
              Configure SQL data sources, query parameters, and live test execution
            </div>
          </div>
        </div>
      </div>

      <div className="uko-tabs">
        <button type="button" className={`uko-tab-btn ${activeTab === 'summary' ? 'active' : ''}`} onClick={() => setActiveTab('summary')}>
          Summary
        </button>
        <button
          type="button"
          disabled={queryId === 0}
          className={`uko-tab-btn ${activeTab === 'execute' ? 'active' : ''}`}
          style={{ opacity: queryId === 0 ? 0.45 : 1, cursor: queryId === 0 ? 'not-allowed' : 'pointer' }}
          onClick={() => queryId > 0 && setActiveTab('execute')}
        >
          Parameters &amp; Test Run
        </button>
      </div>

      {activeTab === 'summary' && (
        <div>
          <div className="row g-3">
            <div className="col-12 col-md-6">
              <DynamicField
                field={{ name: 'name', label: 'Query Name', controlType: 'Nvarchar', required: true }}
                value={values.name}
                onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                alignmentType={2}
                error={errors.name}
              />
            </div>
            <div className="col-12 col-md-6">
              <DynamicField
                field={{
                  name: 'queryTypeId',
                  label: 'Query Type',
                  controlType: 'DropDown',
                  required: true,
                  lookupEndpoint: '/query-types',
                  lookupValueField: 'id',
                  lookupTextField: 'name'
                }}
                value={values.queryTypeId}
                onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                alignmentType={2}
                error={errors.queryTypeId}
              />
            </div>
            <div className="col-12 col-md-6">
              <DynamicField
                field={{ name: 'queryDescription', label: 'Query Description', controlType: 'Nvarchar' }}
                value={values.queryDescription}
                onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                alignmentType={2}
              />
            </div>
            <div className="col-12 col-md-3">
              <DynamicField
                field={{ name: 'pageOffSet', label: 'Page Offset', controlType: 'Int' }}
                value={values.pageOffSet}
                onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                alignmentType={2}
              />
            </div>
            <div className="col-12 col-md-3">
              <DynamicField
                field={{ name: 'pageSize', label: 'Page Size', controlType: 'Int' }}
                value={values.pageSize}
                onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                alignmentType={2}
              />
            </div>
            <div className="col-12">
              <label className="uko-field-label">
                Dynamic SQL Query <span className="text-danger">*</span>
              </label>
              <textarea
                rows={6}
                className="form-control uko-input"
                style={{ fontFamily: "'JetBrains Mono', monospace", fontSize: '0.84rem' }}
                placeholder="SELECT ... FROM ..."
                value={values.dynamicQuery}
                onChange={(e) => setValues((p) => ({ ...p, dynamicQuery: e.target.value }))}
              />
              {errors.dynamicQuery && <div className="text-danger mt-1" style={{ fontSize: '0.78rem' }}>{errors.dynamicQuery}</div>}
            </div>
            <div className="col-12">
              <DynamicField
                field={{ name: 'usageDescription', label: 'Usage Notes', controlType: 'Nvarchar', colSpan: 12 }}
                value={values.usageDescription}
                onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                alignmentType={2}
              />
            </div>
          </div>

          <div className="d-flex justify-content-end flex-wrap gap-2 mt-4 pt-3" style={{ borderTop: '1px solid var(--uko-border)' }}>
            <button type="button" className="uko-btn-outline" onClick={() => navigate('/PredefinedQuery/PredefinedQueryList')}>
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

      {activeTab === 'execute' && queryId > 0 && (
        <div>
          <div className="uko-card p-3 mb-3" style={{ boxShadow: 'none', background: 'var(--uko-surface-alt)' }}>
            <div className="row g-2 align-items-end">
              <div className="col-12 col-md-4">
                <label className="uko-field-label">Param Name</label>
                <input
                  type="text"
                  className="form-control uko-input"
                  placeholder="@ParamName"
                  value={newParam.paramName}
                  onChange={(e) => setNewParam((p) => ({ ...p, paramName: e.target.value }))}
                />
              </div>
              <div className="col-12 col-md-3">
                <label className="uko-field-label">Default Value</label>
                <input
                  type="text"
                  className="form-control uko-input"
                  placeholder="Default value"
                  value={newParam.defaultValue}
                  onChange={(e) => setNewParam((p) => ({ ...p, defaultValue: e.target.value }))}
                />
              </div>
              <div className="col-12 col-md-3">
                <label className="uko-field-label">Description</label>
                <input
                  type="text"
                  className="form-control uko-input"
                  placeholder="Description"
                  value={newParam.description}
                  onChange={(e) => setNewParam((p) => ({ ...p, description: e.target.value }))}
                />
              </div>
              <div className="col-12 col-md-2">
                <button type="button" className="uko-btn-primary w-100 justify-content-center" onClick={handleAddParam}>
                  <Plus size={14} /> Add
                </button>
              </div>
            </div>
          </div>

          {params.length > 0 && (
            <div className="uko-table-wrap mb-4">
              <table className="uko-table">
                <thead>
                  <tr>
                    <th>Parameter</th>
                    <th>Description</th>
                    <th>Test Value</th>
                    <th style={{ textAlign: 'right' }}>Delete</th>
                  </tr>
                </thead>
                <tbody>
                  {params.map((p) => (
                    <tr key={p.id ?? p.ID}>
                      <td className="fw-semibold">{p.paramName}</td>
                      <td>{p.description || '—'}</td>
                      <td style={{ maxWidth: 220 }}>
                        <input
                          type="text"
                          className="form-control form-control-sm uko-input"
                          value={paramValues[p.paramName] ?? ''}
                          onChange={(e) => setParamValues((pv) => ({ ...pv, [p.paramName]: e.target.value }))}
                        />
                      </td>
                      <td style={{ textAlign: 'right' }}>
                        <button
                          type="button"
                          className="uko-icon-btn"
                          style={{ width: 30, height: 30, color: 'var(--uko-danger)' }}
                          onClick={() => handleDeleteParam(p.id ?? p.ID)}
                        >
                          <Trash2 size={14} />
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}

          <div className="d-flex justify-content-between align-items-center mb-3">
            <h6 className="fw-bold mb-0">Live Test Output</h6>
            <button type="button" className="uko-btn-primary" disabled={testing} onClick={handleTestExecute}>
              <Play size={14} /> {testing ? 'Executing...' : 'Execute Query'}
            </button>
          </div>

          {testRows.length > 0 && (
            <div className="uko-table-wrap">
              <table className="uko-table">
                <thead>
                  <tr>
                    {resultCols.map((c) => (
                      <th key={c}>{c}</th>
                    ))}
                  </tr>
                </thead>
                <tbody>
                  {testRows.map((row, rIdx) => (
                    <tr key={rIdx}>
                      {resultCols.map((c) => (
                        <td key={c}>{String(row[c] ?? '')}</td>
                      ))}
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      )}
    </div>
  );
};
