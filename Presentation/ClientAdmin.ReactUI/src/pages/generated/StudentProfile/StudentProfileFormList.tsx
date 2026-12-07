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
    "key": "studentIdCode",
    "title": "Student Roll / Reg ID (e.g. UNI2026-00125)"
  },
  {
    "key": "fullName",
    "title": "Student Full Name"
  },
  {
    "key": "plantId",
    "title": "Campus (RLS Scope)"
  },
  {
    "key": "departmentId",
    "title": "Department (Cascades by Campus)"
  },
  {
    "key": "programId",
    "title": "Program (Cascades by Dept)"
  },
  {
    "key": "admissionSessionId",
    "title": "Admission Cohort Year"
  },
  {
    "key": "currentSemester",
    "title": "Current Semester"
  },
  {
    "key": "enrollmentStatus",
    "title": "Status (Active / Promoted / Transferred / Graduated / Withdrawn)"
  },
  {
    "key": "admissionCategory",
    "title": "Admission Category"
  },
  {
    "key": "email",
    "title": "University Email"
  },
  {
    "key": "phoneNumber",
    "title": "Mobile No"
  },
  {
    "key": "isAlumni",
    "title": "Alumni Transition"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "studentIdCode",
    "label": "Student Roll / Reg ID (e.g. UNI2026-00125)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "fullName",
    "label": "Student Full Name",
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
    "label": "Department (Cascades by Campus)",
    "controlType": "DropDown",
    "lookupEndpoint": "/departments",
    "lookupValueField": "id",
    "lookupTextField": "departmentName"
  },
  {
    "name": "programId",
    "label": "Program (Cascades by Dept)",
    "controlType": "DropDown",
    "lookupEndpoint": "/academicprograms",
    "lookupValueField": "id",
    "lookupTextField": "programName"
  },
  {
    "name": "admissionSessionId",
    "label": "Admission Cohort Year",
    "controlType": "DropDown",
    "lookupEndpoint": "/academicsessions",
    "lookupValueField": "id",
    "lookupTextField": "sessionName"
  },
  {
    "name": "enrollmentStatus",
    "label": "Status (Active / Promoted / Transferred / Graduated / Withdrawn)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "email",
    "label": "University Email",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const StudentProfileFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/StudentProfile/StudentProfileFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/studentprofiles/studentprofilelistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load StudentProfile Form.', 'error');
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
      const usage = await http.get<any>(`/studentprofiles/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/studentprofiles/${rid}`);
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
        exportFileName="StudentProfile_StudentProfileForm"
        onAdd={() => navigate('/StudentProfile/StudentProfileFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/StudentProfile/StudentProfileFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default StudentProfileFormList;
