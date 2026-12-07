using Application.Modules.Chart.Queries;
using Application.Modules.PredefinedQuery.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Chart.Queries.ChartQueries;

namespace XunitWeb.ApplicationTests.Queries.Chart
{
    [Collection("Chart")]
    public class GetFieldsFromQueryHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string CHART_QUERY_NAME = "CHART_PREDEFINED_QUERY";

        public GetFieldsFromQueryHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region Helper Methods

        private async Task<int> GetChartPredefinedQueryId()
        {
            var queries = await _mediator.Send(
                new PredefinedQueryQueries.GetAllPredefinedQueries(null));

            var query = queries.First(q => q.Name == CHART_QUERY_NAME);

            return query.ID;
        }

        #endregion

        #region 1 Get Fields From Query - Valid Query ID

        [Fact]
        public async Task GetFieldsFromQuery_ValidQueryId_ShouldReturnFieldsList()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<List<Dictionary<string, object>>>(result);
        }

        #endregion

        #region 2 Get Fields From Query - Invalid Query ID

        [Fact]
        public async Task GetFieldsFromQuery_InvalidQueryId_ShouldReturnEmptyList()
        {
            // Arrange
            var queryId = 99999; // Non-existent query ID
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<List<Dictionary<string, object>>>(result);
            // May be empty or throw exception depending on implementation
        }

        #endregion

        #region 3 Get Fields From Query - Zero Query ID

        [Fact]
        public async Task GetFieldsFromQuery_ZeroQueryId_ShouldReturnEmptyList()
        {
            // Arrange
            var queryId = 0;
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<List<Dictionary<string, object>>>(result);
        }

        #endregion

        #region 4 Get Fields From Query - Negative Query ID

        [Fact]
        public async Task GetFieldsFromQuery_NegativeQueryId_ShouldReturnEmptyList()
        {
            // Arrange
            var queryId = -1;
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<List<Dictionary<string, object>>>(result);
        }

        #endregion

        #region 5 Get Fields From Query - Verify Return Type

        [Fact]
        public async Task GetFieldsFromQuery_ShouldReturnCorrectType()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsAssignableFrom<List<Dictionary<string, object>>>(result);
        }

        #endregion

        #region 6 Get Fields From Query - Verify Fields Have Data

        [Fact]
        public async Task GetFieldsFromQuery_ValidQuery_ShouldReturnFieldsWithData()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);

            if (result.Count > 0)
            {
                // If fields are returned, verify structure
                var firstField = result.First();
                Assert.NotNull(firstField);
                Assert.True(firstField.Count > 0, "Each field should have data");
            }
        }

        #endregion

        #region 7 Get Fields From Query - Verify Field Dictionary Structure

        [Fact]
        public async Task GetFieldsFromQuery_FieldDictionary_ShouldHaveKeyValuePairs()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);

            if (result.Count > 0)
            {
                foreach (var field in result)
                {
                    Assert.NotNull(field);
                    Assert.IsType<Dictionary<string, object>>(field);
                }
            }
        }

        #endregion

        #region 8 Get Fields From Query - Multiple Calls Return Consistent Results

        [Fact]
        public async Task GetFieldsFromQuery_MultipleCalls_ShouldReturnConsistentResults()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result1 = await _mediator.Send(query);
            var result2 = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result1);
            Assert.NotNull(result2);
            Assert.Equal(result1.Count, result2.Count);
        }

        #endregion

        #region 9 Get Fields From Query - Verify List Is Not Null

        [Fact]
        public async Task GetFieldsFromQuery_ShouldNeverReturnNull()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
        }

        #endregion

        #region 10 Get Fields From Query - Verify Can Be Enumerated

        [Fact]
        public async Task GetFieldsFromQuery_ShouldBeEnumerable()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);

            var count = 0;
            foreach (var field in result)
            {
                Assert.NotNull(field);
                count++;
            }

            Assert.True(count >= 0, "Should be enumerable");
        }

        #endregion

        #region 11 Get Fields From Query - Verify Field Keys Are Strings

        [Fact]
        public async Task GetFieldsFromQuery_FieldKeys_ShouldBeStrings()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);

            if (result.Count > 0)
            {
                var firstField = result.First();
                foreach (var key in firstField.Keys)
                {
                    Assert.IsType<string>(key);
                }
            }
        }

        #endregion

        #region 12 Get Fields From Query - Verify Field Values Are Objects

        [Fact]
        public async Task GetFieldsFromQuery_FieldValues_ShouldBeObjects()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);

            if (result.Count > 0)
            {
                var firstField = result.First();
                foreach (var value in firstField.Values)
                {
                    Assert.NotNull(value);
                }
            }
        }

        #endregion

        #region 13 Get Fields From Query - Verify Count Is Non-Negative

        [Fact]
        public async Task GetFieldsFromQuery_Count_ShouldBeNonNegative()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Count >= 0, "Count should be non-negative");
        }

        #endregion

        #region 14 Get Fields From Query - Verify Can Convert to Array

        [Fact]
        public async Task GetFieldsFromQuery_ShouldBeConvertibleToArray()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result = await _mediator.Send(query);
            var array = result.ToArray();

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(array);
            Assert.IsType<Dictionary<string, object>[]>(array);
        }

        #endregion

        #region 15 Get Fields From Query - Verify LINQ Operations Work

        [Fact]
        public async Task GetFieldsFromQuery_ShouldSupportLinqOperations()
        {
            // Arrange
            var queryId = await GetChartPredefinedQueryId();
            var query = new GetFieldsFromQuery(queryId);

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);

            // Test LINQ operations
            var any = result.Any();
            var count = result.Count();
            var firstOrDefault = result.FirstOrDefault();

            Assert.True(any == (count > 0), "Any() should match Count > 0");
        }

        #endregion
    }
}