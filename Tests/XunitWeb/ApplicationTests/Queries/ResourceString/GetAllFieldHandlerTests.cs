using DTOs.ResourceString;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.ResourceString.Commands.ResourceStringCommands;
using static Application.Modules.ResourceString.Queries.ResourceStringQueries;
using System.Linq;

namespace XunitWeb.ApplicationTests.Queries.ResourceString
{
    [Collection("ResourceString")]
    public class GetAllFieldHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllFieldHandlerTests()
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
                Translation = "Paged result value"
            };
        }
        private async Task<(int ResourceTypeId, int LanguageId)> GetValidLookupIds()
        {
            var type = (await _mediator.Send(new GetResourceTypeDropdownQuery())).First();
            var language = (await _mediator.Send(new GetLanguageDropdownQuery())).First();
            return (type.ID, language.ID);
        }

        #region 1 Valid Request
        [Fact]
        public async Task GetAllField_WhenRequestIsValid_ShouldReturnPagedResult()
        {
            var (resourceTypeId, languageId) = await GetValidLookupIds();
            var resourceString = $"Resource-{TestDataGenerator.RandomAlphabet()}";
            var id = await _mediator.Send(new CreateResourceStringCommand(GetValidDto(resourceTypeId, languageId, resourceString)));

            var query = new GetAllFieldQuery(new Request
            {
                Skip = 0,
                Take = 10
            }, languageId);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.IsType<Response>(result);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.Count > 0);
        }
        #endregion

      
    }
}
