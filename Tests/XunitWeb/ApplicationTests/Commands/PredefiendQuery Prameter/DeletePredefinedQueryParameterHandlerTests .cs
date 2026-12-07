using Application.Modules.PredefinedQuery.Commands;
using DTOs.Predefiend_Query_Parameter;
using DTOs.PredefindQuery;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryCommands;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryParameterCommands;

namespace XunitWeb.ApplicationTests.Commands.PredefinedQuery
{
    [Collection("PredefinedQueryParameter")]
    public class DeletePredefinedQueryParameterHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeletePredefinedQueryParameterHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private async Task<int> CreatePredefinedQuery()
        {
            var queryDto = new PredefinedQueryDto
            {
                Name = TestDataGenerator.QueryName(),
                DynamicQuery = "SELECT 1",
                QueryTypeId = 1,
                PageOffSet = 1,
                PageSize = 10,
                UsageDescription = "XUnit Test Query",
                QueryDescription = "Test Query"
            };

            return await _mediator.Send(new CreatePredefinedQueryCommand(queryDto));
        }

        private PredefinedQueryParameterDto GetValidParameter(int queryId)
        {
            return new PredefinedQueryParameterDto
            {
                PredefinedQueriesID = queryId,
                ParamName = "TestParam",
                FieldType = 2,
                DefaultValue = "Default",
                Description = "XUnit Test Parameter"
            };
        }

        private async Task<int> CreateParameter(int queryId)
        {
            var paramDto = GetValidParameter(queryId);

            return await _mediator.Send(new CreateParameterCommand(paramDto));
        }

        #region 1 Valid Delete

        [Fact]
        public async Task DeletePredefinedQueryParameter_ValidId_ReturnTrue()
        {
            var queryId = await CreatePredefinedQuery();
            var parameterId = await CreateParameter(queryId);

            var result = await _mediator.Send(new DeleteParameterCommand(parameterId));

            Assert.True(result);
        }

        #endregion

        #region 2 Parameter Does Not Exist

        [Fact]
        public async Task DeletePredefinedQueryParameter_ParameterDoesNotExist_ReturnFalse()
        {
            var result = await _mediator.Send(new DeleteParameterCommand(999999));

            Assert.False(result);
        }

        #endregion

        #region 3 ParameterId Zero

        [Fact]
        public async Task DeletePredefinedQueryParameter_ParameterIdZero_ThrowArgumentOutOfRange()
        {
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
                _mediator.Send(new DeleteParameterCommand(0)));
        }

        #endregion

        #region 4 Delete Already Deleted Parameter

        [Fact]
        public async Task DeletePredefinedQueryParameter_AlreadyDeleted_ReturnFalse()
        {
            var queryId = await CreatePredefinedQuery();
            var parameterId = await CreateParameter(queryId);

            // First delete
            var firstDelete = await _mediator.Send(new DeleteParameterCommand(parameterId));
            Assert.True(firstDelete);

            // Second delete attempt
            var secondDelete = await _mediator.Send(new DeleteParameterCommand(parameterId));

            Assert.False(secondDelete);
        }

        #endregion
    }
}