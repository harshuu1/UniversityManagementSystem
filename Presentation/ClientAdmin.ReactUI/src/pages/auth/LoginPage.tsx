import React, { useState } from 'react';
import { Eye, EyeOff, Lock, Mail } from 'lucide-react';
import { http } from '../../api/httpClient';
import { getAppConfig } from '../../config/appConfig';
import { useAuth } from '../../contexts/AuthContext';
import { useToast } from '../../contexts/ToastContext';

export const LoginPage: React.FC = () => {
  const cfg = getAppConfig();
  const { loginSuccess } = useAuth();
  const { showToast } = useToast();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [rememberMe, setRememberMe] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [errorMsg, setErrorMsg] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const [otpModalOpen, setOtpModalOpen] = useState(false);
  const [otpUserId, setOtpUserId] = useState<number>(0);
  const [otpCode, setOtpCode] = useState('');

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setErrorMsg('');
    if (!email.trim() || !password) {
      setErrorMsg('Email and password are required.');
      return;
    }
    setSubmitting(true);
    try {
      const res = await http.post<any>(
        '/auth/login',
        { email: email.trim(), password, rememberMe },
        { requiresAuth: false }
      );
      if (res?.twoFactorRequired) {
        setOtpUserId(res.userId);
        setOtpModalOpen(true);
        return;
      }
      await completeLogin(res);
    } catch (err: any) {
      setErrorMsg(err?.message || 'Invalid email or password.');
    } finally {
      setSubmitting(false);
    }
  };

  const handleVerifyOtp = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!otpCode.trim()) return;
    setSubmitting(true);
    try {
      const res = await http.post<any>(
        '/auth/verify-otp',
        { userId: otpUserId, otp: otpCode.trim(), rememberMe },
        { requiresAuth: false }
      );
      await completeLogin(res);
    } catch (err: any) {
      showToast(err?.message || 'Invalid verification code.', 'error');
    } finally {
      setSubmitting(false);
    }
  };

  const completeLogin = async (result: any) => {
    await loginSuccess(result);
    if (result?.isPasswordExpired || result?.isFirstPasswordChange) {
      const reason = result.isPasswordExpired ? 'expired' : 'firstLogin';
      window.location.href = `/AppUser/ExpiredPassword?userId=${result.id}&reason=${reason}`;
      return;
    }
    window.location.href = '/Notification/NotificationDisplay';
  };

  const logoSrc =
    cfg.projectLogo && cfg.projectLogo !== 'default.png'
      ? `${cfg.apiBaseUrl}/Uploads/ProjectLogo/${cfg.projectLogo}`
      : '/Image/logo_basic.png';

  return (
    <div className="uko-login-shell">
      <div className="liquid-ambient-aura" aria-hidden="true">
        <div className="liquid-aura-orb liquid-aura-orb-1" />
        <div className="liquid-aura-orb liquid-aura-orb-2" />
        <div className="liquid-aura-orb liquid-aura-orb-3" />
      </div>

      <div className="uko-login-card">
        {/* Left: Login Form */}
        <div className="p-4 p-md-5 d-flex flex-column justify-content-center">
          <div className="mb-4">
            <img
              src={logoSrc}
              alt={cfg.projectName}
              style={{ height: 68, maxHeight: 74, maxWidth: 230, width: 'auto', objectFit: 'contain', borderRadius: 10 }}
              onError={(e) => {
                const img = e.target as HTMLImageElement;
                if (!img.dataset.t1 && cfg.projectLogo) {
                  img.dataset.t1 = '1';
                  img.src = `/Image/${cfg.projectLogo}`;
                } else if (!img.dataset.t2) {
                  img.dataset.t2 = '1';
                  img.src = '/Image/logo_basic.png';
                } else {
                  img.style.display = 'none';
                }
              }}
            />
          </div>

          <h3 className="fw-bold mb-1" style={{ color: 'var(--uko-text)', letterSpacing: '-0.02em' }}>
            Welcome back
          </h3>
          <p className="mb-4" style={{ color: 'var(--uko-text-secondary)', fontSize: '0.88rem' }}>
            Sign in to continue to {cfg.projectName}
          </p>

          <form onSubmit={handleSubmit}>
            <div className="mb-3">
              <label htmlFor="email" className="uko-field-label">
                Email Address
              </label>
              <div className="position-relative">
                <Mail
                  size={16}
                  style={{ position: 'absolute', left: 12, top: '50%', transform: 'translateY(-50%)', color: 'var(--uko-text-muted)' }}
                />
                <input
                  id="email"
                  type="email"
                  className="form-control uko-input ps-5"
                  placeholder="you@example.com"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  required
                />
              </div>
            </div>

            <div className="mb-3">
              <label htmlFor="password" className="uko-field-label">
                Password
              </label>
              <div className="position-relative">
                <Lock
                  size={16}
                  style={{ position: 'absolute', left: 12, top: '50%', transform: 'translateY(-50%)', color: 'var(--uko-text-muted)' }}
                />
                <input
                  id="password"
                  type={showPassword ? 'text' : 'password'}
                  className="form-control uko-input ps-5 pe-5"
                  placeholder="Enter your password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  required
                />
                <button
                  type="button"
                  onClick={() => setShowPassword((p) => !p)}
                  className="border-0 bg-transparent p-1"
                  style={{
                    position: 'absolute',
                    right: 10,
                    top: '50%',
                    transform: 'translateY(-50%)',
                    color: 'var(--uko-text-muted)',
                    cursor: 'pointer'
                  }}
                  aria-label="Toggle Password Visibility"
                >
                  {showPassword ? <Eye size={16} /> : <EyeOff size={16} />}
                </button>
              </div>
            </div>

            <div className="d-flex align-items-center justify-content-between mb-4">
              <label className="d-inline-flex align-items-center gap-2 m-0" htmlFor="rememberMe" style={{ cursor: 'pointer', fontSize: '0.84rem', color: 'var(--uko-text-secondary)' }}>
                <input
                  id="rememberMe"
                  type="checkbox"
                  className="form-check-input mt-0"
                  checked={rememberMe}
                  onChange={(e) => setRememberMe(e.target.checked)}
                />
                <span>Remember me</span>
              </label>
            </div>

            {errorMsg && (
              <div className="alert alert-danger py-2 px-3 mb-3" style={{ fontSize: '0.83rem', borderRadius: 10 }}>
                {errorMsg}
              </div>
            )}

            <button
              type="submit"
              className="uko-btn-primary w-100 justify-content-center py-2"
              style={{ height: 44, fontSize: '0.92rem' }}
              disabled={submitting}
            >
              {submitting ? 'Signing in...' : 'Sign In'}
            </button>
          </form>
        </div>

        {/* Right: Clean Illustration Panel (hidden <992px automatically via CSS) */}
        <div
          className="uko-login-illustration-side d-flex flex-column align-items-center justify-content-center p-5"
          style={{ background: 'var(--uko-surface-alt)', borderLeft: '1px solid var(--uko-border)' }}
        >
          <img
            src="/loginimage.png"
            alt="Workspace Illustration"
            style={{ width: '100%', maxWidth: 360, height: 'auto', objectFit: 'contain', marginBottom: 24 }}
            onError={(e) => {
              const img = e.target as HTMLImageElement;
              if (!img.dataset.t1) {
                img.dataset.t1 = '1';
                img.src = '/Image/loginimage.png';
              }
            }}
          />
          <div className="d-flex flex-wrap justify-content-center gap-2">
            <span className="uko-pill-badge primary">Enterprise Workspace</span>
            <span className="uko-pill-badge success">Real-time Sync</span>
            <span className="uko-pill-badge muted">Two-Factor Auth</span>
          </div>
        </div>
      </div>

      {/* Two-Factor OTP Modal */}
      {otpModalOpen && (
        <div
          style={{
            position: 'fixed',
            inset: 0,
            background: 'rgba(15, 23, 42, 0.55)',
            zIndex: 9999,
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            padding: 16
          }}
        >
          <form className="uko-card p-4" style={{ width: '100%', maxWidth: 380 }} onSubmit={handleVerifyOtp}>
            <h5 className="fw-bold mb-2">Two-Factor Authentication</h5>
            <p className="mb-3" style={{ fontSize: '0.84rem', color: 'var(--uko-text-secondary)' }}>
              Enter the 6-digit verification code sent to your device or authenticator app.
            </p>
            <input
              type="text"
              className="form-control uko-input mb-3"
              placeholder="Enter 6-digit OTP"
              value={otpCode}
              onChange={(e) => setOtpCode(e.target.value)}
              required
            />
            <div className="d-flex justify-content-end gap-2">
              <button type="button" className="uko-btn-outline" onClick={() => setOtpModalOpen(false)}>
                Cancel
              </button>
              <button type="submit" className="uko-btn-primary" disabled={submitting}>
                Verify OTP
              </button>
            </div>
          </form>
        </div>
      )}
    </div>
  );
};
