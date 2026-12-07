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
    "key": "curriculumCode",
    "title": "Regulation / Curriculum Version Code"
  },
  {
    "key": "curriculumTitle",
    "title": "Curriculum Title (e.g. B.Tech CSE NEP-2025 vs 2027)"
  },
  {
    "key": "programId",
    "title": "Academic Program"
  },
  {
    "key": "applicableCohortFrom",
    "title": "Applicable Admission Batch (e.g. 2025-2026)"
  },
  {
    "key": "versionNumber",
    "title": "Version"
  },
  {
    "key": "effectiveFromDate",
    "title": "Effective Date"
  },
  {
    "key": "isApprovedByBos",
    "title": "Board of Studies Approved"
  },
  {
    "key": "isActive",
    "title": "Status"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "curriculumCode",
    "label": "Regulation / Curriculum Version Code",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "mappingCode",
    "label": "Slot Code",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "curriculumTitle",
    "label": "Curriculum Title (e.g. B.Tech CSE NEP-2025 vs 2027)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "subjectId",
    "label": "Academic Subject",
    "controlType": "DropDown",
    "lookupEndpoint": "/academicsubjects",
    "lookupValueField": "id",
    "lookupTextField": "subjectName"
  },
  {
    "name": "programId",
    "label": "Academic Program",
    "controlType": "DropDown",
    "lookupEndpoint": "/academicprograms",
    "lookupValueField": "id",
    "lookupTextField": "programName"
  },
  {
    "name": "applicableCohortFrom",
    "label": "Applicable Admission Batch (e.g. 2025-2026)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const CurriculumFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/Curriculum/CurriculumFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/curriculums/curriculumlistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load Curriculum Form.', 'error');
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
      const usage = await http.get<any>(`/curriculums/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/curriculums/${rid}`);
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
        exportFileName="Curriculum_CurriculumForm"
        onAdd={() => navigate('/Curriculum/CurriculumFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/Curriculum/CurriculumFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default CurriculumFormList;
