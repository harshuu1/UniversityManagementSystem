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
    "key": "programCode",
    "title": "Program Code (e.g. BTECH-CSE)"
  },
  {
    "key": "programName",
    "title": "Program Name (e.g. B.Tech Computer Science)"
  },
  {
    "key": "departmentId",
    "title": "Offering Department"
  },
  {
    "key": "degreeLevel",
    "title": "Level (UG / PG / Doctoral / Diploma)"
  },
  {
    "key": "durationSemesters",
    "title": "Duration (Semesters)"
  },
  {
    "key": "totalCreditsRequired",
    "title": "Graduation Credits Required"
  },
  {
    "key": "minAttendancePercent",
    "title": "Minimum Attendance Eligibility (%)"
  },
  {
    "key": "isActive",
    "title": "Status"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "programCode",
    "label": "Program Code (e.g. BTECH-CSE)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "programName",
    "label": "Program Name (e.g. B.Tech Computer Science)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "departmentId",
    "label": "Offering Department",
    "controlType": "DropDown",
    "lookupEndpoint": "/departments",
    "lookupValueField": "id",
    "lookupTextField": "departmentName"
  },
  {
    "name": "degreeLevel",
    "label": "Level (UG / PG / Doctoral / Diploma)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const AcademicProgramFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/AcademicProgram/AcademicProgramFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/academicprograms/academicprogramlistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load AcademicProgram Form.', 'error');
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
      const usage = await http.get<any>(`/academicprograms/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/academicprograms/${rid}`);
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
        exportFileName="AcademicProgram_AcademicProgramForm"
        onAdd={() => navigate('/AcademicProgram/AcademicProgramFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/AcademicProgram/AcademicProgramFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default AcademicProgramFormList;
