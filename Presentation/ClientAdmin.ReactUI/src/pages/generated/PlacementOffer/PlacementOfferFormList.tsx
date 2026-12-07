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
    "key": "offerCode",
    "title": "Offer Letter Ref"
  },
  {
    "key": "placementDriveId",
    "title": "Placement Drive"
  },
  {
    "key": "studentId",
    "title": "Selected Student"
  },
  {
    "key": "offeredCtcLpa",
    "title": "Offered CTC (LPA)"
  },
  {
    "key": "offerDate",
    "title": "Offer Date"
  },
  {
    "key": "offerStatus",
    "title": "Status (Issued / Accepted / Joined / Declined)"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "offerCode",
    "label": "Offer Letter Ref",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "placementDriveId",
    "label": "Placement Drive",
    "controlType": "DropDown",
    "lookupEndpoint": "/placementdrives",
    "lookupValueField": "id",
    "lookupTextField": "driveCode"
  },
  {
    "name": "studentId",
    "label": "Selected Student",
    "controlType": "DropDown",
    "lookupEndpoint": "/studentprofiles",
    "lookupValueField": "id",
    "lookupTextField": "fullName"
  },
  {
    "name": "offerStatus",
    "label": "Status (Issued / Accepted / Joined / Declined)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const PlacementOfferFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/PlacementOffer/PlacementOfferFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/placementoffers/placementofferlistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load PlacementOffer Form.', 'error');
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
      const usage = await http.get<any>(`/placementoffers/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/placementoffers/${rid}`);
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
        exportFileName="PlacementOffer_PlacementOfferForm"
        onAdd={() => navigate('/PlacementOffer/PlacementOfferFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/PlacementOffer/PlacementOfferFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default PlacementOfferFormList;
