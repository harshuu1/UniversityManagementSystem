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
    "key": "invoiceNumber",
    "title": "Fee Invoice No"
  },
  {
    "key": "plantId",
    "title": "Campus (RLS Scope)"
  },
  {
    "key": "studentId",
    "title": "Student"
  },
  {
    "key": "academicSessionId",
    "title": "Academic Session"
  },
  {
    "key": "invoiceDate",
    "title": "Invoice Date"
  },
  {
    "key": "dueDate",
    "title": "Due Date"
  },
  {
    "key": "tuitionFee",
    "title": "Tuition & Academic Fee"
  },
  {
    "key": "scholarshipDiscount",
    "title": "Scholarship Waiver"
  },
  {
    "key": "netPayableAmount",
    "title": "Net Payable (Auto Formula)"
  },
  {
    "key": "amountPaid",
    "title": "Amount Paid"
  },
  {
    "key": "balanceDue",
    "title": "Balance Due (Auto Formula)"
  },
  {
    "key": "invoiceStatus",
    "title": "Status (Pending / Partial / Paid / Overdue)"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "invoiceNumber",
    "label": "Fee Invoice No",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "lineCode",
    "label": "Line Item Code",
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
    "name": "feeHeadId",
    "label": "Fee Head",
    "controlType": "DropDown",
    "lookupEndpoint": "/feeheads",
    "lookupValueField": "id",
    "lookupTextField": "feeHeadName"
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
    "name": "invoiceStatus",
    "label": "Status (Pending / Partial / Paid / Overdue)",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const FeeInvoiceFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/FeeInvoice/FeeInvoiceFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/feeinvoices/feeinvoicelistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load FeeInvoice Form.', 'error');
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
      const usage = await http.get<any>(`/feeinvoices/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/feeinvoices/${rid}`);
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
        exportFileName="FeeInvoice_FeeInvoiceForm"
        onAdd={() => navigate('/FeeInvoice/FeeInvoiceFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/FeeInvoice/FeeInvoiceFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default FeeInvoiceFormList;
