import React, { createContext, useCallback, useContext, useEffect, useState } from 'react';
import { http } from '../api/httpClient';
import { useAuth } from './AuthContext';

export interface MenuItemNode {
  id: number;
  name: string;
  formPath?: string;
  menuIcon?: string;
  iconPath?: string;
  parentId?: number | null;
  formId?: number | null;
  tableId?: number | null;
  isCardView?: boolean;
  items?: MenuItemNode[];
}

export interface FormPermissionEntry {
  formId?: number;
  formPath?: string;
  canView?: boolean;
  canAdd?: boolean;
  canCreate?: boolean;
  canEdit?: boolean;
  canUpdate?: boolean;
  canDelete?: boolean;
  canExport?: boolean;
}

interface PermissionContextValue {
  menus: MenuItemNode[];
  permissions: FormPermissionEntry[];
  loadingMenus: boolean;
  refreshPermissions: () => Promise<void>;
  getPathPermissions: (path: string) => {
    canView: boolean;
    canAdd: boolean;
    canEdit: boolean;
    canDelete: boolean;
    canExport: boolean;
  };
}

const PermissionContext = createContext<PermissionContextValue>({
  menus: [],
  permissions: [],
  loadingMenus: false,
  refreshPermissions: async () => {},
  getPathPermissions: () => ({ canView: true, canAdd: true, canEdit: true, canDelete: true, canExport: true })
});

function normalizeMenuTree(nodes: any[]): MenuItemNode[] {
  if (!Array.isArray(nodes)) return [];
  return nodes.map((raw) => {
    const childList = raw.items ?? raw.Items ?? raw.subMenus ?? raw.SubMenus ?? [];
    return {
      id: Number(raw.id ?? raw.ID ?? 0),
      name: String(raw.name ?? raw.Name ?? raw.text ?? raw.Text ?? raw.menuName ?? raw.MenuName ?? raw.title ?? '').trim(),
      formPath: raw.formPath ?? raw.FormPath ?? '',
      menuIcon: raw.menuIcon ?? raw.MenuIcon ?? raw.icon ?? raw.Icon ?? '',
      iconPath: raw.iconPath ?? raw.IconPath ?? '',
      parentId: raw.parentId ?? raw.ParentId ?? raw.ParentID ?? null,
      formId: raw.formId ?? raw.FormId ?? null,
      tableId: raw.tableId ?? raw.TableId ?? null,
      isCardView: Boolean(raw.isCardView ?? raw.IsCardView ?? false),
      items: normalizeMenuTree(childList)
    };
  });
}

export const PermissionProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { isAuthenticated } = useAuth();
  const [menus, setMenus] = useState<MenuItemNode[]>([]);
  const [permissions, setPermissions] = useState<FormPermissionEntry[]>([]);
  const [loadingMenus, setLoadingMenus] = useState(false);

  const refreshPermissions = useCallback(async () => {
    if (!localStorage.getItem('jwtToken')) return;
    setLoadingMenus(true);
    try {
      const [menuRes, permRes] = await Promise.all([
        http.get<any>('/dynamic-menu').catch(() => []),
        http.get<any>('/dynamic-menu/permissions').catch(() => [])
      ]);
      const rawMenus = Array.isArray(menuRes) ? menuRes : Array.isArray(menuRes?.data) ? menuRes.data : [];
      const rawPerms = Array.isArray(permRes) ? permRes : Array.isArray(permRes?.data) ? permRes.data : [];
      setMenus(normalizeMenuTree(rawMenus));
      setPermissions(rawPerms);
    } finally {
      setLoadingMenus(false);
    }
  }, []);

  useEffect(() => {
    if (isAuthenticated) {
      refreshPermissions();
    }
  }, [isAuthenticated, refreshPermissions]);

  const getPathPermissions = useCallback(
    (path: string) => {
      if (!permissions.length) {
        return { canView: true, canAdd: true, canEdit: true, canDelete: true, canExport: true };
      }
      const norm = path.toLowerCase().replace(/^\/+/, '').replace(/details$|list$/i, '');
      const found = permissions.find((p) => {
        const fp = (p.formPath || '').toLowerCase().replace(/^\/+/, '').replace(/details$|list$/i, '');
        return fp && (fp === norm || norm.startsWith(fp) || fp.startsWith(norm));
      });
      if (!found) {
        return { canView: true, canAdd: true, canEdit: true, canDelete: true, canExport: true };
      }
      return {
        canView: found.canView ?? true,
        canAdd: found.canAdd ?? found.canCreate ?? true,
        canEdit: found.canEdit ?? found.canUpdate ?? true,
        canDelete: found.canDelete ?? true,
        canExport: found.canExport ?? true
      };
    },
    [permissions]
  );

  return (
    <PermissionContext.Provider value={{ menus, permissions, loadingMenus, refreshPermissions, getPathPermissions }}>
      {children}
    </PermissionContext.Provider>
  );
};

export const usePermissions = () => useContext(PermissionContext);
