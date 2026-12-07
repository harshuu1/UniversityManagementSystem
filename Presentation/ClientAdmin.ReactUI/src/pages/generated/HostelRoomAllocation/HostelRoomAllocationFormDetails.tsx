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
        "name": "allocationCode",
        "label": "Bed Allocation Ref",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 40,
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
        "name": "plantId",
        "label": "Campus (RLS Scope)",
        "controlType": "DropDown",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": null,
        "lookupEndpoint": "/campuss",
        "lookupValueField": "id",
        "lookupTextField": "campusName",
        "parentField": null,
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "hostelBuildingId",
        "label": "Hostel Building (Cascades by Campus)",
        "controlType": "DropDown",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": null,
        "lookupEndpoint": "/hostelbuildings",
        "lookupValueField": "id",
        "lookupTextField": "hostelName",
        "parentField": "plantId",
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "roomNumber",
        "label": "Room No",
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
        "name": "bedNumber",
        "label": "Bed Slot",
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
        "name": "studentId",
        "label": "Resident Student",
        "controlType": "DropDown",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": null,
        "lookupEndpoint": "/studentprofiles",
        "lookupValueField": "id",
        "lookupTextField": "fullName",
        "parentField": null,
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "annualHostelFee",
        "label": "Annual Room & Mess Fee",
        "controlType": "Money",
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
        "name": "moveInDate",
        "label": "Check-In Date",
        "controlType": "Date",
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
        "name": "allocationStatus",
        "label": "Status (Occupied / Vacated)",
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
      }
    ]
  }
];
const FORMULAS: FormulaRule[] = [];
const DEFAULTS: Record<string, any> = {};

export const HostelRoomAllocationFormDetails: React.FC = () => {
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
      .get<any>(`/hostelroomallocations/${id}`)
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
        savedRes = await http.put('/forms/hostelroomallocationform', payload);
      } else {
        savedRes = await http.post('/forms/hostelroomallocationform', payload);
      }
      showToast('HostelRoomAllocation Form saved successfully.', 'success');
      const returnedId = savedRes?.data ?? savedRes?.id ?? id;
      if (mode === 'reuse') {
        setValues({ ...DEFAULTS });
        navigate('/HostelRoomAllocation/HostelRoomAllocationFormDetails');
      } else if (mode === 'continue' && returnedId) {
        navigate(`/HostelRoomAllocation/HostelRoomAllocationFormDetails/${returnedId}`);
      } else {
        navigate('/HostelRoomAllocation/HostelRoomAllocationFormList');
      }
    } catch (err: any) {
      showToast(err?.message || 'Error saving HostelRoomAllocation Form.', 'error');
    } finally {
      setSaving(false);
    }
  };

  return (
    <FormShell
      title="HostelRoomAllocation Form"
      tableName="HostelRoomAllocation"
      formId={40}
      recordId={id}
      sections={SECTIONS}
      values={values}
      errors={errors}
      alignmentType={1}
      saving={saving}
      isDocumentEnabled={ false }
      onChange={handleFieldChange}
      onSave={handleSave}
      onCancel={() => navigate('/HostelRoomAllocation/HostelRoomAllocationFormList')}
    />
  );
};

export default HostelRoomAllocationFormDetails;
