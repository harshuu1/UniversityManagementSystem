import React, { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { http } from '../../../api/httpClient';
import { FormShell, FormSectionConfig } from '../../../components/form/FormShell';
import { useToast } from '../../../contexts/ToastContext';
import { applyFormulas, FormulaRule } from '../../../engines/formulaEngine';

const SECTIONS: FormSectionConfig[] = [
  {
    "id": "sec_0_summary",
    "title": "Summary",
    "fields": [
      {
        "name": "frameworkCode",
        "label": "Framework Code (NAAC-2026 / NBA-TIER1)",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 30,
        "lookupEndpoint": null,
        "lookupValueField": "id",
        "lookupTextField": "name",
        "parentField": null,
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "frameworkName",
        "label": "Framework (NAAC / NBA / NIRF / AISHE / UGC)",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 140,
        "lookupEndpoint": null,
        "lookupValueField": "id",
        "lookupTextField": "name",
        "parentField": null,
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "versionYear",
        "label": "Manual Version Year",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 20,
        "lookupEndpoint": null,
        "lookupValueField": "id",
        "lookupTextField": "name",
        "parentField": null,
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "maxScoreScale",
        "label": "Total Weightage Points",
        "controlType": "Decimal",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": null,
        "lookupEndpoint": null,
        "lookupValueField": "id",
        "lookupTextField": "name",
        "parentField": null,
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "isActive",
        "label": "Status",
        "controlType": "Switches",
        "dataType": null,
        "required": false,
        "readOnly": false,
        "maxLength": null,
        "lookupEndpoint": null,
        "lookupValueField": "id",
        "lookupTextField": "name",
        "parentField": null,
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      }
    ]
  }
];
const FORMULAS: FormulaRule[] = [];
const DEFAULTS: Record<string, any> = {};

export const AccreditationFrameworkFormDetails: React.FC = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const { showToast } = useToast();

  const [values, setValues] = useState<Record<string, any>>({ ...DEFAULTS });
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    if (!id) {
      setValues({ ...DEFAULTS });
      return;
    }
    http
      .get<any>(`/accreditationframeworks/${id}`)
      .then((res) => {
        if (res && typeof res === 'object') {
          const normalized: Record<string, any> = { ...DEFAULTS, ...res };
          const resKeys = Object.keys(res);
          SECTIONS.forEach((s) => {
            s.fields.forEach((f) => {
              if (normalized[f.name] === undefined) {
                const ci = resKeys.find((k) => k.toLowerCase() === f.name.toLowerCase());
                if (ci && res[ci] !== undefined) normalized[f.name] = res[ci];
              }
            });
          });
          setValues(normalized);
        }
      })
      .catch((err: any) => showToast(err?.message || 'Could not load record.', 'error'));
  }, [id, showToast]);

  const handleFieldChange = (name: string, value: any) => {
    setValues((prev) => applyFormulas(FORMULAS, { ...prev, [name]: value }));
    if (errors[name]) {
      setErrors((prev) => {
        const next = { ...prev };
        delete next[name];
        return next;
      });
    }
  };

  const validate = () => {
    const nextErr: Record<string, string> = {};
    const vKeys = Object.keys(values);
    SECTIONS.forEach((s) => {
      s.fields.forEach((f) => {
        if (f.required) {
          const ci = values[f.name] === undefined ? vKeys.find((k) => k.toLowerCase() === f.name.toLowerCase()) : undefined;
          const v = values[f.name] !== undefined ? values[f.name] : ci ? values[ci] : undefined;
          if (v === undefined || v === null || v === '') {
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
      const payload = { ...values };
      let savedRes: any;
      if (id) {
        payload.id = Number(id) || id;
        savedRes = await http.put('/forms/accreditationframeworkform', payload);
      } else {
        savedRes = await http.post('/forms/accreditationframeworkform', payload);
      }
      showToast('AccreditationFramework Form saved successfully.', 'success');
      const returnedId = savedRes?.data ?? savedRes?.id ?? id;
      if (mode === 'reuse') {
        setValues({ ...DEFAULTS });
        navigate('/AccreditationFramework/AccreditationFrameworkFormDetails');
      } else if (mode === 'continue' && returnedId) {
        navigate(`/AccreditationFramework/AccreditationFrameworkFormDetails/${returnedId}`);
      } else {
        navigate('/AccreditationFramework/AccreditationFrameworkFormList');
      }
    } catch (err: any) {
      showToast(err?.message || 'Error saving AccreditationFramework Form.', 'error');
    } finally {
      setSaving(false);
    }
  };

  return (
    <FormShell
      title="AccreditationFramework Form"
      tableName="AccreditationFramework"
      formId={13}
      recordId={id}
      sections={SECTIONS}
      values={values}
      errors={errors}
      alignmentType={1}
      saving={saving}
      isDocumentEnabled={ false }
      onChange={handleFieldChange}
      onSave={handleSave}
      onCancel={() => navigate('/AccreditationFramework/AccreditationFrameworkFormList')}
    />
  );
};

export default AccreditationFrameworkFormDetails;
