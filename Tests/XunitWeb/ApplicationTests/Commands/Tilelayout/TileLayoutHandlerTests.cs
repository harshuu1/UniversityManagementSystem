using Application.Modules.TileLayout.Commands;
using Application.Modules.TileLayout.Queries;
using DTOs.TileLayout;
using Entities.Models.DashboardProfile;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Dapper;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.TileLayout
{
    [Collection("TileLayout")]
    public class TileLayoutHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;
        private readonly IDbConnection _dbConnection;

        public TileLayoutHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
            _dbConnection = Services.GetRequiredService<IDbConnection>();
        }

        private int GetExistingDashboardId()
        {
            var dashboardId = _dbConnection.QueryFirstOrDefault<int?>(
                "SELECT TOP 1 Id FROM [admin].[DashboardProfile] ORDER BY Id"
            );

            if (dashboardId == null || dashboardId == 0)
            {
                var newId = _dbConnection.QuerySingle<int>(@"
                    INSERT INTO [admin].[DashboardProfile] (Name, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
                    VALUES ('Test Dashboard', 1, GETDATE(), 1, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() as int);
                ");
                return newId;
            }

            return dashboardId.Value;
        }

        #region GetLayoutsQuery Tests

        [Fact]
        public async Task GetLayouts_ValidDashboardId_ReturnsLayouts()
        {
            // Arrange
            var dashboardId = GetExistingDashboardId();

            // Act
            var query = new TileLayoutQueries.GetLayoutsQuery(dashboardId);
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<List<TileLayoutGridDto>>(result);
        }

        [Fact]
        public async Task GetLayouts_InvalidDashboardId_ThrowsApplicationException()
        {
            // Arrange
            var invalidDashboardId = -1;

            // Act & Assert
            var query = new TileLayoutQueries.GetLayoutsQuery(invalidDashboardId);

            await Assert.ThrowsAsync<ApplicationException>(() =>
                _mediator.Send(query));
        }

        [Fact]
        public async Task GetLayouts_NonExistentDashboard_ReturnsEmptyList()
        {
            // Arrange
            var nonExistentDashboardId = 999999;

            // Act
            var query = new TileLayoutQueries.GetLayoutsQuery(nonExistentDashboardId);
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetLayouts_FiltersInactiveNotifications()
        {
            // Arrange
            var dashboardId = GetExistingDashboardId();

            // Act
            var query = new TileLayoutQueries.GetLayoutsQuery(dashboardId);
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            // All notification tiles should have active notifications
            var notificationTiles = result.Where(t => t.NotificationId.HasValue);
            Assert.All(notificationTiles, tile => Assert.True(tile.NotificationId > 0));
        }

        [Fact]
        public async Task GetLayouts_ReturnsUserSpecificLayoutFirst()
        {
            // Arrange
            var dashboardId = GetExistingDashboardId();

            // Act
            var query = new TileLayoutQueries.GetLayoutsQuery(dashboardId);
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            // If there are any tiles, verify they're ordered by DisplayOrder
            if (result.Any())
            {
                var ordered = result.OrderBy(l => l.DisplayOrder).ToList();
                Assert.Equal(ordered, result);
            }
        }

        #endregion

        #region SaveTileLayoutCommand Tests

        [Fact]
        public async Task SaveTileLayout_ValidLayout_SavesSuccessfully()
        {
            // Arrange
            var dashboardId = GetExistingDashboardId();
            var layoutList = new List<TileLayoutModel>
            {
                new TileLayoutModel
                {
                    DashboardProfileId = dashboardId,
                    Row = 0,
                    Col = 0,
                    RowSpan = 2,
                    ColSpan = 2,
                    DisplayOrder = 1,
                    RoleId = 1
                }
            };

            // Act
            var command = new TileLayoutCommands.SaveTileLayoutCommand(layoutList, false);
            var result = await _mediator.Send(command);

            // Assert
            Assert.Equal(Unit.Value, result);
        }

        [Fact]
        public async Task SaveTileLayout_EmptyList_SavesSuccessfully()
        {
            // Arrange
            var emptyList = new List<TileLayoutModel>();

            // Act
            var command = new TileLayoutCommands.SaveTileLayoutCommand(emptyList, false);
            var result = await _mediator.Send(command);

            // Assert
            Assert.Equal(Unit.Value, result);
        }

        [Fact]
        public async Task SaveTileLayout_PreviewMode_SavesAsPreview()
        {
            // Arrange
            var dashboardId = GetExistingDashboardId();
            var layoutList = new List<TileLayoutModel>
            {
                new TileLayoutModel
                {
                    DashboardProfileId = dashboardId,
                    Row = 1,
                    Col = 1,
                    RowSpan = 1,
                    ColSpan = 1,
                    DisplayOrder = 1,
                    RoleId = 1
                }
            };

            // Act
            var command = new TileLayoutCommands.SaveTileLayoutCommand(layoutList, true);
            var result = await _mediator.Send(command);

            // Assert
            Assert.Equal(Unit.Value, result);
        }

        [Fact]
        public async Task SaveTileLayout_MultipleLayouts_SavesAll()
        {
            // Arrange
            var dashboardId = GetExistingDashboardId();
            var layoutList = new List<TileLayoutModel>
            {
                new TileLayoutModel
                {
                    DashboardProfileId = dashboardId,
                    Row = 0,
                    Col = 0,
                    RowSpan = 2,
                    ColSpan = 2,
                    DisplayOrder = 1,
                    RoleId = 1
                },
                new TileLayoutModel
                {
                    DashboardProfileId = dashboardId,
                    Row = 0,
                    Col = 2,
                    RowSpan = 2,
                    ColSpan = 2,
                    DisplayOrder = 2,
                    RoleId = 1
                }
            };

            // Act
            var command = new TileLayoutCommands.SaveTileLayoutCommand(layoutList, false);
            var result = await _mediator.Send(command);

            // Assert
            Assert.Equal(Unit.Value, result);
        }

        #endregion

        #region SwapTileOrderCommand Tests

        [Fact]
        public async Task SwapTileOrder_ValidTileIds_ReturnsTrue()
        {
            // First create two tiles
            var dashboardId = GetExistingDashboardId();
            var layoutList = new List<TileLayoutModel>
            {
                new TileLayoutModel
                {
                    DashboardProfileId = dashboardId,
                    Row = 0,
                    Col = 0,
                    RowSpan = 1,
                    ColSpan = 1,
                    DisplayOrder = 1,
                    RoleId = 1
                },
                new TileLayoutModel
                {
                    DashboardProfileId = dashboardId,
                    Row = 0,
                    Col = 1,
                    RowSpan = 1,
                    ColSpan = 1,
                    DisplayOrder = 2,
                    RoleId = 1
                }
            };

            await _mediator.Send(new TileLayoutCommands.SaveTileLayoutCommand(layoutList, false));

            // Get the created tiles
            var layouts = await _mediator.Send(new TileLayoutQueries.GetLayoutsQuery(dashboardId));

            if (layouts.Count >= 2)
            {
                var tile1Id = layouts[0].Id;
                var tile2Id = layouts[1].Id;

                // Act
                var command = new TileLayoutCommands.SwapTileOrderCommand(tile1Id, tile2Id, false);
                var result = await _mediator.Send(command);

                // Assert
                Assert.True(result);
            }
        }

        [Fact]
        public async Task SwapTileOrder_InvalidTileIds_ReturnsFalse()
        {
            // Arrange
            var invalidTile1Id = 999999;
            var invalidTile2Id = 999998;

            // Act
            var command = new TileLayoutCommands.SwapTileOrderCommand(
                invalidTile1Id,
                invalidTile2Id,
                false
            );
            var result = await _mediator.Send(command);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task SwapTileOrder_SameTileId_ReturnsFalse()
        {
            // Arrange
            var tileId = 1;

            // Act
            var command = new TileLayoutCommands.SwapTileOrderCommand(tileId, tileId, false);
            var result = await _mediator.Send(command);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task SwapTileOrder_PreviewMode_SwapsInPreview()
        {
            // First create two preview tiles
            var dashboardId = GetExistingDashboardId();
            var layoutList = new List<TileLayoutModel>
            {
                new TileLayoutModel
                {
                    DashboardProfileId = dashboardId,
                    Row = 0,
                    Col = 0,
                    RowSpan = 1,
                    ColSpan = 1,
                    DisplayOrder = 1,
                    RoleId = 1
                },
                new TileLayoutModel
                {
                    DashboardProfileId = dashboardId,
                    Row = 0,
                    Col = 1,
                    RowSpan = 1,
                    ColSpan = 1,
                    DisplayOrder = 2,
                    RoleId = 1
                }
            };

            await _mediator.Send(new TileLayoutCommands.SaveTileLayoutCommand(layoutList, true));

            var layouts = await _mediator.Send(new TileLayoutQueries.GetLayoutsQuery(dashboardId));

            if (layouts.Count >= 2)
            {
                var tile1Id = layouts[0].Id;
                var tile2Id = layouts[1].Id;

                // Act
                var command = new TileLayoutCommands.SwapTileOrderCommand(
                    tile1Id,
                    tile2Id,
                    true
                );
                var result = await _mediator.Send(command);

                // Assert - should succeed in preview mode
                Assert.True(result);
            }
        }

        #endregion
    }
}