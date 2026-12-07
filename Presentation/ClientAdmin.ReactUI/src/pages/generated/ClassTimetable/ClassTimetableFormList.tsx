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
    "key": "slotCode",
    "title": "Timetable Slot Code"
  },
  {
    "key": "plantId",
    "title": "Campus (RLS Scope)"
  },
  {
    "key": "academicSessionId",
    "title": "Session"
  },
  {
    "key": "programId",
    "title": "Program"
  },
  {
    "key": "semesterNumber",
    "title": "Semester"
  },
  {
    "key": "subjectId",
    "title": "Subject"
  },
  {
    "key": "facultyId",
    "title": "Assigned Faculty"
  },
  {
    "key": "roomVenueId",
    "title": "Room / Lab (Cascades by Campus)"
  },
  {
    "key": "dayOfWeek",
    "title": "Day (Monday..Saturday)"
  },
  {
    "key": "startTime",
    "title": "Class Start Time"
  },
  {
    "key": "sessionDuration",
    "title": "Lecture Duration"
  },
  {
    "key": "isPublished",
    "title": "Published to Student Portal"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "slotCode",
    "label": "Timetable Slot Code",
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
    "name": "academicSessionId",
    "label": "Session",
    "controlType": "DropDown",
    "lookupEndpoint": "/academicsessions",
    "lookupValueField": "id",
    "lookupTextField": "sessionName"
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
    "name": "subjectId",
    "label": "Subject",
    "controlType": "DropDown",
    "lookupEndpoint": "/academicsubjects",
    "lookupValueField": "id",
    "lookupTextField": "subjectName"
  },
  {
    "name": "facultyId",
    "label": "Assigned Faculty",
    "controlType": "DropDown",
    "lookupEndpoint": "/facultymembers",
    "lookupValueField": "id",
    "lookupTextField": "fullName"
  },
  {
    "name": "dayOfWeek",
    "label": "Day (Monday..Saturday)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const ClassTimetableFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/ClassTimetable/ClassTimetableFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/classtimetables/classtimetablelistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load ClassTimetable Form.', 'error');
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
      const usage = await http.get<any>(`/classtimetables/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/classtimetables/${rid}`);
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
        exportFileName="ClassTimetable_ClassTimetableForm"
        onAdd={() => navigate('/ClassTimetable/ClassTimetableFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/ClassTimetable/ClassTimetableFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default ClassTimetableFormList;
