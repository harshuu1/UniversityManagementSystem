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
    public class GetPredefinedQueriesForDropdownQueryHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetPredefinedQueriesForDropdownQueryHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private PredefinedQueryDto GetValidDto(string name = null)
        {
            return new PredefinedQueryDto
            {
                Name = name ?? $"DropdownTest_{TestDataGenerator.RandomAlphabet()}",
                DynamicQuery = "SELECT 1",
                QueryTypeId = 1,
                PageOffSet = 1,
                PageSize = 10,
                UsageDescription = "Test Query for Dropdown",
                QueryDescription = "Test"
            };
        }

        private async Task<int> CreateTestQuery(string name = null)
        {
            var dto = GetValidDto(name);
            return await _mediator.Send(new CreatePredefinedQueryCommand(dto));
        }

        #region 1 Queries Exist

        [Fact]
        public async Task GetPredefinedQueriesForDropdown_WhenQueriesExist_ShouldReturnDropdownItems()
        {
            await CreateTestQuery();

            var query = new GetPredefinedQueriesForDropdownQuery();

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }

        #endregion


        #region 2 Items Have Value And Text

        [Fact]
        public async Task GetPredefinedQueriesForDropdown_ItemsHaveValueAndText()
        {
            await CreateTestQuery();

            var query = new GetPredefinedQueriesForDropdownQuery();

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.NotEmpty(result);

            Assert.All(result, item =>
            {
                Assert.True(item.Value > 0);
                Assert.False(string.IsNullOrEmpty(item.Text));
            });
        }

        #endregion


        #region 3 Value Maps To QueryId

        [Fact]
        public async Task GetPredefinedQueriesForDropdown_ValueMapsToQueryId()
        {
            var createdId = await CreateTestQuery();

            var query = new GetPredefinedQueriesForDropdownQuery();

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.Contains(result, item => item.Value == createdId);
        }

        #endregion


        #region 4 Text Maps To QueryName

        [Fact]
        public async Task GetPredefinedQueriesForDropdown_TextMapsToQueryName()
        {
            var queryName = $"TestDropdown_{TestDataGenerator.RandomAlphabet()}";

            await CreateTestQuery(queryName);

            var query = new GetPredefinedQueriesForDropdownQuery();

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.Contains(result, item => item.Text == queryName);
        }

        #endregion


        #region 5 Multiple Queries

        [Fact]
        public async Task GetPredefinedQueriesForDropdown_MultipleQueries_ReturnAll()
        {
            var id1 = await CreateTestQuery();
            var id2 = await CreateTestQuery();
            var id3 = await CreateTestQuery();

            var query = new GetPredefinedQueriesForDropdownQuery();

            var result = await _mediator.Send(query);

            Assert.NotNull(result);

            var resultList = result.ToList();

            Assert.Contains(resultList, item => item.Value == id1);
            Assert.Contains(resultList, item => item.Value == id2);
            Assert.Contains(resultList, item => item.Value == id3);
        }

        #endregion


        #region 6 No Duplicate Values

        [Fact]
        public async Task GetPredefinedQueriesForDropdown_NoDuplicateValues()
        {
            await CreateTestQuery();
            await CreateTestQuery();

            var query = new GetPredefinedQueriesForDropdownQuery();

            var result = await _mediator.Send(query);

            Assert.NotNull(result);

            var resultList = result.ToList();
            var distinctValues = resultList.Select(x => x.Value).Distinct().Count();

            Assert.Equal(resultList.Count, distinctValues);
        }

        #endregion
    }
}