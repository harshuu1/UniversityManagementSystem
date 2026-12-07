using System.ComponentModel.DataAnnotations;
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
    public class CreateResourceStringHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreateResourceStringHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private ResourceStringDto GetValidDto(int resourceTypeId = 1, int languageId = 1)
        {
            return new ResourceStringDto
            {
                ResourceTypeId = resourceTypeId,
                LanguageId = languageId,
                Resourcestring = $"Resource-{TestDataGenerator.RandomAlphabet()}",
                Translation = "Translation"
            };
        }

        #region 1 Valid Model
        [Fact]
        public async Task CreateResourceString_WhenModelIsValid_ShouldCreateRecord()
        {
            var (resourceTypeId, languageId) = await GetValidLookupIds();
            var dto = GetValidDto(resourceTypeId, languageId);
            dto.Translation = "Created translation";

            var id = await _mediator.Send(new CreateResourceStringCommand(dto));

            Assert.True(id > 0);
        }
        #endregion

        #region 2 Resource String Is Null
        [Fact]
        public async Task CreateResourceString_ResourceStringIsNull_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.Resourcestring = null!;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new CreateResourceStringCommand(dto));
            });
        }
        #endregion

        #region 3 Resource String Is Empty
        [Fact]
        public async Task CreateResourceString_ResourceStringIsEmpty_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.Resourcestring = string.Empty;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new CreateResourceStringCommand(dto));
            });
        }
        #endregion

        #region 4 Duplicate Exists
        [Fact]
        public async Task CreateResourceString_WhenDuplicateExists_ThrowValidation()
        {
            var (resourceTypeId, languageId) = await GetValidLookupIds();
            var resourceString = $"Resource-{TestDataGenerator.RandomAlphabet()}";
            var existingDto = GetValidDto(resourceTypeId, languageId);
            existingDto.Resourcestring = resourceString;
            existingDto.Translation = "Existing translation";
            await _mediator.Send(new CreateResourceStringCommand(existingDto));

            var dto = GetValidDto(resourceTypeId, languageId);
            dto.Resourcestring = resourceString;
            dto.Translation = "New translation";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateResourceStringCommand(dto)));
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
