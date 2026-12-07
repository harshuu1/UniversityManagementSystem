using Application.Modules.DashboardProfile.Commands;
using Application.Modules.DashboardProfile.Queries;
using DTOs.DashboardProfiles;
using Entities.Models.DashboardProfile;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.DashboardProfile
{
    [Collection("DashboardProfile")]
    public class GetDashboardUsageHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetDashboardUsageHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Get Dashboard Usage

        [Fact]
        public async Task GetDashboardUsage_ShouldReturnUsageList()
        {
            // Arrange
            var createDto = new DashboardProfileDTO
            {
                Name = TestDataGenerator.DashboardName()
            };

            var id = await _mediator.Send(
                new DashboardProfileCommands.CreateDashboardProfileCommand(createDto));

            var query = new DashboardProfileQueries.GetDashboardUsageQuery(id);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);

            var usageList = Assert.IsAssignableFrom<IEnumerable<DashboardUsage>>(result);
        }

        #endregion
    }
}