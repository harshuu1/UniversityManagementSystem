import React, { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { http } from '../../../api/httpClient';
import { FormShell, FormSectionConfig } from '../../../components/form/FormShell';
import { useToast } from '../../../contexts/ToastContext';
import { applyFormulas, FormulaRule } from '../../../engines/formulaEngine';

const SECTIONS: FormSectionConfig[] = [
  {
    "id": "sec_0_studentidentitycohort",
    "title": "Student Identity & Cohort",
    "fields": [
      {
        "name": "studentIdCode",
        "label": "Student Roll / Reg ID (e.g. UNI2026-00125)",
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
        "name": "fullName",
        "label": "Student Full Name",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 150,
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
        "name": "departmentId",
        "label": "Department (Cascades by Campus)",
        "controlType": "DropDown",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": null,
        "lookupEndpoint": "/departments",
        "lookupValueField": "id",
        "lookupTextField": "departmentName",
        "parentField": "plantId",
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "email",
        "label": "University Email",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 120,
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
        "name": "phoneNumber",
        "label": "Mobile No",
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
        "name": "guardianName",
        "label": "Parent / Guardian Name",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": false,
        "readOnly": false,
        "maxLength": 120,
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
        "name": "guardianPhone",
        "label": "Guardian Contact",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": false,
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
        "name": "idCardBarcode",
        "label": "Student Smart ID Barcode",
        "controlType": "Barcode",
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
      },
      {
        "name": "studentPhoto",
        "label": "Student ID Photograph",
        "controlType": "Image",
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
  },
  {
    "id": "sec_1_academicenrollment",
    "title": "Academic Enrollment",
    "fields": [
      {
        "name": "programId",
        "label": "Program (Cascades by Dept)",
        "controlType": "DropDown",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": null,
        "lookupEndpoint": "/academicprograms",
        "lookupValueField": "id",
        "lookupTextField": "programName",
        "parentField": "departmentId",
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "admissionSessionId",
        "label": "Admission Cohort Year",
        "controlType": "DropDown",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": null,
        "lookupEndpoint": "/academicsessions",
        "lookupValueField": "id",
        "lookupTextField": "sessionName",
        "parentField": null,
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "currentSemester",
        "label": "Current Semester",
        "controlType": "Int",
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
        "name": "enrollmentStatus",
        "label": "Status (Active / Promoted / Transferred / Graduated / Withdrawn)",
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
        "name": "admissionCategory",
        "label": "Admission Category",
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
      }
    ]
  },
  {
    "id": "sec_2_restrictedalumnirecords",
    "title": "Restricted & Alumni Records",
    "fields": [
      {
        "name": "disciplinaryFlag",
        "label": "Restricted Disciplinary Flag",
        "controlType": "Bit",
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
      },
      {
        "name": "feeConcessionNotes",
        "label": "Confidential Financial Aid Notes",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": false,
        "readOnly": false,
        "maxLength": 300,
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
        "name": "isAlumni",
        "label": "Alumni Transition",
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

export const StudentProfileFormDetails: React.FC = () => {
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
      .get<any>(`/studentprofiles/${id}`)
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
        savedRes = await http.put('/forms/studentprofileform', payload);
      } else {
        savedRes = await http.post('/forms/studentprofileform', payload);
      }
      showToast('StudentProfile Form saved successfully.', 'success');
      const returnedId = savedRes?.data ?? savedRes?.id ?? id;
      if (mode === 'reuse') {
        setValues({ ...DEFAULTS });
        navigate('/StudentProfile/StudentProfileFormDetails');
      } else if (mode === 'continue' && returnedId) {
        navigate(`/StudentProfile/StudentProfileFormDetails/${returnedId}`);
      } else {
        navigate('/StudentProfile/StudentProfileFormList');
      }
    } catch (err: any) {
      showToast(err?.message || 'Error saving StudentProfile Form.', 'error');
    } finally {
      setSaving(false);
    }
  };

  return (
    <FormShell
      title="StudentProfile Form"
      tableName="StudentProfile"
      formId={18}
      recordId={id}
      sections={SECTIONS}
      values={values}
      errors={errors}
      alignmentType={1}
      saving={saving}
      isDocumentEnabled={ true }
      onChange={handleFieldChange}
      onSave={handleSave}
      onCancel={() => navigate('/StudentProfile/StudentProfileFormList')}
    />
  );
};

export default StudentProfileFormDetails;
