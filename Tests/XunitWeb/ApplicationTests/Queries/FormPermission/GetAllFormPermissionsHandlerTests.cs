using Application.Modules.FormPermission.Queries;
using Entities.Models.FormPermission;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.FormPermission
{
    [Collection("FormPermission")]
    public class GetAllFormPermissionsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllFormPermissionsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Get All FormPermissions - Data Exists

        [Fact]
        public async Task GetAllFormPermissions_ShouldReturnData()
        {
            // Arrange
            var query = new FormPermissionQueries.GetAllFormPermissionsQuery();

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<List<FormPermissionModel>>(result);
        }

        #endregion

        #region 2 Get All FormPermissions - Not Empty (If Seeded)

        [Fact]
        public async Task GetAllFormPermissions_WhenDataExists_ShouldNotBeEmpty()
        {
            // Arrange
            var query = new FormPermissionQueries.GetAllFormPermissionsQuery();

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result); // ⚠ depends on seeded DB
        }

        #endregion
    }
}