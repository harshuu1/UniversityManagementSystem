using Application.Modules.DashboardProfile.Commands;
using Application.Modules.DashboardProfile.Queries;
using DTOs.DashboardProfiles;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.DashboardProfile
{
    [Collection("DashboardProfile")]
    public class GetDashboardProfileByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetDashboardProfileByIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Valid Id

        [Fact]
        public async Task GetDashboardProfileById_ValidId_ShouldReturnProfile()
        {
            // Arrange - create profile first
            var createDto = new DashboardProfileDTO
            {
                Name = TestDataGenerator.DashboardName()
            };

            var id = await _mediator.Send( new DashboardProfileCommands.CreateDashboardProfileCommand(createDto));

            var query = new DashboardProfileQueries.GetDashboardProfileByIdQuery(id);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(id, result.Id);
        }

        #endregion


        #region 2 Invalid Id

        [Fact]
        public async Task GetDashboardProfileById_InvalidId_ShouldThrowException()
        {
            // Arrange
            var query = new DashboardProfileQueries.GetDashboardProfileByIdQuery(0);

            // Act + Assert
            await Assert.ThrowsAsync<ApplicationException>(() =>_mediator.Send(query));
        }

        #endregion


        #region 3 Not Existing Id

        [Fact]
        public async Task GetDashboardProfileById_NotExistingId_ShouldThrowException()
        {
            // Arrange
            var query = new DashboardProfileQueries.GetDashboardProfileByIdQuery(999999);

            // Act + Assert
            await Assert.ThrowsAsync<ApplicationException>(() =>_mediator.Send(query));
        }

        #endregion
    }
}