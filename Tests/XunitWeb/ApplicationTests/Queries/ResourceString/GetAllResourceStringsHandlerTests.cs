using DTOs.ResourceString;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.ResourceString.Commands.ResourceStringCommands;
using static Application.Modules.ResourceString.Queries.ResourceStringQueries;
using System.Linq;

namespace XunitWeb.ApplicationTests.Queries.ResourceString
{
    [Collection("ResourceString")]
    public class GetAllResourceStringsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllResourceStringsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private ResourceStringDto GetValidDto(int resourceTypeId, int languageId, string? resourceString = null)
        {
            return new ResourceStringDto
            {
                ResourceTypeId = resourceTypeId,
                LanguageId = languageId,
                Resourcestring = resourceString ?? $"Resource-{TestDataGenerator.RandomAlphabet()}",
                Translation = "List value"
            };
        }
        private async Task<(int ResourceTypeId, int LanguageId)> GetValidLookupIds()
        {
            var type = (await _mediator.Send(new GetResourceTypeDropdownQuery())).First();
            var language = (await _mediator.Send(new GetLanguageDropdownQuery())).First();
            return (type.ID, language.ID);
        }

        #region 1 Return List
        [Fact]
        public async Task GetAllResourceStrings_ShouldReturnList()
        {
            var (resourceTypeId, languageId) = await GetValidLookupIds();
            var resourceString = $"Resource-{TestDataGenerator.RandomAlphabet()}";
            var id = await _mediator.Send(new CreateResourceStringCommand(GetValidDto(resourceTypeId, languageId, resourceString)));

            var result = await _mediator.Send(new GetAllResourceStringsQuery());

            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }
        #endregion

       
    }
}
