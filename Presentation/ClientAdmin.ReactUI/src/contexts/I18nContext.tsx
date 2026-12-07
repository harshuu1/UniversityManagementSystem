import React, { createContext, useCallback, useContext, useEffect, useState } from 'react';
import { http } from '../api/httpClient';
import { getAppConfig } from '../config/appConfig';
import { useAuth } from './AuthContext';

interface I18nContextValue {
  languageId: number;
  setLanguageId: (id: number) => void;
  t: (key: string, fallback?: string) => string;
}

const I18nContext = createContext<I18nContextValue>({
  languageId: 1,
  setLanguageId: () => {},
  t: (k, fb) => fb ?? k
});

export const I18nProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { isAuthenticated } = useAuth();
  const [languageId, setLanguageIdState] = useState<number>(() => Number(localStorage.getItem('selectedLanguageId') || 1));
  const [dict, setDict] = useState<Record<string, string>>({});

  useEffect(() => {
    if (!isAuthenticated || !getAppConfig().isMultilingual) return;
    http
      .get<any>(`/resourceString/resource-strings?languageId=${languageId}`)
      .then((res) => {
        const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : [];
        const map: Record<string, string> = {};
        list.forEach((item: any) => {
          const k = item.resourceKey || item.key || item.name;
          const v = item.resourceValue || item.value || item.translatedValue;
          if (k && v) map[String(k).toLowerCase()] = String(v);
        });
        setDict(map);
      })
      .catch(() => {});
  }, [isAuthenticated, languageId]);

  const setLanguageId = useCallback((id: number) => {
    localStorage.setItem('selectedLanguageId', String(id));
    setLanguageIdState(id);
  }, []);

  const t = useCallback(
    (key: string, fallback?: string) => {
      if (!key) return fallback ?? '';
      return dict[key.toLowerCase()] || fallback || key;
    },
    [dict]
  );

  return <I18nContext.Provider value={{ languageId, setLanguageId, t }}>{children}</I18nContext.Provider>;
};

export const useI18n = () => useContext(I18nContext);
