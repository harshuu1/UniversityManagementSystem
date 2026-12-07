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
    public class UpdateResourceStringHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdateResourceStringHandlerTests()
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
                Translation = "Translation"
            };
        }

        private async Task<(int ResourceTypeId, int LanguageId)> GetValidLookupIds()
        {
            var type = (await _mediator.Send(new GetResourceTypeDropdownQuery())).First();
            var language = (await _mediator.Send(new GetLanguageDropdownQuery())).First();
            return (type.ID, language.ID);
        }

        #region 1 Valid Model
        [Fact]
        public async Task UpdateResourceString_WhenModelIsValid_ShouldUpdateRecord()
        {
            var (resourceTypeId, languageId) = await GetValidLookupIds();
            var createDto = GetValidDto(resourceTypeId, languageId);
            createDto.Translation = "Old translation";
            var id = await _mediator.Send(new CreateResourceStringCommand(createDto));

            var dto = GetValidDto(resourceTypeId, languageId);
            dto.ID = id;
            dto.Resourcestring = $"Updated-{TestDataGenerator.RandomAlphabet()}";
            dto.Translation = "Updated translation";

            var result = await _mediator.Send(new UpdateResourceStringCommand(dto));

            Assert.True(result);
        }
        #endregion

        #region 2 Resource String Is Null
        [Fact]
        public async Task UpdateResourceString_ResourceStringIsNull_ThrowValidation()
        {
          
            var dto = GetValidDto(1, 1);
            dto.ID = 1;
            dto.Resourcestring = null!;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new UpdateResourceStringCommand(dto));
            });
        }
        #endregion

        #region 3 Resource String Is Empty
        [Fact]
        public async Task UpdateResourceString_ResourceStringIsEmpty_ThrowValidation()
        {
      
            var dto = GetValidDto(1, 1);
            dto.ID = 1;
            dto.Resourcestring = string.Empty;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new UpdateResourceStringCommand(dto));
            });
        }
        #endregion

        #region 4 Duplicate Exists
        [Fact]
        public async Task UpdateResourceString_WhenDuplicateExists_ThrowValidation()
        {
            var (resourceTypeId, languageId) = await GetValidLookupIds();
            var existingValue = $"Resource-{TestDataGenerator.RandomAlphabet()}";
            var targetCreateDto = GetValidDto(resourceTypeId, languageId);
            targetCreateDto.Translation = "Target";
            var targetId = await _mediator.Send(new CreateResourceStringCommand(targetCreateDto));

            var existingCreateDto = GetValidDto(resourceTypeId, languageId);
            existingCreateDto.Resourcestring = existingValue;
            existingCreateDto.Translation = "Existing";
            await _mediator.Send(new CreateResourceStringCommand(existingCreateDto));

            var dto = GetValidDto(resourceTypeId, languageId);
            dto.ID = targetId;
            dto.Resourcestring = existingValue;
            dto.Translation = "Updated translation";

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateResourceStringCommand(dto)));
        }
        #endregion

        #region 5 Record Does Not Exist
        [Fact]
        public async Task UpdateResourceString_WhenRecordDoesNotExist_ShouldReturnFalse()
        {
            var (resourceTypeId, languageId) = await GetValidLookupIds();
            var dto = GetValidDto(resourceTypeId, languageId);
            dto.ID = 999999;
            dto.Translation = "Updated translation";

            var result = await _mediator.Send(new UpdateResourceStringCommand(dto));

            Assert.False(result);
        }
        #endregion

        
    }
}
