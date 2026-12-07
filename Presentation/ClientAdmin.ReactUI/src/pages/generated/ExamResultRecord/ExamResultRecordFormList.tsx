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
    "key": "resultRefNo",
    "title": "Result Ledger Ref"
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
    "key": "semesterNumber",
    "title": "Semester"
  },
  {
    "key": "totalCredits",
    "title": "Semester Credits"
  },
  {
    "key": "semesterSgpa",
    "title": "SGPA"
  },
  {
    "key": "cumulativeCgpa",
    "title": "CGPA"
  },
  {
    "key": "backlogCount",
    "title": "Active Backlogs"
  },
  {
    "key": "resultOutcome",
    "title": "Outcome (Pass / PromotedWithBacklog / Fail)"
  },
  {
    "key": "workflowStatus",
    "title": "Publication Stage (Draft / Moderated / ControllerApproved / PublishedLocked)"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "resultRefNo",
    "label": "Result Ledger Ref",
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
    "name": "resultOutcome",
    "label": "Outcome (Pass / PromotedWithBacklog / Fail)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "workflowStatus",
    "label": "Publication Stage (Draft / Moderated / ControllerApproved / PublishedLocked)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const ExamResultRecordFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/ExamResultRecord/ExamResultRecordFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/examresultrecords/examresultrecordlistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load ExamResultRecord Form.', 'error');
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
      const usage = await http.get<any>(`/examresultrecords/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/examresultrecords/${rid}`);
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
        exportFileName="ExamResultRecord_ExamResultRecordForm"
        onAdd={() => navigate('/ExamResultRecord/ExamResultRecordFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/ExamResultRecord/ExamResultRecordFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default ExamResultRecordFormList;
