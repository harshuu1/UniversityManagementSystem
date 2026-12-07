import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import {
  Area,
  AreaChart,
  Bar,
  BarChart,
  CartesianGrid,
  Cell,
  ComposedChart,
  Funnel,
  FunnelChart,
  LabelList,
  Legend,
  Line,
  LineChart,
  Pie,
  PieChart,
  PolarAngleAxis,
  PolarGrid,
  PolarRadiusAxis,
  Radar,
  RadarChart,
  ResponsiveContainer,
  Scatter,
  ScatterChart,
  Tooltip,
  XAxis,
  YAxis,
  ZAxis
} from 'recharts';
import { ArrowUpRight, Bell, ExternalLink, LayoutDashboard, TrendingUp } from 'lucide-react';
import { http } from '../../api/httpClient';
import { useToast } from '../../contexts/ToastContext';
import { usePermissions } from '../../contexts/PermissionContext';

const CHART_COLORS = ['#6950e8', '#10b981', '#f59e0b', '#ec4899', '#3b82f6', '#06b6d4'];

function parseKpiNumericValue(tile: any): number {
  const raw = tile.kpiCount ?? tile.kpiValue ?? tile.value ?? tile.queryCount ?? 0;
  if (typeof raw === 'number') return raw;
  const s = String(raw).trim();
  const match = s.match(/(-?\d+(?:\.\d+)?)/);
  return match ? Number(match[1]) : 0;
}

export const NotificationDisplayPage: React.FC = () => {
  const { showToast } = useToast();
  const { menus } = usePermissions();
  const [dashboards, setDashboards] = useState<any[]>([]);
  const [activeDashboardId, setActiveDashboardId] = useState<number>(0);
  const [tiles, setTiles] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);

  const [chartPayloads, setChartPayloads] = useState<Record<number, any>>({});
  const [dashboardLinks, setDashboardLinks] = useState<any[]>([]);
  const [gridNotifications, setGridNotifications] = useState<any[]>([]);
  const [gridKpis, setGridKpis] = useState<any[]>([]);

  useEffect(() => {
    http
      .get<any>('/dashboard-profiles')
      .then((res) => {
        const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : [];
        setDashboards(list);
        const firstId = list[0]?.id ?? list[0]?.ID ?? 0;
        setActiveDashboardId(firstId);
      })
      .catch(() => setDashboards([]));
  }, []);

  useEffect(() => {
    setLoading(true);
    setChartPayloads({});
    http
      .get<any>(`/tile-layouts?dashboardId=${activeDashboardId}`)
      .then(async (res) => {
        const list: any[] = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : [];
        setTiles(list);

        const chartIds = Array.from(
          new Set(
            list
              .filter((t) => t.chartConfigurationId > 0 && !t.isKpiGrid && !t.isNotificationGrid)
              .map((t) => Number(t.chartConfigurationId))
          )
        );
        if (chartIds.length > 0) {
          const results = await Promise.all(
            chartIds.map(async (cid) => {
              try {
                const payload = await http.get<any>(`/charts/generate-chart?configId=${cid}`);
                return { cid, payload };
              } catch {
                return { cid, payload: null };
              }
            })
          );
          const map: Record<number, any> = {};
          results.forEach((r) => {
            if (r.payload) map[r.cid] = r.payload;
          });
          setChartPayloads(map);
        }

        const hasLinks = list.some((t) => t.linkId > 0);
        if (hasLinks) {
          const profId = list.find((t) => t.dashboardProfileId > 0)?.dashboardProfileId || activeDashboardId || 1;
          http
            .get<any>(`/dashboards/${profId}/links`)
            .then((lRes) => setDashboardLinks(Array.isArray(lRes) ? lRes : Array.isArray(lRes?.data) ? lRes.data : []))
            .catch(() => setDashboardLinks([]));
        }

        if (list.some((t) => t.isNotificationGrid)) {
          http
            .post<any>('/notifications?isActive=true', { skip: 0, take: 1000 })
            .then((nRes) => setGridNotifications(Array.isArray(nRes) ? nRes : Array.isArray(nRes?.data) ? nRes.data : []))
            .catch(() => setGridNotifications([]));
        }

        if (list.some((t) => t.isKpiGrid)) {
          http
            .post<any>('/kpis', { skip: 0, take: 1000, filter: null, sort: null })
            .then((kRes) => setGridKpis(Array.isArray(kRes) ? kRes : Array.isArray(kRes?.data) ? kRes.data : []))
            .catch(() => setGridKpis([]));
        }
      })
      .catch(() => {
        showToast('Unable to load dashboard tiles.', 'warning');
        setTiles([]);
      })
      .finally(() => setLoading(false));
  }, [activeDashboardId, showToast]);

  const renderTileBody = (tile: any) => {
    // 1. KPI Grid Summary Tile
    if (tile.isKpiGrid) {
      const ids = String(tile.gridKpiIds || '')
        .split(',')
        .map((x) => Number(x.trim()))
        .filter((n) => n > 0);
      const rows = ids.length > 0 ? gridKpis.filter((k) => ids.includes(Number(k.id ?? k.ID))) : gridKpis;
      return (
        <div className="h-100 overflow-auto">
          {rows.length === 0 ? (
            <div style={{ fontSize: '0.84rem', color: 'var(--uko-text-muted)' }}>No KPI items configured.</div>
          ) : (
            <div className="d-flex flex-column gap-2">
              {rows.slice(0, 8).map((k: any, i: number) => (
                <div
                  key={k.id || i}
                  className="d-flex align-items-center justify-content-between px-3 py-2"
                  style={{ borderRadius: 10, background: 'var(--uko-surface-alt)', border: '1px solid var(--uko-border)' }}
                >
                  <span style={{ fontWeight: 500, fontSize: '0.84rem' }}>{k.kpiName || k.name || k.displayName}</span>
                  <span className="uko-pill-badge primary">{k.actualValue ?? k.count ?? k.kpiCount ?? 0}</span>
                </div>
              ))}
            </div>
          )}
        </div>
      );
    }

    // 2. Notification Grid Tile
    if (tile.isNotificationGrid) {
      const ids = String(tile.gridNotificationIds || '')
        .split(',')
        .map((x) => Number(x.trim()))
        .filter((n) => n > 0);
      const items =
        ids.length > 0 ? gridNotifications.filter((n) => ids.includes(Number(n.id ?? n.ID))) : gridNotifications;
      return (
        <div className="h-100 overflow-auto">
          {items.length === 0 ? (
            <p className="mb-0" style={{ fontSize: '0.84rem', color: 'var(--uko-text-muted)' }}>
              No active notifications.
            </p>
          ) : (
            <div className="d-flex flex-column gap-2">
              {items.slice(0, 8).map((n: any, idx: number) => (
                <div
                  key={n.id || idx}
                  className="px-3 py-2 d-flex justify-content-between align-items-center gap-2"
                  style={{
                    fontSize: '0.83rem',
                    borderRadius: 10,
                    background: 'var(--uko-surface-alt)',
                    border: '1px solid var(--uko-border)'
                  }}
                >
                  <span>{n.notificationTitle || n.message || n.title || n.name}</span>
                  {n.queryCount !== undefined && <span className="uko-pill-badge primary">{n.queryCount}</span>}
                </div>
              ))}
            </div>
          )}
        </div>
      );
    }

    // 3. Single KPI Metric Tile
    if (tile.kpiId > 0) {
      const val = parseKpiNumericValue(tile);
      const goal = Number(tile.goalValue ?? 0);
      const progressPct = goal > 0 ? Math.min(100, Math.round((val / goal) * 100)) : Math.min(100, Math.max(12, val > 0 ? 75 : 15));
      return (
        <div className="d-flex flex-column justify-content-between h-100">
          <div>
            <div className="d-flex align-items-center gap-2 mb-1">
              <span className="fw-bold" style={{ fontSize: '1.85rem', letterSpacing: '-0.02em', color: 'var(--uko-text)' }}>
                {val}
              </span>
              <span className="uko-pill-badge success">
                <TrendingUp size={12} /> KPI
              </span>
            </div>
            <div style={{ fontSize: '0.85rem', color: 'var(--uko-text-secondary)', fontWeight: 500 }}>
              {tile.kpiName || tile.displayName || tile.title || 'KPI Metric'}
            </div>
          </div>

          <div className="mt-3">
            <div className="d-flex justify-content-between mb-1" style={{ fontSize: '0.75rem', color: 'var(--uko-text-muted)' }}>
              <span>{goal > 0 ? `Goal: ${goal}` : 'Status'}</span>
              <span className="fw-semibold" style={{ color: 'var(--uko-text-secondary)' }}>{progressPct}%</span>
            </div>
            <div style={{ height: 6, borderRadius: 999, background: 'var(--uko-border)', overflow: 'hidden' }}>
              <div style={{ width: `${progressPct}%`, height: '100%', borderRadius: 999, background: 'var(--uko-primary)' }} />
            </div>
          </div>
        </div>
      );
    }

    // 4. Single Notification Alert Tile
    if (tile.notificationId > 0) {
      const count = tile.queryCount ?? 0;
      return (
        <div className="d-flex flex-column justify-content-between h-100">
          <div>
            <div className="d-flex align-items-center justify-content-between mb-2">
              <span className="fw-bold" style={{ fontSize: '1.85rem', letterSpacing: '-0.02em', color: 'var(--uko-text)' }}>
                {count}
              </span>
              <span
                className="d-inline-flex align-items-center justify-content-center"
                style={{ width: 34, height: 34, borderRadius: 10, background: 'var(--uko-primary-soft)', color: 'var(--uko-primary)' }}
              >
                <Bell size={16} />
              </span>
            </div>
            <div style={{ fontWeight: 600, fontSize: '0.9rem', color: 'var(--uko-text)' }}>
              {tile.notificationTitle || tile.title || `Notification ${tile.notificationId}`}
            </div>
            {tile.notificationName && (
              <div style={{ fontSize: '0.8rem', color: 'var(--uko-text-secondary)', marginTop: 2 }}>
                {tile.notificationName}
              </div>
            )}
          </div>
        </div>
      );
    }

    // 5. Links Tile
    if (tile.linkId > 0) {
      const linksList = dashboardLinks.length > 0
        ? dashboardLinks
        : tile.linkUrl
        ? [{ id: tile.linkId, name: tile.linkName || tile.title || 'Open Link', url: tile.linkUrl, toolTip: tile.linkToolTip }]
        : [];
      return (
        <div className="h-100 overflow-auto">
          {linksList.length === 0 ? (
            <div style={{ fontSize: '0.84rem', color: 'var(--uko-text-muted)' }}>No quick links available.</div>
          ) : (
            <div className="d-flex flex-column gap-2">
              {linksList.map((lk: any, idx: number) => (
                <a
                  key={lk.id || idx}
                  href={lk.url || '#'}
                  target="_blank"
                  rel="noreferrer"
                  title={lk.toolTip || lk.name}
                  className="uko-btn-outline justify-content-between text-decoration-none"
                  style={{ width: '100%' }}
                >
                  <span>{lk.name || lk.title || 'Link'}</span>
                  <ExternalLink size={14} />
                </a>
              ))}
            </div>
          )}
        </div>
      );
    }

    // 6. Chart Tile (resolved from /charts/generate-chart?configId=...)
    const chartRes = chartPayloads[Number(tile.chartConfigurationId)];
    const rawRows: any[] = Array.isArray(chartRes?.data)
      ? chartRes.data
      : Array.isArray(tile.chartData)
      ? tile.chartData
      : [];
    const xKey = chartRes?.xField || chartRes?.categoryField || 'category';
    const yKey = chartRes?.yField || chartRes?.valueField || 'value';
    const seriesKey = chartRes?.seriesField || (rawRows[0] && 'series' in rawRows[0] ? 'series' : '');
    const sizeKey = chartRes?.sizeField || 'size';
    const valueFieldList: string[] = Array.isArray(chartRes?.valueFieldList)
      ? chartRes.valueFieldList.map((v: any) => String(v).trim()).filter(Boolean)
      : [];
    const chartData = rawRows.map((r) => ({
      ...r,
      category: String(r[xKey] ?? r.category ?? r.label ?? r.name ?? ''),
      value: Number(r[yKey] ?? r.value ?? r.count ?? 0)
    }));
    const cType = String(chartRes?.typeName || chartRes?.type || tile.chartType || 'bar').toLowerCase();

    const seriesNames: string[] = [];
    const pivotedData: any[] = [];
    if (seriesKey && rawRows.length > 0 && ['bar', 'line', 'area', 'stock', 'radar', 'polar'].some((k) => cType.includes(k))) {
      const catMap = new Map<string, any>();
      rawRows.forEach((r) => {
        const cVal = String(r[xKey] ?? r.category ?? r.label ?? r.name ?? '');
        const sVal = String(r[seriesKey] ?? 'Series');
        const yVal = Number(r[yKey] ?? r.value ?? r.count ?? 0);
        if (!seriesNames.includes(sVal)) seriesNames.push(sVal);
        if (!catMap.has(cVal)) catMap.set(cVal, { category: cVal });
        catMap.get(cVal)[sVal] = yVal;
      });
      pivotedData.push(...Array.from(catMap.values()));
    }

    return (
      <div style={{ width: '100%', height: 255 }}>
        {rawRows.length === 0 ? (
          <div className="d-flex align-items-center justify-content-center h-100" style={{ fontSize: '0.84rem', color: 'var(--uko-text-muted)' }}>
            No chart data available
          </div>
        ) : cType.includes('scatter') || cType.includes('bubble') ? (
          (() => {
            const grouped = new Map<string, any[]>();
            rawRows.forEach((r) => {
              const sVal = seriesKey ? String(r[seriesKey] ?? 'Series') : chartRes?.xAxisTitle || 'Records';
              const pt = {
                x: Number(r[xKey] ?? r.x ?? 0),
                y: Number(r[yKey] ?? r.y ?? r.value ?? 0),
                z: Number(r[sizeKey] ?? r.size ?? 12),
                label: String(r[chartRes?.categoryField || 'label'] ?? r.label ?? r.category ?? '')
              };
              if (!grouped.has(sVal)) grouped.set(sVal, []);
              grouped.get(sVal)!.push(pt);
            });
            const groups = Array.from(grouped.entries());
            return (
              <ResponsiveContainer width="100%" height="100%">
                <ScatterChart margin={{ top: 10, right: 16, bottom: 8, left: 0 }}>
                  <CartesianGrid strokeDasharray="3 3" stroke="#eaedf2" />
                  <XAxis type="number" dataKey="x" name={chartRes?.xAxisTitle || 'X'} tick={{ fill: '#9ca3af', fontSize: 11 }} />
                  <YAxis type="number" dataKey="y" name={chartRes?.yAxisTitle || 'Y'} tick={{ fill: '#9ca3af', fontSize: 11 }} />
                  {cType.includes('bubble') && <ZAxis type="number" dataKey="z" range={[70, 420]} name={sizeKey} />}
                  <Tooltip
                    cursor={{ strokeDasharray: '3 3' }}
                    contentStyle={{ borderRadius: 12, border: '1px solid #eaedf2' }}
                    formatter={(val: any, name: any) => [val, name]}
                    labelFormatter={(_, payload) => payload?.[0]?.payload?.label || ''}
                  />
                  {groups.length > 1 && <Legend wrapperStyle={{ fontSize: 11 }} />}
                  {groups.map(([gName, pts], i) => (
                    <Scatter key={gName} name={gName} data={pts} fill={CHART_COLORS[i % CHART_COLORS.length]} />
                  ))}
                </ScatterChart>
              </ResponsiveContainer>
            );
          })()
        ) : cType.includes('boxplot') ? (
          (() => {
            const boxData = rawRows.map((r) => {
              const open = Number(r.open ?? r.low ?? 0);
              const close = Number(r.close ?? r.high ?? open);
              return {
                ...r,
                category: String(r.category ?? ''),
                iqrBase: open,
                iqrSpan: Math.max(1, close - open)
              };
            });
            return (
              <ResponsiveContainer width="100%" height="100%">
                <ComposedChart data={boxData}>
                  <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#eaedf2" />
                  <XAxis dataKey="category" axisLine={false} tickLine={false} tick={{ fill: '#9ca3af', fontSize: 11 }} />
                  <YAxis axisLine={false} tickLine={false} tick={{ fill: '#9ca3af', fontSize: 11 }} />
                  <Tooltip contentStyle={{ borderRadius: 12, border: '1px solid #eaedf2' }} />
                  <Legend wrapperStyle={{ fontSize: 11 }} />
                  <Bar dataKey="iqrBase" stackId="box" fill="transparent" legendType="none" />
                  <Bar dataKey="iqrSpan" name="Q1–Q3 IQR" stackId="box" fill="#6950e8" fillOpacity={0.35} stroke="#6950e8" radius={[4, 4, 4, 4]} barSize={22} />
                  <Line type="monotone" dataKey="high" name="Max" stroke="#10b981" strokeWidth={2} dot={{ r: 3 }} />
                  <Line type="monotone" dataKey="value" name="Median" stroke="#f59e0b" strokeWidth={2.5} dot={{ r: 4 }} />
                  <Line type="monotone" dataKey="low" name="Min" stroke="#ef4444" strokeWidth={2} dot={{ r: 3 }} />
                </ComposedChart>
              </ResponsiveContainer>
            );
          })()
        ) : cType.includes('waterfall') ? (
          (() => {
            let running = 0;
            const wfData = rawRows.map((r, idx) => {
              const label = String(r[xKey] ?? r.category ?? '');
              const val = Number(r[yKey] ?? r.value ?? 0);
              const isTotal = idx === rawRows.length - 1 && /total|net/i.test(label);
              let base = 0;
              let delta = 0;
              if (isTotal) {
                base = 0;
                delta = val;
              } else if (val >= 0) {
                base = running;
                delta = val;
                running += val;
              } else {
                running += val;
                base = Math.max(0, running);
                delta = Math.abs(val);
              }
              return {
                category: label,
                base,
                delta,
                rawValue: val,
                fill: isTotal ? '#6950e8' : val >= 0 ? '#10b981' : '#ef4444'
              };
            });
            return (
              <ResponsiveContainer width="100%" height="100%">
                <BarChart data={wfData} barSize={24}>
                  <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#eaedf2" />
                  <XAxis dataKey="category" axisLine={false} tickLine={false} tick={{ fill: '#9ca3af', fontSize: 11 }} />
                  <YAxis axisLine={false} tickLine={false} tick={{ fill: '#9ca3af', fontSize: 11 }} />
                  <Tooltip
                    contentStyle={{ borderRadius: 12, border: '1px solid #eaedf2' }}
                    formatter={(_: any, __: any, props: any) => [props?.payload?.rawValue ?? 0, 'Amount']}
                  />
                  <Bar dataKey="base" stackId="wf" fill="transparent" />
                  <Bar dataKey="delta" stackId="wf" radius={[6, 6, 6, 6]}>
                    {wfData.map((d, i) => (
                      <Cell key={i} fill={d.fill} />
                    ))}
                  </Bar>
                </BarChart>
              </ResponsiveContainer>
            );
          })()
        ) : cType.includes('funnel') || cType.includes('pyramid') ? (
          (() => {
            const fData = [...chartData].sort((a, b) => (cType.includes('pyramid') ? a.value - b.value : b.value - a.value));
            return (
              <ResponsiveContainer width="100%" height="100%">
                <FunnelChart>
                  <Tooltip contentStyle={{ borderRadius: 12, border: '1px solid #eaedf2' }} />
                  <Funnel dataKey="value" nameKey="category" data={fData} isAnimationActive>
                    {fData.map((_: any, i: number) => (
                      <Cell key={i} fill={CHART_COLORS[i % CHART_COLORS.length]} />
                    ))}
                    <LabelList position="right" fill="#4b5563" stroke="none" dataKey="category" fontSize={11} />
                  </Funnel>
                </FunnelChart>
              </ResponsiveContainer>
            );
          })()
        ) : cType.includes('radar') || cType.includes('polar') ? (
          <ResponsiveContainer width="100%" height="100%">
            <RadarChart outerRadius="72%" data={seriesNames.length > 0 ? pivotedData : chartData}>
              <PolarGrid stroke="#e5e7eb" />
              <PolarAngleAxis dataKey="category" tick={{ fill: '#6b7280', fontSize: 11 }} />
              <PolarRadiusAxis tick={{ fill: '#9ca3af', fontSize: 10 }} />
              <Tooltip contentStyle={{ borderRadius: 12, border: '1px solid #eaedf2' }} />
              {seriesNames.length > 0 ? (
                seriesNames.map((s, i) => (
                  <Radar key={s} name={s} dataKey={s} stroke={CHART_COLORS[i % CHART_COLORS.length]} fill={CHART_COLORS[i % CHART_COLORS.length]} fillOpacity={0.3} />
                ))
              ) : (
                <Radar name={chartRes?.displayName || 'Score'} dataKey="value" stroke={CHART_COLORS[0]} fill={CHART_COLORS[0]} fillOpacity={0.35} />
              )}
              <Legend wrapperStyle={{ fontSize: 11 }} />
            </RadarChart>
          </ResponsiveContainer>
        ) : cType.includes('area') ? (
          (() => {
            const areaKeys = valueFieldList.length > 0 ? valueFieldList : seriesNames.length > 0 ? seriesNames : ['value'];
            const aData = seriesNames.length > 0 ? pivotedData : chartData;
            return (
              <ResponsiveContainer width="100%" height="100%">
                <AreaChart data={aData}>
                  <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#eaedf2" />
                  <XAxis dataKey="category" axisLine={false} tickLine={false} tick={{ fill: '#9ca3af', fontSize: 11 }} />
                  <YAxis axisLine={false} tickLine={false} tick={{ fill: '#9ca3af', fontSize: 11 }} />
                  <Tooltip contentStyle={{ borderRadius: 12, border: '1px solid #eaedf2' }} />
                  {areaKeys.length > 1 && <Legend wrapperStyle={{ fontSize: 11 }} />}
                  {areaKeys.map((k, i) => (
                    <Area
                      key={k}
                      type="monotone"
                      dataKey={k}
                      stroke={CHART_COLORS[i % CHART_COLORS.length]}
                      fill={CHART_COLORS[i % CHART_COLORS.length]}
                      fillOpacity={0.22}
                      strokeWidth={2.5}
                    />
                  ))}
                </AreaChart>
              </ResponsiveContainer>
            );
          })()
        ) : cType.includes('line') || cType.includes('stock') ? (
          (() => {
            const lineKeys = seriesNames.length > 0 ? seriesNames : ['value'];
            const lData = seriesNames.length > 0 ? pivotedData : chartData;
            return (
              <ResponsiveContainer width="100%" height="100%">
                <LineChart data={lData}>
                  <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#eaedf2" />
                  <XAxis dataKey="category" axisLine={false} tickLine={false} tick={{ fill: '#9ca3af', fontSize: 11 }} />
                  <YAxis axisLine={false} tickLine={false} tick={{ fill: '#9ca3af', fontSize: 11 }} />
                  <Tooltip contentStyle={{ borderRadius: 12, border: '1px solid #eaedf2' }} />
                  {lineKeys.length > 1 && <Legend wrapperStyle={{ fontSize: 11 }} />}
                  {lineKeys.map((k, i) => (
                    <Line key={k} type="monotone" dataKey={k} stroke={CHART_COLORS[i % CHART_COLORS.length]} strokeWidth={2.5} dot={{ r: 4 }} />
                  ))}
                </LineChart>
              </ResponsiveContainer>
            );
          })()
        ) : cType.includes('pie') || cType.includes('donut') ? (
          <ResponsiveContainer width="100%" height="100%">
            <PieChart>
              <Pie
                data={chartData}
                dataKey="value"
                nameKey="category"
                outerRadius={76}
                innerRadius={cType.includes('donut') ? 44 : 0}
                paddingAngle={3}
              >
                {chartData.map((_: any, i: number) => (
                  <Cell key={i} fill={CHART_COLORS[i % CHART_COLORS.length]} />
                ))}
              </Pie>
              <Tooltip contentStyle={{ borderRadius: 12, border: '1px solid #eaedf2' }} />
              <Legend wrapperStyle={{ fontSize: 11 }} />
            </PieChart>
          </ResponsiveContainer>
        ) : seriesNames.length > 0 ? (
          <ResponsiveContainer width="100%" height="100%">
            <BarChart data={pivotedData} barSize={16}>
              <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#eaedf2" />
              <XAxis dataKey="category" axisLine={false} tickLine={false} tick={{ fill: '#9ca3af', fontSize: 11 }} />
              <YAxis axisLine={false} tickLine={false} tick={{ fill: '#9ca3af', fontSize: 11 }} />
              <Tooltip contentStyle={{ borderRadius: 12, border: '1px solid #eaedf2' }} cursor={{ fill: 'rgba(105,80,232,0.06)' }} />
              <Legend wrapperStyle={{ fontSize: 11 }} />
              {seriesNames.map((s, i) => (
                <Bar key={s} dataKey={s} fill={CHART_COLORS[i % CHART_COLORS.length]} radius={[6, 6, 0, 0]} />
              ))}
            </BarChart>
          </ResponsiveContainer>
        ) : (
          <ResponsiveContainer width="100%" height="100%">
            <BarChart data={chartData} barSize={18}>
              <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#eaedf2" />
              <XAxis dataKey="category" axisLine={false} tickLine={false} tick={{ fill: '#9ca3af', fontSize: 11 }} />
              <YAxis axisLine={false} tickLine={false} tick={{ fill: '#9ca3af', fontSize: 11 }} />
              <Tooltip contentStyle={{ borderRadius: 12, border: '1px solid #eaedf2' }} cursor={{ fill: 'rgba(105,80,232,0.06)' }} />
              <Bar dataKey="value" radius={[8, 8, 0, 0]}>
                {chartData.map((_: any, i: number) => (
                  <Cell key={i} fill={CHART_COLORS[i % CHART_COLORS.length]} />
                ))}
              </Bar>
            </BarChart>
          </ResponsiveContainer>
        )}
      </div>
    );
  };

  const quickLinks = menus
    .flatMap((m) => (m.items?.length ? m.items : [m]))
    .filter((m) => m.formPath && m.formPath !== '#')
    .slice(0, 6);

  return (
    <div>
      {/* Header Strip */}
      <div className="uko-card p-3 px-md-4 mb-4 d-flex flex-wrap justify-content-between align-items-center gap-3">
        <div className="d-flex align-items-center gap-3 flex-wrap">
          <div
            className="d-inline-flex align-items-center justify-content-center"
            style={{ width: 38, height: 38, borderRadius: 10, background: 'var(--uko-primary-soft)', color: 'var(--uko-primary)' }}
          >
            <LayoutDashboard size={18} />
          </div>
          <div>
            <h5 className="fw-bold mb-0" style={{ fontSize: '1.05rem' }}>
              Analytics &amp; Workspace Overview
            </h5>
            <div style={{ fontSize: '0.78rem', color: 'var(--uko-text-secondary)' }}>
              Real-time metrics, alerts and quick navigation
            </div>
          </div>

          {dashboards.length > 0 && (
            <select
              className="form-select uko-select"
              style={{ width: 220 }}
              value={activeDashboardId}
              onChange={(e) => setActiveDashboardId(Number(e.target.value))}
            >
              {dashboards.map((d) => (
                <option key={d.id ?? d.ID} value={d.id ?? d.ID}>
                  {d.name || d.profileName || `Dashboard ${d.id ?? d.ID}`}
                </option>
              ))}
            </select>
          )}
        </div>

        <span className="uko-pill-badge success">Live Synced</span>
      </div>

      {loading ? (
        <div className="uko-card p-5 text-center" style={{ color: 'var(--uko-text-muted)' }}>
          Loading workspace tiles...
        </div>
      ) : tiles.length === 0 ? (
        <div className="uko-card p-4 p-md-5">
          <div className="text-center mb-4">
            <h5 className="fw-bold mb-1">Welcome to your Workspace</h5>
            <p className="mb-0" style={{ color: 'var(--uko-text-secondary)', fontSize: '0.88rem' }}>
              No custom dashboard tiles are assigned yet. Jump directly into a module below:
            </p>
          </div>
          {quickLinks.length > 0 && (
            <div className="row g-3">
              {quickLinks.map((m) => (
                <div key={m.id} className="col-12 col-sm-6 col-lg-4">
                  <Link
                    to={m.formPath!.startsWith('/') ? m.formPath! : `/${m.formPath}`}
                    className="uko-card p-3 d-flex align-items-center justify-content-between text-decoration-none h-100"
                    style={{ boxShadow: 'none' }}
                  >
                    <div>
                      <div className="fw-semibold" style={{ color: 'var(--uko-text)' }}>
                        {m.name}
                      </div>
                      <div style={{ fontSize: '0.75rem', color: 'var(--uko-text-muted)' }}>Open module</div>
                    </div>
                    <span
                      className="d-inline-flex align-items-center justify-content-center"
                      style={{ width: 32, height: 32, borderRadius: 8, background: 'var(--uko-primary-soft)', color: 'var(--uko-primary)' }}
                    >
                      <ArrowUpRight size={15} />
                    </span>
                  </Link>
                </div>
              ))}
            </div>
          )}
        </div>
      ) : (
        <div className="row g-3">
          {tiles.map((t, idx) => {
            const isCompact = Boolean((t.kpiId > 0 && !t.isKpiGrid) || (t.notificationId > 0 && !t.isNotificationGrid));
            const chartPayload = chartPayloads[Number(t.chartConfigurationId)];
            const chartTitle = chartPayload?.displayName || chartPayload?.title;
            const chartKindBadge = t.chartConfigurationId > 0 && !t.isKpiGrid && !t.isNotificationGrid
              ? String(chartPayload?.typeName || chartPayload?.type || '').toUpperCase()
              : '';
            const headerLabel = t.isKpiGrid
              ? 'KPI Summary'
              : t.isNotificationGrid
              ? 'Notifications Summary'
              : t.linkId > 0
              ? 'Quick Links'
              : chartTitle || t.displayName || t.chartName || t.title;
            const colClass = isCompact
              ? 'col-12 col-sm-6 col-xl-3'
              : `col-12 col-lg-${Math.min(12, Math.max(4, (t.colSpan || 4) * 2))}`;
            return (
              <div key={t.id ?? idx} className={colClass}>
                <div className="uko-card p-3 p-md-4 h-100">
                  {!isCompact && headerLabel && (
                    <div className="d-flex align-items-center justify-content-between gap-2 mb-3">
                      <div className="fw-bold" style={{ fontSize: '0.96rem', color: 'var(--uko-text)' }}>
                        {headerLabel}
                      </div>
                      {chartKindBadge && (
                        <span className="uko-pill-badge primary" style={{ fontSize: '0.68rem' }}>
                          {chartKindBadge}
                        </span>
                      )}
                    </div>
                  )}
                  {renderTileBody(t)}
                </div>
              </div>
            );
          })}
        </div>
      )}
    </div>
  );
};
