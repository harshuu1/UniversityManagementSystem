using System.ComponentModel.DataAnnotations;
using Application.Modules.SequenceFormat.Commands;
using DTOs.SequenceFormat;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.SequenceFormat
{
    [Collection("SequenceFormat")]
    public class CreateSequenceFormatHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreateSequenceFormatHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }
        private SequenceFormatDTO GetValidModel(string? sequenceName = null)
        {
            return new SequenceFormatDTO
            {
                SequenceName = sequenceName ?? $"SEQ-{TestDataGenerator.RandomAlphabet()}",
                SequenceType = 1,
                FormatPrefix = "PRE-",
                SequentialCounter = 1,
                StartValue = 100,
                FormatSuffix = "-SUF",
                PaddingCharacter = "0",
                PaddingCharacterLength = 5,
                AddYearPrefix = true,
                ResetWhenYearChanges = true
            };
        }

        #region 1 Valid Model
        [Fact]
        public async Task CreateSequenceFormat_WhenValidModelProvided_ShouldReturnCreatedId()
        {
            var model = GetValidModel();

            var id = await _mediator.Send(new SequenceFormatCommands.CreateSequenceFormatCommand(model));

            Assert.True(id > 0);
        }
        #endregion

        #region 2 Sequence Name Is Null
        [Fact]
        public async Task CreateSequenceFormat_SequenceNameIsNull_ThrowValidation()
        {
            var dto = GetValidModel();
            dto.SequenceName = null!;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new SequenceFormatCommands.CreateSequenceFormatCommand(dto));
            });
        }
        #endregion

        #region 3 Sequence Name Is Empty
        [Fact]
        public async Task CreateSequenceFormat_SequenceNameIsEmpty_ThrowValidation()
        {
            var dto = GetValidModel();
            dto.SequenceName = string.Empty;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new SequenceFormatCommands.CreateSequenceFormatCommand(dto));
            });
        }
        #endregion

        #region 4 Sequence Name Already Exists
        [Fact]
        public async Task CreateSequenceFormat_WhenSequenceNameAlreadyExistsThrowValidation()
        {
            var sequenceName = $"SEQ-{TestDataGenerator.RandomAlphabet()}";
            await _mediator.Send(new SequenceFormatCommands.CreateSequenceFormatCommand(
                GetValidModel(sequenceName)));

            var dto = GetValidModel(sequenceName);

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new SequenceFormatCommands.CreateSequenceFormatCommand(dto)));
        }
        #endregion

    }
}
