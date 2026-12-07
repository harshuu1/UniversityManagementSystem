using Application.Modules.SequenceFormat.Commands;
using Application.Modules.SequenceFormat.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.SequenceFormat
{
    [Collection("SequenceFormat")]
    public class GetAllSequenceFormatsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllSequenceFormatsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Records Exist
        [Fact]
        public async Task GetAllSequenceFormats_WhenRecordsExist_ShouldReturnSequenceFormatList()
        {
            var id = await _mediator.Send(new SequenceFormatCommands.CreateSequenceFormatCommand(new DTOs.SequenceFormat.SequenceFormatDTO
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
            }));

            var result = await _mediator.Send(new SequenceFormatQueries.GetAllSequenceFormatsQuery());

            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }
        #endregion
    }
}
