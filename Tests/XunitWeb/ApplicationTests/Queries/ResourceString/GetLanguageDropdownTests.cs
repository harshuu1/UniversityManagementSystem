using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.ResourceString.Queries.ResourceStringQueries;

namespace XunitWeb.ApplicationTests.Queries.ResourceString
{
    [Collection("ResourceString")]
    public class GetLanguageDropdownTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetLanguageDropdownTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Return Languages
        [Fact]
        public async Task GetLanguageDropdown_ShouldReturnLanguages()
        {
            var result = await _mediator.Send(new GetLanguageDropdownQuery());

            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.Contains(result, x => string.Equals(x.Name, "English", StringComparison.OrdinalIgnoreCase));
        }
        #endregion
    }
}
