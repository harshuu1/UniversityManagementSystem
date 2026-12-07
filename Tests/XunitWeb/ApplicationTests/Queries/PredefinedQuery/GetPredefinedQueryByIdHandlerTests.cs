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
    public class GetPredefinedQueryByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetPredefinedQueryByIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private PredefinedQueryDto GetValidDto(string name = null, int queryTypeId = 1)
        {
            return new PredefinedQueryDto
            {
                Name = name ?? TestDataGenerator.PredefinedQueryName(),
                DynamicQuery = "SELECT 1",
                QueryTypeId = queryTypeId,
                PageOffSet = 1,
                PageSize = 10,
                UsageDescription = "Test Query",
                QueryDescription = "Test Description"
            };
        }

        private async Task<int> CreateTestQuery(string name = null, int queryTypeId = 1)
        {
            var dto = GetValidDto(name, queryTypeId);
            return await _mediator.Send(new CreatePredefinedQueryCommand(dto));
        }

        #region 1 Query Exists

        [Fact]
        public async Task GetPredefinedQueryById_WhenQueryExists_ShouldReturnQuery()
        {
            var createdId = await CreateTestQuery();
            var query = new GetPredefinedQueryById(createdId);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.Equal(createdId, result.Id);
        }

        #endregion


        #region 2 Query Does Not Exist

        [Fact]
        public async Task GetPredefinedQueryById_WhenQueryDoesNotExist_ShouldThrowKeyNotFoundException()
        {
            var nonExistentId = 999999;
            var query = new GetPredefinedQueryById(nonExistentId);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _mediator.Send(query));
        }

        #endregion


        #region 3 Correct Name Returned

        [Fact]
        public async Task GetPredefinedQueryById_ReturnedDtoHasCorrectName()
        {
            var queryName = $"SpecificName{TestDataGenerator.RandomAlphabet()}";
            var createdId = await CreateTestQuery(queryName);
            var query = new GetPredefinedQueryById(createdId);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.Equal(queryName, result.Name);
        }

        #endregion


        #region 4 Correct QueryTypeId Returned

        [Fact]
        public async Task GetPredefinedQueryById_ReturnedDtoHasCorrectQueryTypeId()
        {
            var queryTypeId = 2;
            var createdId = await CreateTestQuery(queryTypeId: queryTypeId);
            var query = new GetPredefinedQueryById(createdId);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.Equal(queryTypeId, result.QueryTypeId);
        }

        #endregion


        #region 5 All Required Fields

        [Fact]
        public async Task GetPredefinedQueryById_ReturnedDtoHasAllRequiredFields()
        {
            var createdId = await CreateTestQuery();
            var query = new GetPredefinedQueryById(createdId);

            var result = await _mediator.Send(query);

            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.False(string.IsNullOrWhiteSpace(result.Name));
            Assert.False(string.IsNullOrWhiteSpace(result.DynamicQuery));
            Assert.True(result.QueryTypeId > 0);
        }

        #endregion


        #region 6 Negative Id

        [Fact]
        public async Task GetPredefinedQueryById_NegativeId_ThrowKeyNotFoundException()
        {
            var query = new GetPredefinedQueryById(-1);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _mediator.Send(query));
        }

        #endregion
    }
}