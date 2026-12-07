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
    "key": "driveCode",
    "title": "Placement Drive Code"
  },
  {
    "key": "recruiterId",
    "title": "Recruiting Company"
  },
  {
    "key": "academicSessionId",
    "title": "Placement Batch"
  },
  {
    "key": "jobRoleTitle",
    "title": "Job Role"
  },
  {
    "key": "packageLpa",
    "title": "CTC Package (LPA)"
  },
  {
    "key": "minCgpaCutoff",
    "title": "Eligibility CGPA Cutoff"
  },
  {
    "key": "driveDate",
    "title": "Campus Drive Date"
  },
  {
    "key": "driveStatus",
    "title": "Status (Open / Interviewing / Closed)"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "driveCode",
    "label": "Placement Drive Code",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "recruiterId",
    "label": "Recruiting Company",
    "controlType": "DropDown",
    "lookupEndpoint": "/recruitercompanys",
    "lookupValueField": "id",
    "lookupTextField": "companyName"
  },
  {
    "name": "academicSessionId",
    "label": "Placement Batch",
    "controlType": "DropDown",
    "lookupEndpoint": "/academicsessions",
    "lookupValueField": "id",
    "lookupTextField": "sessionName"
  },
  {
    "name": "jobRoleTitle",
    "label": "Job Role",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "driveStatus",
    "label": "Status (Open / Interviewing / Closed)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const PlacementDriveFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/PlacementDrive/PlacementDriveFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/placementdrives/placementdrivelistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load PlacementDrive Form.', 'error');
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
      const usage = await http.get<any>(`/placementdrives/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/placementdrives/${rid}`);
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
        exportFileName="PlacementDrive_PlacementDriveForm"
        onAdd={() => navigate('/PlacementDrive/PlacementDriveFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/PlacementDrive/PlacementDriveFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default PlacementDriveFormList;
