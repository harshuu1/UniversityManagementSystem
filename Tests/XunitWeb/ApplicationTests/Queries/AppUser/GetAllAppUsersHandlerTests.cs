using Application.Modules.AppUser.Queries;
using Entities.Models.AppUser;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.AppUser
{
    [Collection("AppUser")]
    public class GetAllAppUsersHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllAppUsersHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Get All Users

        [Fact]
        public async Task GetAllAppUsers_ReturnUserList()
        {
            // Act
            var result = await _mediator.Send(
                new AppUserQueries.GetAllAppUsersQuery());

            // Assert
            Assert.NotNull(result);
            Assert.IsType<List<AppUserModel>>(result);

            if (result.Count > 0)
            {
                Assert.True(result.First().ID > 0);
                Assert.False(string.IsNullOrWhiteSpace(result.First().Email));
            }
        }

        #endregion

        #region 2 Ensure Returned List Is Not Null

        [Fact]
        public async Task GetAllAppUsers_ResultShouldNotBeNull()
        {
            // Act
            var result = await _mediator.Send(
                new AppUserQueries.GetAllAppUsersQuery());

            // Assert
            Assert.NotNull(result);
        }

        #endregion
    }
}