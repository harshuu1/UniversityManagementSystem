using Application.Modules.DashboardProfile.Queries;
using Dapper;
using DTOs.DashboardProfiles;
using Entities.Models.Auth;
using Entities.Models.DashboardProfile;
using Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class DashboardProfileRepository(DbContext context, UserInfo userInfo) : IDashboardProfile
    {
        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #region GET

        public async Task<IEnumerable<DashboardProfileModel>> GetAll()
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<DashboardProfileModel>(
                DashboardProfileSQLQuery.GetAll
            );
        }

        public async Task<DashboardProfileDTO?> GetById(int id)
        {
            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                DashboardProfileSQLQuery.GetById,
                new { Id = id }
            );

            var profile = await multi.ReadFirstOrDefaultAsync<DashboardProfileDTO>();
            if (profile == null)
                return null;

            profile.RoleId = (await multi.ReadAsync<int>()).ToList();
            profile.ChartConfigurationId = (await multi.ReadAsync<int>()).ToList();
            profile.KpiId = (await multi.ReadAsync<int>()).ToList();
            profile.NotificationId = (await multi.ReadAsync<int>()).ToList();
            profile.LinkId = (await multi.ReadAsync<int>()).ToList();
            profile.NotificationGridIds = (await multi.ReadAsync<int>()).ToList();
            profile.KpiGridIds = (await multi.ReadAsync<int>()).ToList();

            return profile;
        }

        public async Task<List<DashboardUsage>> GetUsage(int dashboardId)
        {
            using var connection = _context.CreateConnection();

            var charts = (await connection.QueryAsync<DashboardUsage>(
                DashboardProfileSQLQuery.GetDashboardUsageCharts,
                new { dashboardId }
            )).ToList();

            var notifications = (await connection.QueryAsync<DashboardUsage>(
                DashboardProfileSQLQuery.GetDashboardUsageNotificationsFromTile,
                new { dashboardId }
            )).ToList();

            var notificationGrids = (await connection.QueryAsync<DashboardUsage>(
                DashboardProfileSQLQuery.GetDashboardUsageNotificationGrid,
                new { dashboardId }
            )).ToList();

            var links = (await connection.QueryAsync<DashboardUsage>(
                DashboardProfileSQLQuery.GetDashboardUsageLinks,
                new { dashboardId }
            )).ToList();

            var kpis = (await connection.QueryAsync<DashboardUsage>(
                DashboardProfileSQLQuery.GetDashboardUsageKpisFromTile,
                new { dashboardId }
            )).ToList();

            var kpiGrids = (await connection.QueryAsync<DashboardUsage>(
                DashboardProfileSQLQuery.GetDashboardUsageKpiGrid,
                new { dashboardId }
            )).ToList();

            var roles = (await connection.QueryAsync<DashboardUsage>(
                DashboardProfileSQLQuery.GetDashboardUsageRoles,
                new { dashboardId }
            )).ToList();

            List<DashboardUsage> ProcessList(List<DashboardUsage> list, int maxVisible = 3)
            {
                if (list == null || list.Count == 0)
                    return list!;

                if (list.Count > maxVisible)
                {
                    int remaining = list.Count - maxVisible;
                    var visibleList = list.Take(maxVisible).ToList();

                    visibleList.Add(new DashboardUsage
                    {
                        Name = $"+{remaining} more...",
                        Type = list.First().Type
                    });

                    return visibleList;
                }

                return list;
            }

            return ProcessList(charts)
                .Concat(ProcessList(notifications))
                .Concat(ProcessList(notificationGrids))
                .Concat(ProcessList(links))
                .Concat(ProcessList(kpis))
                .Concat(ProcessList(kpiGrids))
                .Concat(ProcessList(roles))
                .ToList();
        }

        /// Determines whether a dashboard profile with the given name already exists.
        public async Task<bool> IsDashboardProfileExistsAsync(string name, int id)
        {
            using var connection = _context.CreateConnection();

            int count = await connection.ExecuteScalarAsync<int>(DashboardProfileSQLQuery.CheckDashboardProfileExists,new { Name = name, Id = id });

            return count > 0;
        }


        #endregion

        #region PUT & POST
        public async Task<int> Create(DashboardProfileModel profile)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                profile.CREATEDBY = _userInfo.UserId;
                profile.CREATEDDATE = DateTime.UtcNow;

                var dashboardProfileId = await connection.ExecuteScalarAsync<int>(
                    DashboardProfileSQLQuery.InsertDashboardProfile,
                    new
                    {
                        profile.Name,
                        profile.Description,
                        profile.CREATEDBY,
                        profile.CREATEDDATE
                    },
                    transaction
                );

                if (profile.RoleId != null && profile.RoleId.Any())
                {
                    await AssignRolesToProfile(
                        connection,
                        transaction,
                        dashboardProfileId,
                        profile.RoleId
                    );
                }

                await InsertDashboardMappings(
                    connection,
                    transaction,
                    dashboardProfileId,
                    profile
                );

                var tilesToInsert = BuildTilesToInsert(profile);

                await InsertTileLayouts(
                    connection,
                    transaction,
                    dashboardProfileId,
                    tilesToInsert,
                    profile.RoleId
                );

                transaction.Commit();
                return dashboardProfileId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> Update(DashboardProfileModel profile)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                profile.MODIFIEDBY = _userInfo.UserId;
                profile.MODIFIEDDATE = DateTime.UtcNow;

                await connection.ExecuteAsync(
                    DashboardProfileSQLQuery.UpdateDashboardProfile,
                    new
                    {
                        profile.Name,
                        profile.Description,
                        ModifiedBy = profile.MODIFIEDBY,
                        ModifiedDate = profile.MODIFIEDDATE,
                        profile.Id
                    },
                    transaction
                );

                if (profile.RoleId != null && profile.RoleId.Any())
                {
                    await AssignRolesToProfile(
                        connection,
                        transaction,
                        profile.Id,
                        profile.RoleId
                    );
                }

                await DeleteDashboardMappings(
                    connection,
                    transaction,
                    profile.Id
                );

                await InsertDashboardMappings(
                    connection,
                    transaction,
                    profile.Id,
                    profile
                );

                await DeleteAllTileLayouts(
                     connection,
                     transaction,
                     profile.Id
                 );

                var tilesToInsert = BuildTilesToInsert(profile);

                // Always insert base tiles (RoleId = NULL)
                await InsertTileLayouts(
                    connection,
                    transaction,
                    profile.Id,
                    tilesToInsert,
                    null  // Pass null to create base tiles
                );

                // If roles exist, also insert role-specific tiles
                bool hasRoles = profile.RoleId != null && profile.RoleId.Any();
                if (hasRoles)
                {
                    await InsertTileLayouts(
                        connection,
                        transaction,
                        profile.Id,
                        tilesToInsert,
                        profile.RoleId
                    );
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        #endregion

        #region DELETE
        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            await ((SqlConnection)connection).OpenAsync();

            using var transaction = connection.BeginTransaction();
            try
            {
                await connection.ExecuteAsync(DashboardProfileSQLQuery.DeleteDashboardChartConfiguration, new { Id = id }, transaction);
                await connection.ExecuteAsync(DashboardProfileSQLQuery.DeleteDashboardLink, new { Id = id }, transaction);
                await connection.ExecuteAsync(DashboardProfileSQLQuery.DeleteDashboardNotificationGrid, new { Id = id }, transaction);
                await connection.ExecuteAsync(DashboardProfileSQLQuery.DeleteDashboardKpiGrid, new { Id = id }, transaction);
                await connection.ExecuteAsync(DashboardProfileSQLQuery.DeleteTileLayout, new { Id = id }, transaction);

                var rows = await connection.ExecuteAsync(
                    DashboardProfileSQLQuery.DeleteDashboardProfile,
                    new { Id = id },
                    transaction);

                transaction.Commit();
                return rows > 0;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        #endregion

        #region DashboardProfile Helpers

        private static List<dynamic> BuildTilesToInsert(DashboardProfileModel profile)
        {
            var tilesToInsert = new List<dynamic>();

            // Chart tiles
            if (profile.ChartConfigurationId != null)
            {
                foreach (var chartId in profile.ChartConfigurationId.Where(id => id != 0))
                {
                    tilesToInsert.Add(new
                    {
                        ChartConfigurationId = chartId,
                        NotificationId = (int?)null,
                        KpiId = (int?)null,
                        LinkId = (int?)null,
                        IsNotificationGrid = false,
                        IsKpiGrid = false
                    });
                }
            }

            // KPI tiles
            if (profile.KpiId != null)
            {
                foreach (var kpiId in profile.KpiId.Where(id => id != 0))
                {
                    tilesToInsert.Add(new
                    {
                        ChartConfigurationId = (int?)null,
                        NotificationId = (int?)null,
                        KpiId = kpiId,
                        LinkId = (int?)null,
                        IsNotificationGrid = false,
                        IsKpiGrid = false
                    });
                }
            }

            // Notification tiles
            if (profile.NotificationId != null)
            {
                foreach (var notificationId in profile.NotificationId.Where(id => id != 0))
                {
                    tilesToInsert.Add(new
                    {
                        ChartConfigurationId = (int?)null,
                        NotificationId = notificationId,
                        KpiId = (int?)null,
                        LinkId = (int?)null,
                        IsNotificationGrid = false,
                        IsKpiGrid = false
                    });
                }
            }

            // Link tile (only first)
            if (profile.LinkId != null && profile.LinkId.Any(id => id != 0))
            {
                var firstLinkId = profile.LinkId.First(id => id != 0);

                tilesToInsert.Add(new
                {
                    ChartConfigurationId = (int?)null,
                    NotificationId = (int?)null,
                    KpiId = (int?)null,
                    LinkId = firstLinkId,
                    IsNotificationGrid = false,
                    IsKpiGrid = false
                });
            }

            // NotificationGrid tile
            if (profile.NotificationGridIds != null && profile.NotificationGridIds.Any(id => id != 0))
            {
                tilesToInsert.Add(new
                {
                    ChartConfigurationId = (int?)null,
                    NotificationId = (int?)null,
                    KpiId = (int?)null,
                    LinkId = (int?)null,
                    IsNotificationGrid = true,
                    IsKpiGrid = false
                });
            }

            // KpiGrid tile
            if (profile.KpiGridIds != null && profile.KpiGridIds.Any(id => id != 0))
            {
                tilesToInsert.Add(new
                {
                    ChartConfigurationId = (int?)null,
                    NotificationId = (int?)null,
                    KpiId = (int?)null,
                    LinkId = (int?)null,
                    IsNotificationGrid = false,
                    IsKpiGrid = true
                });
            }

            return tilesToInsert;
        }

        private async Task InsertTileLayouts(IDbConnection connection,IDbTransaction transaction,int dashboardProfileId,List<dynamic> tilesToInsert,IEnumerable<int>? roleIds)
        {
            int row = 0, col = 0;
            const int maxCols = 6;
            const int tileWidth = 2;
            int currentDisplayOrder = 1;

            foreach (var tile in tilesToInsert)
            {
                bool isCompactMetric = (tile.KpiId != null || tile.NotificationId != null)
                    && !((bool)(tile.IsNotificationGrid ?? false))
                    && !((bool)(tile.IsKpiGrid ?? false));
                int tileHeight = isCompactMetric ? 2 : 3;

                if (col + tileWidth > maxCols)
                {
                    col = 0;
                    row += 3;
                }

                if (roleIds != null && roleIds.Any())
                {
                    foreach (var roleId in roleIds)
                    {
                        await connection.ExecuteAsync(
                            DashboardProfileSQLQuery.InsertTileLayout,
                            new
                            {
                                DashboardProfileId = dashboardProfileId,
                                tile.ChartConfigurationId,
                                tile.NotificationId,
                                tile.KpiId,
                                tile.LinkId,
                                Row = row,
                                Col = col,
                                RowSpan = tileHeight,
                                ColSpan = tileWidth,
                                DisplayOrder = currentDisplayOrder,
                                RoleId = roleId,
                                tile.IsNotificationGrid,
                                tile.IsKpiGrid
                            },
                            transaction
                        );
                    }
                }
                else
                {
                    await connection.ExecuteAsync(
                        DashboardProfileSQLQuery.InsertTileLayout,
                        new
                        {
                            DashboardProfileId = dashboardProfileId,
                            tile.ChartConfigurationId,
                            tile.NotificationId,
                            tile.KpiId,
                            tile.LinkId,
                            Row = row,
                            Col = col,
                            RowSpan = tileHeight,
                            ColSpan = tileWidth,
                            DisplayOrder = currentDisplayOrder,
                            RoleId = (int?)null,
                            tile.IsNotificationGrid,
                            tile.IsKpiGrid
                        },
                        transaction
                    );
                }

                currentDisplayOrder++;
                col += tileWidth;
            }
        }

        private async Task InsertDashboardMappings(IDbConnection connection,IDbTransaction transaction,int dashboardProfileId,DashboardProfileModel profile)
        {
            var insertMap = new (string Query, IEnumerable<int> Ids)[]
            {
        (DashboardProfileSQLQuery.InsertDashboardChartConfiguration, profile.ChartConfigurationId),
        (DashboardProfileSQLQuery.InsertDashboardLink, profile.LinkId),
        (DashboardProfileSQLQuery.InsertDashboardNotificationGrid, profile.NotificationGridIds!),
        (DashboardProfileSQLQuery.InsertDashboardKpiGrid, profile.KpiGridIds!)
            };

            foreach (var (query, ids) in insertMap)
            {
                foreach (var id in ids ?? Enumerable.Empty<int>())
                {
                    await connection.ExecuteAsync(
                        query,
                        new { DashboardProfileId = dashboardProfileId, Id = id },
                        transaction
                    );
                }
            }
        }

        private async Task AssignRolesToProfile(IDbConnection connection,IDbTransaction transaction,int dashboardProfileId,IEnumerable<int> roleIds)
        {
            foreach (var roleId in roleIds)
            {
                var oldProfileId = await connection.QueryFirstOrDefaultAsync<int?>(
                    DashboardProfileSQLQuery.GetRoleDashboardProfileId,
                    new { Id = roleId },
                    transaction
                );

                if (oldProfileId.HasValue)
                {
                    await connection.ExecuteAsync(
                        DashboardProfileSQLQuery.ClearTileLayoutRole,
                        new { RoleId = roleId, OldProfileId = oldProfileId.Value },
                        transaction
                    );
                }

                await connection.ExecuteAsync(
                    DashboardProfileSQLQuery.UpdateRoleDashboardProfile,
                    new { DashboardProfileId = dashboardProfileId, RoleId = roleId },
                    transaction
                );
            }
        }

        private async Task DeleteDashboardMappings(IDbConnection connection,IDbTransaction transaction,int dashboardProfileId)
        {
            await connection.ExecuteAsync(
                DashboardProfileSQLQuery.DeleteDashboardChartConfiguration,
                new { Id = dashboardProfileId },
                transaction
            );

            await connection.ExecuteAsync(
                DashboardProfileSQLQuery.DeleteDashboardLink,
                new { Id = dashboardProfileId },
                transaction
            );

            await connection.ExecuteAsync(
                DashboardProfileSQLQuery.DeleteDashboardNotificationGrid,
                new { Id = dashboardProfileId },
                transaction
            );

            await connection.ExecuteAsync(
                DashboardProfileSQLQuery.DeleteDashboardKpiGrid,
                new { Id = dashboardProfileId },
                transaction
            );
        }

        private async Task DeleteAllTileLayouts(IDbConnection connection, IDbTransaction transaction, int dashboardProfileId)
        {
            // Delete customized user tiles (OriginalTileId IS NOT NULL)
            await connection.ExecuteAsync(
                DashboardProfileSQLQuery.DeleteTileLayoutOriginal,
                new { DashboardProfileId = dashboardProfileId },
                transaction
            );

            // Delete ALL base tiles (both with and without RoleId)
            await connection.ExecuteAsync(
                DashboardProfileSQLQuery.DeleteAllTileLayouts,
                new { DashboardProfileId = dashboardProfileId },
                transaction
            );
        }

        #endregion
    }

}
