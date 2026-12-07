import React, { useEffect, useState } from 'react';
import { ShieldCheck } from 'lucide-react';
import { http } from '../../api/httpClient';
import { FormPermissionPanel, MenuPermissionPanel } from './MenuAndFormPermissions';

export const PermissionsPage: React.FC<{ mode: 'menu' | 'form' }> = ({ mode }) => {
  const [roles, setRoles] = useState<any[]>([]);
  const [roleId, setRoleId] = useState<number>(0);

  useEffect(() => {
    http
      .get<any>('/roles')
      .then((res) => {
        const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : [];
        setRoles(list);
        if (list[0]) setRoleId(Number(list[0].id ?? list[0].ID));
      })
      .catch(() => {});
  }, []);

  return (
    <div className="uko-card p-3 p-md-4">
      <div className="d-flex justify-content-between align-items-center flex-wrap gap-3 mb-4 pb-3" style={{ borderBottom: '1px solid var(--uko-border)' }}>
        <div className="d-flex align-items-center gap-3">
          <div
            className="d-inline-flex align-items-center justify-content-center"
            style={{ width: 38, height: 38, borderRadius: 10, background: 'var(--uko-primary-soft)', color: 'var(--uko-primary)' }}
          >
            <ShieldCheck size={18} />
          </div>
          <div>
            <h5 className="fw-bold mb-0">{mode === 'menu' ? 'Menu Permissions' : 'Form Permissions'}</h5>
            <div style={{ fontSize: '0.78rem', color: 'var(--uko-text-secondary)' }}>
              {mode === 'menu' ? 'Configure menu tree visibility per role' : 'Manage View, Edit, and Delete rights per form & role'}
            </div>
          </div>
        </div>

        <div className="d-flex align-items-center gap-2">
          <label className="uko-field-label mb-0 me-1">Role:</label>
          <select className="form-select uko-select" style={{ width: 240 }} value={roleId} onChange={(e) => setRoleId(Number(e.target.value))}>
            {roles.map((r) => (
              <option key={r.id ?? r.ID} value={r.id ?? r.ID}>
                {r.name}
              </option>
            ))}
          </select>
        </div>
      </div>

      {roleId > 0 ? (
        mode === 'menu' ? (
          <MenuPermissionPanel roleId={roleId} />
        ) : (
          <FormPermissionPanel roleId={roleId} />
        )
      ) : (
        <div className="text-center py-5" style={{ color: 'var(--uko-text-muted)' }}>
          Loading roles...
        </div>
      )}
    </div>
  );
};
