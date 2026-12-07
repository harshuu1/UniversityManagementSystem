using Application.Modules.FormPermission.Queries;
using Entities.Models.FormPermission;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.FormPermission.Queries.FormPermissionQueries;

namespace XunitWeb.ApplicationTests.Queries.FormPermission
{
    [Collection("FormPermission")]
    public class GetFormPermissionByRoleAndFormHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetFormPermissionByRoleAndFormHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Get Permission - Valid Role & Form

        [Fact]
        public async Task GetFormPermissionByRoleAndForm_ValidIds_ShouldReturnData()
        {
            // Arrange
            var query = new GetFormPermissionByRoleAndFormQuery(RoleId: 6, FormId: 5);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(6, result.RoleId);
            Assert.Equal(5, result.FormId);
        }

        #endregion

        #region 2 Get Permission - Invalid Role & Form

        [Fact]
        public async Task GetFormPermissionByRoleAndForm_InvalidIds_ShouldThrowException()
        {
            // Arrange
            var query = new GetFormPermissionByRoleAndFormQuery(RoleId: 9999, FormId: 9999);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _mediator.Send(query));

            Assert.Equal("Permission not found for RoleId=9999, FormId=9999", exception.Message);
        }

        #endregion
    }
}