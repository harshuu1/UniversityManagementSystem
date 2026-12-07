import React, { useCallback, useEffect, useState } from 'react';
import { useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { Save, Shield, UserPlus, XCircle } from 'lucide-react';
import { http } from '../../api/httpClient';
import { DataGrid } from '../../components/grid/DataGrid';
import { DynamicField } from '../../components/controls/DynamicField';
import { useToast } from '../../contexts/ToastContext';
import { FormPermissionPanel, MenuPermissionPanel } from './MenuAndFormPermissions';

export const RoleDetailsPage: React.FC = () => {
  const { id } = useParams();
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const { showToast } = useToast();

  const initialId = Number(id || searchParams.get('id') || 0);
  const [roleId, setRoleId] = useState<number>(initialId);
  const initialTab = (searchParams.get('tab') || 'summary').toLowerCase();
  const [activeTab, setActiveTab] = useState<'summary' | 'users' | 'forms' | 'menu'>(
    initialTab === 'users' ? 'users' : initialTab === 'forms' ? 'forms' : initialTab === 'menupermission' ? 'menu' : 'summary'
  );

  const [values, setValues] = useState<Record<string, any>>({
    name: '',
    dashboardProfileId: '',
    isAdministrator: false,
    description: ''
  });
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  // Users tab state
  const [assignedUsers, setAssignedUsers] = useState<any[]>([]);
  const [availableUsers, setAvailableUsers] = useState<any[]>([]);
  const [selectedAssignIds, setSelectedAssignIds] = useState<number[]>([]);
  const [loadingUsers, setLoadingUsers] = useState(false);
  const [assigning, setAssigning] = useState(false);

  useEffect(() => {
    setRoleId(Number(id || searchParams.get('id') || 0));
  }, [id, searchParams]);

  useEffect(() => {
    if (!roleId) return;
    http
      .get<any>(`/roles/${roleId}`)
      .then((res) => {
        if (res) {
          setValues({
            id: res.id ?? res.ID ?? roleId,
            name: res.name ?? '',
            dashboardProfileId: res.dashboardProfileId ?? '',
            isAdministrator: Boolean(res.isAdministrator),
            description: res.description ?? ''
          });
        }
      })
      .catch((e: any) => showToast(e?.message || 'Failed to load role.', 'error'));
  }, [roleId, showToast]);

  const loadRoleUsers = useCallback(async () => {
    if (!roleId) return;
    setLoadingUsers(true);
    try {
      const [inRole, outsideRole] = await Promise.all([
        http.get<any[]>(`/app-users/role/${roleId}/non-admin`).catch(() => []),
        http.get<any[]>(`/app-users/non-admin/exclude-role?roleId=${roleId}`).catch(() => [])
      ]);
      setAssignedUsers(Array.isArray(inRole) ? inRole : []);
      setAvailableUsers(Array.isArray(outsideRole) ? outsideRole : []);
    } finally {
      setLoadingUsers(false);
    }
  }, [roleId]);

  useEffect(() => {
    if (roleId > 0 && activeTab === 'users') {
      loadRoleUsers();
    }
  }, [roleId, activeTab, loadRoleUsers]);

  const handleSave = async (mode: 'save' | 'continue' | 'reuse') => {
    const errs: Record<string, string> = {};
    if (!String(values.name || '').trim()) errs.name = 'Role Name is required.';
    if (!values.dashboardProfileId) errs.dashboardProfileId = 'Dashboard Profile is required.';
    setErrors(errs);
    if (Object.keys(errs).length > 0) return;

    setSaving(true);
    try {
      const payload = {
        id: roleId,
        name: String(values.name).trim(),
        dashboardProfileId: Number(values.dashboardProfileId),
        isAdministrator: Boolean(values.isAdministrator),
        description: values.description || ''
      };
      if (roleId > 0) {
        await http.put('/roles', payload);
        showToast('Role updated successfully.', 'success');
        if (mode === 'save') navigate('/Role/RoleList');
        else if (mode === 'reuse') {
          setRoleId(0);
          setValues({ name: '', dashboardProfileId: '', isAdministrator: false, description: '' });
          navigate('/Role/RoleDetails');
        }
      } else {
        const res = await http.post<any>('/role', payload);
        const newId = typeof res === 'number' ? res : Number(res?.id ?? res?.ID ?? res?.data ?? 0);
        showToast('Role created successfully.', 'success');
        if (mode === 'save') navigate('/Role/RoleList');
        else if (mode === 'continue' && newId > 0) {
          setRoleId(newId);
          navigate(`/Role/RoleDetails/${newId}`, { replace: true });
        } else if (mode === 'reuse') {
          setValues({ name: '', dashboardProfileId: '', isAdministrator: false, description: '' });
        }
      }
    } catch (e: any) {
      showToast(e?.message || 'Could not save role.', 'error');
    } finally {
      setSaving(false);
    }
  };

  const handleAssignUsers = async () => {
    if (!roleId || selectedAssignIds.length === 0) {
      showToast('Select at least one user to assign.', 'warning');
      return;
    }
    setAssigning(true);
    try {
      await http.post('/roles/app-users/', { roleId, userIds: selectedAssignIds });
      showToast('Users assigned to role.', 'success');
      setSelectedAssignIds([]);
      loadRoleUsers();
    } catch (e: any) {
      showToast(e?.message || 'Failed assigning users.', 'error');
    } finally {
      setAssigning(false);
    }
  };

  const handleDeleteUser = async (row: any) => {
    const uid = Number(row.id ?? row.ID);
    if (!uid || !window.confirm(`Delete user "${row.firstName} ${row.lastName}"?`)) return;
    try {
      await http.del(`/app-users/${uid}`);
      showToast('User deleted successfully.', 'success');
      loadRoleUsers();
    } catch (e: any) {
      showToast(e?.message || 'Failed deleting user.', 'error');
    }
  };

  const tabs: Array<{ key: 'summary' | 'users' | 'forms' | 'menu'; label: string; locked?: boolean }> = [
    { key: 'summary', label: 'Summary' },
    { key: 'users', label: 'Users', locked: roleId === 0 },
    { key: 'forms', label: 'Form Permission', locked: roleId === 0 },
    { key: 'menu', label: 'Menu Permission', locked: roleId === 0 }
  ];

  return (
    <div className="uko-card p-3 p-md-4">
      {/* Header */}
      <div className="d-flex justify-content-between align-items-center flex-wrap gap-3 mb-3 pb-3" style={{ borderBottom: '1px solid var(--uko-border)' }}>
        <div className="d-flex align-items-center gap-3">
          <div
            className="d-inline-flex align-items-center justify-content-center"
            style={{ width: 38, height: 38, borderRadius: 10, background: 'var(--uko-primary-soft)', color: 'var(--uko-primary)' }}
          >
            <Shield size={18} />
          </div>
          <div>
            <h5 className="fw-bold mb-0">{roleId > 0 ? `Role: ${values.name || `#${roleId}`}` : 'Create Role'}</h5>
            <div style={{ fontSize: '0.78rem', color: 'var(--uko-text-secondary)' }}>
              Manage role profile, assigned users, form rights, and menu visibility
            </div>
          </div>
        </div>
        {roleId > 0 && values.isAdministrator && <span className="uko-pill-badge primary">Administrator Role</span>}
      </div>

      {/* 4 Tabs matching MVC RoleDetails */}
      <div className="uko-tabs">
        {tabs.map((t) => (
          <button
            key={t.key}
            type="button"
            disabled={t.locked}
            className={`uko-tab-btn ${activeTab === t.key ? 'active' : ''}`}
            style={{ opacity: t.locked ? 0.45 : 1, cursor: t.locked ? 'not-allowed' : 'pointer' }}
            title={t.locked ? 'Save Role Summary first to unlock this tab' : undefined}
            onClick={() => !t.locked && setActiveTab(t.key)}
          >
            {t.label}
          </button>
        ))}
      </div>

      {/* Tab 1: Summary */}
      {activeTab === 'summary' && (
        <div>
          <div className="row g-3">
            <div className="col-12 col-md-6">
              <DynamicField
                field={{ name: 'name', label: 'Role Name', controlType: 'Nvarchar', required: true }}
                value={values.name}
                onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                alignmentType={2}
                error={errors.name}
              />
            </div>
            <div className="col-12 col-md-6">
              <DynamicField
                field={{
                  name: 'dashboardProfileId',
                  label: 'Dashboard Profile',
                  controlType: 'DropDown',
                  required: true,
                  lookupEndpoint: '/dashboard-profiles',
                  lookupValueField: 'id',
                  lookupTextField: 'name'
                }}
                value={values.dashboardProfileId}
                onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                alignmentType={2}
                error={errors.dashboardProfileId}
              />
            </div>
            <div className="col-12 col-md-6">
              <DynamicField
                field={{ name: 'isAdministrator', label: 'Administrator Access', controlType: 'Switches' }}
                value={values.isAdministrator}
                onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                alignmentType={2}
              />
            </div>
            <div className="col-12 col-md-6">
              <DynamicField
                field={{ name: 'description', label: 'Description', controlType: 'Richtexteditor' }}
                value={values.description}
                onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                alignmentType={2}
              />
            </div>
          </div>

          <div className="d-flex justify-content-end flex-wrap gap-2 mt-4 pt-3" style={{ borderTop: '1px solid var(--uko-border)' }}>
            <button type="button" className="uko-btn-outline" onClick={() => navigate('/Role/RoleList')}>
              <XCircle size={15} /> Cancel
            </button>
            <button type="button" className="uko-btn-outline" disabled={saving} onClick={() => handleSave('reuse')}>
              Save &amp; Reuse
            </button>
            <button
              type="button"
              className="uko-btn-outline"
              style={{ borderColor: 'var(--uko-primary)', color: 'var(--uko-primary)' }}
              disabled={saving}
              onClick={() => handleSave('continue')}
            >
              Save &amp; Continue
            </button>
            <button type="button" className="uko-btn-primary" disabled={saving} onClick={() => handleSave('save')}>
              <Save size={15} /> {saving ? 'Saving...' : 'Save'}
            </button>
          </div>
        </div>
      )}

      {/* Tab 2: Users */}
      {activeTab === 'users' && roleId > 0 && (
        <div>
          <div className="uko-card p-3 mb-3" style={{ boxShadow: 'none', background: 'var(--uko-surface-alt)' }}>
            <div className="row g-2 align-items-end">
              <div className="col-12 col-md-8">
                <DynamicField
                  field={{
                    name: 'assignUsers',
                    label: 'Assign Existing Users to Role',
                    controlType: 'MultiSelect',
                    options: availableUsers.map((u) => ({
                      value: Number(u.id ?? u.ID),
                      label: `${u.firstName || ''} ${u.lastName || ''} (${u.email || ''})`.trim()
                    }))
                  }}
                  value={selectedAssignIds}
                  onChange={(_, v) => setSelectedAssignIds(Array.isArray(v) ? v.map(Number) : [])}
                  alignmentType={2}
                />
              </div>
              <div className="col-12 col-md-4 pb-3">
                <button
                  type="button"
                  className="uko-btn-primary w-100 justify-content-center"
                  disabled={assigning || selectedAssignIds.length === 0}
                  onClick={handleAssignUsers}
                >
                  <UserPlus size={15} /> {assigning ? 'Assigning...' : 'Assign Selected Users'}
                </button>
              </div>
            </div>
          </div>

          <DataGrid
            columns={[
              { key: 'firstName', title: 'First Name' },
              { key: 'lastName', title: 'Last Name' },
              { key: 'email', title: 'Email' },
              { key: 'phoneNo', title: 'Phone' },
              { key: 'isActive', title: 'Status' }
            ]}
            data={assignedUsers}
            loading={loadingUsers}
            exportFileName={`Role_${roleId}_Users`}
            onAdd={() => navigate('/AppUser/AppUserDetails')}
            onEdit={(row) => navigate(`/AppUser/AppUserDetails/${row.id ?? row.ID}`)}
            onDelete={handleDeleteUser}
          />
        </div>
      )}

      {/* Tab 3: Form Permission */}
      {activeTab === 'forms' && roleId > 0 && <FormPermissionPanel roleId={roleId} />}

      {/* Tab 4: Menu Permission */}
      {activeTab === 'menu' && roleId > 0 && <MenuPermissionPanel roleId={roleId} />}
    </div>
  );
};
