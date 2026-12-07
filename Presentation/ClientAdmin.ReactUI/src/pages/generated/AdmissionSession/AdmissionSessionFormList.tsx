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
    "key": "sessionCode",
    "title": "Admission Cycle Code"
  },
  {
    "key": "title",
    "title": "Admission Session Title"
  },
  {
    "key": "academicSessionId",
    "title": "Academic Year"
  },
  {
    "key": "plantId",
    "title": "Campus (RLS Scope)"
  },
  {
    "key": "programId",
    "title": "Program"
  },
  {
    "key": "approvedIntakeSeats",
    "title": "Approved Intake Seats"
  },
  {
    "key": "minEligibilityPercent",
    "title": "Minimum Qualifying (%)"
  },
  {
    "key": "applicationStartDate",
    "title": "Portal Open Date"
  },
  {
    "key": "applicationEndDate",
    "title": "Closing Date"
  },
  {
    "key": "applicationFee",
    "title": "Application Fee"
  },
  {
    "key": "sessionStatus",
    "title": "Status (Open / Counseling / Closed)"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "sessionCode",
    "label": "Admission Cycle Code",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "title",
    "label": "Admission Session Title",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "academicSessionId",
    "label": "Academic Year",
    "controlType": "DropDown",
    "lookupEndpoint": "/academicsessions",
    "lookupValueField": "id",
    "lookupTextField": "sessionName"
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
    "name": "programId",
    "label": "Program",
    "controlType": "DropDown",
    "lookupEndpoint": "/academicprograms",
    "lookupValueField": "id",
    "lookupTextField": "programName"
  },
  {
    "name": "sessionStatus",
    "label": "Status (Open / Counseling / Closed)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const AdmissionSessionFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/AdmissionSession/AdmissionSessionFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/admissionsessions/admissionsessionlistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load AdmissionSession Form.', 'error');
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
      const usage = await http.get<any>(`/admissionsessions/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/admissionsessions/${rid}`);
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
        exportFileName="AdmissionSession_AdmissionSessionForm"
        onAdd={() => navigate('/AdmissionSession/AdmissionSessionFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/AdmissionSession/AdmissionSessionFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default AdmissionSessionFormList;
