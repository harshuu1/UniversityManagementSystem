using Application.Modules.DashboardProfile.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using System.Linq;

namespace XunitWeb.ApplicationTests.Queries.DashboardProfile
{
    [Collection("DashboardProfile")]
    public class GetAllDashboardProfilesHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllDashboardProfilesHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Profiles Exist

        [Fact]
        public async Task GetAllDashboardProfiles_WhenProfilesExist_ShouldReturnNonEmptyList()
        {
            // Arrange
            var query = new DashboardProfileQueries.GetAllDashboardProfilesQuery();

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Any());
        }

        #endregion
    }
}