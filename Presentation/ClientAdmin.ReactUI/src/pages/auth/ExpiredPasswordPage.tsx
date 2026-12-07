import React, { useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import { http } from '../../api/httpClient';
import { useToast } from '../../contexts/ToastContext';

export const ExpiredPasswordPage: React.FC = () => {
  const [params] = useSearchParams();
  const { showToast } = useToast();
  const [oldPassword, setOldPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [saving, setSaving] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (newPassword !== confirmPassword) {
      showToast('Passwords do not match.', 'error');
      return;
    }
    setSaving(true);
    try {
      await http.post('/auth/change-password', {
        userId: Number(params.get('userId') || 0),
        oldPassword,
        newPassword
      });
      showToast('Password updated. Please sign in again.', 'success');
      window.location.href = '/Account/Index';
    } catch (err: any) {
      showToast(err?.message || 'Could not update password.', 'error');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="uko-login-shell">
      <form className="uko-card p-4" style={{ width: '100%', maxWidth: 420 }} onSubmit={handleSubmit}>
        <h5 className="fw-bold mb-2">Update Password</h5>
        <p className="mb-3" style={{ fontSize: '0.85rem', color: 'var(--uko-text-secondary)' }}>
          {params.get('reason') === 'expired'
            ? 'Your password has expired. Please set a new password.'
            : 'Please set your new password before continuing.'}
        </p>
        <div className="mb-3">
          <label className="uko-field-label">Current Password</label>
          <input type="password" className="form-control uko-input" value={oldPassword} onChange={(e) => setOldPassword(e.target.value)} required />
        </div>
        <div className="mb-3">
          <label className="uko-field-label">New Password</label>
          <input type="password" className="form-control uko-input" value={newPassword} onChange={(e) => setNewPassword(e.target.value)} required />
        </div>
        <div className="mb-3">
          <label className="uko-field-label">Confirm Password</label>
          <input type="password" className="form-control uko-input" value={confirmPassword} onChange={(e) => setConfirmPassword(e.target.value)} required />
        </div>
        <button type="submit" className="uko-btn-primary w-100 justify-content-center" disabled={saving}>
          {saving ? 'Updating...' : 'Save Password'}
        </button>
      </form>
    </div>
  );
};
