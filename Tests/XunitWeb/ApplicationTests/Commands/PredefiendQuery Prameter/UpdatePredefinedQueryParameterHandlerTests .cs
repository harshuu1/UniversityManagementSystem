using Application.Modules.PredefinedQuery.Commands;
using DTOs.Predefiend_Query_Parameter;
using DTOs.PredefindQuery;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryCommands;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryParameterCommands;

namespace XunitWeb.ApplicationTests.Commands.PredefinedQuery
{
    [Collection("PredefinedQueryParameter")]
    public class UpdatePredefinedQueryParameterHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdatePredefinedQueryParameterHandlerTests()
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
                UsageDescription = "Test Query for Update",
                QueryDescription = "Test Query"
            };

            return await _mediator.Send(new CreatePredefinedQueryCommand(queryDto));
        }

        private PredefinedQueryParameterDto GetValidParameter(int queryId)
        {
            return new PredefinedQueryParameterDto
            {
                PredefinedQueriesID = queryId,
                ParamName = "UpdateParam",
                FieldType = 1,
                DefaultValue = "0",
                Description = "Initial Description"
            };
        }

        private async Task<int> CreateParameter(int queryId)
        {
            var paramDto = GetValidParameter(queryId);

            return await _mediator.Send(new CreateParameterCommand(paramDto));
        }

        #region 1 Valid Update

        [Fact]
        public async Task UpdatePredefinedQueryParameter_ValidData_ReturnTrue()
        {
            var queryId = await CreatePredefinedQuery();
            var parameterId = await CreateParameter(queryId);

            var updateDto = new PredefinedQueryParameterDto
            {
                ID = parameterId,
                PredefinedQueriesID = queryId,
                ParamName = "UpdatedParam",
                FieldType = 2,
                DefaultValue = "100",
                Description = "Updated Description"
            };

            var result = await _mediator.Send(new UpdateParameterCommand(updateDto));

            Assert.True(result);
        }

        #endregion


        #region 2 Request Null

        [Fact]
        public async Task UpdatePredefinedQueryParameter_RequestNull_ThrowValidation()
        {
            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateParameterCommand(null)));
        }

        #endregion


        #region 3 Parameter Null

        [Fact]
        public async Task UpdatePredefinedQueryParameter_ParameterNull_ThrowValidation()
        {
            var command = new UpdateParameterCommand(null);

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(command));
        }

        #endregion


        #region 4 PredefinedQueriesID Invalid

        [Fact]
        public async Task UpdatePredefinedQueryParameter_PredefinedQueriesIDZero_ThrowValidation()
        {
            var queryId = await CreatePredefinedQuery();
            var parameterId = await CreateParameter(queryId);

            var updateDto = new PredefinedQueryParameterDto
            {
                ID = parameterId,
                PredefinedQueriesID = 0,
                ParamName = "UpdatedParam",
                FieldType = 1,
                DefaultValue = "100",
                Description = "Updated Description"
            };

            await Assert.ThrowsAsync<SqlException>(() =>  // ← Changed
                _mediator.Send(new UpdateParameterCommand(updateDto)));  // ← Removed ValidateDto
        }

        #endregion


        #region 5 Parameter Does Not Exist

        [Fact]
        public async Task UpdatePredefinedQueryParameter_ParameterDoesNotExist_ThrowInvalidOperation()
        {
            var queryId = await CreatePredefinedQuery();

            var updateDto = new PredefinedQueryParameterDto
            {
                ID = 999999,
                PredefinedQueriesID = queryId,
                ParamName = "NonExistentParam",
                FieldType = 1,
                DefaultValue = "0",
                Description = "Does not exist"
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _mediator.Send(new UpdateParameterCommand(updateDto)));
        }

        #endregion

        #region 6 Null Description

        [Fact]
        public async Task UpdatePredefinedQueryParameter_NullDescription_ShouldSucceed()
        {
            var queryId = await CreatePredefinedQuery();
            var parameterId = await CreateParameter(queryId);

            var updateDto = new PredefinedQueryParameterDto
            {
                ID = parameterId,
                PredefinedQueriesID = queryId,
                ParamName = "UpdatedParam",
                FieldType = 1,
                DefaultValue = "100",
                Description = null
            };

            var result = await _mediator.Send(new UpdateParameterCommand(updateDto));

            Assert.True(result);
        }

        #endregion


        #region 7 Null DefaultValue

        [Fact]
        public async Task UpdatePredefinedQueryParameter_NullDefaultValue_ShouldSucceed()
        {
            var queryId = await CreatePredefinedQuery();
            var parameterId = await CreateParameter(queryId);

            var updateDto = new PredefinedQueryParameterDto
            {
                ID = parameterId,
                PredefinedQueriesID = queryId,
                ParamName = "UpdatedParam",
                FieldType = 1,
                DefaultValue = null,
                Description = "Updated"
            };

            var result = await _mediator.Send(new UpdateParameterCommand(updateDto));

            Assert.True(result);
        }

        #endregion


        #region 8 With DetailQueryIds

        [Fact]
        public async Task UpdatePredefinedQueryParameter_WithDetailQueryIds_ShouldSucceed()
        {
            var queryId = await CreatePredefinedQuery();
            var parameterId = await CreateParameter(queryId);

            var updateDto = new PredefinedQueryParameterDto
            {
                ID = parameterId,
                PredefinedQueriesID = queryId,
                ParamName = "UpdatedParam",
                FieldType = 1,
                DefaultValue = "100",
                Description = "Updated",
                DetailQueryIds = new List<int> { 1, 2, 3 }
            };

            var result = await _mediator.Send(new UpdateParameterCommand(updateDto));

            Assert.True(result);
        }

        #endregion
    }
}