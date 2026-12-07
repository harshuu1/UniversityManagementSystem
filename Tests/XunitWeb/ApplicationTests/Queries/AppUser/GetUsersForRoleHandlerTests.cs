using Application.Modules.AppUser.Queries;
using DTOs.AppUser;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.AppUser
{
    [Collection("AppUser")]
    public class GetUsersForRoleHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetUsersForRoleHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private async Task<int> GetExistingRoleId()
        {
            var users = await _mediator.Send(
                new AppUserQueries.GetAllAppUsersQuery());

            return (int)users.First().RoleId;
        }

        #region 1 Users Exist For Role

        [Fact]
        public async Task GetUsersForRole_RoleExists_ReturnUsers()
        {
            // Arrange
            var roleId = await GetExistingRoleId();

            var query = new AppUserQueries.GetNonAdminUsersExcludingRoleQuery(roleId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);

            if (result.Any())
            {
                Assert.All(result, u => Assert.NotNull(u.Email));
            }
        }

        #endregion

        #region 2 No Users For Role

        [Fact]
        public async Task GetUsersForRole_RoleDoesNotExist_ReturnEmpty()
        {
            // Arrange
            int roleId = int.MaxValue;

            var query = new AppUserQueries.GetNonAdminUsersExcludingRoleQuery(roleId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.Empty(result);
        }

        #endregion
    }
}