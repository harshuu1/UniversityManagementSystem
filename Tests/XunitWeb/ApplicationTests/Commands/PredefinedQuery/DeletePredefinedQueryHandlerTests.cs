using Application.Modules.PredefinedQuery.Commands;
using DTOs.PredefindQuery;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryCommands;

namespace XunitWeb.ApplicationTests.Commands.PredefinedQuery
{
    [Collection("PredefinedQuery")]
    public class DeletePredefinedQueryHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeletePredefinedQueryHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private PredefinedQueryDto GetValidDto()
        {
            return new PredefinedQueryDto
            {
                Name = TestDataGenerator.QueryName(),
                DynamicQuery = "SELECT 1",
                QueryTypeId = 1,
                PageOffSet = 1,
                PageSize = 10,
                UsageDescription = "Delete Test",
                QueryDescription = "Delete Test Query"
            };
        }

        private async Task<int> CreateTestQuery()
        {
            var dto = GetValidDto();

            return await _mediator.Send(
                new CreatePredefinedQueryCommand(dto));
        }

        #region 1 Valid Delete

        [Fact]
        public async Task DeletePredefinedQuery_ValidIdProvided_ReturnTrue()
        {
            var id = await CreateTestQuery();

            var result = await _mediator.Send(
                new DeletePredefinedQueryCommand(id));

            Assert.True(result);
        }

        #endregion

        #region 2 Query Does Not Exist

        [Fact]
        public async Task DeletePredefinedQuery_QueryDoesNotExist_ReturnFalse()
        {
            var result = await _mediator.Send(
                new DeletePredefinedQueryCommand(999999));

            Assert.False(result);
        }

        #endregion
    }
}