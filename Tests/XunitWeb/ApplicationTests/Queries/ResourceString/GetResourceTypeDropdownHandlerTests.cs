using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.ResourceString.Queries.ResourceStringQueries;

namespace XunitWeb.ApplicationTests.Queries.ResourceString
{
    [Collection("ResourceString")]
    public class GetResourceTypeDropdownHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetResourceTypeDropdownHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Return Types
        [Fact]
        public async Task GetResourceTypeDropdown_ShouldReturnTypes()
        {
            var result = await _mediator.Send(new GetResourceTypeDropdownQuery());

            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.Contains(result, x => string.Equals(x.ResourceTypeName, "Warning", StringComparison.OrdinalIgnoreCase));
        }
        #endregion
    }
}
