import React, { useMemo, useState } from 'react';
import {
  ColumnDef,
  flexRender,
  getCoreRowModel,
  getFilteredRowModel,
  getPaginationRowModel,
  getSortedRowModel,
  SortingState,
  useReactTable
} from '@tanstack/react-table';
import * as XLSX from 'xlsx';
import {
  ArrowUpDown,
  ChevronLeft,
  ChevronRight,
  ChevronsLeft,
  ChevronsRight,
  Download,
  Edit2,
  LayoutGrid,
  List as ListIcon,
  Plus,
  Printer,
  Search,
  Trash2
} from 'lucide-react';

export interface GridColumnConfig {
  key: string;
  title: string;
  render?: (value: any, row: any) => React.ReactNode;
}

interface DataGridProps {
  columns: GridColumnConfig[];
  data: any[];
  idField?: string;
  loading?: boolean;
  canAdd?: boolean;
  canEdit?: boolean;
  canDelete?: boolean;
  canExport?: boolean;
  selectable?: boolean;
  isBarcodePrinting?: boolean;
  exportFileName?: string;
  onAdd?: () => void;
  onEdit?: (row: any) => void;
  onDelete?: (row: any) => void;
  onBarcodePrint?: (selectedRows: any[]) => void;
  extraToolbar?: React.ReactNode;
}

function resolveRowValue(row: any, key: string): any {
  if (!row || typeof row !== 'object' || !key) return undefined;
  if (row[key] !== undefined && row[key] !== null) return row[key];

  const low = key.toLowerCase();
  const keys = Object.keys(row);

  // Prefer human-readable foreign-key lookup projection (e.g. plantId -> plantid_Campus) when available
  const displayKey = keys.find(
    (k) =>
      k.toLowerCase().startsWith(`${low}_`) &&
      !k.toLowerCase().endsWith('ids') &&
      row[k] !== undefined &&
      row[k] !== null &&
      row[k] !== ''
  );
  if (displayKey) return row[displayKey];

  // Fallback case-insensitive match (e.g. studentIdCode -> studentidcode, fullName -> fullname)
  const exactCi = keys.find((k) => k.toLowerCase() === low);
  return exactCi !== undefined ? row[exactCi] : undefined;
}

function renderFormattedValue(col: GridColumnConfig, value: any, row: any): React.ReactNode {
  if (col.render) return col.render(value, row);
  if (value === null || value === undefined || value === '') {
    return <span style={{ color: 'var(--uko-text-muted)' }}>—</span>;
  }
  if (typeof value === 'boolean') {
    return (
      <span className={`uko-pill-badge ${value ? 'success' : 'danger'}`}>
        {value ? 'Active' : 'Inactive'}
      </span>
    );
  }
  const str = String(value);
  const low = str.trim().toLowerCase();
  const keyLow = col.key.toLowerCase();
  if (low === 'true' || low === 'false') {
    const isTrue = low === 'true';
    return (
      <span className={`uko-pill-badge ${isTrue ? 'success' : 'danger'}`}>
        {isTrue ? 'Active' : 'Inactive'}
      </span>
    );
  }
  if (keyLow.includes('status') || keyLow.includes('state') || keyLow.includes('active')) {
    if (['active', 'approved', 'published', 'verified', 'completed', 'paid'].includes(low)) {
      return <span className="uko-pill-badge success">{str}</span>;
    }
    if (['inactive', 'rejected', 'cancelled', 'failed', 'blocked'].includes(low)) {
      return <span className="uko-pill-badge danger">{str}</span>;
    }
    if (['pending', 'in progress', 'submitted', 'review'].includes(low)) {
      return <span className="uko-pill-badge primary">{str}</span>;
    }
    if (['draft', 'archived'].includes(low)) {
      return <span className="uko-pill-badge muted">{str}</span>;
    }
  }
  return str;
}

export const DataGrid: React.FC<DataGridProps> = ({
  columns,
  data,
  idField = 'id',
  loading = false,
  canAdd = true,
  canEdit = true,
  canDelete = true,
  canExport = true,
  selectable = false,
  isBarcodePrinting = false,
  exportFileName = 'Export',
  onAdd,
  onEdit,
  onDelete,
  onBarcodePrint,
  extraToolbar
}) => {
  const [sorting, setSorting] = useState<SortingState>([]);
  const [globalFilter, setGlobalFilter] = useState('');
  const [selectedIds, setSelectedIds] = useState<Record<string, boolean>>({});
  const [viewMode, setViewMode] = useState<'table' | 'cards'>('table');

  const getRowIdValue = (row: any) => row[idField] ?? row.ID ?? row.Id ?? row.id;

  const colDefs = useMemo<ColumnDef<any>[]>(() => {
    const defs: ColumnDef<any>[] = [];

    if (selectable || isBarcodePrinting) {
      defs.push({
        id: '__select',
        enableSorting: false,
        header: () => (
          <input
            type="checkbox"
            className="form-check-input"
            checked={data.length > 0 && data.every((r) => selectedIds[String(getRowIdValue(r))])}
            onChange={(e) => {
              const next: Record<string, boolean> = {};
              if (e.target.checked) {
                data.forEach((r) => (next[String(getRowIdValue(r))] = true));
              }
              setSelectedIds(next);
            }}
          />
        ),
        cell: ({ row }) => {
          const rid = String(getRowIdValue(row.original));
          return (
            <input
              type="checkbox"
              className="form-check-input"
              checked={Boolean(selectedIds[rid])}
              onChange={(e) => setSelectedIds((p) => ({ ...p, [rid]: e.target.checked }))}
            />
          );
        }
      });
    }

    columns.forEach((c) => {
      defs.push({
        id: c.key,
        accessorFn: (row) => resolveRowValue(row, c.key),
        header: c.title,
        cell: ({ getValue, row }) => renderFormattedValue(c, getValue(), row.original)
      });
    });

    if (canEdit || canDelete) {
      defs.push({
        id: '__actions',
        enableSorting: false,
        header: 'Actions',
        cell: ({ row }) => (
          <div className="d-inline-flex gap-1 justify-content-end">
            {canEdit && onEdit && (
              <button
                type="button"
                className="uko-icon-btn"
                style={{ width: 32, height: 32, borderRadius: 8 }}
                title="Edit"
                onClick={() => onEdit(row.original)}
              >
                <Edit2 size={14} />
              </button>
            )}
            {canDelete && onDelete && (
              <button
                type="button"
                className="uko-icon-btn"
                style={{ width: 32, height: 32, borderRadius: 8, color: 'var(--uko-danger)' }}
                title="Delete"
                onClick={() => onDelete(row.original)}
              >
                <Trash2 size={14} />
              </button>
            )}
          </div>
        )
      });
    }

    return defs;
  }, [columns, canEdit, canDelete, onEdit, onDelete, selectable, isBarcodePrinting, selectedIds, data]);

  const table = useReactTable({
    data,
    columns: colDefs,
    state: { sorting, globalFilter },
    onSortingChange: setSorting,
    onGlobalFilterChange: setGlobalFilter,
    getCoreRowModel: getCoreRowModel(),
    getSortedRowModel: getSortedRowModel(),
    getFilteredRowModel: getFilteredRowModel(),
    getPaginationRowModel: getPaginationRowModel(),
    initialState: { pagination: { pageSize: 10 } }
  });

  const handleExportExcel = () => {
    const cleanRows = data.map((row) => {
      const obj: Record<string, any> = {};
      columns.forEach((c) => {
        obj[c.title] = row[c.key] ?? '';
      });
      return obj;
    });
    const ws = XLSX.utils.json_to_sheet(cleanRows);
    const wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Data');
    XLSX.writeFile(wb, `${exportFileName}.xlsx`);
  };

  const selectedRows = data.filter((r) => selectedIds[String(getRowIdValue(r))]);
  const visibleRows = table.getRowModel().rows;
  const totalFiltered = table.getFilteredRowModel().rows.length;
  const pageIdx = table.getState().pagination.pageIndex;
  const pageSize = table.getState().pagination.pageSize;
  const rangeStart = totalFiltered === 0 ? 0 : pageIdx * pageSize + 1;
  const rangeEnd = Math.min(totalFiltered, (pageIdx + 1) * pageSize);

  const renderMobileOrGridCards = (isGridMode: boolean) => {
    if (loading) {
      return (
        <div className="text-center py-4" style={{ color: 'var(--uko-text-muted)' }}>
          Loading records...
        </div>
      );
    }
    if (visibleRows.length === 0) {
      return (
        <div className="text-center py-4" style={{ color: 'var(--uko-text-muted)' }}>
          No records available.
        </div>
      );
    }

    return (
      <div className={isGridMode ? 'row g-3' : 'uko-mobile-cards'}>
        {visibleRows.map((row) => {
          const orig = row.original;
          const rid = String(getRowIdValue(orig));
          const titleCol = columns[0];
          const restCols = columns.slice(1, 6);
          return (
            <div key={row.id} className={isGridMode ? 'col-12 col-md-6 col-xl-4' : ''}>
              <div className="uko-card p-3 h-100" style={{ boxShadow: 'none', borderRadius: 14 }}>
                <div className="d-flex justify-content-between align-items-start gap-2 mb-2 pb-2" style={{ borderBottom: '1px solid var(--uko-border)' }}>
                  <div className="d-flex align-items-center gap-2" style={{ minWidth: 0 }}>
                    {(selectable || isBarcodePrinting) && (
                      <input
                        type="checkbox"
                        className="form-check-input mt-0"
                        checked={Boolean(selectedIds[rid])}
                        onChange={(e) => setSelectedIds((p) => ({ ...p, [rid]: e.target.checked }))}
                      />
                    )}
                    <div style={{ minWidth: 0 }}>
                      <div style={{ fontSize: '0.72rem', color: 'var(--uko-text-muted)' }}>{titleCol?.title || 'Record'}</div>
                      <div style={{ fontWeight: 700, fontSize: '0.92rem', wordBreak: 'break-word' }}>
                        {titleCol ? renderFormattedValue(titleCol, resolveRowValue(orig, titleCol.key), orig) : `#${rid}`}
                      </div>
                    </div>
                  </div>
                  {(canEdit || canDelete) && (
                    <div className="d-inline-flex gap-1 flex-shrink-0">
                      {canEdit && onEdit && (
                        <button
                          type="button"
                          className="uko-icon-btn"
                          style={{ width: 30, height: 30, borderRadius: 8 }}
                          title="Edit"
                          onClick={() => onEdit(orig)}
                        >
                          <Edit2 size={13} />
                        </button>
                      )}
                      {canDelete && onDelete && (
                        <button
                          type="button"
                          className="uko-icon-btn"
                          style={{ width: 30, height: 30, borderRadius: 8, color: 'var(--uko-danger)' }}
                          title="Delete"
                          onClick={() => onDelete(orig)}
                        >
                          <Trash2 size={13} />
                        </button>
                      )}
                    </div>
                  )}
                </div>

                <div className="row g-2">
                  {restCols.map((c) => (
                    <div key={c.key} className="col-6">
                      <div style={{ fontSize: '0.72rem', color: 'var(--uko-text-muted)' }}>{c.title}</div>
                      <div style={{ fontSize: '0.82rem', fontWeight: 500, wordBreak: 'break-word' }}>
                        {renderFormattedValue(c, resolveRowValue(orig, c.key), orig)}
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            </div>
          );
        })}
      </div>
    );
  };

  return (
    <div className="uko-card p-3 p-md-4">
      {/* Toolbar Header */}
      <div className="d-flex flex-column flex-md-row justify-content-between align-items-stretch align-items-md-center gap-3 mb-3">
        <div className="position-relative flex-grow-1" style={{ maxWidth: 360 }}>
          <Search
            size={15}
            style={{ position: 'absolute', left: 12, top: '50%', transform: 'translateY(-50%)', color: 'var(--uko-text-muted)' }}
          />
          <input
            type="text"
            className="form-control uko-input ps-5"
            placeholder="Search records..."
            value={globalFilter}
            onChange={(e) => setGlobalFilter(e.target.value)}
            style={{ height: 40 }}
          />
        </div>

        <div className="d-flex flex-wrap gap-2 align-items-center justify-content-md-end">
          {extraToolbar}
          {isBarcodePrinting && onBarcodePrint && (
            <button
              type="button"
              className="uko-btn-outline"
              onClick={() => onBarcodePrint(selectedRows)}
            >
              <Printer size={15} /> Print ({selectedRows.length})
            </button>
          )}
          {canExport && data.length > 0 && (
            <button type="button" className="uko-btn-outline" onClick={handleExportExcel}>
              <Download size={15} /> Excel
            </button>
          )}

          {/* List / Grid View Switcher (Desktop/Tablet) */}
          <div
            className="d-none d-sm-inline-flex p-1"
            style={{ background: 'var(--uko-surface-alt)', borderRadius: 10, border: '1px solid var(--uko-border)' }}
          >
            <button
              type="button"
              onClick={() => setViewMode('table')}
              className="border-0 bg-transparent px-2 py-1 rounded"
              style={{
                color: viewMode === 'table' ? 'var(--uko-primary)' : 'var(--uko-text-muted)',
                backgroundColor: viewMode === 'table' ? 'var(--uko-surface)' : 'transparent'
              }}
              title="Table View"
            >
              <ListIcon size={15} />
            </button>
            <button
              type="button"
              onClick={() => setViewMode('cards')}
              className="border-0 bg-transparent px-2 py-1 rounded"
              style={{
                color: viewMode === 'cards' ? 'var(--uko-primary)' : 'var(--uko-text-muted)',
                backgroundColor: viewMode === 'cards' ? 'var(--uko-surface)' : 'transparent'
              }}
              title="Card Grid View"
            >
              <LayoutGrid size={15} />
            </button>
          </div>

          {canAdd && onAdd && (
            <button type="button" className="uko-btn-primary" onClick={onAdd}>
              <Plus size={16} /> New
            </button>
          )}
        </div>
      </div>

      {/* Desktop / Tablet View */}
      {viewMode === 'table' ? (
        <>
          <div className="uko-desktop-table-wrap uko-table-wrap">
            <table className="uko-table">
              <thead>
                {table.getHeaderGroups().map((hg) => (
                  <tr key={hg.id}>
                    {hg.headers.map((header) => (
                      <th
                        key={header.id}
                        onClick={header.column.getToggleSortingHandler()}
                        style={{
                          cursor: header.column.getCanSort() ? 'pointer' : 'default',
                          textAlign: header.id === '__actions' ? 'right' : 'left'
                        }}
                      >
                        <span className="d-inline-flex align-items-center gap-1">
                          {flexRender(header.column.columnDef.header, header.getContext())}
                          {header.column.getCanSort() && <ArrowUpDown size={12} style={{ opacity: 0.45 }} />}
                        </span>
                      </th>
                    ))}
                  </tr>
                ))}
              </thead>
              <tbody>
                {loading ? (
                  <tr>
                    <td colSpan={colDefs.length} className="text-center py-5" style={{ color: 'var(--uko-text-muted)' }}>
                      Loading records...
                    </td>
                  </tr>
                ) : visibleRows.length === 0 ? (
                  <tr>
                    <td colSpan={colDefs.length} className="text-center py-5" style={{ color: 'var(--uko-text-muted)' }}>
                      No records available.
                    </td>
                  </tr>
                ) : (
                  visibleRows.map((row) => (
                    <tr key={row.id}>
                      {row.getVisibleCells().map((cell) => (
                        <td
                          key={cell.id}
                          style={{ textAlign: cell.column.id === '__actions' ? 'right' : 'left' }}
                        >
                          {flexRender(cell.column.columnDef.cell, cell.getContext())}
                        </td>
                      ))}
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>

          {/* Mobile Responsive Card View (<640px) */}
          {renderMobileOrGridCards(false)}
        </>
      ) : (
        renderMobileOrGridCards(true)
      )}

      {/* Uko Pagination Footer */}
      <div
        className="d-flex justify-content-between align-items-center flex-wrap gap-3 pt-3 mt-2"
        style={{ borderTop: '1px solid var(--uko-border)', fontSize: '0.82rem', color: 'var(--uko-text-secondary)' }}
      >
        <div className="d-flex align-items-center gap-2">
          <span>Rows per page:</span>
          <select
            className="form-select form-select-sm uko-select"
            style={{ width: 72, padding: '4px 8px' }}
            value={pageSize}
            onChange={(e) => table.setPageSize(Number(e.target.value))}
          >
            {[5, 10, 20, 50, 100].map((size) => (
              <option key={size} value={size}>
                {size}
              </option>
            ))}
          </select>
        </div>

        <div className="d-flex align-items-center gap-3">
          <span>
            {rangeStart}–{rangeEnd} of {totalFiltered}
          </span>
          <div className="d-inline-flex align-items-center gap-1">
            <button
              type="button"
              className="uko-icon-btn"
              style={{ width: 32, height: 32, borderRadius: 8 }}
              disabled={!table.getCanPreviousPage()}
              onClick={() => table.setPageIndex(0)}
              title="First Page"
            >
              <ChevronsLeft size={15} />
            </button>
            <button
              type="button"
              className="uko-icon-btn"
              style={{ width: 32, height: 32, borderRadius: 8 }}
              disabled={!table.getCanPreviousPage()}
              onClick={() => table.previousPage()}
              title="Previous Page"
            >
              <ChevronLeft size={15} />
            </button>
            <button
              type="button"
              className="uko-icon-btn"
              style={{ width: 32, height: 32, borderRadius: 8 }}
              disabled={!table.getCanNextPage()}
              onClick={() => table.nextPage()}
              title="Next Page"
            >
              <ChevronRight size={15} />
            </button>
            <button
              type="button"
              className="uko-icon-btn"
              style={{ width: 32, height: 32, borderRadius: 8 }}
              disabled={!table.getCanNextPage()}
              onClick={() => table.setPageIndex(Math.max(0, table.getPageCount() - 1))}
              title="Last Page"
            >
              <ChevronsRight size={15} />
            </button>
          </div>
        </div>
      </div>
    </div>
  );
};
