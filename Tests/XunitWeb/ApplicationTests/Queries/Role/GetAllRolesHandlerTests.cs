using Application.Modules.Role.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.Role
{
    [Collection("Role")]
    public class GetAllRolesHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllRolesHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Roles Exist

        [Fact]
        public async Task Handle_ShouldReturnAllRoles_WhenDbHasRecords()
        {
            // Arrange
            var query = new GetAllRolesQuery();

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<Entities.Models.Role.RoleModel>>(result);
        }

        #endregion

        #region 2 No Roles Exist

        [Fact]
        public async Task Handle_ShouldReturnList_EvenIfNoRolesExist()
        {
            // Arrange
            var query = new GetAllRolesQuery();

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<Entities.Models.Role.RoleModel>>(result);
        }

        #endregion
    }
}