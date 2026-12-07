using Application.Modules.Role.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.Role
{
    [Collection("Role")]
    public class GetRoleDropdownHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetRoleDropdownHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Dropdown Data Exists

        [Fact]
        public async Task Handle_ShouldReturnDropdownData()
        {
            // Arrange
            var query = new GetRoleDropdownQuery();

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
        }

        #endregion


        #region 2 Empty Dropdown

        [Fact]
        public async Task Handle_ShouldReturnList_EvenIfEmpty()
        {
            // Arrange
            var query = new GetRoleDropdownQuery();

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
        }

        #endregion
    }
}