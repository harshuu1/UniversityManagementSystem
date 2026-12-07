import React, { useState } from 'react';
import { ChevronDown, ChevronRight, Filter, RotateCcw, Search } from 'lucide-react';
import { DynamicField, DynamicFieldConfig } from '../controls/DynamicField';

export interface SearchFilterCriterion {
  field: string;
  operator: string;
  value: any;
}

interface SearchCriteriaPanelProps {
  fields: DynamicFieldConfig[];
  onSearch: (filters: SearchFilterCriterion[]) => void;
  onClear: () => void;
}

const OPERATORS = [
  { value: 'contains', label: 'Contains' },
  { value: 'eq', label: 'Equals' },
  { value: 'neq', label: 'Not Equals' },
  { value: 'startswith', label: 'Starts With' },
  { value: 'endswith', label: 'Ends With' },
  { value: 'gte', label: '>=' },
  { value: 'lte', label: '<=' }
];

export const SearchCriteriaPanel: React.FC<SearchCriteriaPanelProps> = ({ fields, onSearch, onClear }) => {
  const [expanded, setExpanded] = useState(false);
  const [values, setValues] = useState<Record<string, any>>({});
  const [ops, setOps] = useState<Record<string, string>>({});

  if (!fields || fields.length === 0) return null;

  const activeCount = fields.filter((f) => {
    const v = values[f.name];
    return v !== undefined && v !== null && v !== '';
  }).length;

  const triggerSearch = () => {
    const activeFilters: SearchFilterCriterion[] = [];
    for (const f of fields) {
      const val = values[f.name];
      if (val !== undefined && val !== null && val !== '') {
        activeFilters.push({
          field: f.name,
          operator: ops[f.name] || (f.controlType === 'Int' || f.controlType === 'DropDown' ? 'eq' : 'contains'),
          value: val
        });
      }
    }
    onSearch(activeFilters);
  };

  const handleClear = () => {
    setValues({});
    setOps({});
    onClear();
  };

  return (
    <div className="uko-card mb-3">
      <button
        type="button"
        onClick={() => setExpanded((p) => !p)}
        className="w-100 d-flex align-items-center justify-content-between px-3 px-md-4 py-3 border-0 bg-transparent"
        style={{ cursor: 'pointer', fontWeight: 600, fontSize: '0.9rem', color: 'var(--uko-text)' }}
      >
        <span className="d-inline-flex align-items-center gap-2">
          <span
            className="d-inline-flex align-items-center justify-content-center"
            style={{
              width: 28,
              height: 28,
              borderRadius: 8,
              background: 'var(--uko-primary-soft)',
              color: 'var(--uko-primary)'
            }}
          >
            <Filter size={14} />
          </span>
          <span>Search Criteria</span>
          {activeCount > 0 && <span className="uko-pill-badge primary">{activeCount} active</span>}
        </span>
        {expanded ? (
          <ChevronDown size={18} style={{ color: 'var(--uko-text-secondary)' }} />
        ) : (
          <ChevronRight size={18} style={{ color: 'var(--uko-text-secondary)' }} />
        )}
      </button>

      {expanded && (
        <div className="px-3 px-md-4 pb-3 pt-2" style={{ borderTop: '1px solid var(--uko-border)' }}>
          <div className="row g-3 mt-1">
            {fields.map((f) => {
              const cLow = (f.controlType || '').toLowerCase();
              const defaultOp = cLow === 'int' || cLow === 'dropdown' ? 'eq' : 'contains';
              return (
                <div key={f.name} className="col-12 col-lg-6">
                  <div className="d-flex flex-column flex-sm-row align-items-stretch align-items-sm-start gap-2">
                    <div style={{ flex: '0 0 132px' }}>
                      <label className="uko-field-label">Operator</label>
                      <select
                        className="form-select uko-select w-100"
                        value={ops[f.name] || defaultOp}
                        onChange={(e) => setOps((p) => ({ ...p, [f.name]: e.target.value }))}
                      >
                        {OPERATORS.map((o) => (
                          <option key={o.value} value={o.value}>
                            {o.label}
                          </option>
                        ))}
                      </select>
                    </div>
                    <div className="flex-grow-1 uko-search-field-compact" style={{ minWidth: 0 }}>
                      <DynamicField
                        field={{ ...f, required: false }}
                        value={values[f.name] ?? ''}
                        allValues={values}
                        onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                        alignmentType={2}
                      />
                    </div>
                  </div>
                </div>
              );
            })}
          </div>
          <div className="d-flex flex-wrap justify-content-end gap-2 mt-3 pt-2" style={{ borderTop: '1px solid var(--uko-border)' }}>
            <button type="button" className="uko-btn-outline" onClick={handleClear}>
              <RotateCcw size={14} /> Clear
            </button>
            <button type="button" className="uko-btn-primary" onClick={triggerSearch}>
              <Search size={14} /> Search
            </button>
          </div>
        </div>
      )}
    </div>
  );
};
