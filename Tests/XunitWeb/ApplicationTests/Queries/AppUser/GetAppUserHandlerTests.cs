using Application.Modules.AppUser.Queries;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.AppUser
{
    [Collection("AppUser")]
    public class GetAppUserHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAppUserHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private Request GetRequest()
        {
            return new Request
            {
                Skip = 0,
                Take = 10
            };
        }

        #region 1 Get Filtered Users

        [Fact]
        public async Task GetFilteredUsers_ValidRequest_ReturnUsers()
        {
            // Arrange
            var request = GetRequest();

            var query = new AppUserQueries.GetFilteredUsersQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<Response>(result);

            if (result.Data.Count > 0)
            {
                Assert.True(result.Total >= result.Data.Count);
            }
        }

        #endregion

        #region 2 Pagination Works

        [Fact]
        public async Task GetFilteredUsers_WithPagination_ReturnPagedResult()
        {
            // Arrange
            var request = new Request
            {
                Skip = 0,
                Take = 5
            };

            var query = new AppUserQueries.GetFilteredUsersQuery(request);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Data.Count <= 5);
        }

        #endregion
    }
}