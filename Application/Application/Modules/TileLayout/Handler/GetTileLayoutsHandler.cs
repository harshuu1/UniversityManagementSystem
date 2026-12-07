using Application.Modules.TileLayout.Queries;
using DTOs.TileLayout;
using Entities.Models.Auth;
using Entities.Models.DashboardProfile;
using Entities.Models.Notification;
using Interfaces;
using MediatR;
using NotificationService = Interfaces.INotification;

namespace Application.Modules.TileLayout.Handler
{
    public class GetTileLayoutsHandler(ITileLayout repository,NotificationService notificationRepo,IDynamicQuery dynamicQuery,IKpi kpi, IUserInfo userInfo) : IRequestHandler<TileLayoutQueries.GetLayoutsQuery, List<TileLayoutGridDto>>
    {
        private readonly ITileLayout _repository = repository;
        private readonly NotificationService _notificationRepo = notificationRepo;
        private readonly IDynamicQuery _dynamicQuery = dynamicQuery;
        private readonly IKpi _kpi = kpi;
        private readonly IUserInfo _userInfo = userInfo;

        public async Task<List<TileLayoutGridDto>> Handle(TileLayoutQueries.GetLayoutsQuery request,CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (request.DashboardId < 0)
                throw new ApplicationException("Invalid dashboard ID.");

            var repoResult = await _repository.GetLayouts(request.DashboardId);

            // STEP 2: deduplicate
            var allLayouts = repoResult?.Where(l => l != null).ToList() ?? new List<TileLayoutGridDto>();

            if (allLayouts.Count == 0)
                return [];
            var layouts = allLayouts
                .GroupBy(l => new
                {
                    l.DashboardProfileId,
                    l.ChartConfigurationId,
                    l.KpiId,
                    l.NotificationId,
                    l.LinkId,
                    l.IsKpiGrid,
                    l.IsNotificationGrid
                })
                .Select(g =>
                    g.FirstOrDefault(x => x.UserId == _userInfo.UserId)
                    ?? g.FirstOrDefault(x => x.UserId == null && x.RoleId == _userInfo.RoleId)
                    ?? g.FirstOrDefault(x => x.UserId == null))
                .Where(x => x != null)
                .OrderBy(l => l.DisplayOrder)
                .ThenBy(l => l.Id)
                .ToList();

            if (layouts.Count == 0)
                return [];

            // Load active notifications 
            var dashboardProfileId = layouts
                .Select(l => l.DashboardProfileId)
                .FirstOrDefault(id => id > 0);

            var activeNotifications = dashboardProfileId > 0
                ? await _notificationRepo.GetActiveForToday(dashboardProfileId)
                : new List<NotificationModel>();

            var activeNotificationIds = activeNotifications?
                .Select(n => n.ID)
                .ToHashSet()
                ?? new HashSet<int>();

            layouts = layouts
                .Where(l =>
                {
                    if (l.IsNotificationGrid) //  Notification GRID tile
                    {
                        if (string.IsNullOrWhiteSpace(l.GridNotificationIds))
                            return false; //  remove empty grid tile

                        var gridIds = l.GridNotificationIds
                            .Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(id => int.TryParse(id, out var val) ? val : 0)
                            .Where(val => val > 0);

                        return gridIds.Any(id => activeNotificationIds.Contains(id));
                    }

                    if (l.NotificationId is > 0) //  Normal notification tile
                    {
                        return activeNotificationIds.Contains(l.NotificationId.Value);
                    }

                    return true;
                })
                .ToList();

            // STEP 4: resolve counts
            if (layouts.Count == 0)
                return [];

            // Resolve counts 
            foreach (var layout in layouts)
            {
                layout.QueryCount = 0;
                layout.KpiCount = "0";
                try
                {
                    if (!string.IsNullOrWhiteSpace(layout.DynamicQuery))
                    {
                        layout.QueryCount = await _dynamicQuery.ExecuteQueryCountAsync(layout.DynamicQuery);
                    }
                    else if (!string.IsNullOrWhiteSpace(layout.KPIQuery)
                             && layout.KpiId is > 0)
                    {
                        var result = await _kpi.GetActualValue(layout.KpiId.Value);
                        layout.KpiCount =
                            result?.ActualValue?.ToString() ?? "0";
                    }
                }
                catch
                {
                    layout.QueryCount = 0;
                    layout.KpiCount = "0";
                }
            }

            // Final DTO Mapping
            // Final DTO Mapping - Return ALL Grid Properties
            return layouts.Select(layout => new TileLayoutGridDto
            {
                Id = layout.Id,DashboardProfileId = layout.DashboardProfileId,
                ChartConfigurationId = layout.ChartConfigurationId, NotificationId = layout.NotificationId,
                KpiId = layout.KpiId, Row = layout.Row,
                Col = layout.Col, RowSpan = layout.RowSpan,
                ColSpan = layout.ColSpan, DisplayOrder = layout.DisplayOrder,
                UserId = layout.UserId, RoleId = layout.RoleId,
                IsNotificationGrid = layout.IsNotificationGrid,
                IsKpiGrid = layout.IsKpiGrid, NotificationName = layout.NotificationName,
                KpiName = layout.KpiName, QueryCount = layout.QueryCount,
                KPIQuery = layout.KPIQuery, KpiCount = layout.KpiCount,
                DynamicQuery = layout.DynamicQuery, ChartName = layout.ChartName,
                DisplayName = layout.DisplayName, NotificationTitle = layout.NotificationTitle,
                KpiStatus = layout.KpiStatus, GoalValue = layout.GoalValue,
                Threshold = layout.Threshold, IconName = layout.IconName,
                OriginalTileId = layout.OriginalTileId, LinkId = layout.LinkId,
                LinkName = layout.LinkName, LinkUrl = layout.LinkUrl,
                LinkToolTip = layout.LinkToolTip, Links = layout.Links,
                GridKpiIds = layout.GridKpiIds, GridNotificationIds = layout.GridNotificationIds
            }).ToList();
        }
    }
}
