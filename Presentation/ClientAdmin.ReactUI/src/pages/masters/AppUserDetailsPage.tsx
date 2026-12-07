import React, { useCallback, useEffect, useRef, useState } from 'react';
import { useNavigate, useParams, useSearchParams } from 'react-router-dom';
import bwipjs from 'bwip-js';
import { CheckCircle2, Copy, KeyRound, Lock, Save, ShieldAlert, User, XCircle } from 'lucide-react';
import { http } from '../../api/httpClient';
import { DynamicField } from '../../components/controls/DynamicField';
import { useToast } from '../../contexts/ToastContext';

const COUNTRY_CODES = ['+91', '+1', '+44', '+61', '+971', '+65', '+60', '+81', '+82', '+86', '+49', '+33', '+39', '+34'];

function splitPhone(raw?: string): { code: string; local: string } {
  const s = String(raw || '').trim();
  const matched = COUNTRY_CODES.slice().sort((a, b) => b.length - a.length).find((c) => s.startsWith(c));
  if (matched) return { code: matched, local: s.slice(matched.length).replace(/\D/g, '') };
  return { code: '+91', local: s.replace(/\D/g, '') };
}

const TotpQrCanvas: React.FC<{ value: string }> = ({ value }) => {
  const canvasRef = useRef<HTMLCanvasElement | null>(null);
  useEffect(() => {
    if (!canvasRef.current || !value) return;
    try {
      bwipjs.toCanvas(canvasRef.current, { bcid: 'qrcode', text: value, scale: 4, width: 32, height: 32 });
    } catch {
      // ignore
    }
  }, [value]);
  return <canvas ref={canvasRef} style={{ borderRadius: 10, padding: 6, background: '#fff', border: '1px solid var(--uko-border)' }} />;
};

export const AppUserDetailsPage: React.FC = () => {
  const { id } = useParams();
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const { showToast } = useToast();

  const initialId = Number(id || searchParams.get('id') || searchParams.get('userId') || 0);
  const [userId, setUserId] = useState<number>(initialId);
  const [activeTab, setActiveTab] = useState<'summary' | 'scope'>(
    (searchParams.get('tab') || '').toLowerCase() === 'userscope' ? 'scope' : 'summary'
  );

  const [values, setValues] = useState<Record<string, any>>({
    firstName: '',
    lastName: '',
    countryCode: '+91',
    phoneNo: '',
    email: '',
    roleId: '',
    isActive: true,
    isAutoPassword: false,
    isFirstPasswordChange: true,
    password: ''
  });
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  // 2FA state
  const [tfaEnabled, setTfaEnabled] = useState(false);
  const [tfaHasTotp, setTfaHasTotp] = useState(false);
  const [tfaSetupOpen, setTfaSetupOpen] = useState(false);
  const [tfaMode, setTfaMode] = useState<'otp' | 'both'>('otp');
  const [tfaQr, setTfaQr] = useState('');
  const [tfaSecret, setTfaSecret] = useState('');
  const [tfaSmsOtp, setTfaSmsOtp] = useState('');
  const [tfaTotpToken, setTfaTotpToken] = useState('');
  const [tfaBusy, setTfaBusy] = useState(false);

  // User Scope state
  const [scopeTables, setScopeTables] = useState<any[]>([]);
  const [selectedTableIds, setSelectedTableIds] = useState<number[]>([]);
  const [tableDataMap, setTableDataMap] = useState<Record<number, Array<{ value: number; label: string }>>>({});
  const [scopeSelections, setScopeSelections] = useState<Record<number, number[]>>({});
  const [savingScope, setSavingScope] = useState(false);

  useEffect(() => {
    setUserId(Number(id || searchParams.get('id') || searchParams.get('userId') || 0));
  }, [id, searchParams]);

  const load2FAStatus = useCallback(async (uid: number) => {
    if (!uid) return;
    try {
      const st = await http.get<any>(`/auth/2fa-status?userId=${uid}`);
      setTfaEnabled(Boolean(st?.isTwoFactorEnabled ?? st?.isEnabled));
      setTfaHasTotp(Boolean(st?.hasTotpConfigured));
    } catch {
      // ignore if endpoint unavailable
    }
  }, []);

  useEffect(() => {
    if (!userId) return;
    http
      .get<any>(`/app-users/${userId}`)
      .then((res) => {
        if (!res) return;
        const { code, local } = splitPhone(res.phoneNo);
        setValues({
          id: res.id ?? res.ID ?? userId,
          firstName: res.firstName ?? '',
          lastName: res.lastName ?? '',
          countryCode: code,
          phoneNo: local,
          email: res.email ?? '',
          roleId: res.roleId ?? '',
          isActive: res.isActive ?? true,
          isAutoPassword: Boolean(res.isAutoPassword),
          isFirstPasswordChange: Boolean(res.isFirstPasswordChange),
          password: ''
        });
      })
      .catch((e: any) => showToast(e?.message || 'Failed loading user.', 'error'));
    load2FAStatus(userId);
  }, [userId, showToast, load2FAStatus]);

  // Load Scope Tables & User Saved Scopes
  useEffect(() => {
    if (!userId || activeTab !== 'scope') return;
    Promise.all([
      http.get<any[]>('/ScopeFields/lookup-tables').catch(() => []),
      http.get<any[]>(`/ScopeFields/saved-scope/${userId}`).catch(() => [])
    ]).then(([tablesRes, savedRes]) => {
      const tbls = Array.isArray(tablesRes) ? tablesRes : [];
      const saved = Array.isArray(savedRes) ? savedRes : [];
      setScopeTables(tbls);
      const tIds = saved.map((s) => Number(s.tableId));
      setSelectedTableIds(tIds);
      const selMap: Record<number, number[]> = {};
      saved.forEach((s) => {
        selMap[Number(s.tableId)] = Array.isArray(s.values) ? s.values.map(Number) : [];
      });
      setScopeSelections(selMap);
    });
  }, [userId, activeTab]);

  // Fetch lookup rows for any newly selected entity table
  useEffect(() => {
    selectedTableIds.forEach((tid) => {
      if (tableDataMap[tid]) return;
      http
        .get<any[]>(`/ScopeFields/${tid}/scoped-data`)
        .then((rows) => {
          const list = Array.isArray(rows) ? rows : [];
          setTableDataMap((prev) => ({
            ...prev,
            [tid]: list.map((r) => ({
              value: Number(r.id ?? r.ID ?? r.value ?? 0),
              label: String(r.name ?? r.Name ?? r.displayName ?? r.title ?? r.id ?? '')
            }))
          }));
        })
        .catch(() => {
          setTableDataMap((prev) => ({ ...prev, [tid]: [] }));
        });
    });
  }, [selectedTableIds, tableDataMap]);

  const handleSaveUser = async (e: React.FormEvent) => {
    e.preventDefault();
    const errs: Record<string, string> = {};
    if (!String(values.firstName || '').trim()) errs.firstName = 'First Name is required.';
    if (!String(values.lastName || '').trim()) errs.lastName = 'Last Name is required.';
    if (!String(values.phoneNo || '').trim()) errs.phoneNo = 'Phone Number is required.';
    if (!String(values.email || '').trim()) errs.email = 'Email is required.';
    if (!values.roleId) errs.roleId = 'Role is required.';
    if (!userId && !values.isAutoPassword && !String(values.password || '').trim()) {
      errs.password = 'Password is required unless Auto-Generate Password is enabled.';
    }
    setErrors(errs);
    if (Object.keys(errs).length > 0) return;

    setSaving(true);
    try {
      const fullPhone = `${values.countryCode || '+91'}${String(values.phoneNo).replace(/\D/g, '')}`;
      const payload: any = {
        id: userId,
        firstName: String(values.firstName).trim(),
        lastName: String(values.lastName).trim(),
        phoneNo: fullPhone,
        email: String(values.email).trim(),
        roleId: Number(values.roleId),
        isActive: Boolean(values.isActive),
        isAutoPassword: Boolean(values.isAutoPassword),
        isFirstPasswordChange: Boolean(values.isFirstPasswordChange),
        isAdministrator: false
      };
      if (!userId && !values.isAutoPassword && values.password) {
        payload.password = values.password;
      }

      if (userId > 0) {
        await http.put('/app-users', payload);
        showToast('User updated successfully.', 'success');
      } else {
        const res = await http.post<any>('/app-user', payload);
        const createdId = typeof res === 'number' ? res : Number(res?.id ?? res?.ID ?? res?.data ?? 0);
        showToast('User created! You can now configure 2FA or User Scope.', 'success');
        if (createdId > 0) {
          setUserId(createdId);
          navigate(`/AppUser/AppUserDetails/${createdId}`, { replace: true });
        } else {
          navigate('/AppUser/AppUserList');
        }
      }
    } catch (err: any) {
      showToast(err?.message || 'Could not save user.', 'error');
    } finally {
      setSaving(false);
    }
  };

  const handleStart2FASetup = async () => {
    setTfaBusy(true);
    try {
      const fullPhone = `${values.countryCode || '+91'}${String(values.phoneNo).replace(/\D/g, '')}`;
      const res = await http.post<any>('/auth/enable-2fa', {
        userId,
        mode: tfaMode,
        email: values.email,
        phone: fullPhone
      });
      setTfaQr(res?.qrCodeUrl || '');
      setTfaSecret(res?.secret || '');
      setTfaSetupOpen(true);
      showToast(res?.message || '2FA verification initiated.', 'info');
    } catch (err: any) {
      showToast(err?.message || 'Unable to start 2FA setup.', 'error');
    } finally {
      setTfaBusy(false);
    }
  };

  const handleVerify2FASetup = async () => {
    if (!tfaSmsOtp.trim()) {
      showToast('Enter SMS verification code.', 'warning');
      return;
    }
    if (tfaMode === 'both' && !tfaTotpToken.trim()) {
      showToast('Enter 6-digit code from Authenticator app.', 'warning');
      return;
    }
    setTfaBusy(true);
    try {
      await http.post('/auth/verify-2fa', {
        userId,
        smsOtp: tfaSmsOtp.trim(),
        totpToken: tfaMode === 'both' ? tfaTotpToken.trim() : null,
        mode: tfaMode
      });
      showToast('Two-Factor Authentication enabled!', 'success');
      setTfaSetupOpen(false);
      setTfaSmsOtp('');
      setTfaTotpToken('');
      load2FAStatus(userId);
    } catch (err: any) {
      showToast(err?.message || 'Invalid verification code.', 'error');
    } finally {
      setTfaBusy(false);
    }
  };

  const handleDisable2FA = async () => {
    if (!window.confirm('Disable Two-Factor Authentication for this user?')) return;
    setTfaBusy(true);
    try {
      await http.post('/auth/disable-2fa', { userId });
      showToast('2FA disabled.', 'success');
      setTfaEnabled(false);
      setTfaSetupOpen(false);
    } catch (err: any) {
      showToast(err?.message || 'Failed to disable 2FA.', 'error');
    } finally {
      setTfaBusy(false);
    }
  };

  const handleSaveScope = async () => {
    if (!userId) return;
    setSavingScope(true);
    try {
      const payload = selectedTableIds.map((tableId) => ({
        tableId,
        userId,
        values: scopeSelections[tableId] || []
      }));
      await http.post('/ScopeFields/save-scope', payload);
      showToast('User data scope saved successfully.', 'success');
    } catch (err: any) {
      showToast(err?.message || 'Failed to save user scope.', 'error');
    } finally {
      setSavingScope(false);
    }
  };

  return (
    <div className="uko-card p-3 p-md-4">
      <div className="d-flex justify-content-between align-items-center flex-wrap gap-3 mb-3 pb-3" style={{ borderBottom: '1px solid var(--uko-border)' }}>
        <div className="d-flex align-items-center gap-3">
          <div
            className="d-inline-flex align-items-center justify-content-center"
            style={{ width: 38, height: 38, borderRadius: 10, background: 'var(--uko-primary-soft)', color: 'var(--uko-primary)' }}
          >
            <User size={18} />
          </div>
          <div>
            <h5 className="fw-bold mb-0">
              {userId > 0 ? `User: ${values.firstName} ${values.lastName}`.trim() : 'Create User'}
            </h5>
            <div style={{ fontSize: '0.78rem', color: 'var(--uko-text-secondary)' }}>
              Manage user profile, Two-Factor Authentication, and row-level entity data scope
            </div>
          </div>
        </div>
        {userId > 0 && (
          <span className={`uko-pill-badge ${tfaEnabled ? 'success' : 'muted'}`}>
            2FA {tfaEnabled ? 'Enabled' : 'Disabled'}
          </span>
        )}
      </div>

      {/* 2 Tabs: Summary & User Scope */}
      <div className="uko-tabs">
        <button type="button" className={`uko-tab-btn ${activeTab === 'summary' ? 'active' : ''}`} onClick={() => setActiveTab('summary')}>
          Summary
        </button>
        <button
          type="button"
          disabled={userId === 0}
          className={`uko-tab-btn ${activeTab === 'scope' ? 'active' : ''}`}
          style={{ opacity: userId === 0 ? 0.45 : 1, cursor: userId === 0 ? 'not-allowed' : 'pointer' }}
          title={userId === 0 ? 'Save user profile first to configure User Scope' : undefined}
          onClick={() => userId > 0 && setActiveTab('scope')}
        >
          User Scope
        </button>
      </div>

      {/* Tab 1: Summary + 2FA */}
      {activeTab === 'summary' && (
        <div>
          {/* 2-Step Bar */}
          <div className="row g-2 mb-4">
            <div className="col-12 col-sm-6">
              <div
                className="p-3 d-flex align-items-center gap-3"
                style={{ borderRadius: 12, background: 'var(--uko-surface-alt)', border: '1px solid var(--uko-border)' }}
              >
                <span className="uko-avatar-circle" style={{ width: 30, height: 30, fontSize: '0.8rem' }}>
                  {userId > 0 ? '✓' : '1'}
                </span>
                <div>
                  <div className="fw-semibold" style={{ fontSize: '0.86rem' }}>
                    {userId > 0 ? 'User Details Saved' : 'Step 1: Fill User Details'}
                  </div>
                  <div style={{ fontSize: '0.74rem', color: 'var(--uko-text-secondary)' }}>Name, email, phone &amp; role</div>
                </div>
              </div>
            </div>
            <div className="col-12 col-sm-6">
              <div
                className="p-3 d-flex align-items-center gap-3"
                style={{ borderRadius: 12, background: 'var(--uko-surface-alt)', border: '1px solid var(--uko-border)', opacity: userId > 0 ? 1 : 0.65 }}
              >
                <span
                  className="uko-avatar-circle"
                  style={{ width: 30, height: 30, fontSize: '0.8rem', background: tfaEnabled ? 'var(--uko-success)' : undefined }}
                >
                  2
                </span>
                <div>
                  <div className="fw-semibold" style={{ fontSize: '0.86rem' }}>Step 2: Two-Factor Authentication</div>
                  <div style={{ fontSize: '0.74rem', color: 'var(--uko-text-secondary)' }}>
                    {userId > 0 ? 'Optional SMS or Authenticator TOTP' : 'Available after saving user'}
                  </div>
                </div>
              </div>
            </div>
          </div>

          <form onSubmit={handleSaveUser}>
            <div className="row g-3">
              <div className="col-12 col-md-6">
                <DynamicField
                  field={{ name: 'firstName', label: 'First Name', controlType: 'Nvarchar', required: true }}
                  value={values.firstName}
                  onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                  alignmentType={2}
                  error={errors.firstName}
                />
              </div>
              <div className="col-12 col-md-6">
                <DynamicField
                  field={{ name: 'lastName', label: 'Last Name', controlType: 'Nvarchar', required: true }}
                  value={values.lastName}
                  onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                  alignmentType={2}
                  error={errors.lastName}
                />
              </div>

              <div className="col-12 col-md-6">
                <label className="uko-field-label">
                  Phone Number <span className="text-danger">*</span>
                </label>
                <div className="d-flex gap-2">
                  <select
                    className="form-select uko-select"
                    style={{ width: 96 }}
                    value={values.countryCode}
                    onChange={(e) => setValues((p) => ({ ...p, countryCode: e.target.value }))}
                  >
                    {COUNTRY_CODES.map((c) => (
                      <option key={c} value={c}>
                        {c}
                      </option>
                    ))}
                  </select>
                  <input
                    type="text"
                    className="form-control uko-input flex-grow-1"
                    placeholder="Enter Phone Number"
                    maxLength={15}
                    value={values.phoneNo}
                    onChange={(e) => setValues((p) => ({ ...p, phoneNo: e.target.value.replace(/\D/g, '').slice(0, 15) }))}
                  />
                </div>
                {errors.phoneNo && <div className="text-danger mt-1" style={{ fontSize: '0.78rem' }}>{errors.phoneNo}</div>}
              </div>

              <div className="col-12 col-md-6">
                <DynamicField
                  field={{ name: 'email', label: 'Email', controlType: 'Nvarchar', required: true }}
                  value={values.email}
                  onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                  alignmentType={2}
                  error={errors.email}
                />
              </div>

              <div className="col-12 col-md-6">
                <DynamicField
                  field={{
                    name: 'roleId',
                    label: 'Role',
                    controlType: 'DropDown',
                    required: true,
                    lookupEndpoint: '/roles',
                    lookupValueField: 'id',
                    lookupTextField: 'name'
                  }}
                  value={values.roleId}
                  onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                  alignmentType={2}
                  error={errors.roleId}
                />
              </div>

              <div className="col-12 col-md-6">
                <DynamicField
                  field={{ name: 'isActive', label: 'Active Status', controlType: 'Switches' }}
                  value={values.isActive}
                  onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                  alignmentType={2}
                />
              </div>

              {userId === 0 && (
                <div className="col-12 col-md-6">
                  <DynamicField
                    field={{ name: 'isAutoPassword', label: 'Auto-Generate Password', controlType: 'Switches' }}
                    value={values.isAutoPassword}
                    onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                    alignmentType={2}
                  />
                </div>
              )}

              <div className="col-12 col-md-6">
                <DynamicField
                  field={{ name: 'isFirstPasswordChange', label: 'Change Password at First Login', controlType: 'Switches' }}
                  value={values.isFirstPasswordChange}
                  onChange={(k, v) => setValues((p) => ({ ...p, [k]: v }))}
                  alignmentType={2}
                />
              </div>

              {userId === 0 && !values.isAutoPassword && (
                <div className="col-12 col-md-6">
                  <label className="uko-field-label">
                    Password <span className="text-danger">*</span>
                  </label>
                  <input
                    type="password"
                    autoComplete="new-password"
                    className="form-control uko-input"
                    placeholder="Enter initial password"
                    value={values.password}
                    onChange={(e) => setValues((p) => ({ ...p, password: e.target.value }))}
                  />
                  {errors.password && <div className="text-danger mt-1" style={{ fontSize: '0.78rem' }}>{errors.password}</div>}
                </div>
              )}
            </div>

            <div className="d-flex justify-content-end flex-wrap gap-2 mt-3 pt-3" style={{ borderTop: '1px solid var(--uko-border)' }}>
              <button type="button" className="uko-btn-outline" onClick={() => navigate('/AppUser/AppUserList')}>
                <XCircle size={15} /> Cancel
              </button>
              <button type="submit" className="uko-btn-primary" disabled={saving}>
                <Save size={15} /> {saving ? 'Saving...' : userId > 0 ? 'Update User' : 'Create User'}
              </button>
            </div>
          </form>

          {/* 2FA Configuration Panel when User Saved */}
          {userId > 0 && (
            <div className="uko-card p-3 p-md-4 mt-4" style={{ boxShadow: 'none', background: 'var(--uko-surface-alt)' }}>
              <div className="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
                <div className="d-flex align-items-center gap-2">
                  <Lock size={17} style={{ color: 'var(--uko-primary)' }} />
                  <h6 className="fw-bold mb-0">Two-Factor Authentication (2FA)</h6>
                </div>
                <span className={`uko-pill-badge ${tfaEnabled ? 'success' : 'muted'}`}>
                  {tfaEnabled ? (tfaHasTotp ? 'Enabled (OTP + Authenticator)' : 'Enabled (SMS OTP)') : 'Disabled'}
                </span>
              </div>

              {tfaEnabled ? (
                <div className="d-flex flex-wrap justify-content-between align-items-center gap-3">
                  <div className="d-flex align-items-center gap-2" style={{ color: 'var(--uko-success)', fontSize: '0.86rem', fontWeight: 500 }}>
                    <CheckCircle2 size={18} /> Account is protected with Two-Factor Authentication.
                  </div>
                  <button type="button" className="uko-btn-outline" style={{ color: 'var(--uko-danger)' }} disabled={tfaBusy} onClick={handleDisable2FA}>
                    <ShieldAlert size={14} /> Disable 2FA
                  </button>
                </div>
              ) : (
                <div>
                  <div className="d-flex flex-wrap gap-3 mb-3">
                    <label className="d-inline-flex align-items-center gap-2" style={{ cursor: 'pointer', fontSize: '0.86rem' }}>
                      <input type="radio" name="tfa_mode" checked={tfaMode === 'otp'} onChange={() => setTfaMode('otp')} />
                      <span>SMS / Email OTP Only</span>
                    </label>
                    <label className="d-inline-flex align-items-center gap-2" style={{ cursor: 'pointer', fontSize: '0.86rem' }}>
                      <input type="radio" name="tfa_mode" checked={tfaMode === 'both'} onChange={() => setTfaMode('both')} />
                      <span>SMS OTP + Authenticator App (TOTP QR)</span>
                    </label>
                  </div>
                  <button type="button" className="uko-btn-primary" disabled={tfaBusy} onClick={handleStart2FASetup}>
                    <KeyRound size={15} /> {tfaBusy ? 'Preparing...' : 'Configure & Enable 2FA'}
                  </button>

                  {tfaSetupOpen && (
                    <div className="uko-card p-3 mt-3">
                      <div className="row g-3">
                        <div className="col-12 col-md-6">
                          <label className="uko-field-label">1. Enter 6-digit SMS Verification Code</label>
                          <div className="d-flex gap-2">
                            <input
                              type="text"
                              className="form-control uko-input"
                              maxLength={6}
                              placeholder="SMS OTP"
                              value={tfaSmsOtp}
                              onChange={(e) => setTfaSmsOtp(e.target.value)}
                            />
                            <button
                              type="button"
                              className="uko-btn-outline flex-shrink-0"
                              onClick={() =>
                                http.post('/auth/resend-setup-otp', { userId, channel: 'sms' }).then(() => showToast('OTP resent.', 'info'))
                              }
                            >
                              Resend
                            </button>
                          </div>
                        </div>

                        {tfaMode === 'both' && (
                          <div className="col-12 col-md-6">
                            <label className="uko-field-label">2. Scan QR &amp; Enter Authenticator Code</label>
                            {tfaQr && (
                              <div className="mb-2 d-flex align-items-center gap-3 flex-wrap">
                                <TotpQrCanvas value={tfaQr} />
                                {tfaSecret && (
                                  <div>
                                    <div style={{ fontSize: '0.73rem', color: 'var(--uko-text-muted)' }}>Manual Key</div>
                                    <div className="d-inline-flex align-items-center gap-1 fw-semibold" style={{ fontSize: '0.82rem' }}>
                                      <code>{tfaSecret}</code>
                                      <button
                                        type="button"
                                        className="border-0 bg-transparent p-1"
                                        onClick={() => {
                                          navigator.clipboard?.writeText(tfaSecret);
                                          showToast('Secret copied.', 'info');
                                        }}
                                      >
                                        <Copy size={13} />
                                      </button>
                                    </div>
                                  </div>
                                )}
                              </div>
                            )}
                            <input
                              type="text"
                              className="form-control uko-input"
                              maxLength={6}
                              placeholder="6-digit Authenticator Code"
                              value={tfaTotpToken}
                              onChange={(e) => setTfaTotpToken(e.target.value)}
                            />
                          </div>
                        )}
                      </div>

                      <div className="d-flex justify-content-end gap-2 mt-3">
                        <button type="button" className="uko-btn-outline" onClick={() => setTfaSetupOpen(false)}>Cancel</button>
                        <button type="button" className="uko-btn-primary" disabled={tfaBusy} onClick={handleVerify2FASetup}>
                          Verify &amp; Activate 2FA
                        </button>
                      </div>
                    </div>
                  )}
                </div>
              )}
            </div>
          )}
        </div>
      )}

      {/* Tab 2: User Scope (Row-Level Security per Entity) */}
      {activeTab === 'scope' && userId > 0 && (
        <div>
          <div className="mb-3">
            <DynamicField
              field={{
                name: 'scopeEntities',
                label: 'Scoped Entities',
                controlType: 'MultiSelect',
                options: scopeTables.map((t) => ({
                  value: Number(t.id ?? t.ID),
                  label: String(t.name ?? t.Name ?? t.tableName ?? '')
                }))
              }}
              value={selectedTableIds}
              onChange={(_, vals) => setSelectedTableIds(Array.isArray(vals) ? vals.map(Number) : [])}
              alignmentType={2}
            />
          </div>

          <div className="row g-3">
            {selectedTableIds.map((tid) => {
              const tbl = scopeTables.find((t) => Number(t.id ?? t.ID) === tid);
              return (
                <div key={tid} className="col-12 col-md-6">
                  <div className="uko-card p-3" style={{ boxShadow: 'none' }}>
                    <DynamicField
                      field={{
                        name: `scope_tbl_${tid}`,
                        label: `${tbl?.name || `Entity #${tid}`} Records`,
                        controlType: 'MultiSelect',
                        options: tableDataMap[tid] || []
                      }}
                      value={scopeSelections[tid] || []}
                      onChange={(_, vals) =>
                        setScopeSelections((prev) => ({
                          ...prev,
                          [tid]: Array.isArray(vals) ? vals.map(Number) : []
                        }))
                      }
                      alignmentType={2}
                    />
                  </div>
                </div>
              );
            })}
          </div>

          <div className="d-flex justify-content-end gap-2 mt-4 pt-3" style={{ borderTop: '1px solid var(--uko-border)' }}>
            <button type="button" className="uko-btn-outline" onClick={() => setActiveTab('summary')}>Back</button>
            <button type="button" className="uko-btn-primary" disabled={savingScope} onClick={handleSaveScope}>
              <Save size={15} /> {savingScope ? 'Saving Scope...' : 'Save Scope'}
            </button>
          </div>
        </div>
      )}
    </div>
  );
};
