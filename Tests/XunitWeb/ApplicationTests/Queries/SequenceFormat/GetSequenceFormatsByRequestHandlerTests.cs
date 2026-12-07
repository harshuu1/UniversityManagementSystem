using Application.Modules.SequenceFormat.Commands;
using Application.Modules.SequenceFormat.Queries;
using DTOs.SequenceFormat;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.SequenceFormat
{
    [Collection("SequenceFormat")]
    public class GetSequenceFormatsByRequestHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetSequenceFormatsByRequestHandlerTests()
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

        #region 1 Valid Request
        [Fact]
        public async Task GetSequenceFormatsByRequest_WhenValidRequestProvided_ShouldReturnPagedResponse()
        {
            var id = await _mediator.Send(new SequenceFormatCommands.CreateSequenceFormatCommand(GetValidDto()));

            var result = await _mediator.Send(
                new SequenceFormatQueries.GetSequenceFormatsByRequestQuery(new Request
                {
                    Skip = 0,
                    Take = 10
                }));

            Assert.NotNull(result);
            Assert.IsType<Response>(result);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.Count > 0);
        }
        #endregion
    }
}
