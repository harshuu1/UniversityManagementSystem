using System.ComponentModel.DataAnnotations;
using Application.Modules.SequenceFormat.Commands;
using DTOs.SequenceFormat;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.SequenceFormat
{
    [Collection("SequenceFormat")]
    public class UpdateSequenceFormatHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdateSequenceFormatHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }
        private SequenceFormatDTO GetValidModel(int id, string? sequenceName = null)
        {
            return new SequenceFormatDTO
            {
                Id = id,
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

        private SequenceFormatDTO GetValidUpdateModel(int id)
        {
            return new SequenceFormatDTO
            {
                Id = id,
                SequenceName = $"UPDATED-{TestDataGenerator.RandomAlphabet()}",
                SequenceType = 2,
                FormatPrefix = "UPD-",
                SequentialCounter = 10,
                StartValue = 500,
                FormatSuffix = "-END",
                PaddingCharacter = "X",
                PaddingCharacterLength = 8,
                AddYearPrefix = false,
                ResetWhenYearChanges = false
            };
        }

        #region 1 Valid Model
        [Fact]
        public async Task UpdateSequenceFormat_WhenValidModelProvided_ShouldReturnTrue()
        {
            var id = await _mediator.Send(new SequenceFormatCommands.CreateSequenceFormatCommand(
                GetValidModel(0, $"SEQ-{TestDataGenerator.RandomAlphabet()}")));

            var model = GetValidUpdateModel(id);

            var result = await _mediator.Send(new SequenceFormatCommands.UpdateSequenceFormatCommand(model.Id, model));

            Assert.True(result);
        }
        #endregion

        #region 2 Sequence Name Is Null
        [Fact]
        public async Task UpdateSequenceFormat_SequenceNameIsNull_ThrowValidation()
        {
            var dto = GetValidModel(1);
            dto.SequenceName = null!;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new SequenceFormatCommands.UpdateSequenceFormatCommand(dto.Id, dto));
            });
        }
        #endregion

        #region 3 Sequence Name Is Empty
        [Fact]
        public async Task UpdateSequenceFormat_SequenceNameIsEmpty_ThrowValidation()
        {
            var dto = GetValidModel(1);
            dto.SequenceName = string.Empty;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new SequenceFormatCommands.UpdateSequenceFormatCommand(dto.Id, dto));
            });
        }
        #endregion

        #region 4 Record Does Not Exist
        [Fact]
        public async Task UpdateSequenceFormat_WhenRecordDoesNotExist_ThrowValidation()
        {
            var model = GetValidModel(999999);

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new SequenceFormatCommands.UpdateSequenceFormatCommand(model.Id, model)));
        }
        #endregion

        #region 5 Sequence Name Already Exists
        [Fact]
        public async Task UpdateSequenceFormat_WhenSequenceNameAlreadyExists_ThrowValidation()
        {
            var firstId = await _mediator.Send(new SequenceFormatCommands.CreateSequenceFormatCommand(
                GetValidModel(0, $"SEQ-{TestDataGenerator.RandomAlphabet()}")));
            var duplicateName = $"SEQ-{TestDataGenerator.RandomAlphabet()}";
            await _mediator.Send(new SequenceFormatCommands.CreateSequenceFormatCommand(
                GetValidModel(0, duplicateName)));

            var model = GetValidModel(firstId, duplicateName);

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new SequenceFormatCommands.UpdateSequenceFormatCommand(firstId, model)));
        }
        #endregion

    }
}
