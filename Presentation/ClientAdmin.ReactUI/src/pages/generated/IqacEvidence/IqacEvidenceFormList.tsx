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
    "key": "evidenceCode",
    "title": "SSR Evidence ID"
  },
  {
    "key": "plantId",
    "title": "Campus (RLS Scope)"
  },
  {
    "key": "departmentId",
    "title": "Submitting Department (Cascades by Campus)"
  },
  {
    "key": "criterionId",
    "title": "NAAC / NBA Criterion"
  },
  {
    "key": "academicSessionId",
    "title": "Assessment Cycle"
  },
  {
    "key": "achievedMetricValue",
    "title": "Achieved Metric Score / Count"
  },
  {
    "key": "complianceProgress",
    "title": "SSR Readiness (%)"
  },
  {
    "key": "verificationStatus",
    "title": "IQAC Status (Submitted / Verified / Approved)"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "evidenceCode",
    "label": "SSR Evidence ID",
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
    "label": "Submitting Department (Cascades by Campus)",
    "controlType": "DropDown",
    "lookupEndpoint": "/departments",
    "lookupValueField": "id",
    "lookupTextField": "departmentName"
  },
  {
    "name": "criterionId",
    "label": "NAAC / NBA Criterion",
    "controlType": "DropDown",
    "lookupEndpoint": "/iqaccriterions",
    "lookupValueField": "id",
    "lookupTextField": "criterionTitle"
  },
  {
    "name": "verificationStatus",
    "label": "IQAC Status (Submitted / Verified / Approved)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const IqacEvidenceFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/IqacEvidence/IqacEvidenceFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/iqacevidences/iqacevidencelistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load IqacEvidence Form.', 'error');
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
      const usage = await http.get<any>(`/iqacevidences/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/iqacevidences/${rid}`);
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
        exportFileName="IqacEvidence_IqacEvidenceForm"
        onAdd={() => navigate('/IqacEvidence/IqacEvidenceFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/IqacEvidence/IqacEvidenceFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default IqacEvidenceFormList;
