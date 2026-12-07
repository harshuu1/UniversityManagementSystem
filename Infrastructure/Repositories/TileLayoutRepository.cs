using Application.Modules.TileLayout.Queries;
using Dapper;
using DTOs.TileLayout;
using Entities.Models.Auth;
using Entities.Models.DashboardProfile;
using Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class TileLayoutRepository(DbContext context, UserInfo userInfo) : ITileLayout
    {
        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET
        public async Task<IEnumerable<TileLayoutGridDto>> GetLayouts(int dashboardId)
        {
            using var connection = _context.CreateConnection();

            // Get first RoleId for the Dashboard
            int firstRoleId = await connection.ExecuteScalarAsync<int>(
                TileLayoutSQLQuery.GetFirstRoleIdForDashboard,
                new { DashboardId = dashboardId }
            );

            string Opertor = (firstRoleId > 0) ? "AND" : "OR";

            // Base SELECT
            string query = TileLayoutSQLQuery.GetLayoutsBase;

            if (dashboardId == 0)
            {
                query += TileLayoutSQLQuery.GetLayoutsForAdministrator;
            }
            else
            {
                query += @$"
                    WHERE 
                        TL.DashboardProfileId = @DashboardId
                        AND (TL.UserId IS NULL)
                        {Opertor} TL.RoleId = @FirstRoleId
                    ORDER BY 
                        CASE WHEN TL.UserId = @UserId THEN 0 ELSE 1 END,
                        TL.DisplayOrder;";
                                }

            // Return RAW rows (NO LOGIC)
            return await connection.QueryAsync<TileLayoutGridDto>(
                query,
                new
                {
                    _userInfo.RoleId,
                    _userInfo.UserId,
                    DashboardId = dashboardId,
                    FirstRoleId = firstRoleId
                }
            );
        }

        #endregion

        #region SWAP TILE ORDER
        public async Task<bool> SwapOrder(int tileId1, int tileId2, bool isPreviewDashboard)
        {
            using var connection = _context.CreateConnection();
            if (connection is SqlConnection sqlConnection)
                await sqlConnection.OpenAsync();
            else
                connection.Open();

            using var transaction = connection.BeginTransaction();
            try
            {
                if (isPreviewDashboard)
                {
                    // Get the two preview tiles (base layout — could have RoleId or not)
                    var tiles = (await connection.QueryAsync<(int Id, int DisplayOrder, int DashboardProfileId, int? RoleId)>(
                        TileLayoutSQLQuery.GetTilesForSwap,
                        new { A = tileId1, B = tileId2 },
                        transaction
                    )).ToList();

                    if (tiles.Count != 2)
                        throw new InvalidOperationException("Both tile IDs must exist in the preview layout (UserId IS NULL).");

                    var t1 = tiles.First(x => x.Id == tileId1);
                    var t2 = tiles.First(x => x.Id == tileId2);

                    if (t1.DashboardProfileId != t2.DashboardProfileId)
                        throw new InvalidOperationException("Tiles belong to different dashboard profiles.");

                    int dashboardProfileId = t1.DashboardProfileId;
                    int originalOrder1 = t1.DisplayOrder;
                    int originalOrder2 = t2.DisplayOrder;
                    int? baseRoleId = t1.RoleId;

                    // Swap the two base tiles first (whatever RoleId they have)
                    await connection.ExecuteAsync(
                        TileLayoutSQLQuery.UpdateTileDisplayOrder,
                        new { DisplayOrder = originalOrder2, Id = t1.Id },
                        transaction
                    );

                    await connection.ExecuteAsync(
                        TileLayoutSQLQuery.UpdateTileDisplayOrder,
                        new { DisplayOrder = originalOrder1, Id = t2.Id },
                        transaction
                    );

                    // Get all roleIds for this dashboard (include nulls)
                    var roleIds = (await connection.QueryAsync<int?>(
                        TileLayoutSQLQuery.GetDistinctRoleIdsForDashboard,
                        new { DashboardProfileId = dashboardProfileId },
                        transaction
                    )).ToList();

                    // Apply same swap to all roles EXCEPT the one already updated
                    foreach (var roleId in roleIds)
                    {
                        // Skip the role that was already updated in step 2
                        if (roleId == baseRoleId)
                            continue;

                        var roleTiles = (await connection.QueryAsync<(int Id, int DisplayOrder)>(
                            TileLayoutSQLQuery.GetRoleTilesForSwap,
                            new
                            {
                                DashboardProfileId = dashboardProfileId,
                                RoleId = roleId,
                                Order1 = originalOrder1,
                                Order2 = originalOrder2
                            },
                            transaction
                        )).ToList();

                        if (roleTiles.Count == 2)
                        {
                            var r1 = roleTiles.First(x => x.DisplayOrder == originalOrder1);
                            var r2 = roleTiles.First(x => x.DisplayOrder == originalOrder2);

                            // Apply same directional swap
                            await connection.ExecuteAsync(
                                TileLayoutSQLQuery.UpdateTileDisplayOrder,
                                new { DisplayOrder = originalOrder2, Id = r1.Id },
                                transaction
                            );
                            await connection.ExecuteAsync(
                                TileLayoutSQLQuery.UpdateTileDisplayOrder,
                                new { DisplayOrder = originalOrder1, Id = r2.Id },
                                transaction
                            );
                        }
                        // If role missing one of the tiles — skip gracefully
                    }
                }
                else
                {
                    // Existing user-specific cloning and swap logic
                    var userTileId1 = await EnsureUserSpecificRowAsync(connection, transaction, tileId1);
                    var userTileId2 = await EnsureUserSpecificRowAsync(connection, transaction, tileId2);

                    var rows = (await connection.QueryAsync<(int Id, int DisplayOrder)>(
                        TileLayoutSQLQuery.GetTileDisplayOrdersForSwap,
                        new { A = userTileId1, B = userTileId2 },
                        transaction
                    )).ToList();

                    if (rows.Count != 2)
                        throw new InvalidOperationException("Both tile IDs must exist to perform swap.");

                    var t1 = rows.First(r => r.Id == userTileId1);
                    var t2 = rows.First(r => r.Id == userTileId2);

                    await connection.ExecuteAsync(
                        TileLayoutSQLQuery.UpdateTileDisplayOrder,
                        new { DisplayOrder = t2.DisplayOrder, Id = t1.Id },
                        transaction
                    );
                    await connection.ExecuteAsync(
                        TileLayoutSQLQuery.UpdateTileDisplayOrder,
                        new { DisplayOrder = t1.DisplayOrder, Id = t2.Id },
                        transaction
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

        #region SAVE LAYOUT
        public async Task SaveLayout(List<TileLayoutModel> layouts, bool isPreview)
        {
            using var connection = _context.CreateConnection();
            if (connection is SqlConnection sqlConnection)
                await sqlConnection.OpenAsync();
            else
                connection.Open();

            using var transaction = connection.BeginTransaction();
            try
            {
                if (isPreview)
                {
                    // Preview mode -> update base layout and sync sibling role templates by widget identity
                    foreach (var l in layouts)
                    {
                        await connection.ExecuteAsync(
                            TileLayoutSQLQuery.UpdateBaseTileLayout,
                            new
                            {
                                l.Row,
                                l.Col,
                                l.RowSpan,
                                l.ColSpan,
                                l.DisplayOrder,
                                Id = l.Id
                            },
                            transaction
                        );

                        var tileInfo = await connection.QueryFirstOrDefaultAsync<TileLayoutModel>(
                            TileLayoutSQLQuery.GetTileInfoForPreview,
                            new { l.Id },
                            transaction
                        );

                        if (tileInfo == null || tileInfo.DashboardProfileId == 0)
                            continue;

                        var roleIds = (await connection.QueryAsync<int?>(
                            TileLayoutSQLQuery.GetDistinctRoleIdsForPreview,
                            new { DashboardProfileId = tileInfo.DashboardProfileId },
                            transaction
                        )).ToList();

                        foreach (var roleId in roleIds)
                        {
                            if (roleId == tileInfo.RoleId)
                                continue;

                            await connection.ExecuteAsync(
                                TileLayoutSQLQuery.UpdateRoleTileLayout,
                                new
                                {
                                    l.Row,
                                    l.Col,
                                    l.RowSpan,
                                    l.ColSpan,
                                    l.DisplayOrder,
                                    tileInfo.DashboardProfileId,
                                    RoleId = roleId,
                                    tileInfo.ChartConfigurationId,
                                    tileInfo.NotificationId,
                                    tileInfo.KpiId,
                                    tileInfo.LinkId,
                                    tileInfo.IsNotificationGrid,
                                    tileInfo.IsKpiGrid
                                },
                                transaction
                            );
                        }
                    }
                }
                else if (layouts.Any())
                {
                    // Live NotificationDisplay mode -> clone per user per dashboard if needed, then update user rows
                    var firstTile = await connection.QueryFirstOrDefaultAsync<TileLayoutModel>(
                        TileLayoutSQLQuery.GetTileById,
                        new { layouts.First().Id },
                        transaction
                    );

                    int targetDashboardProfileId = firstTile?.DashboardProfileId
                        ?? layouts.FirstOrDefault(x => x.DashboardProfileId > 0)?.DashboardProfileId
                        ?? 0;

                    if (targetDashboardProfileId > 0)
                    {
                        var userHasTiles = await connection.QuerySingleAsync<int>(
                            TileLayoutSQLQuery.CheckUserHasTiles,
                            new { _userInfo.UserId, DashboardProfileId = targetDashboardProfileId },
                            transaction
                        ) > 0;

                        if (!userHasTiles)
                        {
                            var defaultTiles = (await connection.QueryAsync<TileLayoutModel>(
                                TileLayoutSQLQuery.GetDefaultTilesForDashboard,
                                new { DashboardProfileId = targetDashboardProfileId, RoleId = _userInfo.RoleId },
                                transaction
                            )).ToList();

                            if (defaultTiles.Any())
                            {
                                var tilesToInsert = defaultTiles.Select(tile => new
                                {
                                    tile.DashboardProfileId,
                                    tile.ChartConfigurationId,
                                    tile.NotificationId,
                                    tile.KpiId,
                                    tile.Row,
                                    tile.Col,
                                    tile.RowSpan,
                                    tile.ColSpan,
                                    tile.DisplayOrder,
                                    UserId = _userInfo.UserId,
                                    RoleId = _userInfo.RoleId,
                                    tile.LinkId,
                                    tile.IsNotificationGrid,
                                    tile.IsKpiGrid,
                                    OriginalTileId = tile.Id
                                }).ToList();

                                await connection.ExecuteAsync(
                                    TileLayoutSQLQuery.BulkInsertUserTiles,
                                    tilesToInsert,
                                    transaction
                                );
                            }
                        }
                    }

                    foreach (var l in layouts)
                    {
                        var userTile = await connection.QueryFirstOrDefaultAsync<TileLayoutModel>(
                            TileLayoutSQLQuery.GetUserTileByIdOrOriginal,
                            new { l.Id, _userInfo.UserId },
                            transaction
                        );

                        int targetUserTileId = userTile?.Id ?? await EnsureUserSpecificRowAsync(connection, transaction, l.Id);

                        await connection.ExecuteAsync(
                            TileLayoutSQLQuery.UpdateUserTileLayout,
                            new
                            {
                                l.Row,
                                l.Col,
                                l.RowSpan,
                                l.ColSpan,
                                l.DisplayOrder,
                                Id = targetUserTileId,
                                _userInfo.UserId
                            },
                            transaction
                        );
                    }
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        #endregion

        #region PRIVATE HELPER METHODS
        private async Task<int> EnsureUserSpecificRowAsync(IDbConnection connection, IDbTransaction transaction, int sourceTileId)
        {
            var source = await connection.QueryFirstOrDefaultAsync<TileLayoutModel>(
                TileLayoutSQLQuery.GetTileById,
                new { Id = sourceTileId },
                transaction
            );

            if (source == null)
                throw new InvalidOperationException($"Tile {sourceTileId} not found.");

            if (source.UserId != null && source.UserId == _userInfo.UserId)
                return source.Id;

            var existingUserRow = await connection.QueryFirstOrDefaultAsync<TileLayoutModel>(
                TileLayoutSQLQuery.GetTileByOriginalTileId,
                new { Original = source.Id, UserId = _userInfo.UserId },
                transaction
            );

            if (existingUserRow != null)
                return existingUserRow.Id;

            var userHasTilesForDashboard = await connection.QuerySingleAsync<int>(
                TileLayoutSQLQuery.GetUserTileCount,
                new { UserId = _userInfo.UserId, DashboardProfileId = source.DashboardProfileId },
                transaction
            ) > 0;

            if (!userHasTilesForDashboard)
            {
                var defaultTiles = (await connection.QueryAsync<TileLayoutModel>(
                    TileLayoutSQLQuery.GetDefaultTilesForDashboard,
                    new { DashboardProfileId = source.DashboardProfileId, RoleId = _userInfo.RoleId },
                    transaction
                )).ToList();

                if (defaultTiles.Any())
                {
                    var tilesToInsert = defaultTiles.Select(tile => new
                    {
                        tile.DashboardProfileId,
                        tile.ChartConfigurationId,
                        tile.NotificationId,
                        tile.KpiId,
                        tile.Row,
                        tile.Col,
                        tile.RowSpan,
                        tile.ColSpan,
                        tile.DisplayOrder,
                        UserId = _userInfo.UserId,
                        tile.RoleId,
                        tile.LinkId,
                        OriginalTileId = tile.Id,
                        tile.IsNotificationGrid,
                        tile.IsKpiGrid
                    }).ToList();

                    await connection.ExecuteAsync(
                        TileLayoutSQLQuery.BulkInsertUserTiles,
                        tilesToInsert,
                        transaction
                    );

                    var userVersion = await connection.QueryFirstOrDefaultAsync<TileLayoutModel>(
                        TileLayoutSQLQuery.GetTileByOriginalTileId,
                        new { Original = source.Id, UserId = _userInfo.UserId },
                        transaction
                    );

                    if (userVersion != null)
                        return userVersion.Id;
                }
            }

            var newId = await connection.ExecuteScalarAsync<int>(
                TileLayoutSQLQuery.InsertUserTile,
                new
                {
                    DashboardProfileId = source.DashboardProfileId,
                    ChartConfigurationId = source.ChartConfigurationId,
                    NotificationId = source.NotificationId,
                    KpiId = source.KpiId,
                    Row = source.Row,
                    Col = source.Col,
                    RowSpan = source.RowSpan,
                    ColSpan = source.ColSpan,
                    DisplayOrder = source.DisplayOrder,
                    UserId = _userInfo.UserId,
                    RoleId = source.RoleId,
                    LinkId = source.LinkId,
                    OriginalTileId = source.Id,
                    IsNotificationGrid = source.IsNotificationGrid,
                    IsKpiGrid = source.IsKpiGrid
                },
                transaction
            );

            return newId;
        }

        #endregion
    }
}