using Application.Modules.AppUser.Queries;
using DTOs.AppUser;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.AppUser
{
    [Collection("AppUser")]
    public class GetAppUserByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAppUserByIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private async Task<int> GetExistingUserId()
        {
            var users = await _mediator.Send(
                new AppUserQueries.GetAllAppUsersQuery());

            return users.First().ID;
        }

        #region 1 Valid User Id

        [Fact]
        public async Task GetAppUserById_UserExists_ReturnUser()
        {
            // Arrange
            var userId = await GetExistingUserId();

            var query = new AppUserQueries.GetAppUserByIdQuery(userId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userId, result.ID);
            Assert.False(string.IsNullOrWhiteSpace(result.Email));
        }

        #endregion

        #region 2 User Not Found

        [Fact]
        public async Task GetAppUserById_UserDoesNotExist_ReturnNull()
        {
            // Arrange
            int userId = int.MaxValue;

            var query = new AppUserQueries.GetAppUserByIdQuery(userId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.Null(result);
        }

        #endregion
    }
}