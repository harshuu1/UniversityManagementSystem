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
    "key": "issueRefNo",
    "title": "Circulation Ref"
  },
  {
    "key": "libraryBookId",
    "title": "Book Title"
  },
  {
    "key": "bookCopyId",
    "title": "Physical Copy (Cascades by Book)"
  },
  {
    "key": "studentId",
    "title": "Borrower Student"
  },
  {
    "key": "issueDate",
    "title": "Issue Date"
  },
  {
    "key": "dueDate",
    "title": "Due Date"
  },
  {
    "key": "returnDate",
    "title": "Actual Return Date"
  },
  {
    "key": "overdueDays",
    "title": "Overdue Days"
  },
  {
    "key": "fineAmount",
    "title": "Late Fine (Auto Formula)"
  },
  {
    "key": "circulationStatus",
    "title": "Status (Issued / Returned / Overdue)"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "issueRefNo",
    "label": "Circulation Ref",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "libraryBookId",
    "label": "Book Title",
    "controlType": "DropDown",
    "lookupEndpoint": "/librarybooks",
    "lookupValueField": "id",
    "lookupTextField": "bookTitle"
  },
  {
    "name": "bookCopyId",
    "label": "Physical Copy (Cascades by Book)",
    "controlType": "DropDown",
    "lookupEndpoint": "/librarybookcopys",
    "lookupValueField": "id",
    "lookupTextField": "accessionNumber"
  },
  {
    "name": "studentId",
    "label": "Borrower Student",
    "controlType": "DropDown",
    "lookupEndpoint": "/studentprofiles",
    "lookupValueField": "id",
    "lookupTextField": "fullName"
  },
  {
    "name": "circulationStatus",
    "label": "Status (Issued / Returned / Overdue)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const LibraryCirculationFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/LibraryCirculation/LibraryCirculationFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/librarycirculations/librarycirculationlistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load LibraryCirculation Form.', 'error');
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
      const usage = await http.get<any>(`/librarycirculations/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/librarycirculations/${rid}`);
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
        exportFileName="LibraryCirculation_LibraryCirculationForm"
        onAdd={() => navigate('/LibraryCirculation/LibraryCirculationFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/LibraryCirculation/LibraryCirculationFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default LibraryCirculationFormList;
