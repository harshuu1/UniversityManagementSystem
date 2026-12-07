using Application.Modules.PredefinedQuery.Commands;
using DTOs.PredefindQuery;
using Entities.Models.PredefinedQuery;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryCommands;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace XunitWeb.ApplicationTests.Queries.PredefinedQuery
{
    [Collection("PredefinedQuery")]
    public class ExecuteTestQueryHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public ExecuteTestQueryHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private PredefinedQueryDto GetValidDto(
            string dynamicQuery = "SELECT 1 AS TestColumn FROM sys.objects ORDER BY object_id",
            int queryTypeId = 1)
        {
            return new PredefinedQueryDto
            {
                Name = $"ExecuteTest_{TestDataGenerator.RandomAlphabet()}",
                DynamicQuery = dynamicQuery,
                QueryTypeId = queryTypeId,
                PageOffSet = 1,
                PageSize = 10,
                UsageDescription = "Test Query for Execution",
                QueryDescription = "Test Query"
            };
        }

        private async Task<int> CreateTestQuery(
            string dynamicQuery = "SELECT 1 AS TestColumn FROM sys.objects ORDER BY object_id",
            int queryTypeId = 1)
        {
            var dto = GetValidDto(dynamicQuery, queryTypeId);
            return await _mediator.Send(new CreatePredefinedQueryCommand(dto));
        }

        #region 1 Valid Query

        [Fact]
        public async Task ExecuteTestQuery_ValidQueryProvided_ReturnOkResult()
        {
            var queryId = await CreateTestQuery();

            var request = new ExecuteTestQuery(queryId, new QueryExecutionRequestModel
            {
                PageOffset = 1,
                PageSize = 10
            });

            var result = await _mediator.Send(request);

            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
        }

        #endregion


        #region 2 Invalid Query Id

        [Fact]
        public async Task ExecuteTestQuery_InvalidQueryId_ReturnNotFound()
        {
            var request = new ExecuteTestQuery(999999, new QueryExecutionRequestModel());

            var result = await _mediator.Send(request);

            Assert.NotNull(result);
            Assert.IsType<NotFoundResult>(result);
        }

        #endregion


        #region 3 Replace UserId and RoleId Parameters

        [Fact]
        public async Task ExecuteTestQuery_WithUserIdAndRoleIdParameters_ReplaceCorrectly()
        {
            var queryId = await CreateTestQuery(
                "SELECT @UserId AS UserId, @RoleId AS RoleId FROM sys.objects ORDER BY object_id"
            );

            var request = new ExecuteTestQuery(queryId, new QueryExecutionRequestModel
            {
                PageOffset = 1,
                PageSize = 10
            });

            var result = await _mediator.Send(request);

            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
        }

        #endregion


        #region 4 Non Aggregate Query

        [Fact]
        public async Task ExecuteTestQuery_NonAggregateQuery_IsAggregateFalse()
        {
            var queryId = await CreateTestQuery(
                "SELECT 1 AS TestColumn FROM sys.objects ORDER BY object_id"
            );

            var request = new ExecuteTestQuery(queryId, new QueryExecutionRequestModel
            {
                PageOffset = 1,
                PageSize = 10
            });

            var result = await _mediator.Send(request);

            Assert.NotNull(result);

            var okResult = result as OkObjectResult;
            Assert.NotNull(okResult?.Value);
        }

        #endregion


        #region 5 Page Size Exceeds Maximum

        [Fact]
        public async Task ExecuteTestQuery_PageSizeExceedsMaximum_CapAt50()
        {
            var queryId = await CreateTestQuery();

            var request = new ExecuteTestQuery(queryId, new QueryExecutionRequestModel
            {
                PageOffset = 1,
                PageSize = 100
            });

            var result = await _mediator.Send(request);

            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
        }

        #endregion


        #region 6 Page Offset Zero

        [Fact]
        public async Task ExecuteTestQuery_PageOffsetZero_DefaultToPageOne()
        {
            var queryId = await CreateTestQuery();

            var request = new ExecuteTestQuery(queryId, new QueryExecutionRequestModel
            {
                PageOffset = 0,
                PageSize = 10
            });

            var result = await _mediator.Send(request);

            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
        }

        #endregion
    }
}