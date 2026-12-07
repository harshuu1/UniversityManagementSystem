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
    "key": "facultyCode",
    "title": "Faculty ID"
  },
  {
    "key": "fullName",
    "title": "Professor / Faculty Name"
  },
  {
    "key": "plantId",
    "title": "Campus (RLS Scope)"
  },
  {
    "key": "departmentId",
    "title": "Department"
  },
  {
    "key": "designationId",
    "title": "Academic Rank"
  },
  {
    "key": "highestQualification",
    "title": "Qualification (Ph.D / M.Tech / MD)"
  },
  {
    "key": "email",
    "title": "Institutional Email"
  },
  {
    "key": "weeklyTeachingHours",
    "title": "Weekly Teaching Load (Hrs)"
  },
  {
    "key": "publicationsCount",
    "title": "Indexed Publications"
  },
  {
    "key": "appraisalRating",
    "title": "Annual Appraisal Rating (1-5)"
  },
  {
    "key": "isActive",
    "title": "Status"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "facultyCode",
    "label": "Faculty ID",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "fullName",
    "label": "Professor / Faculty Name",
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
    "name": "departmentId",
    "label": "Department",
    "controlType": "DropDown",
    "lookupEndpoint": "/departments",
    "lookupValueField": "id",
    "lookupTextField": "departmentName"
  },
  {
    "name": "designationId",
    "label": "Academic Rank",
    "controlType": "DropDown",
    "lookupEndpoint": "/designations",
    "lookupValueField": "id",
    "lookupTextField": "designationTitle"
  }
];

export const FacultyMemberFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/FacultyMember/FacultyMemberFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/facultymembers/facultymemberlistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load FacultyMember Form.', 'error');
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
      const usage = await http.get<any>(`/facultymembers/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/facultymembers/${rid}`);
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
        exportFileName="FacultyMember_FacultyMemberForm"
        onAdd={() => navigate('/FacultyMember/FacultyMemberFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/FacultyMember/FacultyMemberFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default FacultyMemberFormList;
