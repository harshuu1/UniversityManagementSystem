using DTOs.ResourceString;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.ResourceString.Commands.ResourceStringCommands;
using static Application.Modules.ResourceString.Queries.ResourceStringQueries;
using System.Linq;

namespace XunitWeb.ApplicationTests.Commands.ResourceString
{
    [Collection("ResourceString")]
    public class DeleteResourceStringHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeleteResourceStringHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private ResourceStringDto GetValidDto(int resourceTypeId, int languageId)
        {
            return new ResourceStringDto
            {
                ResourceTypeId = resourceTypeId,
                LanguageId = languageId,
                Resourcestring = $"Resource-{TestDataGenerator.RandomAlphabet()}",
                Translation = "Delete me"
            };
        }

        #region 1 Record Exists
        [Fact]
        public async Task DeleteResourceString_WhenRecordExists_ShouldDeleteRecord()
        {
            var (resourceTypeId, languageId) = await GetValidLookupIds();
            var id = await _mediator.Send(new CreateResourceStringCommand(GetValidDto(resourceTypeId, languageId)));

            var result = await _mediator.Send(new DeleteResourceStringCommand(id));

            Assert.True(result);
        }
        #endregion

        #region 2 Record Does Not Exist
        [Fact]
        public async Task DeleteResourceString_WhenRecordDoesNotExist_ShouldReturnFalse()
        {
            var result = await _mediator.Send(new DeleteResourceStringCommand(999999));

            Assert.False(result);
        }
        #endregion

       
        private async Task<(int ResourceTypeId, int LanguageId)> GetValidLookupIds()
        {
            var type = (await _mediator.Send(new GetResourceTypeDropdownQuery())).First();
            var language = (await _mediator.Send(new GetLanguageDropdownQuery())).First();
            return (type.ID, language.ID);
        }

    }
}
