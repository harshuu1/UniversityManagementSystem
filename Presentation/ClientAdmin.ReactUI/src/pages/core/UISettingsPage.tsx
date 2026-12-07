import React, { useState } from 'react';
import { Check, CheckCircle2, Eye, Moon, Palette, RotateCcw, Sparkles, Sun, SwatchBook, Type } from 'lucide-react';
import { LIQUID_THEME_CATALOG, useTheme } from '../../contexts/ThemeContext';
import { useToast } from '../../contexts/ToastContext';

const FONTS = [
  { key: 'Inter', label: 'Inter', family: "'Inter', sans-serif" },
  { key: 'Geist', label: 'Geist', family: "'Geist', sans-serif" },
  { key: 'Plus Jakarta Sans', label: 'Jakarta', family: "'Plus Jakarta Sans', sans-serif" },
  { key: 'SF Pro', label: 'SF Pro', family: '-apple-system, sans-serif' },
  { key: 'Satoshi', label: 'Satoshi', family: "'Satoshi', sans-serif" },
  { key: 'Poppins', label: 'Poppins', family: "'Poppins', sans-serif" },
  { key: 'DM Sans', label: 'DM Sans', family: "'DM Sans', sans-serif" },
  { key: 'Roboto', label: 'Roboto', family: "'Roboto', sans-serif" },
  { key: 'Manrope', label: 'Manrope', family: "'Manrope', sans-serif" },
  { key: 'JetBrains Mono', label: 'Mono', family: "'JetBrains Mono', monospace" }
];

export const UISettingsPage: React.FC = () => {
  const { prefs, colorMode, setColorMode, updatePrefs, selectTheme, saveToServer, resetToDefaults } = useTheme();
  const { showToast } = useToast();
  const [saving, setSaving] = useState(false);

  const activeEntry = LIQUID_THEME_CATALOG.find((t) => t.id === prefs.themeName) || LIQUID_THEME_CATALOG[0];

  const handleSave = async () => {
    setSaving(true);
    try {
      await saveToServer();
      showToast('UI Settings saved to your account.', 'success');
    } catch {
      showToast('Could not save UI settings to database.', 'error');
    } finally {
      setSaving(false);
    }
  };

  const handleReset = async () => {
    setSaving(true);
    try {
      await resetToDefaults();
      setColorMode('light');
      showToast('Settings reset to default theme and saved.', 'success');
    } catch {
      showToast('Could not reset UI settings.', 'error');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div style={{ maxWidth: 1180, margin: '0 auto' }}>
      <div className="row g-3">
        <div className="col-12 col-lg-8">
          {/* Appearance Mode & Application Themes */}
          <div className="uko-card p-3 p-md-4 mb-3">
            <div className="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
              <div>
                <h5 className="fw-bold mb-0 d-flex align-items-center gap-2" style={{ fontSize: '1.02rem' }}>
                  <SwatchBook size={18} style={{ color: 'var(--uko-primary)' }} /> Color Mode &amp; Application Themes
                </h5>
                <div style={{ fontSize: '0.8rem', color: 'var(--uko-text-secondary)' }}>
                  Switch Light/Dark mode or apply an alternate CSS theme preset
                </div>
              </div>
              <span className="uko-pill-badge primary">{activeEntry.name}</span>
            </div>

            {/* Light / Dark Mode Switch */}
            <div className="d-flex flex-wrap gap-2 mb-4">
              <button
                type="button"
                className={colorMode === 'light' ? 'uko-btn-primary' : 'uko-btn-outline'}
                onClick={() => setColorMode('light')}
              >
                <Sun size={15} /> Light Mode
              </button>
              <button
                type="button"
                className={colorMode === 'dark' ? 'uko-btn-primary' : 'uko-btn-outline'}
                onClick={() => setColorMode('dark')}
              >
                <Moon size={15} /> Dark Mode
              </button>
            </div>

            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(165px, 1fr))', gap: 12 }}>
              {LIQUID_THEME_CATALOG.map((theme) => {
                const isActive = prefs.themeName === theme.id;
                return (
                  <button
                    key={theme.id}
                    type="button"
                    onClick={() => selectTheme(theme.id)}
                    style={{
                      position: 'relative',
                      background: isActive ? 'var(--uko-primary-soft)' : 'var(--uko-surface-alt)',
                      border: isActive ? '2px solid var(--uko-primary)' : '1px solid var(--uko-border)',
                      borderRadius: 14,
                      padding: 13,
                      textAlign: 'left',
                      cursor: 'pointer'
                    }}
                  >
                    {isActive && (
                      <span
                        style={{
                          position: 'absolute',
                          top: 8,
                          right: 8,
                          width: 20,
                          height: 20,
                          borderRadius: '50%',
                          background: 'var(--uko-primary)',
                          color: '#fff',
                          display: 'inline-flex',
                          alignItems: 'center',
                          justifyContent: 'center'
                        }}
                      >
                        <Check size={12} />
                      </span>
                    )}
                    <div className="d-flex gap-1 mb-2">
                      {theme.swatches.map((hex) => (
                        <span key={hex} style={{ width: 17, height: 17, borderRadius: '50%', background: hex, border: '1px solid rgba(0,0,0,0.15)' }} />
                      ))}
                    </div>
                    <div className="fw-bold" style={{ fontSize: '0.86rem', color: 'var(--uko-text)' }}>{theme.name}</div>
                    <div style={{ fontSize: '0.73rem', color: 'var(--uko-text-secondary)' }}>{theme.subtitle}</div>
                  </button>
                );
              })}
            </div>
          </div>

          {/* Clarity Presets (No Sliders) */}
          <div className="uko-card p-3 p-md-4 mb-3">
            <div className="d-flex justify-content-between align-items-center mb-3">
              <div>
                <h5 className="fw-bold mb-0" style={{ fontSize: '1.02rem' }}>Surface Clarity Preset</h5>
                <div style={{ fontSize: '0.8rem', color: 'var(--uko-text-secondary)' }}>
                  Choose frosted surface translucency preset when using optional CSS themes
                </div>
              </div>
              <span className="uko-pill-badge primary">
                {prefs.themeClarity}% {prefs.themePreset}
              </span>
            </div>
            <div className="d-flex flex-wrap gap-2">
              {[
                { key: 'ultra', val: 20, label: 'Ultra Glass (20%)' },
                { key: 'balanced', val: 80, label: 'Balanced (80%)' },
                { key: 'subtle', val: 95, label: 'Subtle Frost (95%)' }
              ].map((p) => (
                <button
                  key={p.key}
                  type="button"
                  className={prefs.themePreset === p.key ? 'uko-btn-primary' : 'uko-btn-outline'}
                  onClick={() => updatePrefs({ themePreset: p.key, themeClarity: p.val })}
                >
                  {p.label}
                </button>
              ))}
            </div>
          </div>

          {/* Typography & Radius */}
          <div className="uko-card p-3 p-md-4 mb-3">
            <div className="d-flex justify-content-between align-items-center mb-3">
              <div>
                <h5 className="fw-bold mb-0 d-flex align-items-center gap-2" style={{ fontSize: '1.02rem' }}>
                  <Type size={18} style={{ color: 'var(--uko-primary)' }} /> Typography &amp; Radius
                </h5>
                <div style={{ fontSize: '0.8rem', color: 'var(--uko-text-secondary)' }}>
                  Choose from 10 curated fonts, base text size, and corner roundness
                </div>
              </div>
              <span className="uko-pill-badge primary">{prefs.themeFont}</span>
            </div>

            <div className="mb-3" style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(115px, 1fr))', gap: 10 }}>
              {FONTS.map((f) => {
                const isActive = prefs.themeFont === f.key;
                return (
                  <button
                    key={f.key}
                    type="button"
                    onClick={() => updatePrefs({ themeFont: f.key }, false)}
                    className="text-center p-2"
                    style={{
                      fontFamily: f.family,
                      borderRadius: 12,
                      cursor: 'pointer',
                      border: isActive ? '2px solid var(--uko-primary)' : '1px solid var(--uko-border)',
                      background: isActive ? 'var(--uko-primary-soft)' : 'var(--uko-surface-alt)',
                      color: 'var(--uko-text)'
                    }}
                  >
                    <div className="fw-bold" style={{ fontSize: '1.05rem' }}>Ag</div>
                    <small style={{ color: 'var(--uko-text-secondary)' }}>{f.label}</small>
                  </button>
                );
              })}
            </div>

            <div className="row g-3">
              <div className="col-12 col-md-6">
                <label className="uko-field-label">Base Text Size</label>
                <div className="d-flex flex-wrap gap-1">
                  {['12px', '13px', '14px', '15px', '16px'].map((sz) => (
                    <button
                      key={sz}
                      type="button"
                      className={prefs.fontSize === sz ? 'uko-btn-primary' : 'uko-btn-outline'}
                      style={{ padding: '6px 11px', fontSize: '0.8rem' }}
                      onClick={() => updatePrefs({ fontSize: sz }, false)}
                    >
                      {sz}
                    </button>
                  ))}
                </div>
              </div>
              <div className="col-12 col-md-6">
                <label className="uko-field-label">Card Corner Radius</label>
                <div className="d-flex flex-wrap gap-1">
                  {[
                    { val: '8px', label: 'Sharp' },
                    { val: '16px', label: 'Rounded' },
                    { val: '24px', label: 'Pill' }
                  ].map((r) => (
                    <button
                      key={r.val}
                      type="button"
                      className={prefs.borderRadius === r.val ? 'uko-btn-primary' : 'uko-btn-outline'}
                      style={{ padding: '6px 12px', fontSize: '0.8rem' }}
                      onClick={() => updatePrefs({ borderRadius: r.val })}
                    >
                      {r.label}
                    </button>
                  ))}
                </div>
              </div>
            </div>
          </div>

          {/* Colors & Aura */}
          <div className="uko-card p-3 p-md-4 mb-3">
            <h5 className="fw-bold mb-3 d-flex align-items-center gap-2" style={{ fontSize: '1.02rem' }}>
              <Palette size={18} style={{ color: 'var(--uko-primary)' }} /> Colors &amp; Accent Customization
            </h5>
            <div className="row g-3 mb-4">
              {[
                { key: 'textPrimary', label: 'Primary Text', fallback: '#111827' },
                { key: 'textSecondary', label: 'Muted Text', fallback: '#6b7280' },
                { key: 'sidebarText', label: 'Sidebar Text', fallback: '#374151' },
                { key: 'accentColor', label: 'Brand Accent', fallback: '#6950e8' }
              ].map((c) => (
                <div key={c.key} className="col-6 col-md-3">
                  <label className="uko-field-label">{c.label}</label>
                  <input
                    type="color"
                    className="form-control form-control-color"
                    style={{ width: 52, height: 38, borderRadius: 10 }}
                    value={(prefs as any)[c.key] || c.fallback}
                    onChange={(e) => updatePrefs({ [c.key]: e.target.value })}
                  />
                </div>
              ))}
            </div>

            <h6 className="fw-bold mb-2 d-flex align-items-center gap-2" style={{ fontSize: '0.9rem' }}>
              <Sparkles size={15} style={{ color: 'var(--uko-primary)' }} /> Ambient Aura Palette
            </h6>
            <div className="d-flex flex-wrap gap-2">
              {['ocean', 'lavender', 'emerald', 'sunset', 'minimal'].map((aura) => (
                <button
                  key={aura}
                  type="button"
                  className={prefs.auraTheme === aura ? 'uko-btn-primary' : 'uko-btn-outline'}
                  style={{ padding: '6px 14px', fontSize: '0.82rem' }}
                  onClick={() => updatePrefs({ auraTheme: aura })}
                >
                  {aura.charAt(0).toUpperCase() + aura.slice(1)}
                </button>
              ))}
            </div>
          </div>
        </div>

        {/* Sticky Live Preview */}
        <div className="col-12 col-lg-4">
          <div className="uko-card p-4 text-center" style={{ position: 'sticky', top: 92 }}>
            <h6 className="fw-bold mb-3 d-flex align-items-center justify-content-center gap-1">
              <Eye size={16} style={{ color: 'var(--uko-primary)' }} /> Live Theme Preview
            </h6>
            <div
              className="p-3 mb-4"
              style={{ borderRadius: 12, background: 'var(--uko-surface-alt)', border: '1px solid var(--uko-border)' }}
            >
              <div className="fw-bold mb-1">Sample Module Card</div>
              <p className="mb-2" style={{ fontSize: '0.82rem', color: 'var(--uko-text-secondary)' }}>
                Changes save per user in your account and persist across sessions.
              </p>
              <span className="uko-pill-badge primary">
                {activeEntry.name} • {colorMode.toUpperCase()} • {prefs.themeFont} ({prefs.fontSize})
              </span>
            </div>
            <button
              type="button"
              className="uko-btn-primary w-100 justify-content-center mb-2"
              disabled={saving}
              onClick={handleSave}
            >
              <CheckCircle2 size={16} /> Save &amp; Confirm
            </button>
            <button
              type="button"
              className="uko-btn-outline w-100 justify-content-center"
              style={{ color: 'var(--uko-danger)', borderColor: 'rgba(239, 68, 68, 0.35)' }}
              disabled={saving}
              onClick={handleReset}
            >
              <RotateCcw size={15} /> Reset to Defaults
            </button>
          </div>
        </div>
      </div>
    </div>
  );
};
