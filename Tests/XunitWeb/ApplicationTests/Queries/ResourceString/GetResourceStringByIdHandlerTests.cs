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
    public class GetResourceStringByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetResourceStringByIdHandlerTests()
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
                Translation = "By id value"
            };
        }

        private async Task<(int ResourceTypeId, int LanguageId)> GetValidLookupIds()
        {
            var type = (await _mediator.Send(new GetResourceTypeDropdownQuery())).First();
            var language = (await _mediator.Send(new GetLanguageDropdownQuery())).First();
            return (type.ID, language.ID);
        }

        #region 1 Record Found
        [Fact]
        public async Task GetResourceStringById_WhenFound_ShouldReturnRecord()
        {
            var (resourceTypeId, languageId) = await GetValidLookupIds();
            var dto = GetValidDto(resourceTypeId, languageId);

            var id = await _mediator.Send(new CreateResourceStringCommand(dto));

            var result = await _mediator.Send(new GetResourceStringByIdQuery(id));

            Assert.NotNull(result);
            Assert.Equal(id, result.ID);
        }
        #endregion

        #region 2 Record Not Found
        [Fact]
        public async Task GetResourceStringById_WhenNotFound_ShouldThrowKeyNotFoundException()
        {
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _mediator.Send(new GetResourceStringByIdQuery(999999)));
        }
        #endregion

       
    }
}
