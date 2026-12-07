using Application.Modules.SequenceFormat.Commands;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.SequenceFormat
{
    [Collection("SequenceFormat")]
    public class DeleteSequenceFormatHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeleteSequenceFormatHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private DTOs.SequenceFormat.SequenceFormatDTO GetValidModel()
        {
            return new DTOs.SequenceFormat.SequenceFormatDTO
            {
                SequenceName = $"SEQ-{TestDataGenerator.RandomAlphabet()}",
                SequenceType = 1,
                FormatPrefix = "PRE-",
                SequentialCounter = 1,
                StartValue = 100,
                FormatSuffix = "-SUF",
                PaddingCharacter = "0",
                PaddingCharacterLength = 5,
                AddYearPrefix = true,
                ResetWhenYearChanges = false
            };
        }

        #region 1 Record Does Not Exist
        [Fact]
        public async Task DeleteSequenceFormat_WhenRecordDoesNotExist_ShouldReturnFalse()
        {
            var result = await _mediator.Send(new SequenceFormatCommands.DeleteSequenceFormatCommand(999999));

            Assert.False(result);
        }
        #endregion

        #region 2 Valid Id
        [Fact]
        public async Task DeleteSequenceFormat_WhenValidIdProvided_ShouldReturnTrue()
        {
            var id = await _mediator.Send(new SequenceFormatCommands.CreateSequenceFormatCommand(GetValidModel()));

            var result = await _mediator.Send(new SequenceFormatCommands.DeleteSequenceFormatCommand(id));

            Assert.True(result);
        }
        #endregion
    }
}
