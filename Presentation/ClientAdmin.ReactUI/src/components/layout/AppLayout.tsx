import React, { useEffect, useMemo, useRef, useState } from 'react';
import { Link, Outlet, useLocation, useNavigate } from 'react-router-dom';
import {
  Bell,
  ChevronDown,
  ChevronRight,
  Folder,
  Home,
  KeyRound,
  LogOut,
  Menu,
  Moon,
  Palette,
  PanelLeftClose,
  PanelLeftOpen,
  Search,
  Sun,
  X
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { MenuItemNode, usePermissions } from '../../contexts/PermissionContext';
import { useTheme } from '../../contexts/ThemeContext';
import { getAppConfig } from '../../config/appConfig';

function normalizePath(p?: string) {
  if (!p) return '';
  return p.startsWith('/') ? p : `/${p}`;
}

function flattenMenus(nodes: MenuItemNode[], trail: string[] = []): Array<{ id: number; name: string; path: string; trail: string }> {
  const result: Array<{ id: number; name: string; path: string; trail: string }> = [];
  for (const n of nodes) {
    const p = normalizePath(n.formPath);
    if (p && p !== '#') {
      result.push({ id: n.id, name: n.name, path: p, trail: trail.join(' > ') });
    }
    if (n.items?.length) {
      result.push(...flattenMenus(n.items, [...trail, n.name]));
    }
  }
  return result;
}

export const AppLayout: React.FC = () => {
  const { user, logout } = useAuth();
  const { menus } = usePermissions();
  const { colorMode, toggleColorMode } = useTheme();
  const location = useLocation();
  const navigate = useNavigate();
  const cfg = getAppConfig();

  const [collapsed, setCollapsed] = useState(() => localStorage.getItem('sidebarState') === 'closed');
  const [mobileOpen, setMobileOpen] = useState(false);
  const [popoverOpen, setPopoverOpen] = useState(false);
  const [searchOpen, setSearchOpen] = useState(false);
  const [searchQuery, setSearchQuery] = useState('');
  const [manualOpenIds, setManualOpenIds] = useState<Record<number, boolean>>({});
  const popoverRef = useRef<HTMLDivElement | null>(null);

  const currentPathLower = location.pathname.toLowerCase();
  const isTopMenu = cfg.alignmentType === 2;

  useEffect(() => {
    setMobileOpen(false);
    setPopoverOpen(false);
  }, [location.pathname]);

  useEffect(() => {
    const onKeyDown = (e: KeyboardEvent) => {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
        e.preventDefault();
        setSearchOpen((p) => !p);
      } else if (e.key === 'Escape') {
        setSearchOpen(false);
        setPopoverOpen(false);
        setMobileOpen(false);
      }
    };
    window.addEventListener('keydown', onKeyDown);
    return () => window.removeEventListener('keydown', onKeyDown);
  }, []);

  useEffect(() => {
    const onDocClick = (e: MouseEvent) => {
      if (popoverRef.current && !popoverRef.current.contains(e.target as Node)) {
        setPopoverOpen(false);
      }
    };
    document.addEventListener('mousedown', onDocClick);
    return () => document.removeEventListener('mousedown', onDocClick);
  }, []);

  const isNodeActive = (node: MenuItemNode): boolean => {
    const np = normalizePath(node.formPath).toLowerCase();
    if (np) {
      const detailsMatch = currentPathLower.replace(/formdetails$/i, 'formlist').replace(/details$/i, 'list');
      if (currentPathLower === np || detailsMatch === np) return true;
    }
    return Boolean(node.items?.some((c) => isNodeActive(c)));
  };

  const toggleGroup = (id: number, currentlyOpen: boolean) => {
    setManualOpenIds((prev) => ({ ...prev, [id]: !currentlyOpen }));
  };

  const flatSearchItems = useMemo(() => flattenMenus(menus), [menus]);
  const filteredSearchItems = useMemo(() => {
    const q = searchQuery.trim().toLowerCase();
    if (!q) return flatSearchItems.slice(0, 10);
    return flatSearchItems.filter((item) => item.name.toLowerCase().includes(q) || item.trail.toLowerCase().includes(q)).slice(0, 12);
  }, [flatSearchItems, searchQuery]);

  const breadcrumbs = useMemo(() => {
    const crumbs: Array<{ text: string; href?: string }> = [{ text: 'Home', href: '/Notification/NotificationDisplay' }];
    const findChain = (nodes: MenuItemNode[], chain: MenuItemNode[]): MenuItemNode[] | null => {
      for (const n of nodes) {
        if (isNodeActive(n)) {
          if (n.items?.length) {
            const inner = findChain(n.items, [...chain, n]);
            if (inner) return inner;
          }
          return [...chain, n];
        }
      }
      return null;
    };
    const matched = findChain(menus, []);
    if (matched) {
      matched.forEach((m, idx) => {
        const path = normalizePath(m.formPath);
        crumbs.push({
          text: m.name,
          href: idx < matched.length - 1 || !path ? undefined : path
        });
      });
      if (/details/i.test(currentPathLower)) {
        crumbs.push({ text: 'Details' });
      }
    } else {
      const segs = location.pathname.split('/').filter(Boolean);
      segs.forEach((s, idx) => {
        crumbs.push({
          text: s,
          href: idx === segs.length - 1 ? location.pathname : undefined
        });
      });
    }
    return crumbs;
  }, [menus, location.pathname, currentPathLower]);

  const logoSrc =
    cfg.projectLogo && cfg.projectLogo !== 'default.png'
      ? `${cfg.apiBaseUrl}/Uploads/ProjectLogo/${cfg.projectLogo}`
      : '/Image/logo_basic.png';

  const fullName = user ? `${user.firstName} ${user.lastName}`.trim() || user.email : 'User';

  const renderLogoImg = (className = 'uko-brand-logo', style?: React.CSSProperties) => (
    <img
      src={logoSrc}
      alt={cfg.projectName}
      className={className}
      style={style}
      onError={(e) => {
        const img = e.target as HTMLImageElement;
        if (!img.dataset.t1 && cfg.projectLogo) {
          img.dataset.t1 = '1';
          img.src = `/Image/${cfg.projectLogo}`;
        } else {
          img.style.display = 'none';
        }
      }}
    />
  );

  const renderNodeIcon = (node: MenuItemNode, hasChildren: boolean) => {
    const rawIcon = (node.iconPath || node.menuIcon || '').trim();
    const looksLikeImage = /\.(png|jpe?g|svg|webp|gif|ico)(\?.*)?$/i.test(rawIcon);
    if (looksLikeImage) {
      const src = rawIcon.startsWith('http') || rawIcon.startsWith('/') ? rawIcon : `/Icon/${rawIcon}`;
      return (
        <img
          src={src}
          alt=""
          style={{ width: 17, height: 17, flexShrink: 0, objectFit: 'contain' }}
          onError={(e) => ((e.target as HTMLImageElement).style.display = 'none')}
        />
      );
    }
    if (/\bfa-[a-z0-9-]+/i.test(rawIcon)) {
      const faClass = /\bfa-(solid|regular|brands|light|thin|duotone)\b|\bfas\b|\bfar\b|\bfab\b/i.test(rawIcon)
        ? rawIcon
        : `fa-solid ${rawIcon}`;
      return (
        <i
          className={faClass}
          aria-hidden="true"
          style={{ width: 17, textAlign: 'center', fontSize: 14, flexShrink: 0, opacity: 0.9 }}
        />
      );
    }
    if (hasChildren) {
      return <Folder size={16} style={{ flexShrink: 0, opacity: 0.85 }} />;
    }
    return <span className="uko-nav-dot" />;
  };

  const renderMenuNodes = (nodes: MenuItemNode[]) =>
    nodes.map((node) => {
      const hasChildren = Boolean(node.items && node.items.length > 0);
      const active = isNodeActive(node);
      const open = manualOpenIds[node.id] !== undefined ? manualOpenIds[node.id] : active;
      const targetUrl = normalizePath(node.formPath);
      const labelText = node.name || 'Menu Item';

      if (hasChildren) {
        return (
          <li key={node.id} style={{ listStyle: 'none' }}>
            <button
              type="button"
              onClick={() => {
                if (collapsed && !mobileOpen) {
                  setCollapsed(false);
                  localStorage.setItem('sidebarState', 'open');
                }
                toggleGroup(node.id, open);
              }}
              className={`uko-nav-btn ${active ? 'active' : ''}`}
              title={collapsed ? labelText : undefined}
            >
              <span className="d-flex align-items-center gap-2" style={{ minWidth: 0, flex: 1 }}>
                {renderNodeIcon(node, true)}
                {(!collapsed || mobileOpen) && (
                  <span style={{ whiteSpace: 'normal', wordBreak: 'break-word', lineHeight: 1.35 }}>
                    {labelText}
                  </span>
                )}
              </span>
              {(!collapsed || mobileOpen) &&
                (open ? <ChevronDown size={15} style={{ flexShrink: 0 }} /> : <ChevronRight size={15} style={{ flexShrink: 0 }} />)}
            </button>
            {open && (!collapsed || mobileOpen) && (
              <ul className="uko-nav-sublist">{renderMenuNodes(node.items!)}</ul>
            )}
          </li>
        );
      }

      return (
        <li key={node.id} style={{ listStyle: 'none' }}>
          <Link
            to={targetUrl || '#'}
            className={`uko-nav-link ${active ? 'active' : ''}`}
            title={collapsed ? labelText : undefined}
            onClick={() => setMobileOpen(false)}
          >
            <span className="d-flex align-items-center gap-2" style={{ minWidth: 0, flex: 1 }}>
              {renderNodeIcon(node, false)}
              {(!collapsed || mobileOpen) && (
                <span style={{ whiteSpace: 'normal', wordBreak: 'break-word', lineHeight: 1.35 }}>
                  {labelText}
                </span>
              )}
            </span>
          </Link>
        </li>
      );
    });

  return (
    <div className="uko-shell">
      <div className="liquid-ambient-aura" aria-hidden="true">
        <div className="liquid-aura-orb liquid-aura-orb-1" />
        <div className="liquid-aura-orb liquid-aura-orb-2" />
        <div className="liquid-aura-orb liquid-aura-orb-3" />
      </div>

      {/* Mobile Sidebar Backdrop */}
      {mobileOpen && <div className="uko-backdrop d-lg-none" onClick={() => setMobileOpen(false)} aria-hidden="true" />}

      {/* Sidebar: Always visible on desktop unless TopMenu; always available as slide drawer on <992px */}
      <aside
        className={`uko-sidebar ${collapsed && !mobileOpen ? 'collapsed' : ''} ${mobileOpen ? 'mobile-open' : ''} ${
          isTopMenu ? 'd-lg-none' : ''
        }`}
      >
        <div className="uko-sidebar-header">
          <Link to="/Notification/NotificationDisplay" className="d-flex align-items-center gap-2 text-decoration-none" style={{ minWidth: 0 }}>
            {renderLogoImg()}
          </Link>

          {/* Desktop collapse toggle */}
          <button
            type="button"
            className="uko-collapse-btn d-none d-lg-inline-flex"
            onClick={() => {
              const next = !collapsed;
              setCollapsed(next);
              localStorage.setItem('sidebarState', next ? 'closed' : 'open');
            }}
            title={collapsed ? 'Expand Sidebar' : 'Collapse Sidebar'}
            aria-label="Toggle Sidebar"
          >
            {collapsed ? <PanelLeftOpen size={15} /> : <PanelLeftClose size={15} />}
          </button>

          {/* Mobile close drawer button */}
          <button
            type="button"
            className="uko-collapse-btn d-lg-none"
            onClick={() => setMobileOpen(false)}
            aria-label="Close Menu"
          >
            <X size={16} />
          </button>
        </div>

        <nav className="uko-sidebar-nav" aria-label="Primary Navigation">
          {(!collapsed || mobileOpen) && <div className="uko-nav-section-label">Navigation</div>}
          <ul className="m-0 p-0" style={{ listStyle: 'none' }}>
            <li style={{ listStyle: 'none' }}>
              <Link
                to="/Notification/NotificationDisplay"
                className={`uko-nav-link ${currentPathLower === '/notification/notificationdisplay' ? 'active' : ''}`}
                title={collapsed ? 'Dashboard' : undefined}
                onClick={() => setMobileOpen(false)}
              >
                <span className="d-flex align-items-center gap-2">
                  <Home size={16} style={{ flexShrink: 0 }} />
                  {(!collapsed || mobileOpen) && <span>Dashboard</span>}
                </span>
              </Link>
            </li>
            {renderMenuNodes(menus)}
          </ul>
        </nav>
      </aside>

      {/* Main Content Shell */}
      <div className={`uko-main-wrap ${isTopMenu ? 'top-menu-mode' : collapsed ? 'sidebar-collapsed' : ''}`}>
        {/* Sticky Topbar */}
        <header className="uko-topbar">
          <div className="d-flex align-items-center gap-2 gap-md-3" style={{ minWidth: 0 }}>
            <button
              type="button"
              className="uko-icon-btn d-lg-none"
              onClick={() => setMobileOpen(true)}
              aria-label="Open Navigation"
            >
              <Menu size={18} />
            </button>

            {isTopMenu && (
              <Link to="/Notification/NotificationDisplay" className="d-flex align-items-center text-decoration-none me-2">
                {renderLogoImg('uko-brand-logo', { height: 38 })}
              </Link>
            )}

            <button
              type="button"
              onClick={() => setSearchOpen(true)}
              className="uko-btn-outline d-flex align-items-center gap-2"
              style={{
                borderRadius: 999,
                padding: '7px 14px',
                minWidth: 0,
                background: 'var(--uko-surface-alt)'
              }}
              aria-label="Quick Search Modules"
            >
              <Search size={15} />
              <span className="d-none d-sm-inline" style={{ fontWeight: 500, fontSize: '0.83rem' }}>
                Quick search...
              </span>
              <span
                className="d-none d-md-inline"
                style={{
                  fontSize: '0.7rem',
                  padding: '1px 6px',
                  borderRadius: 6,
                  border: '1px solid var(--uko-border)',
                  background: 'var(--uko-surface)',
                  marginLeft: 8
                }}
              >
                Ctrl+K
              </span>
            </button>
          </div>

          <div className="d-flex align-items-center gap-2 position-relative" ref={popoverRef}>
            <button
              type="button"
              className="uko-icon-btn"
              onClick={toggleColorMode}
              title={colorMode === 'dark' ? 'Switch to Light Mode' : 'Switch to Dark Mode'}
              aria-label="Toggle Light or Dark Mode"
            >
              {colorMode === 'dark' ? <Sun size={17} /> : <Moon size={17} />}
            </button>

            <button
              type="button"
              className="uko-icon-btn d-none d-sm-inline-flex"
              onClick={() => navigate('/Notification/NotificationDisplay')}
              title="Notifications & Dashboard"
              aria-label="Notifications"
            >
              <Bell size={17} />
            </button>

            <button
              type="button"
              className="uko-icon-btn d-none d-sm-inline-flex"
              onClick={() => navigate('/Home/UISettings')}
              title="Appearance & UI Settings"
              aria-label="UI Settings"
            >
              <Palette size={17} />
            </button>

            <button
              type="button"
              className="uko-avatar-pill"
              onClick={() => setPopoverOpen((p) => !p)}
              aria-label="User Account Menu"
            >
              <span className="uko-avatar-circle">{fullName.charAt(0).toUpperCase()}</span>
              <span className="uko-avatar-name">{fullName}</span>
              <ChevronDown size={14} style={{ opacity: 0.6 }} />
            </button>

            {popoverOpen && (
              <div
                className="uko-card p-2"
                style={{
                  position: 'absolute',
                  top: 48,
                  right: 0,
                  width: 230,
                  zIndex: 1100,
                  boxShadow: 'var(--uko-shadow-lg)'
                }}
              >
                <div className="px-2 py-2 mb-1" style={{ borderBottom: '1px solid var(--uko-border)' }}>
                  <div style={{ fontWeight: 700, fontSize: '0.86rem' }}>{fullName}</div>
                  {user?.email && (
                    <div style={{ fontSize: '0.75rem', color: 'var(--uko-text-secondary)', wordBreak: 'break-all' }}>
                      {user.email}
                    </div>
                  )}
                </div>
                <button
                  type="button"
                  className="uko-nav-btn"
                  onClick={() => {
                    setPopoverOpen(false);
                    navigate('/Home/UISettings');
                  }}
                >
                  <span className="d-flex align-items-center gap-2">
                    <Palette size={15} /> UI Settings
                  </span>
                </button>
                <button
                  type="button"
                  className="uko-nav-btn"
                  onClick={() => {
                    setPopoverOpen(false);
                    navigate('/AppUser/ChangePassword');
                  }}
                >
                  <span className="d-flex align-items-center gap-2">
                    <KeyRound size={15} /> Change Password
                  </span>
                </button>
                <button
                  type="button"
                  className="uko-nav-btn"
                  style={{ color: 'var(--uko-danger)' }}
                  onClick={logout}
                >
                  <span className="d-flex align-items-center gap-2">
                    <LogOut size={15} /> Sign Out
                  </span>
                </button>
              </div>
            )}
          </div>
        </header>

        {/* Horizontal Top Menu Bar if alignmentType === 2 (Desktop only) */}
        {isTopMenu && menus.length > 0 && (
          <div
            className="d-none d-lg-block px-4 py-2"
            style={{ background: 'var(--uko-surface)', borderBottom: '1px solid var(--uko-border)' }}
          >
            <ul className="nav gap-2 m-0">
              {menus.map((top) => (
                <li key={top.id} className="nav-item dropdown">
                  {top.items?.length ? (
                    <div className="btn-group">
                      <button
                        type="button"
                        className="uko-nav-link dropdown-toggle"
                        data-bs-toggle="dropdown"
                      >
                        {top.name}
                      </button>
                      <ul className="dropdown-menu shadow-sm border" style={{ borderRadius: 12 }}>
                        {top.items.map((child) => (
                          <li key={child.id}>
                            <Link className="dropdown-item py-2" to={normalizePath(child.formPath)}>
                              {child.name}
                            </Link>
                          </li>
                        ))}
                      </ul>
                    </div>
                  ) : (
                    <Link className="uko-nav-link" to={normalizePath(top.formPath)}>
                      {top.name}
                    </Link>
                  )}
                </li>
              ))}
            </ul>
          </div>
        )}

        {/* Main Workspace Body */}
        <main className="uko-content flex-grow-1">
          {/* Frosted Glass Uko Breadcrumb Pill */}
          <div className="mb-3">
            <nav aria-label="Breadcrumb" className="uko-breadcrumb">
              {breadcrumbs.map((b, idx) => {
                const isLast = idx === breadcrumbs.length - 1;
                return (
                  <React.Fragment key={idx}>
                    {idx > 0 && <ChevronRight size={13} style={{ color: 'var(--uko-text-muted)', flexShrink: 0 }} />}
                    {b.href && !isLast ? (
                      <Link to={b.href}>
                        {idx === 0 && <Home size={13} />}
                        <span>{b.text}</span>
                      </Link>
                    ) : (
                      <span className={isLast ? 'uko-breadcrumb-current' : ''} style={!isLast ? { color: 'var(--uko-text-secondary)' } : undefined}>
                        {idx === 0 && <Home size={13} className="me-1" />}
                        {b.text}
                      </span>
                    )}
                  </React.Fragment>
                );
              })}
            </nav>
          </div>

          <Outlet />
        </main>
      </div>

      {/* Quick Search Palette Modal */}
      {searchOpen && (
        <div
          className="modal fade show d-block"
          style={{ background: 'rgba(15, 23, 42, 0.45)', zIndex: 1150 }}
          onClick={() => setSearchOpen(false)}
        >
          <div className="modal-dialog modal-dialog-centered" onClick={(e) => e.stopPropagation()}>
            <div className="modal-content uko-card p-3" style={{ borderRadius: 16 }}>
              <div className="d-flex align-items-center gap-2 pb-2 mb-2" style={{ borderBottom: '1px solid var(--uko-border)' }}>
                <Search size={17} style={{ color: 'var(--uko-primary)' }} />
                <input
                  type="text"
                  autoFocus
                  className="form-control border-0 shadow-none p-1"
                  placeholder="Jump to page or module..."
                  value={searchQuery}
                  onChange={(e) => setSearchQuery(e.target.value)}
                />
                <button type="button" className="btn-close" onClick={() => setSearchOpen(false)} />
              </div>
              <div style={{ maxHeight: 320, overflowY: 'auto' }}>
                {filteredSearchItems.length === 0 ? (
                  <div className="text-center py-4" style={{ color: 'var(--uko-text-muted)' }}>
                    No matching modules found
                  </div>
                ) : (
                  filteredSearchItems.map((item) => (
                    <button
                      key={`${item.id}-${item.path}`}
                      type="button"
                      className="uko-nav-btn mb-1"
                      onClick={() => {
                        setSearchOpen(false);
                        setSearchQuery('');
                        navigate(item.path);
                      }}
                    >
                      <div>
                        <div style={{ fontWeight: 600, color: 'var(--uko-text)' }}>{item.name}</div>
                        {item.trail && <div style={{ fontSize: '0.73rem', color: 'var(--uko-text-muted)' }}>{item.trail}</div>}
                      </div>
                      <ChevronRight size={14} />
                    </button>
                  ))
                )}
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
