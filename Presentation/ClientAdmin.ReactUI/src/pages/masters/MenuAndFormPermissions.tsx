import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { CheckSquare, ChevronDown, ChevronRight, Folder, Plus, Save, Search, ShieldCheck, Trash2, X } from 'lucide-react';
import { http } from '../../api/httpClient';
import { useToast } from '../../contexts/ToastContext';

interface TreeNode {
  id: number;
  name: string;
  parentId: number | null;
  children: TreeNode[];
}

function buildTree(items: any[], idKey = 'id', nameKey = 'name', parentKey = 'parentID'): TreeNode[] {
  const map: Record<number, TreeNode> = {};
  const roots: TreeNode[] = [];
  items.forEach((it) => {
    const id = Number(it[idKey] ?? it.ID ?? it.id ?? it.formId ?? 0);
    const parentIdRaw = it[parentKey] ?? it.parentId ?? it.ParentId ?? it.parentFormId ?? null;
    const parentId = parentIdRaw ? Number(parentIdRaw) : null;
    map[id] = {
      id,
      name: String(it[nameKey] ?? it.formName ?? it.name ?? it.text ?? ''),
      parentId,
      children: []
    };
  });
  Object.values(map).forEach((node) => {
    if (node.parentId && map[node.parentId]) {
      map[node.parentId].children.push(node);
    } else {
      roots.push(node);
    }
  });
  return roots;
}

export const MenuPermissionPanel: React.FC<{ roleId: number; onSaved?: () => void }> = ({ roleId, onSaved }) => {
  const { showToast } = useToast();
  const [rawMenus, setRawMenus] = useState<any[]>([]);
  const [selectedIds, setSelectedIds] = useState<Set<number>>(new Set());
  const [expandedIds, setExpandedIds] = useState<Record<number, boolean>>({});
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);

  const loadData = useCallback(async () => {
    if (!roleId) return;
    setLoading(true);
    try {
      const [allMenus, rolePerms] = await Promise.all([
        http.get<any[]>('/menu-permissions/menu-dropdown').catch(() => []),
        http.get<any[]>(`/roles/${roleId}/menu-permissions`).catch(() => [])
      ]);
      const list = Array.isArray(allMenus) ? allMenus : [];
      const perms = Array.isArray(rolePerms) ? rolePerms : [];
      setRawMenus(list);
      setSelectedIds(new Set(perms.map((p) => Number(p.menuId ?? p.MenuId ?? p.id))));
      const exp: Record<number, boolean> = {};
      list.forEach((m) => {
        exp[Number(m.id ?? m.ID)] = true;
      });
      setExpandedIds(exp);
    } finally {
      setLoading(false);
    }
  }, [roleId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const tree = useMemo(() => buildTree(rawMenus, 'id', 'name', 'parentID'), [rawMenus]);

  const parentLookup = useMemo(() => {
    const pMap: Record<number, number | null> = {};
    const cMap: Record<number, number[]> = {};
    rawMenus.forEach((m) => {
      const id = Number(m.id ?? m.ID);
      const pid = m.parentID ?? m.parentId ?? null;
      pMap[id] = pid ? Number(pid) : null;
      if (pid) {
        cMap[Number(pid)] = cMap[Number(pid)] || [];
        cMap[Number(pid)].push(id);
      }
    });
    return { pMap, cMap };
  }, [rawMenus]);

  const toggleMenu = (id: number) => {
    setSelectedIds((prev) => {
      const next = new Set(prev);
      const willCheck = !next.has(id);
      if (willCheck) {
        next.add(id);
        let cur = parentLookup.pMap[id];
        while (cur) {
          next.add(cur);
          cur = parentLookup.pMap[cur];
        }
      } else {
        const removeDescendants = (nid: number) => {
          next.delete(nid);
          (parentLookup.cMap[nid] || []).forEach(removeDescendants);
        };
        removeDescendants(id);
      }
      return next;
    });
  };

  const handleSave = async () => {
    if (!roleId) return;
    setSaving(true);
    try {
      await http.post('/menu-permissions', {
        permissionRoleId: roleId,
        menuIds: Array.from(selectedIds)
      });
      showToast('Menu permissions saved.', 'success');
      onSaved?.();
    } catch (e: any) {
      showToast(e?.message || 'Failed to save menu permissions.', 'error');
    } finally {
      setSaving(false);
    }
  };

  const q = search.trim().toLowerCase();

  const matchesSearch = (node: TreeNode): boolean => {
    if (!q) return true;
    if (node.name.toLowerCase().includes(q)) return true;
    return node.children.some(matchesSearch);
  };

  const renderNodes = (nodes: TreeNode[], depth = 0) =>
    nodes.filter(matchesSearch).map((node) => {
      const hasChildren = node.children.length > 0;
      const isOpen = expandedIds[node.id] !== false;
      const checked = selectedIds.has(node.id);
      return (
        <div key={node.id} style={{ paddingLeft: depth * 22 }}>
          <div
            className="d-flex align-items-center justify-content-between py-2 px-2 rounded"
            style={{ borderBottom: '1px solid var(--uko-border)' }}
          >
            <div className="d-flex align-items-center gap-2">
              {hasChildren ? (
                <button
                  type="button"
                  className="border-0 bg-transparent p-0"
                  style={{ width: 20, color: 'var(--uko-text-secondary)' }}
                  onClick={() => setExpandedIds((p) => ({ ...p, [node.id]: !isOpen }))}
                >
                  {isOpen ? <ChevronDown size={15} /> : <ChevronRight size={15} />}
                </button>
              ) : (
                <span style={{ width: 20 }} />
              )}
              <input
                type="checkbox"
                id={`mp_${node.id}`}
                className="form-check-input mt-0"
                checked={checked}
                onChange={() => toggleMenu(node.id)}
              />
              <label htmlFor={`mp_${node.id}`} className="d-flex align-items-center gap-2 mb-0" style={{ cursor: 'pointer', fontWeight: hasChildren ? 600 : 400 }}>
                {hasChildren && <Folder size={15} style={{ color: 'var(--uko-primary)' }} />}
                <span>{node.name}</span>
              </label>
            </div>
            {checked && <span className="uko-pill-badge primary">Granted</span>}
          </div>
          {hasChildren && isOpen && renderNodes(node.children, depth + 1)}
        </div>
      );
    });

  return (
    <div>
      <div className="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
        <div className="position-relative" style={{ minWidth: 240, maxWidth: 340, flex: 1 }}>
          <Search size={14} style={{ position: 'absolute', left: 12, top: '50%', transform: 'translateY(-50%)', color: 'var(--uko-text-muted)' }} />
          <input
            type="text"
            className="form-control uko-input ps-5"
            placeholder="Filter menu items..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
        </div>
        <div className="d-flex flex-wrap gap-2">
          <button
            type="button"
            className="uko-btn-outline"
            onClick={() => setSelectedIds(new Set(rawMenus.map((m) => Number(m.id ?? m.ID))))}
          >
            <CheckSquare size={14} /> Select All
          </button>
          <button type="button" className="uko-btn-outline" onClick={() => setSelectedIds(new Set())}>
            Clear All
          </button>
          <button type="button" className="uko-btn-primary" disabled={saving || !roleId} onClick={handleSave}>
            <Save size={15} /> {saving ? 'Saving...' : 'Save Menu Permissions'}
          </button>
        </div>
      </div>

      {loading ? (
        <div className="text-center py-4" style={{ color: 'var(--uko-text-muted)' }}>Loading menu hierarchy...</div>
      ) : rawMenus.length === 0 ? (
        <div className="text-center py-4" style={{ color: 'var(--uko-text-muted)' }}>No menus available.</div>
      ) : (
        <div className="uko-card p-3" style={{ boxShadow: 'none', maxHeight: 480, overflowY: 'auto' }}>
          {renderNodes(tree)}
        </div>
      )}
    </div>
  );
};

export const FormPermissionPanel: React.FC<{ roleId: number }> = ({ roleId }) => {
  const { showToast } = useToast();
  const [rolePerms, setRolePerms] = useState<any[]>([]);
  const [allForms, setAllForms] = useState<any[]>([]);
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(false);

  const [addModalOpen, setAddModalOpen] = useState(false);
  const [selectedFormIds, setSelectedFormIds] = useState<number[]>([]);
  const [newPerms, setNewPerms] = useState({ isView: true, isEdit: true, isDelete: false });
  const [submitting, setSubmitting] = useState(false);

  const loadData = useCallback(async () => {
    if (!roleId) return;
    setLoading(true);
    try {
      const [assigned, catalog] = await Promise.all([
        http.get<any[]>(`/form-permissions/${roleId}`).catch(() => []),
        http.get<any[]>('/form-permissions').catch(() => [])
      ]);
      setRolePerms(Array.isArray(assigned) ? assigned : []);
      setAllForms(Array.isArray(catalog) ? catalog : []);
    } finally {
      setLoading(false);
    }
  }, [roleId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleInlineUpdate = async (row: any, field: 'isView' | 'isEdit' | 'isDelete') => {
    const nextVal = !Boolean(row[field]);
    const payload = {
      id: row.id ?? row.ID ?? 0,
      formId: Number(row.formId ?? row.FormId),
      formName: row.formName ?? row.FormName ?? '',
      roleId,
      isView: field === 'isView' ? nextVal : Boolean(row.isView),
      isEdit: field === 'isEdit' ? nextVal : Boolean(row.isEdit),
      isDelete: field === 'isDelete' ? nextVal : Boolean(row.isDelete)
    };
    setRolePerms((prev) =>
      prev.map((r) => (Number(r.formId) === payload.formId ? { ...r, [field]: nextVal } : r))
    );
    try {
      await http.put('/form-permissions', payload);
      showToast(`Updated permission for ${payload.formName}.`, 'success');
    } catch (e: any) {
      showToast(e?.message || 'Could not update form permission.', 'error');
      loadData();
    }
  };

  const handleDelete = async (row: any) => {
    const formId = Number(row.formId ?? row.FormId);
    if (!formId || !roleId) return;
    if (!window.confirm(`Remove permission for "${row.formName}"?`)) return;
    try {
      await http.del(`/form-permissions/${formId}/${roleId}`);
      showToast('Permission removed.', 'success');
      loadData();
    } catch (e: any) {
      showToast(e?.message || 'Failed removing permission.', 'error');
    }
  };

  const handleBatchAdd = async () => {
    if (selectedFormIds.length === 0) {
      showToast('Select at least one form.', 'warning');
      return;
    }
    setSubmitting(true);
    try {
      await Promise.all(
        selectedFormIds.map((fid) =>
          http.post('/form-permission', {
            formId: fid,
            roleId,
            isView: newPerms.isView,
            isEdit: newPerms.isEdit,
            isDelete: newPerms.isDelete
          })
        )
      );
      showToast('Form permissions granted.', 'success');
      setAddModalOpen(false);
      setSelectedFormIds([]);
      loadData();
    } catch (e: any) {
      showToast(e?.message || 'Failed creating form permission.', 'error');
    } finally {
      setSubmitting(false);
    }
  };

  const q = search.trim().toLowerCase();
  const filtered = rolePerms.filter((r) => String(r.formName || '').toLowerCase().includes(q));
  const assignedSet = new Set(rolePerms.map((r) => Number(r.formId ?? r.FormId)));
  const unassignedForms = allForms.filter((f) => !assignedSet.has(Number(f.id ?? f.formId ?? f.ID)));

  return (
    <div>
      <div className="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
        <div className="position-relative" style={{ minWidth: 230, maxWidth: 340, flex: 1 }}>
          <Search size={14} style={{ position: 'absolute', left: 12, top: '50%', transform: 'translateY(-50%)', color: 'var(--uko-text-muted)' }} />
          <input
            type="text"
            className="form-control uko-input ps-5"
            placeholder="Search form permissions..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
        </div>
        <button type="button" className="uko-btn-primary" disabled={!roleId} onClick={() => setAddModalOpen(true)}>
          <Plus size={15} /> Grant Form Permission
        </button>
      </div>

      <div className="uko-table-wrap">
        <table className="uko-table">
          <thead>
            <tr>
              <th>Form Name</th>
              <th style={{ textAlign: 'center' }}>View</th>
              <th style={{ textAlign: 'center' }}>Edit</th>
              <th style={{ textAlign: 'center' }}>Delete</th>
              <th style={{ textAlign: 'right' }}>Action</th>
            </tr>
          </thead>
          <tbody>
            {loading ? (
              <tr>
                <td colSpan={5} className="text-center py-4" style={{ color: 'var(--uko-text-muted)' }}>
                  Loading form permissions...
                </td>
              </tr>
            ) : filtered.length === 0 ? (
              <tr>
                <td colSpan={5} className="text-center py-4" style={{ color: 'var(--uko-text-muted)' }}>
                  No form permissions assigned to this role yet.
                </td>
              </tr>
            ) : (
              filtered.map((r) => (
                <tr key={r.formId ?? r.id}>
                  <td style={{ fontWeight: 500 }}>{r.formName || `Form #${r.formId}`}</td>
                  <td style={{ textAlign: 'center' }}>
                    <input
                      type="checkbox"
                      className="form-check-input"
                      checked={Boolean(r.isView)}
                      onChange={() => handleInlineUpdate(r, 'isView')}
                    />
                  </td>
                  <td style={{ textAlign: 'center' }}>
                    <input
                      type="checkbox"
                      className="form-check-input"
                      checked={Boolean(r.isEdit)}
                      onChange={() => handleInlineUpdate(r, 'isEdit')}
                    />
                  </td>
                  <td style={{ textAlign: 'center' }}>
                    <input
                      type="checkbox"
                      className="form-check-input"
                      checked={Boolean(r.isDelete)}
                      onChange={() => handleInlineUpdate(r, 'isDelete')}
                    />
                  </td>
                  <td style={{ textAlign: 'right' }}>
                    <button
                      type="button"
                      className="uko-icon-btn"
                      style={{ width: 30, height: 30, borderRadius: 8, color: 'var(--uko-danger)' }}
                      onClick={() => handleDelete(r)}
                      title="Remove Form Permission"
                    >
                      <Trash2 size={14} />
                    </button>
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>

      {/* Add Form Permission Modal */}
      {addModalOpen && (
        <div
          style={{
            position: 'fixed',
            inset: 0,
            background: 'rgba(15, 23, 42, 0.5)',
            zIndex: 9998,
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            padding: 16
          }}
          onClick={() => setAddModalOpen(false)}
        >
          <div className="uko-card p-4" style={{ width: '100%', maxWidth: 540, maxHeight: '85vh', overflowY: 'auto' }} onClick={(e) => e.stopPropagation()}>
            <div className="d-flex justify-content-between align-items-center mb-3 pb-2" style={{ borderBottom: '1px solid var(--uko-border)' }}>
              <h6 className="fw-bold mb-0 d-flex align-items-center gap-2">
                <ShieldCheck size={17} style={{ color: 'var(--uko-primary)' }} /> Grant Form Permission
              </h6>
              <button type="button" className="uko-icon-btn" style={{ width: 30, height: 30 }} onClick={() => setAddModalOpen(false)}>
                <X size={14} />
              </button>
            </div>

            <div className="mb-3">
              <label className="uko-field-label">Access Rights</label>
              <div className="d-flex gap-4 pt-1">
                {(['isView', 'isEdit', 'isDelete'] as const).map((k) => (
                  <label key={k} className="d-inline-flex align-items-center gap-2" style={{ cursor: 'pointer' }}>
                    <input
                      type="checkbox"
                      className="form-check-input mt-0"
                      checked={newPerms[k]}
                      onChange={(e) => setNewPerms((p) => ({ ...p, [k]: e.target.checked }))}
                    />
                    <span>{k.replace('is', '')}</span>
                  </label>
                ))}
              </div>
            </div>

            <div className="mb-3">
              <label className="uko-field-label">Select Forms ({selectedFormIds.length} selected)</label>
              <div className="uko-card p-2" style={{ boxShadow: 'none', maxHeight: 240, overflowY: 'auto' }}>
                {unassignedForms.length === 0 ? (
                  <div className="text-center py-3" style={{ color: 'var(--uko-text-muted)', fontSize: '0.84rem' }}>
                    All forms are already assigned to this role.
                  </div>
                ) : (
                  unassignedForms.map((f) => {
                    const fid = Number(f.id ?? f.formId ?? f.ID);
                    const checked = selectedFormIds.includes(fid);
                    return (
                      <label key={fid} className="d-flex align-items-center gap-2 px-2 py-1 rounded" style={{ cursor: 'pointer', fontSize: '0.86rem' }}>
                        <input
                          type="checkbox"
                          className="form-check-input mt-0"
                          checked={checked}
                          onChange={(e) =>
                            setSelectedFormIds((p) => (e.target.checked ? [...p, fid] : p.filter((x) => x !== fid)))
                          }
                        />
                        <span>{f.name || f.formName || `Form #${fid}`}</span>
                      </label>
                    );
                  })
                )}
              </div>
            </div>

            <div className="d-flex justify-content-end gap-2">
              <button type="button" className="uko-btn-outline" onClick={() => setAddModalOpen(false)}>Cancel</button>
              <button type="button" className="uko-btn-primary" disabled={submitting} onClick={handleBatchAdd}>
                <Save size={14} /> {submitting ? 'Saving...' : 'Grant Selected'}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
