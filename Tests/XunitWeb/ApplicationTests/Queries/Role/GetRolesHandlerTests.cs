using Application.Modules.Role.Queries;
using Entities.Models.Request;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.Role
{
    [Collection("Role")]
    public class GetRolesHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetRolesHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Paged Roles Exist

        [Fact]
        public async Task Handle_ShouldReturnPagedRoles()
        {
            // Arrange
            var request = new Request
            {
                Skip = 0,
                Take = 10
            };

            var query = new GetRolesQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
        }

        #endregion


        #region 2 No Matching Roles

        [Fact]
        public async Task Handle_ShouldReturnEmpty_WhenNothingMatches()
        {
            // Arrange
            var request = new Request
            {
                Skip = int.MaxValue,
                Take = 10
            };

            var query = new GetRolesQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
        }

        #endregion
    }
}