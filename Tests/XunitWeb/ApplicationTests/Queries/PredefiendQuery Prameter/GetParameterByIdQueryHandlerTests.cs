using Application.Modules.PredefinedQuery.Commands;
using Application.Modules.PredefinedQuery.Queries;
using DTOs.Predefiend_Query_Parameter;
using DTOs.PredefindQuery;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryCommands;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryParameterCommands;

namespace XunitWeb.ApplicationTests.Queries.PredefinedQuery
{
    [Collection("PredefiendQueryPrameter")]
    public class GetParametersByQueryIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetParametersByQueryIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region Helper Methods

        private async Task<int> CreatePredefinedQuery()
        {
            var queryDto = new PredefinedQueryDto
            {
                Name = $"TestQuery_{Guid.NewGuid()}",
                DynamicQuery = "SELECT 1",
                UsageDescription = "Test",
                QueryTypeId = 1
            };

            return await _mediator.Send(new CreatePredefinedQueryCommand(queryDto));
        }

        private async Task CreateParameter(int queryId, string paramName = "TestParam")
        {
            var dto = new PredefinedQueryParameterDto
            {
                PredefinedQueriesID = queryId,
                ParamName = paramName,
                FieldType = 1,
                DefaultValue = "0",
                Description = "Test Parameter"
            };

            await _mediator.Send(new CreateParameterCommand(dto));
        }

        #endregion

        #region 1 Get Parameters By QueryId - Data Exists

        [Fact]
        public async Task GetParametersByQueryId_ValidId_ShouldReturnData()
        {
            // Arrange
            var queryId = await CreatePredefinedQuery();
            await CreateParameter(queryId, "Param1");

            var query = new PredefinedQueryParameterQueries.GetParametersByQueryIdQuery(queryId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.All(result, p => Assert.Equal(queryId, p.PredefinedQueriesID));
            Assert.Contains(result, x => x.ParamName == "Param1"); // 🔥 strong check
        }

        #endregion

        #region 2 Get Parameters By QueryId - No Data

        [Fact]
        public async Task GetParametersByQueryId_InvalidId_ShouldReturnEmpty()
        {
            // Arrange
            var query = new PredefinedQueryParameterQueries.GetParametersByQueryIdQuery(99999);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion
    }
}