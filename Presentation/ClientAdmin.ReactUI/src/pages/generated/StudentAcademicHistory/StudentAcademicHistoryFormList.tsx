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
    "key": "historyCode",
    "title": "Academic Snapshot ID"
  },
  {
    "key": "studentId",
    "title": "Student"
  },
  {
    "key": "academicSessionId",
    "title": "Academic Session"
  },
  {
    "key": "semesterNumber",
    "title": "Semester #"
  },
  {
    "key": "creditsRegistered",
    "title": "Registered Credits"
  },
  {
    "key": "creditsEarned",
    "title": "Earned Credits"
  },
  {
    "key": "semesterSgpa",
    "title": "Semester SGPA"
  },
  {
    "key": "cumulativeCgpa",
    "title": "Cumulative CGPA"
  },
  {
    "key": "promotionStatus",
    "title": "Outcome (Promoted / Backlog / Graduated)"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "historyCode",
    "label": "Academic Snapshot ID",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "studentId",
    "label": "Student",
    "controlType": "DropDown",
    "lookupEndpoint": "/studentprofiles",
    "lookupValueField": "id",
    "lookupTextField": "studentIdCode"
  },
  {
    "name": "academicSessionId",
    "label": "Academic Session",
    "controlType": "DropDown",
    "lookupEndpoint": "/academicsessions",
    "lookupValueField": "id",
    "lookupTextField": "sessionName"
  },
  {
    "name": "promotionStatus",
    "label": "Outcome (Promoted / Backlog / Graduated)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const StudentAcademicHistoryFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/StudentAcademicHistory/StudentAcademicHistoryFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/studentacademichistorys/studentacademichistorylistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load StudentAcademicHistory Form.', 'error');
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
      const usage = await http.get<any>(`/studentacademichistorys/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/studentacademichistorys/${rid}`);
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
        exportFileName="StudentAcademicHistory_StudentAcademicHistoryForm"
        onAdd={() => navigate('/StudentAcademicHistory/StudentAcademicHistoryFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/StudentAcademicHistory/StudentAcademicHistoryFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default StudentAcademicHistoryFormList;
