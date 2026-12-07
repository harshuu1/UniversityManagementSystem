import React, { useEffect, useRef, useState } from 'react';
import SignatureCanvas from 'react-signature-canvas';
import bwipjs from 'bwip-js';
import { UploadCloud, X } from 'lucide-react';
import { http } from '../../api/httpClient';
import { getAppConfig } from '../../config/appConfig';

export interface FieldOption {
  value: any;
  label: string;
}

export interface DynamicFieldConfig {
  name: string;
  label: string;
  controlType: string;
  dataType?: string;
  required?: boolean;
  readOnly?: boolean;
  hidden?: boolean;
  maxLength?: number;
  placeholder?: string;
  options?: FieldOption[];
  lookupEndpoint?: string;
  lookupValueField?: string;
  lookupTextField?: string;
  parentField?: string;
  cascadeEndpoint?: string;
  barcodeType?: string;
  min?: number;
  max?: number;
  step?: number;
  colSpan?: number;
}

interface DynamicFieldProps {
  field: DynamicFieldConfig;
  value: any;
  allValues?: Record<string, any>;
  onChange: (name: string, value: any) => void;
  alignmentType?: number;
  error?: string;
}

const BarcodeView: React.FC<{ value: string; barcodeType?: string }> = ({ value, barcodeType = 'code128' }) => {
  const canvasRef = useRef<HTMLCanvasElement | null>(null);
  useEffect(() => {
    if (!canvasRef.current || !value) return;
    try {
      const bcidMap: Record<string, string> = {
        qrcode: 'qrcode',
        code128: 'code128',
        code39: 'code39',
        code93: 'code93',
        code11: 'code11'
      };
      const bcid = bcidMap[(barcodeType || '').toLowerCase()] || 'code128';
      bwipjs.toCanvas(canvasRef.current, {
        bcid,
        text: String(value),
        scale: bcid === 'qrcode' ? 3 : 2,
        height: bcid === 'qrcode' ? 24 : 10,
        includetext: bcid !== 'qrcode'
      });
    } catch {
      // Ignore transient invalid barcode strings while typing
    }
  }, [value, barcodeType]);
  if (!value) return null;
  return <canvas ref={canvasRef} style={{ maxWidth: '100%', marginTop: 6 }} />;
};

const MultiSelectControl: React.FC<{
  id: string;
  label: string;
  options: FieldOption[];
  selected: string[];
  disabled?: boolean;
  onChange: (nextValues: any[]) => void;
}> = ({ id, label, options, selected, disabled, onChange }) => {
  const [open, setOpen] = useState(false);
  const [filterText, setFilterText] = useState('');
  const wrapRef = useRef<HTMLDivElement | null>(null);

  useEffect(() => {
    const onDocClick = (e: MouseEvent) => {
      if (wrapRef.current && !wrapRef.current.contains(e.target as Node)) {
        setOpen(false);
      }
    };
    document.addEventListener('mousedown', onDocClick);
    return () => document.removeEventListener('mousedown', onDocClick);
  }, []);

  const filtered = options.filter((o) => o.label.toLowerCase().includes(filterText.trim().toLowerCase()));
  const numericMode = options.length > 0 && typeof options[0].value === 'number';

  const commit = (vals: string[]) => {
    onChange(numericMode ? vals.map((v) => Number(v)) : vals);
  };

  const toggleVal = (vStr: string) => {
    if (disabled) return;
    const next = selected.includes(vStr) ? selected.filter((x) => x !== vStr) : [...selected, vStr];
    commit(next);
  };

  return (
    <div ref={wrapRef} className="position-relative" id={id}>
      <div
        onClick={() => !disabled && setOpen((p) => !p)}
        className="form-control uko-input d-flex flex-wrap align-items-center justify-content-between gap-1"
        style={{ minHeight: 40, cursor: disabled ? 'not-allowed' : 'pointer' }}
      >
        <div className="d-flex flex-wrap gap-1 flex-grow-1">
          {selected.length === 0 ? (
            <span style={{ color: 'var(--uko-text-muted)', fontSize: '0.84rem' }}>Select {label}...</span>
          ) : (
            selected.slice(0, 5).map((v) => {
              const opt = options.find((o) => String(o.value) === v);
              return (
                <span key={v} className="uko-pill-badge primary" style={{ fontSize: '0.73rem' }}>
                  {opt?.label || v}
                  {!disabled && (
                    <button
                      type="button"
                      className="border-0 bg-transparent p-0 ms-1"
                      style={{ color: 'inherit', lineHeight: 1 }}
                      onClick={(e) => {
                        e.stopPropagation();
                        toggleVal(v);
                      }}
                    >
                      ×
                    </button>
                  )}
                </span>
              );
            })
          )}
          {selected.length > 5 && <span className="uko-pill-badge muted">+{selected.length - 5} more</span>}
        </div>
        <span style={{ fontSize: '0.72rem', color: 'var(--uko-text-muted)' }}>▼</span>
      </div>

      {open && !disabled && (
        <div
          className="uko-card p-2 mt-1"
          style={{ position: 'absolute', left: 0, right: 0, zIndex: 1120, boxShadow: 'var(--uko-shadow-lg)', maxHeight: 270, display: 'flex', flexDirection: 'column' }}
        >
          <input
            type="text"
            className="form-control form-control-sm uko-input mb-2"
            placeholder="Filter options..."
            value={filterText}
            onChange={(e) => setFilterText(e.target.value)}
            autoFocus
          />
          <div className="d-flex justify-content-between px-1 pb-1 mb-1" style={{ borderBottom: '1px solid var(--uko-border)', fontSize: '0.74rem' }}>
            <button
              type="button"
              className="border-0 bg-transparent p-0 fw-semibold"
              style={{ color: 'var(--uko-primary)' }}
              onClick={() => commit(options.map((o) => String(o.value)))}
            >
              Select All
            </button>
            <button
              type="button"
              className="border-0 bg-transparent p-0"
              style={{ color: 'var(--uko-text-muted)' }}
              onClick={() => commit([])}
            >
              Clear ({selected.length})
            </button>
          </div>
          <div style={{ overflowY: 'auto', flex: 1 }}>
            {filtered.length === 0 ? (
              <div className="text-center py-2" style={{ fontSize: '0.8rem', color: 'var(--uko-text-muted)' }}>
                No options found
              </div>
            ) : (
              filtered.map((opt) => {
                const vStr = String(opt.value);
                const checked = selected.includes(vStr);
                return (
                  <label
                    key={vStr}
                    className="d-flex align-items-center gap-2 px-2 py-1 rounded"
                    style={{ cursor: 'pointer', fontSize: '0.84rem' }}
                  >
                    <input type="checkbox" className="form-check-input mt-0" checked={checked} onChange={() => toggleVal(vStr)} />
                    <span>{opt.label}</span>
                  </label>
                );
              })
            )}
          </div>
        </div>
      )}
    </div>
  );
};

export const DynamicField: React.FC<DynamicFieldProps> = ({
  field,
  value,
  allValues = {},
  onChange,
  alignmentType = 1,
  error
}) => {
  const [options, setOptions] = useState<FieldOption[]>(field.options || []);
  const sigRef = useRef<any>(null);
  const [captchaInput, setCaptchaInput] = useState('');
  const [captchaCode] = useState(() => Math.random().toString(36).substring(2, 7).toUpperCase());

  const cType = (field.controlType || field.dataType || 'Nvarchar').toLowerCase();
  const parentKey = field.parentField
    ? Object.keys(allValues).find((k) => k.toLowerCase() === field.parentField!.toLowerCase())
    : undefined;
  const parentVal = parentKey ? allValues[parentKey] : undefined;

  useEffect(() => {
    if (field.options && field.options.length > 0) {
      setOptions(field.options);
      return;
    }
    const endpoint =
      field.parentField && field.cascadeEndpoint && parentVal !== undefined && parentVal !== '' && parentVal !== null
        ? field.cascadeEndpoint.replace('{parentValue}', encodeURIComponent(String(parentVal)))
        : field.lookupEndpoint;
    if (!endpoint) return;

    let active = true;
    http
      .get<any>(endpoint)
      .then((res) => {
        if (!active) return;
        const rows = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : [];
        const vKey = field.lookupValueField || 'id';
        const lKey = field.lookupTextField || 'name';
        const getCi = (obj: any, key: string) => {
          if (!obj || typeof obj !== 'object') return undefined;
          if (obj[key] !== undefined) return obj[key];
          const found = Object.keys(obj).find((k) => k.toLowerCase() === key.toLowerCase());
          return found ? obj[found] : undefined;
        };
        setOptions(
          rows.map((r: any) => ({
            value: getCi(r, vKey) ?? r.ID ?? r.Id ?? r.value ?? r.id,
            label: String(
              getCi(r, lKey) ??
                r.Name ??
                r.name ??
                r.displayName ??
                r.DisplayName ??
                r.notificationTitle ??
                r.NotificationTitle ??
                r.kpiTitle ??
                r.KPITitle ??
                r.reportName ??
                r.ReportName ??
                r.formName ??
                r.FormName ??
                r.title ??
                r.Text ??
                r.label ??
                getCi(r, vKey) ??
                ''
            )
          }))
        );
      })
      .catch(() => {
        if (active) setOptions([]);
      });
    return () => {
      active = false;
    };
  }, [field.lookupEndpoint, field.cascadeEndpoint, field.parentField, parentVal, field.options, field.lookupValueField, field.lookupTextField]);

  if (field.hidden) return null;

  const isTop = alignmentType === 2;
  const labelNode = (
    <label htmlFor={`fld_${field.name}`} className="uko-field-label">
      {field.label}
      {field.required && <span className="text-danger ms-1">*</span>}
    </label>
  );

  const renderControl = () => {
    if (cType === 'dropdown' || cType === 'select') {
      return (
        <select
          id={`fld_${field.name}`}
          className="form-select inputcontrol"
          value={value ?? ''}
          disabled={field.readOnly}
          onChange={(e) => onChange(field.name, e.target.value)}
        >
          <option value="">Select {field.label}...</option>
          {options.map((opt) => (
            <option key={String(opt.value)} value={opt.value}>
              {opt.label}
            </option>
          ))}
        </select>
      );
    }

    if (cType === 'multiselect') {
      const selected: string[] = Array.isArray(value)
        ? value.map(String)
        : typeof value === 'string' && value
        ? value.split(',').map((s) => s.trim())
        : [];
      return (
        <MultiSelectControl
          id={`fld_${field.name}`}
          label={field.label}
          options={options}
          selected={selected}
          disabled={field.readOnly}
          onChange={(nextVals) => onChange(field.name, nextVals)}
        />
      );
    }

    if (cType === 'radiogroup') {
      return (
        <div className="d-flex flex-wrap gap-3 pt-1">
          {options.map((opt) => (
            <label key={String(opt.value)} className="d-inline-flex align-items-center gap-1" style={{ cursor: 'pointer' }}>
              <input
                type="radio"
                name={field.name}
                checked={String(value ?? '') === String(opt.value)}
                disabled={field.readOnly}
                onChange={() => onChange(field.name, opt.value)}
              />
              <span>{opt.label}</span>
            </label>
          ))}
        </div>
      );
    }

    if (cType === 'checkboxgroup') {
      const selected: string[] = Array.isArray(value)
        ? value.map(String)
        : typeof value === 'string' && value
        ? value.split(',').map((s) => s.trim())
        : [];
      return (
        <div className="d-flex flex-wrap gap-3 pt-1">
          {options.map((opt) => {
            const vStr = String(opt.value);
            const checked = selected.includes(vStr);
            return (
              <label key={vStr} className="d-inline-flex align-items-center gap-1" style={{ cursor: 'pointer' }}>
                <input
                  type="checkbox"
                  checked={checked}
                  disabled={field.readOnly}
                  onChange={(e) => {
                    const next = e.target.checked ? [...selected, vStr] : selected.filter((x) => x !== vStr);
                    onChange(field.name, next);
                  }}
                />
                <span>{opt.label}</span>
              </label>
            );
          })}
        </div>
      );
    }

    if (cType === 'bit' || cType === 'switches' || cType === 'boolean') {
      return (
        <div className="form-check form-switch pt-1">
          <input
            id={`fld_${field.name}`}
            type="checkbox"
            className="form-check-input"
            checked={Boolean(value)}
            disabled={field.readOnly}
            onChange={(e) => onChange(field.name, e.target.checked)}
            style={{ width: 42, height: 22, cursor: 'pointer' }}
          />
        </div>
      );
    }

    if (cType === 'date') {
      const v = typeof value === 'string' && value.includes('T') ? value.split('T')[0] : value || '';
      return (
        <input
          id={`fld_${field.name}`}
          type="date"
          className="form-control inputcontrol"
          value={v}
          disabled={field.readOnly}
          onChange={(e) => onChange(field.name, e.target.value)}
        />
      );
    }

    if (cType === 'datetime') {
      const v = typeof value === 'string' && value.length >= 16 ? value.slice(0, 16) : value || '';
      return (
        <input
          id={`fld_${field.name}`}
          type="datetime-local"
          className="form-control inputcontrol"
          value={v}
          disabled={field.readOnly}
          onChange={(e) => onChange(field.name, e.target.value)}
        />
      );
    }

    if (cType === 'timeduration') {
      return (
        <input
          id={`fld_${field.name}`}
          type="time"
          className="form-control inputcontrol"
          value={value || ''}
          disabled={field.readOnly}
          onChange={(e) => onChange(field.name, e.target.value)}
        />
      );
    }

    if (['int', 'bigint', 'smallint', 'tinyint', 'decimal', 'float', 'money', 'numeric'].includes(cType)) {
      const step = ['decimal', 'float', 'money', 'numeric'].includes(cType) ? '0.01' : '1';
      return (
        <input
          id={`fld_${field.name}`}
          type="number"
          step={step}
          className="form-control inputcontrol"
          value={value ?? ''}
          placeholder={field.placeholder || `Enter ${field.label}`}
          disabled={field.readOnly}
          onChange={(e) => onChange(field.name, e.target.value === '' ? null : Number(e.target.value))}
        />
      );
    }

    if (cType === 'colorpicker') {
      return (
        <div className="d-flex align-items-center gap-2">
          <input
            id={`fld_${field.name}`}
            type="color"
            className="form-control form-control-color"
            value={value || '#6950e8'}
            disabled={field.readOnly}
            onChange={(e) => onChange(field.name, e.target.value)}
            style={{ width: 44, height: 38, borderRadius: 10, padding: 3 }}
          />
          <input
            type="text"
            className="form-control uko-input"
            value={value || ''}
            readOnly
            style={{ maxWidth: 140 }}
          />
        </div>
      );
    }

    if (cType === 'slider' || cType === 'rangeslider') {
      const min = field.min ?? 0;
      const max = field.max ?? 100;
      return (
        <div className="d-flex align-items-center gap-3">
          <input
            id={`fld_${field.name}`}
            type="range"
            className="form-range"
            min={min}
            max={max}
            step={field.step ?? 1}
            value={Number(value ?? min)}
            disabled={field.readOnly}
            onChange={(e) => onChange(field.name, Number(e.target.value))}
          />
          <span className="uko-pill-badge primary">{value ?? min}</span>
        </div>
      );
    }

    if (cType === 'rating') {
      const stars = field.max ?? 5;
      const current = Number(value ?? 0);
      return (
        <div className="d-flex gap-1 pt-1">
          {Array.from({ length: stars }, (_, idx) => {
            const val = idx + 1;
            return (
              <button
                key={val}
                type="button"
                disabled={field.readOnly}
                onClick={() => onChange(field.name, val)}
                style={{
                  border: 'none',
                  background: 'transparent',
                  fontSize: '1.35rem',
                  color: val <= current ? '#f59e0b' : '#cbd5e1',
                  cursor: 'pointer',
                  padding: '0 2px'
                }}
              >
                ★
              </button>
            );
          })}
        </div>
      );
    }

    if (cType === 'richtexteditor') {
      return (
        <textarea
          id={`fld_${field.name}`}
          rows={4}
          className="form-control inputcontrol"
          value={value ?? ''}
          disabled={field.readOnly}
          placeholder={field.placeholder || `Enter ${field.label}...`}
          onChange={(e) => onChange(field.name, e.target.value)}
        />
      );
    }

    if (cType === 'signature') {
      return (
        <div style={{ border: '1px solid rgba(148,163,184,0.4)', borderRadius: 10, padding: 8, background: '#fff' }}>
          <SignatureCanvas
            ref={sigRef}
            penColor="#0f172a"
            canvasProps={{ width: 320, height: 110, style: { width: '100%', height: 110 } }}
            onEnd={() => {
              if (sigRef.current && !sigRef.current.isEmpty()) {
                onChange(field.name, sigRef.current.toDataURL());
              }
            }}
          />
          <div className="d-flex justify-content-end mt-1">
            <button
              type="button"
              className="btn btn-sm btn-outline-secondary"
              onClick={() => {
                sigRef.current?.clear();
                onChange(field.name, '');
              }}
            >
              Clear
            </button>
          </div>
        </div>
      );
    }

    if (cType === 'image' || cType === 'imageupload' || cType === 'varbinary') {
      const apiBase = getAppConfig().apiBaseUrl;
      const previewUrl =
        typeof value === 'string' && value
          ? value.startsWith('data:') || value.startsWith('http')
            ? value
            : `${apiBase}/Uploads/${value}`
          : '';
      const handleFile = (file?: File) => {
        if (!file || field.readOnly) return;
        const reader = new FileReader();
        reader.onload = () => onChange(field.name, reader.result);
        reader.readAsDataURL(file);
      };
      return (
        <div className="d-flex flex-column gap-2">
          {previewUrl && (
            <div className="d-inline-flex align-items-center gap-3 p-2" style={{ borderRadius: 12, border: '1px solid var(--uko-border)', background: 'var(--uko-surface-alt)' }}>
              <img src={previewUrl} alt={field.label} style={{ maxHeight: 76, maxWidth: 140, objectFit: 'contain', borderRadius: 8 }} />
              {!field.readOnly && (
                <button
                  type="button"
                  className="uko-icon-btn"
                  style={{ width: 30, height: 30, borderRadius: 8, color: 'var(--uko-danger)' }}
                  onClick={() => onChange(field.name, '')}
                  title="Remove"
                >
                  <X size={14} />
                </button>
              )}
            </div>
          )}
          <label
            htmlFor={`fld_${field.name}`}
            className="uko-dropzone m-0"
            onDragOver={(e) => e.preventDefault()}
            onDrop={(e) => {
              e.preventDefault();
              handleFile(e.dataTransfer.files?.[0]);
            }}
          >
            <UploadCloud size={26} style={{ color: 'var(--uko-text-muted)' }} className="mb-1" />
            <div style={{ fontWeight: 600, fontSize: '0.84rem', color: 'var(--uko-primary)' }}>
              Drop file here or click to upload
            </div>
            <div style={{ fontSize: '0.74rem', color: 'var(--uko-text-muted)' }}>
              {cType === 'varbinary' ? 'Browse files from your device' : 'PNG, JPG, GIF or SVG'}
            </div>
            <input
              id={`fld_${field.name}`}
              type="file"
              className="d-none"
              disabled={field.readOnly}
              accept={cType === 'varbinary' ? undefined : 'image/*'}
              onChange={(e) => handleFile(e.target.files?.[0])}
            />
          </label>
        </div>
      );
    }

    if (cType === 'barcode') {
      return (
        <div>
          <input
            id={`fld_${field.name}`}
            type="text"
            className="form-control inputcontrol"
            value={value ?? ''}
            disabled={field.readOnly}
            placeholder={field.placeholder || `Enter ${field.label}`}
            onChange={(e) => onChange(field.name, e.target.value)}
          />
          <BarcodeView value={value || ''} barcodeType={field.barcodeType} />
        </div>
      );
    }

    if (cType === 'captcha') {
      return (
        <div className="d-flex align-items-center gap-2">
          <span className="badge bg-dark px-3 py-2" style={{ letterSpacing: 3, fontSize: '0.95rem' }}>
            {captchaCode}
          </span>
          <input
            type="text"
            className="form-control inputcontrol"
            placeholder="Enter captcha"
            value={captchaInput}
            onChange={(e) => {
              setCaptchaInput(e.target.value);
              onChange(field.name, e.target.value.toUpperCase() === captchaCode ? captchaCode : '');
            }}
          />
        </div>
      );
    }

    if (cType === 'hyperlink') {
      return (
        <div className="d-flex gap-2 align-items-center">
          <input
            id={`fld_${field.name}`}
            type="url"
            className="form-control inputcontrol"
            value={value ?? ''}
            disabled={field.readOnly}
            placeholder="https://..."
            onChange={(e) => onChange(field.name, e.target.value)}
          />
          {value && (
            <a href={String(value)} target="_blank" rel="noreferrer" className="btn btn-sm btn-outline-primary">
              Open
            </a>
          )}
        </div>
      );
    }

    return (
      <input
        id={`fld_${field.name}`}
        type="text"
        className="form-control inputcontrol"
        maxLength={field.maxLength}
        value={value ?? ''}
        disabled={field.readOnly}
        placeholder={field.placeholder || `Enter ${field.label}`}
        onChange={(e) => onChange(field.name, e.target.value)}
      />
    );
  };

  return isTop ? (
    <div className="mb-3">
      {labelNode}
      {renderControl()}
      {error && <div className="text-danger mt-1" style={{ fontSize: '0.78rem' }}>{error}</div>}
    </div>
  ) : (
    <div className="row g-2 align-items-center mb-3">
      <div className="col-12 col-md-4">{labelNode}</div>
      <div className="col-12 col-md-8">
        {renderControl()}
        {error && <div className="text-danger mt-1" style={{ fontSize: '0.78rem' }}>{error}</div>}
      </div>
    </div>
  );
};
