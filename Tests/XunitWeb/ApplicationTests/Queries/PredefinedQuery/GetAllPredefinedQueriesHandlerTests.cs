using Application.Modules.PredefinedQuery.Commands;
using DTOs.PredefindQuery;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryCommands;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace XunitWeb.ApplicationTests.Queries.PredefinedQuery
{
    [Collection("PredefinedQuery")]
    public class GetAllPredefinedQueriesHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllPredefinedQueriesHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private PredefinedQueryDto GetValidDto(int queryTypeId = 1)
        {
            return new PredefinedQueryDto
            {
                Name = $"GetAllTest_{TestDataGenerator.RandomAlphabet()}",
                DynamicQuery = "SELECT 1",
                QueryTypeId = queryTypeId,
                PageOffSet = 1,
                PageSize = 10,
                UsageDescription = "Test Query",
                QueryDescription = "Test"
            };
        }

        private async Task<int> CreateTestQuery(int queryTypeId = 1)
        {
            var dto = GetValidDto(queryTypeId);

            return await _mediator.Send(new CreatePredefinedQueryCommand(dto));
        }

        #region 1 Queries Exist

        [Fact]
        public async Task GetAllPredefinedQueries_WhenQueriesExist_ShouldReturnQueries()
        {
            await CreateTestQuery();

            var query = new GetAllPredefinedQueries(null);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }

        #endregion


        #region 2 No Queries Exist

        [Fact]
        public async Task GetAllPredefinedQueries_WhenNoQueriesExist_ShouldReturnEmpty()
        {
            var query = new GetAllPredefinedQueries(9999);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion


        #region 3 Filter By QueryTypeId

        [Fact]
        public async Task GetAllPredefinedQueries_FilterByQueryTypeId_ReturnMatchingQueries()
        {
            var queryTypeId = 1;

            await CreateTestQuery(queryTypeId);

            var query = new GetAllPredefinedQueries(queryTypeId);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.All(result, q => Assert.Equal(queryTypeId, q.QueryTypeId));
        }

        #endregion


        #region 4 Multiple Query Types

        [Fact]
        public async Task GetAllPredefinedQueries_MultipleQueryTypes_ReturnOnlyMatchingType()
        {
            await CreateTestQuery(1);
            await CreateTestQuery(2);

            var query = new GetAllPredefinedQueries(1);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.All(result, q => Assert.Equal(1, q.QueryTypeId));
        }

        #endregion


        #region 5 Null QueryTypeId

        [Fact]
        public async Task GetAllPredefinedQueries_NullQueryTypeId_ReturnAllQueries()
        {
            await CreateTestQuery(1);
            await CreateTestQuery(2);

            var query = new GetAllPredefinedQueries(null);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }

        #endregion


        #region 6 Required Properties

        [Fact]
        public async Task GetAllPredefinedQueries_ReturnedQueriesHaveRequiredProperties()
        {
            await CreateTestQuery();

            var query = new GetAllPredefinedQueries(null);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.NotEmpty(result);

            foreach (var item in result)
            {
                Assert.NotNull(item.Name);
                Assert.True(item.ID > 0);
            }
        }

        #endregion
    }
}