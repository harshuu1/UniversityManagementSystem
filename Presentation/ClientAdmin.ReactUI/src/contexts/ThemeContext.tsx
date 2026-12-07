import React, { createContext, useCallback, useContext, useEffect, useState } from 'react';
import { http } from '../api/httpClient';

export interface ThemeCatalogItem {
  id: string;
  name: string;
  subtitle: string;
  file: string | null;
  swatches: string[];
}

export const LIQUID_THEME_CATALOG: ThemeCatalogItem[] = [
  { id: 'default', name: 'Uko SaaS Indigo', subtitle: 'Clean Enterprise UI', file: null, swatches: ['#6950e8', '#f4f5f8', '#111827'] },
  { id: 'liquid-event-pink-theme', name: 'Event Pink', subtitle: 'Plum & Rose Glow', file: '/css/themes/liquid-event-pink-theme.css?v=1.0', swatches: ['#d6336c', '#4a1d63', '#fdf0f5'] },
  { id: 'liquid-learn-theme', name: 'Learn Indigo', subtitle: 'Periwinkle & Sky', file: '/css/themes/liquid-learn-theme.css?v=1.0', swatches: ['#7b84e2', '#93d5f5', '#6fcfc8'] },
  { id: 'liquid-lime-theme', name: 'Lime Minimal', subtitle: 'Editorial Zen Lime', file: '/css/themes/liquid-lime-theme.css?v=1.0', swatches: ['#dcf45a', '#141414', '#f3f3f1'] },
  { id: 'liquid-neo-theme', name: 'Neo-Pop', subtitle: 'Lavender & Navy Ink', file: '/css/themes/liquid-neo-theme.css?v=1.0', swatches: ['#fbbf24', '#b7a6ff', '#1c1b4a'] },
  { id: 'liquid-oldsoul-theme', name: 'OldSoul', subtitle: 'Monochrome Stone', file: '/css/themes/liquid-oldsoul-theme.css?v=1.0', swatches: ['#141414', '#dedcd3', '#efeee7'] },
  { id: 'liquid-pupper-theme', name: 'Pupper', subtitle: 'Sunny Buttercup', file: '/css/themes/liquid-pupper-theme.css?v=1.0', swatches: ['#f6c915', '#eaf8f2', '#fffdf6'] },
  { id: 'liquid-sense-theme', name: 'Sense Frost', subtitle: 'Peach & Coral', file: '/css/themes/liquid-sense-theme.css?v=1.0', swatches: ['#f4713b', '#ffd9c7', '#d3c0f2'] }
];

export type ColorMode = 'light' | 'dark';

export interface UIPreferenceState {
  themeName: string;
  themeClarity: number;
  themePreset: string;
  themeFont: string;
  fontSize: string;
  borderRadius: string;
  textPrimary: string | null;
  textSecondary: string | null;
  sidebarText: string | null;
  accentColor: string | null;
  auraTheme: string;
  hasCustomOverrides: boolean;
}

export const DEFAULT_UI_PREFS: UIPreferenceState = {
  themeName: 'default',
  themeClarity: 80,
  themePreset: 'balanced',
  themeFont: 'Inter',
  fontSize: '14px',
  borderRadius: '16px',
  textPrimary: '#111827',
  textSecondary: '#6b7280',
  sidebarText: '#374151',
  accentColor: '#6950e8',
  auraTheme: 'ocean',
  hasCustomOverrides: false
};

const FONT_MAP: Record<string, string> = {
  Inter: "'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif",
  Geist: "'Geist', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif",
  'Plus Jakarta Sans': "'Plus Jakarta Sans', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif",
  'SF Pro': "-apple-system, BlinkMacSystemFont, 'SF Pro Display', 'SF Pro Text', sans-serif",
  Satoshi: "'Satoshi', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif",
  Poppins: "'Poppins', -apple-system, BlinkMacSystemFont, sans-serif",
  'DM Sans': "'DM Sans', -apple-system, BlinkMacSystemFont, sans-serif",
  Roboto: "'Roboto', -apple-system, BlinkMacSystemFont, sans-serif",
  Manrope: "'Manrope', -apple-system, BlinkMacSystemFont, sans-serif",
  'JetBrains Mono': "'JetBrains Mono', monospace"
};

const AURA_MAP: Record<string, string[]> = {
  ocean: ['#e0f2fe', '#dbeafe', '#f0f9ff'],
  lavender: ['#ede9fe', '#fae8ff', '#e0e7ff'],
  emerald: ['#d1fae5', '#ccfbf1', '#ecfdf5'],
  sunset: ['#ffedd5', '#fee2e2', '#fef3c7'],
  minimal: ['#f1f5f9', '#e2e8f0', '#f8fafc']
};

export function normalizeFontKey(raw?: string | null): string {
  const val = (raw || '').trim().toLowerCase();
  const lookup: Record<string, string> = {
    inter: 'Inter',
    geist: 'Geist',
    'plus jakarta sans': 'Plus Jakarta Sans',
    jakarta: 'Plus Jakarta Sans',
    'sf pro': 'SF Pro',
    sf: 'SF Pro',
    satoshi: 'Satoshi',
    poppins: 'Poppins',
    'dm sans': 'DM Sans',
    dmsans: 'DM Sans',
    roboto: 'Roboto',
    manrope: 'Manrope',
    'jetbrains mono': 'JetBrains Mono',
    jetbrains: 'JetBrains Mono'
  };
  return lookup[val] || 'Inter';
}

function hexToRgbTuple(hex: string): string {
  const clean = (hex || '').replace('#', '').trim();
  const full = clean.length === 3 ? clean.split('').map((c) => c + c).join('') : clean;
  if (!/^[0-9a-fA-F]{6}$/.test(full)) return '105, 80, 232';
  const r = parseInt(full.slice(0, 2), 16);
  const g = parseInt(full.slice(2, 4), 16);
  const b = parseInt(full.slice(4, 6), 16);
  return `${r}, ${g}, ${b}`;
}

function readLocalColorMode(): ColorMode {
  const raw = (localStorage.getItem('uko_color_mode') || 'light').trim().toLowerCase();
  return raw === 'dark' ? 'dark' : 'light';
}

function readLocalPrefs(): UIPreferenceState {
  const themeName = (localStorage.getItem('liquid_theme_name') || 'default').trim().toLowerCase();
  const clarity = Math.min(100, Math.max(20, parseInt(localStorage.getItem('liquid_glass_depth') || '80', 10) || 80));
  const preset = localStorage.getItem('liquid_glass_preset') || 'balanced';
  const font = normalizeFontKey(localStorage.getItem('liquid_app_font') || 'Inter');
  const fontSize = localStorage.getItem('liquid_font_size') || '14px';
  const borderRadius = localStorage.getItem('liquid_border_radius') || '16px';
  const auraTheme = localStorage.getItem('liquid_aura_theme') || 'ocean';
  const hasCustomOverrides = localStorage.getItem('liquid_custom_overrides') === '1';
  const storedAccent = localStorage.getItem('liquid_accent_color');
  const effectiveAccent =
    themeName === 'default' && (!storedAccent || (!hasCustomOverrides && storedAccent.toLowerCase() === '#007aff'))
      ? '#6950e8'
      : storedAccent || (themeName === 'default' ? '#6950e8' : null);

  return {
    themeName,
    themeClarity: clarity,
    themePreset: preset,
    themeFont: font,
    fontSize,
    borderRadius,
    textPrimary: localStorage.getItem('liquid_text_primary') || (themeName === 'default' ? '#111827' : null),
    textSecondary: localStorage.getItem('liquid_text_secondary') || (themeName === 'default' ? '#6b7280' : null),
    sidebarText: localStorage.getItem('liquid_sidebar_text') || (themeName === 'default' ? '#374151' : null),
    accentColor: effectiveAccent,
    auraTheme,
    hasCustomOverrides: themeName === 'default' ? hasCustomOverrides : hasCustomOverrides
  };
}

function applyPrefsToDom(prefs: UIPreferenceState, colorMode: ColorMode) {
  const root = document.documentElement;
  const themeName = (prefs.themeName || 'default').trim().toLowerCase();
  const entry = LIQUID_THEME_CATALOG.find((t) => t.id === themeName) || LIQUID_THEME_CATALOG[0];
  const isDark = colorMode === 'dark';

  root.setAttribute('data-color-mode', colorMode);

  const link = document.getElementById('activeThemeStylesheet') as HTMLLinkElement | null;
  if (link) {
    if (entry.file) {
      if (link.getAttribute('href') !== entry.file) link.setAttribute('href', entry.file);
      link.disabled = false;
    } else {
      link.disabled = true;
      link.removeAttribute('href');
    }
  }
  root.setAttribute('data-liquid-theme', themeName);

  const fontKey = normalizeFontKey(prefs.themeFont);
  const fontStack = FONT_MAP[fontKey] || FONT_MAP.Inter;
  root.style.setProperty('--liquid-app-font', fontStack);
  root.style.setProperty('--liquid-font-size', prefs.fontSize || '14px');
  root.style.setProperty('--uko-font', fontStack);
  root.style.setProperty('--uko-font-size', prefs.fontSize || '14px');

  const isDefault = themeName === 'default';
  const hasOverrides = prefs.hasCustomOverrides;

  // Determine Uko primary accent cleanly
  let resolvedPrimary = '#6950e8';
  if (isDefault) {
    const acc = (prefs.accentColor || '#6950e8').trim();
    resolvedPrimary = !hasOverrides && acc.toLowerCase() === '#007aff' ? '#6950e8' : acc;
  } else if (hasOverrides && prefs.accentColor) {
    resolvedPrimary = prefs.accentColor;
  } else if (entry.swatches && entry.swatches[0]) {
    resolvedPrimary = entry.swatches[0];
  }

  const rgb = hexToRgbTuple(resolvedPrimary);
  root.style.setProperty('--uko-primary', resolvedPrimary);
  root.style.setProperty('--uko-primary-hover', resolvedPrimary);
  root.style.setProperty('--uko-primary-soft', `rgba(${rgb}, 0.12)`);
  root.style.setProperty('--uko-primary-ring', `0 0 0 3px rgba(${rgb}, 0.18)`);
  root.style.setProperty('--uko-radius', prefs.borderRadius || '16px');
  root.style.setProperty('--liquid-card-radius', prefs.borderRadius || '16px');

  if (isDefault || (hasOverrides && (prefs.themePreset !== 'balanced' || prefs.themeClarity !== 80 || localStorage.getItem('liquid_custom_clarity') === '1'))) {
    const clarity = Math.min(99, Math.max(20, prefs.themeClarity || 80));
    const opacity = (clarity / 100).toFixed(2);
    const elevated = Math.min(0.99, clarity / 100 + 0.08).toFixed(2);
    const sidebar = Math.max(0.24, clarity / 100 - 0.08).toFixed(2);
    const blurPx = Math.round(28 - (clarity - 20) * (12 / 79));
    const aura = Math.max(0.22, 1.0 - (clarity / 100) * 0.65).toFixed(2);
    const borderAlpha = Math.min(0.85, (clarity / 100) * 0.55 + 0.28).toFixed(2);

    const glassRgb = isDark ? '30, 41, 59' : '255, 255, 255';
    const sidebarRgb = isDark ? '17, 24, 39' : '255, 255, 255';
    const borderCol = isDark ? `rgba(255, 255, 255, ${(Number(borderAlpha) * 0.16).toFixed(2)})` : `rgba(255, 255, 255, ${borderAlpha})`;

    root.style.setProperty('--liquid-glass-surface', `rgba(${glassRgb}, ${opacity})`);
    root.style.setProperty('--liquid-glass-surface-elevated', `rgba(${glassRgb}, ${elevated})`);
    root.style.setProperty('--liquid-sidebar-bg', `rgba(${sidebarRgb}, ${sidebar})`);
    root.style.setProperty('--liquid-card-bg', `rgba(${glassRgb}, ${opacity})`);
    root.style.setProperty('--liquid-glass-blur', `blur(${blurPx}px) saturate(190%)`);
    root.style.setProperty('--liquid-aura-opacity', isDark ? (Number(aura) * 0.55).toFixed(2) : aura);
    root.style.setProperty('--liquid-glass-border', borderCol);
  } else {
    [
      '--liquid-glass-surface',
      '--liquid-glass-surface-elevated',
      '--liquid-sidebar-bg',
      '--liquid-card-bg',
      '--liquid-glass-blur',
      '--liquid-aura-opacity',
      '--liquid-glass-border'
    ].forEach((p) => root.style.removeProperty(p));
  }

  // Sync text & sidebar color customizers cleanly with both Light & Dark mode
  if (!isDark) {
    if (isDefault || (hasOverrides && prefs.textPrimary)) {
      root.style.setProperty('--liquid-text-primary', prefs.textPrimary || '#111827');
      root.style.setProperty('--uko-text', prefs.textPrimary || '#111827');
    } else {
      root.style.removeProperty('--liquid-text-primary');
      root.style.removeProperty('--uko-text');
    }

    if (isDefault || (hasOverrides && prefs.textSecondary)) {
      root.style.setProperty('--liquid-text-secondary', prefs.textSecondary || '#6b7280');
      root.style.setProperty('--uko-text-secondary', prefs.textSecondary || '#6b7280');
    } else {
      root.style.removeProperty('--liquid-text-secondary');
      root.style.removeProperty('--uko-text-secondary');
    }

    if (isDefault || (hasOverrides && prefs.sidebarText)) {
      root.style.setProperty('--liquid-sidebar-text', prefs.sidebarText || '#374151');
      root.style.setProperty('--uko-sidebar-text', prefs.sidebarText || '#374151');
    } else {
      root.style.removeProperty('--liquid-sidebar-text');
      root.style.removeProperty('--uko-sidebar-text');
    }
  } else {
    root.style.setProperty('--liquid-text-primary', '#f9fafb');
    root.style.setProperty('--uko-text', '#f9fafb');
    root.style.setProperty('--liquid-text-secondary', '#cbd5e1');
    root.style.setProperty('--uko-text-secondary', '#cbd5e1');
    root.style.setProperty('--liquid-sidebar-text', '#e2e8f0');
    root.style.setProperty('--uko-sidebar-text', '#e2e8f0');
  }

  if (isDefault || (hasOverrides && prefs.accentColor)) {
    root.style.setProperty('--liquid-primary', resolvedPrimary);
    root.style.setProperty('--liquid-accent', resolvedPrimary);
  } else {
    root.style.removeProperty('--liquid-primary');
    root.style.removeProperty('--liquid-accent');
  }

  if (isDefault || (hasOverrides && (prefs.auraTheme !== 'ocean' || localStorage.getItem('liquid_custom_aura') === '1'))) {
    const cols = AURA_MAP[prefs.auraTheme] || AURA_MAP.ocean;
    root.style.setProperty('--liquid-aura-1', cols[0]);
    root.style.setProperty('--liquid-aura-2', cols[1]);
    root.style.setProperty('--liquid-aura-3', cols[2]);
  } else {
    ['--liquid-aura-1', '--liquid-aura-2', '--liquid-aura-3'].forEach((p) => root.style.removeProperty(p));
  }
}

function writeLocalPrefs(prefs: UIPreferenceState) {
  localStorage.setItem('liquid_theme_name', prefs.themeName);
  localStorage.setItem('liquid_glass_depth', String(prefs.themeClarity));
  localStorage.setItem('liquid_glass_preset', prefs.themePreset);
  localStorage.setItem('liquid_app_font', prefs.themeFont);
  localStorage.setItem('liquid_font_size', prefs.fontSize);
  localStorage.setItem('liquid_border_radius', prefs.borderRadius);
  localStorage.setItem('liquid_aura_theme', prefs.auraTheme);
  localStorage.setItem('liquid_custom_overrides', prefs.hasCustomOverrides ? '1' : '0');
  if (prefs.textPrimary) localStorage.setItem('liquid_text_primary', prefs.textPrimary);
  else localStorage.removeItem('liquid_text_primary');
  if (prefs.textSecondary) localStorage.setItem('liquid_text_secondary', prefs.textSecondary);
  else localStorage.removeItem('liquid_text_secondary');
  if (prefs.sidebarText) localStorage.setItem('liquid_sidebar_text', prefs.sidebarText);
  else localStorage.removeItem('liquid_sidebar_text');
  if (prefs.accentColor) localStorage.setItem('liquid_accent_color', prefs.accentColor);
  else localStorage.removeItem('liquid_accent_color');
}

interface ThemeContextValue {
  prefs: UIPreferenceState;
  colorMode: ColorMode;
  setColorMode: (mode: ColorMode) => void;
  toggleColorMode: () => void;
  updatePrefs: (partial: Partial<UIPreferenceState>, markOverride?: boolean) => void;
  selectTheme: (themeId: string) => void;
  syncFromServer: () => Promise<void>;
  saveToServer: (overridePrefs?: UIPreferenceState) => Promise<void>;
  resetToDefaults: () => Promise<void>;
}

const ThemeContext = createContext<ThemeContextValue>({
  prefs: DEFAULT_UI_PREFS,
  colorMode: 'light',
  setColorMode: () => {},
  toggleColorMode: () => {},
  updatePrefs: () => {},
  selectTheme: () => {},
  syncFromServer: async () => {},
  saveToServer: async () => {},
  resetToDefaults: async () => {}
});

export const ThemeProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [prefs, setPrefs] = useState<UIPreferenceState>(() => readLocalPrefs());
  const [colorMode, setColorModeState] = useState<ColorMode>(() => readLocalColorMode());

  const setColorMode = useCallback((mode: ColorMode) => {
    const clean: ColorMode = mode === 'dark' ? 'dark' : 'light';
    localStorage.setItem('uko_color_mode', clean);
    setColorModeState(clean);
  }, []);

  const toggleColorMode = useCallback(() => {
    setColorModeState((prev) => {
      const next: ColorMode = prev === 'dark' ? 'light' : 'dark';
      localStorage.setItem('uko_color_mode', next);
      return next;
    });
  }, []);

  useEffect(() => {
    applyPrefsToDom(prefs, colorMode);
  }, [prefs, colorMode]);

  const selectTheme = useCallback((themeId: string) => {
    const cleanId = (themeId || 'default').trim().toLowerCase();
    localStorage.removeItem('liquid_custom_clarity');
    localStorage.removeItem('liquid_custom_radius');
    localStorage.removeItem('liquid_custom_aura');
    setPrefs((prev) => {
      const next: UIPreferenceState =
        cleanId === 'default'
          ? {
              ...DEFAULT_UI_PREFS,
              themeFont: prev.themeFont,
              fontSize: prev.fontSize
            }
          : {
              ...prev,
              themeName: cleanId,
              themeClarity: 80,
              themePreset: 'balanced',
              borderRadius: '16px',
              auraTheme: 'ocean',
              textPrimary: null,
              textSecondary: null,
              sidebarText: null,
              accentColor: null,
              hasCustomOverrides: false
            };
      writeLocalPrefs(next);
      return next;
    });
  }, []);

  const updatePrefs = useCallback((partial: Partial<UIPreferenceState>, markOverride = true) => {
    setPrefs((prev) => {
      const hasNonDefaultTheme = prev.themeName !== 'default';
      if (hasNonDefaultTheme && markOverride) {
        if (partial.themePreset !== undefined || partial.themeClarity !== undefined) {
          localStorage.setItem('liquid_custom_clarity', '1');
        }
        if (partial.borderRadius !== undefined) {
          localStorage.setItem('liquid_custom_radius', '1');
        }
        if (partial.auraTheme !== undefined) {
          localStorage.setItem('liquid_custom_aura', '1');
        }
      }
      const next: UIPreferenceState = {
        ...prev,
        ...partial,
        hasCustomOverrides: markOverride ? true : partial.hasCustomOverrides ?? prev.hasCustomOverrides
      };
      writeLocalPrefs(next);
      return next;
    });
  }, []);

  const syncFromServer = useCallback(async () => {
    if (!localStorage.getItem('jwtToken')) return;
    try {
      const data = await http.get<any>('/ui-preferences');
      if (!data) return;
      const mapped: UIPreferenceState = {
        themeName: (data.themeName ?? data.ThemeName ?? 'default').trim().toLowerCase(),
        themeClarity: data.themeClarity ?? data.ThemeClarity ?? 80,
        themePreset: (data.themePreset ?? data.ThemePreset ?? 'balanced').trim().toLowerCase(),
        themeFont: normalizeFontKey(data.themeFont ?? data.ThemeFont ?? 'Inter'),
        fontSize: (data.fontSize ?? data.FontSize ?? '14px').trim(),
        borderRadius: (data.borderRadius ?? data.BorderRadius ?? '16px').trim(),
        textPrimary: data.textPrimary ?? data.TextPrimary ?? null,
        textSecondary: data.textSecondary ?? data.TextSecondary ?? null,
        sidebarText: data.sidebarText ?? data.SidebarText ?? null,
        accentColor: data.accentColor ?? data.AccentColor ?? null,
        auraTheme: (data.auraTheme ?? data.AuraTheme ?? 'ocean').trim().toLowerCase(),
        hasCustomOverrides: Boolean(data.hasCustomOverrides ?? data.HasCustomOverrides ?? false)
      };
      writeLocalPrefs(mapped);
      setPrefs(mapped);
    } catch {
      // Keep local defaults if endpoint is unavailable
    }
  }, []);

  const saveToServer = useCallback(
    async (overridePrefs?: UIPreferenceState) => {
      const target = overridePrefs || prefs;
      const saved = await http.post<any>('/ui-preferences', target);
      if (saved) {
        const mapped: UIPreferenceState = {
          themeName: (saved.themeName ?? saved.ThemeName ?? target.themeName).trim().toLowerCase(),
          themeClarity: saved.themeClarity ?? saved.ThemeClarity ?? target.themeClarity,
          themePreset: (saved.themePreset ?? saved.ThemePreset ?? target.themePreset).trim().toLowerCase(),
          themeFont: normalizeFontKey(saved.themeFont ?? saved.ThemeFont ?? target.themeFont),
          fontSize: saved.fontSize ?? saved.FontSize ?? target.fontSize,
          borderRadius: saved.borderRadius ?? saved.BorderRadius ?? target.borderRadius,
          textPrimary: saved.textPrimary ?? saved.TextPrimary ?? null,
          textSecondary: saved.textSecondary ?? saved.TextSecondary ?? null,
          sidebarText: saved.sidebarText ?? saved.SidebarText ?? null,
          accentColor: saved.accentColor ?? saved.AccentColor ?? null,
          auraTheme: (saved.auraTheme ?? saved.AuraTheme ?? target.auraTheme).trim().toLowerCase(),
          hasCustomOverrides: Boolean(saved.hasCustomOverrides ?? saved.HasCustomOverrides ?? false)
        };
        writeLocalPrefs(mapped);
        setPrefs(mapped);
      }
    },
    [prefs]
  );

  const resetToDefaults = useCallback(async () => {
    localStorage.removeItem('liquid_custom_clarity');
    localStorage.removeItem('liquid_custom_radius');
    localStorage.removeItem('liquid_custom_aura');
    writeLocalPrefs(DEFAULT_UI_PREFS);
    setPrefs(DEFAULT_UI_PREFS);
    await saveToServer(DEFAULT_UI_PREFS);
  }, [saveToServer]);

  useEffect(() => {
    syncFromServer();
  }, [syncFromServer]);

  return (
    <ThemeContext.Provider
      value={{
        prefs,
        colorMode,
        setColorMode,
        toggleColorMode,
        updatePrefs,
        selectTheme,
        syncFromServer,
        saveToServer,
        resetToDefaults
      }}
    >
      {children}
    </ThemeContext.Provider>
  );
};

export const useTheme = () => useContext(ThemeContext);
