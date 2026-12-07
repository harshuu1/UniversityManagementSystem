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
    "key": "grantCode",
    "title": "Grant / Project ID"
  },
  {
    "key": "projectTitle",
    "title": "Research Project Title"
  },
  {
    "key": "plantId",
    "title": "Campus (RLS Scope)"
  },
  {
    "key": "principalInvestigatorId",
    "title": "Principal Investigator (PI)"
  },
  {
    "key": "fundingAgency",
    "title": "Funding Agency (DST / AICTE / ICMR / Industry)"
  },
  {
    "key": "sanctionedGrant",
    "title": "Sanctioned Grant Amount"
  },
  {
    "key": "ethicsCleared",
    "title": "Ethics Committee Approved"
  },
  {
    "key": "workflowStatus",
    "title": "Stage (Proposal / DeanReview / FinanceSanctioned / ActiveLocked)"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "grantCode",
    "label": "Grant / Project ID",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "projectTitle",
    "label": "Research Project Title",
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
    "name": "principalInvestigatorId",
    "label": "Principal Investigator (PI)",
    "controlType": "DropDown",
    "lookupEndpoint": "/facultymembers",
    "lookupValueField": "id",
    "lookupTextField": "fullName"
  },
  {
    "name": "fundingAgency",
    "label": "Funding Agency (DST / AICTE / ICMR / Industry)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "workflowStatus",
    "label": "Stage (Proposal / DeanReview / FinanceSanctioned / ActiveLocked)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const ResearchProjectFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/ResearchProject/ResearchProjectFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/researchprojects/researchprojectlistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load ResearchProject Form.', 'error');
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
      const usage = await http.get<any>(`/researchprojects/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/researchprojects/${rid}`);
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
        exportFileName="ResearchProject_ResearchProjectForm"
        onAdd={() => navigate('/ResearchProject/ResearchProjectFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/ResearchProject/ResearchProjectFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default ResearchProjectFormList;
