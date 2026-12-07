import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { http } from '../../api/httpClient';
import { useAuth } from '../../contexts/AuthContext';
import { useToast } from '../../contexts/ToastContext';

export const ChangePasswordPage: React.FC = () => {
  const { user } = useAuth();
  const { showToast } = useToast();
  const navigate = useNavigate();

  const [currentPassword, setCurrentPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [saving, setSaving] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (newPassword !== confirmPassword) {
      showToast('New password and confirmation do not match.', 'error');
      return;
    }
    setSaving(true);
    try {
      await http.post('/auth/change-password', {
        userId: user?.id || 0,
        oldPassword: currentPassword,
        newPassword
      });
      showToast('Password changed successfully.', 'success');
      navigate('/Notification/NotificationDisplay');
    } catch (e: any) {
      showToast(e?.message || 'Failed to change password.', 'error');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="uko-card p-4" style={{ maxWidth: 480 }}>
      <h5 className="fw-bold mb-3">Change Password</h5>
      <form onSubmit={handleSubmit}>
        <div className="mb-3">
          <label className="uko-field-label">Current Password</label>
          <input type="password" className="form-control uko-input" value={currentPassword} onChange={(e) => setCurrentPassword(e.target.value)} required />
        </div>
        <div className="mb-3">
          <label className="uko-field-label">New Password</label>
          <input type="password" className="form-control uko-input" value={newPassword} onChange={(e) => setNewPassword(e.target.value)} required />
        </div>
        <div className="mb-3">
          <label className="uko-field-label">Confirm Password</label>
          <input type="password" className="form-control uko-input" value={confirmPassword} onChange={(e) => setConfirmPassword(e.target.value)} required />
        </div>
        <div className="d-flex gap-2 justify-content-end pt-2">
          <button type="button" className="uko-btn-outline" onClick={() => navigate(-1)}>
            Cancel
          </button>
          <button type="submit" className="uko-btn-primary" disabled={saving}>
            {saving ? 'Saving...' : 'Update Password'}
          </button>
        </div>
      </form>
    </div>
  );
};
