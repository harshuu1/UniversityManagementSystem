using Application.Modules.SequenceFormat.Commands;
using Application.Modules.SequenceFormat.Queries;
using DTOs.SequenceFormat;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.SequenceFormat
{
    [Collection("SequenceFormat")]
    public class GetSequenceFormatByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetSequenceFormatByIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private SequenceFormatDTO GetValidDto(string? sequenceName = null)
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
                ResetWhenYearChanges = false
            };
        }

        #region 1 Record Exists
        [Fact]
        public async Task GetSequenceFormatById_WhenRecordExists_ShouldReturnSequenceFormat()
        {
            var id = await _mediator.Send(new SequenceFormatCommands.CreateSequenceFormatCommand(GetValidDto()));

            var result = await _mediator.Send(new SequenceFormatQueries.GetSequenceFormatByIdQuery(id));

            Assert.NotNull(result);
            Assert.Equal(id, result!.Id);
        }
        #endregion

        #region 2 Record Does Not Exist
        [Fact]
        public async Task GetSequenceFormatById_WhenRecordDoesNotExist_ShouldReturnNull()
        {
            var result = await _mediator.Send(
                new SequenceFormatQueries.GetSequenceFormatByIdQuery(999999));

            Assert.Null(result);
        }
        #endregion

    }
}
