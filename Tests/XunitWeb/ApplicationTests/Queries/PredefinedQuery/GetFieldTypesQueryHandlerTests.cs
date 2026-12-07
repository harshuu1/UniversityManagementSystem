using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PredefinedQuery.Queries.PredefinedQueryQueries;

namespace XunitWeb.ApplicationTests.Queries.PredefinedQuery
{
    [Collection("PredefinedQuery")]
    public class GetFieldTypesQueryHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetFieldTypesQueryHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        #region 1 Query Executes Successfully

        [Fact]
        public async Task GetFieldTypes_ShouldReturnCollection()
        {
            var query = new GetFieldTypesQuery();

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
        }

        #endregion


        #region 2 Result Should Be Enumerable

        [Fact]
        public async Task GetFieldTypes_ResultShouldBeEnumerable()
        {
            var query = new GetFieldTypesQuery();

            var result = await _mediator.Send(query);

            Assert.IsAssignableFrom<IEnumerable<dynamic>>(result);
        }

        #endregion


        #region 3 No Duplicate Field Type Names (if data exists)

        [Fact]
        public async Task GetFieldTypes_NoDuplicateFieldTypeNames()
        {
            var query = new GetFieldTypesQuery();

            var result = await _mediator.Send(query);

            Assert.NotNull(result);

            var fieldTypes = result.ToList();

            if (fieldTypes.Any())
            {
                var distinctNames = fieldTypes
                    .Select(f => f.Name.ToLower())
                    .Distinct()
                    .Count();

                Assert.Equal(fieldTypes.Count, distinctNames);
            }
        }

        #endregion
    }
}