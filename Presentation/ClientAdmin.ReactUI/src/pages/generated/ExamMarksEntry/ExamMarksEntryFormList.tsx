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
    "key": "entryCode",
    "title": "Marks Sheet Ref"
  },
  {
    "key": "examSessionId",
    "title": "Exam Session"
  },
  {
    "key": "studentId",
    "title": "Student"
  },
  {
    "key": "subjectId",
    "title": "Subject"
  },
  {
    "key": "internalMarks",
    "title": "Internal Marks (Max 40)"
  },
  {
    "key": "practicalMarks",
    "title": "Practical Marks"
  },
  {
    "key": "externalMarks",
    "title": "External Exam Marks (Max 60)"
  },
  {
    "key": "moderationGraceMarks",
    "title": "Moderation / Grace Marks"
  },
  {
    "key": "totalMarks",
    "title": "Total Marks (Auto Formula)"
  },
  {
    "key": "gradeAwarded",
    "title": "Grade"
  },
  {
    "key": "isRevaluation",
    "title": "Revaluation Case"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "entryCode",
    "label": "Marks Sheet Ref",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "examSessionId",
    "label": "Exam Session",
    "controlType": "DropDown",
    "lookupEndpoint": "/examsessions",
    "lookupValueField": "id",
    "lookupTextField": "examTitle"
  },
  {
    "name": "studentId",
    "label": "Student",
    "controlType": "DropDown",
    "lookupEndpoint": "/studentprofiles",
    "lookupValueField": "id",
    "lookupTextField": "fullName"
  },
  {
    "name": "subjectId",
    "label": "Subject",
    "controlType": "DropDown",
    "lookupEndpoint": "/academicsubjects",
    "lookupValueField": "id",
    "lookupTextField": "subjectName"
  }
];

export const ExamMarksEntryFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/ExamMarksEntry/ExamMarksEntryFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/exammarksentrys/exammarksentrylistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load ExamMarksEntry Form.', 'error');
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
      const usage = await http.get<any>(`/exammarksentrys/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/exammarksentrys/${rid}`);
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
        exportFileName="ExamMarksEntry_ExamMarksEntryForm"
        onAdd={() => navigate('/ExamMarksEntry/ExamMarksEntryFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/ExamMarksEntry/ExamMarksEntryFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default ExamMarksEntryFormList;
