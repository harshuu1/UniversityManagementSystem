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
    "key": "publicationCode",
    "title": "Publication ID"
  },
  {
    "key": "paperTitle",
    "title": "Journal / Patent Title"
  },
  {
    "key": "facultyId",
    "title": "Lead Author (Faculty)"
  },
  {
    "key": "researchProjectId",
    "title": "Linked Grant"
  },
  {
    "key": "publicationType",
    "title": "Type (SCI Journal / Scopus / IEEE Conference / Patent)"
  },
  {
    "key": "impactFactor",
    "title": "Impact Factor"
  },
  {
    "key": "publishedDate",
    "title": "Publication Date"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "publicationCode",
    "label": "Publication ID",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "paperTitle",
    "label": "Journal / Patent Title",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "facultyId",
    "label": "Lead Author (Faculty)",
    "controlType": "DropDown",
    "lookupEndpoint": "/facultymembers",
    "lookupValueField": "id",
    "lookupTextField": "fullName"
  },
  {
    "name": "publicationType",
    "label": "Type (SCI Journal / Scopus / IEEE Conference / Patent)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const ResearchPublicationFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/ResearchPublication/ResearchPublicationFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/researchpublications/researchpublicationlistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load ResearchPublication Form.', 'error');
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
      const usage = await http.get<any>(`/researchpublications/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/researchpublications/${rid}`);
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
        exportFileName="ResearchPublication_ResearchPublicationForm"
        onAdd={() => navigate('/ResearchPublication/ResearchPublicationFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/ResearchPublication/ResearchPublicationFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default ResearchPublicationFormList;
