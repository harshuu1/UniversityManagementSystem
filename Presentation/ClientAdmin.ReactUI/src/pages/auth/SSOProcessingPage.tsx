import React, { useEffect } from 'react';
import { useSearchParams } from 'react-router-dom';
import { http } from '../../api/httpClient';
import { useAuth } from '../../contexts/AuthContext';

export const SSOProcessingPage: React.FC = () => {
  const [params] = useSearchParams();
  const { loginSuccess } = useAuth();

  useEffect(() => {
    const tokenKey = params.get('token') || params.get('code') || '';
    if (!tokenKey) {
      window.location.href = '/Account/Index';
      return;
    }
    http
      .post<any>('/saml/exchange-token', { token: tokenKey }, { requiresAuth: false })
      .then(async (res) => {
        await loginSuccess(res);
        window.location.href = '/Notification/NotificationDisplay';
      })
      .catch(() => {
        window.location.href = '/Account/Index';
      });
  }, [params, loginSuccess]);

  return (
    <div className="d-flex align-items-center justify-content-center" style={{ minHeight: '100vh' }}>
      <div className="card p-4 text-center">
        <h6>Completing Single Sign-On...</h6>
      </div>
    </div>
  );
};
