import React, { useCallback, useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { http } from '../../../api/httpClient';
import { DataGrid, GridColumnConfig } from '../../../components/grid/DataGrid';
import { SearchCriteriaPanel, SearchFilterCriterion } from '../../../components/search/SearchCriteriaPanel';
import { DynamicFieldConfig } from '../../../components/controls/DynamicField';
import { useToast } from '../../../contexts/ToastContext';
import { usePermissions } from '../../../contexts/PermissionContext';

const COLUMNS: GridColumnConfig[] = [
  {
    "key": "applicationNumber",
    "title": "Application No (UNI-ADM-2026)"
  },
  {
    "key": "plantId",
    "title": "Campus (RLS Scope)"
  },
  {
    "key": "admissionSessionId",
    "title": "Admission Session (Cascades by Campus)"
  },
  {
    "key": "programId",
    "title": "Applied Program"
  },
  {
    "key": "applicantName",
    "title": "Applicant Full Name"
  },
  {
    "key": "applicantEmail",
    "title": "Email"
  },
  {
    "key": "phoneNumber",
    "title": "Phone"
  },
  {
    "key": "admissionCategory",
    "title": "Category (General / OBC / SC / ST / EWS / Management)"
  },
  {
    "key": "qualifyingPercent",
    "title": "12th / Qualifying Exam (%)"
  },
  {
    "key": "entranceScore",
    "title": "Entrance Test Score"
  },
  {
    "key": "compositeMeritScore",
    "title": "Composite Merit Score (Auto Formula)"
  },
  {
    "key": "meritRank",
    "title": "Merit List Rank"
  },
  {
    "key": "applicationFeePaid",
    "title": "Application Fee Verified"
  },
  {
    "key": "documentsVerified",
    "title": "Certificates Verified"
  },
  {
    "key": "seatAllocated",
    "title": "Seat Confirmed"
  },
  {
    "key": "workflowStatus",
    "title": "Stage (Submitted / DocVerified / MeritListed / Enrolled / Rejected)"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "applicationNumber",
    "label": "Application No (UNI-ADM-2026)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "plantId",
    "label": "Campus (RLS Scope)",
    "controlType": "DropDown",
    "lookupEndpoint": "/campuss",
    "lookupValueField": "id",
    "lookupTextField": "campusName"
  },
  {
    "name": "admissionSessionId",
    "label": "Admission Session (Cascades by Campus)",
    "controlType": "DropDown",
    "lookupEndpoint": "/admissionsessions",
    "lookupValueField": "id",
    "lookupTextField": "title"
  },
  {
    "name": "programId",
    "label": "Applied Program",
    "controlType": "DropDown",
    "lookupEndpoint": "/academicprograms",
    "lookupValueField": "id",
    "lookupTextField": "programName"
  },
  {
    "name": "applicantName",
    "label": "Applicant Full Name",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "admissionCategory",
    "label": "Category (General / OBC / SC / ST / EWS / Management)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "workflowStatus",
    "label": "Stage (Submitted / DocVerified / MeritListed / Enrolled / Rejected)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const AdmissionApplicationFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/AdmissionApplication/AdmissionApplicationFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/admissionapplications/admissionapplicationlistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load AdmissionApplication Form.', 'error');
      setRows([]);
    } finally {
      setLoading(false);
    }
  }, [showToast]);

  useEffect(() => {
    loadRows();
  }, [loadRows]);

  const handleDelete = async (row: any) => {
    const rid = row.id ?? row.ID ?? row.Id;
    if (!rid) return;
    if (!window.confirm('Are you sure you want to delete this record?')) return;
    try {
      const usage = await http.get<any>(`/admissionapplications/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/admissionapplications/${rid}`);
      showToast('Record deleted successfully.', 'success');
      loadRows();
    } catch (err: any) {
      showToast(err?.message || 'Delete failed.', 'error');
    }
  };

  return (
    <div>
      <SearchCriteriaPanel
        fields={SEARCH_FIELDS}
        onSearch={(filters) => loadRows(filters)}
        onClear={() => loadRows([])}
      />
      <DataGrid
        columns={COLUMNS}
        data={rows}
        loading={loading}
        canAdd={perms.canAdd}
        canEdit={perms.canEdit}
        canDelete={perms.canDelete}
        canExport={perms.canExport}
        selectable={ false }
        isBarcodePrinting={ false }
        exportFileName="AdmissionApplication_AdmissionApplicationForm"
        onAdd={() => navigate('/AdmissionApplication/AdmissionApplicationFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/AdmissionApplication/AdmissionApplicationFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default AdmissionApplicationFormList;
