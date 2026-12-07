import React, { createContext, useCallback, useContext, useEffect, useState } from 'react';
import { http } from '../api/httpClient';
import { useTheme } from './ThemeContext';

export interface AuthUser {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNo?: string;
  roleId?: number;
  roleName?: string;
  isPasswordExpired?: boolean;
  isFirstPasswordChange?: boolean;
}

interface AuthContextValue {
  user: AuthUser | null;
  isAuthenticated: boolean;
  loading: boolean;
  loginSuccess: (result: any) => Promise<void>;
  logout: () => Promise<void>;
}

const AuthContext = createContext<AuthContextValue>({
  user: null,
  isAuthenticated: false,
  loading: true,
  loginSuccess: async () => {},
  logout: async () => {}
});

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { syncFromServer } = useTheme();
  const [user, setUser] = useState<AuthUser | null>(() => {
    try {
      const raw = localStorage.getItem('authUser');
      return raw ? JSON.parse(raw) : null;
    } catch {
      return null;
    }
  });
  const [loading, setLoading] = useState(true);

  const clearSessionLocal = useCallback(() => {
    localStorage.clear();
    sessionStorage.clear();
    setUser(null);
  }, []);

  const logout = useCallback(async () => {
    try {
      await http.post('/auth/logout', {});
    } catch {
      // ignore logout error
    }
    clearSessionLocal();
    window.location.href = '/Account/Index';
  }, [clearSessionLocal]);

  const loginSuccess = useCallback(
    async (result: any) => {
      const u: AuthUser = {
        id: result.id ?? result.userId ?? 0,
        firstName: result.firstName || '',
        lastName: result.lastName || '',
        email: result.email || '',
        phoneNo: result.phoneNo,
        roleId: result.roleId,
        roleName: result.roleName,
        isPasswordExpired: result.isPasswordExpired,
        isFirstPasswordChange: result.isFirstPasswordChange
      };
      localStorage.setItem('authUser', JSON.stringify(u));
      if (result.token) localStorage.setItem('jwtToken', result.token);
      setUser(u);
      await syncFromServer();
    },
    [syncFromServer]
  );

  useEffect(() => {
    const onUnauthorized = () => {
      clearSessionLocal();
      if (!window.location.pathname.toLowerCase().includes('/account/')) {
        window.location.href = '/Account/Index';
      }
    };
    window.addEventListener('auth:unauthorized', onUnauthorized);
    setLoading(false);
    return () => window.removeEventListener('auth:unauthorized', onUnauthorized);
  }, [clearSessionLocal]);

  return (
    <AuthContext.Provider
      value={{
        user,
        isAuthenticated: Boolean(localStorage.getItem('jwtToken') && user),
        loading,
        loginSuccess,
        logout
      }}
    >
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = () => useContext(AuthContext);
