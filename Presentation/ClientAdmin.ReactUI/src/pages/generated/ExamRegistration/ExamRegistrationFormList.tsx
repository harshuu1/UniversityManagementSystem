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
    "key": "hallTicketNo",
    "title": "Hall Ticket / Admit Card No"
  },
  {
    "key": "plantId",
    "title": "Campus (RLS Scope)"
  },
  {
    "key": "examSessionId",
    "title": "Exam Session"
  },
  {
    "key": "studentId",
    "title": "Registered Student"
  },
  {
    "key": "examCenterId",
    "title": "Assigned Exam Hall (Cascades by Campus)"
  },
  {
    "key": "seatNumber",
    "title": "Bench / Seat No"
  },
  {
    "key": "isAttendanceEligible",
    "title": "Attendance >= 75% Verified"
  },
  {
    "key": "isFeeCleared",
    "title": "Exam Fee Cleared"
  },
  {
    "key": "registrationStatus",
    "title": "Status (Eligible / HallTicketIssued / Debarred)"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "hallTicketNo",
    "label": "Hall Ticket / Admit Card No",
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
    "name": "examSessionId",
    "label": "Exam Session",
    "controlType": "DropDown",
    "lookupEndpoint": "/examsessions",
    "lookupValueField": "id",
    "lookupTextField": "examTitle"
  },
  {
    "name": "studentId",
    "label": "Registered Student",
    "controlType": "DropDown",
    "lookupEndpoint": "/studentprofiles",
    "lookupValueField": "id",
    "lookupTextField": "fullName"
  },
  {
    "name": "registrationStatus",
    "label": "Status (Eligible / HallTicketIssued / Debarred)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const ExamRegistrationFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/ExamRegistration/ExamRegistrationFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/examregistrations/examregistrationlistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load ExamRegistration Form.', 'error');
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
      const usage = await http.get<any>(`/examregistrations/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/examregistrations/${rid}`);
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
        isBarcodePrinting={ true }
        exportFileName="ExamRegistration_ExamRegistrationForm"
        onAdd={() => navigate('/ExamRegistration/ExamRegistrationFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/ExamRegistration/ExamRegistrationFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default ExamRegistrationFormList;
