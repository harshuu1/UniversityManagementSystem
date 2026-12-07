using Application.Modules.PredefinedQuery.Commands;
using DTOs.Predefiend_Query_Parameter;
using DTOs.PredefindQuery;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PredefinedQuery.Commands.PredefinedQueryParameterCommands;

namespace XunitWeb.ApplicationTests.Commands.PredefinedQuery
{
    [Collection("PredefinedQueryParameter")]
    public class CreatePredefinedQueryParameterHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreatePredefinedQueryParameterHandlerTests()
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

            return await _mediator.Send(
                new PredefinedQueryCommands.CreatePredefinedQueryCommand(queryDto));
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

        #region 1 Valid Parameter

        [Fact]
        public async Task CreatePredefinedQueryParameter_ValidParameterProvided_ReturnParameterId()
        {
            var queryId = await CreatePredefinedQuery();

            var paramDto = GetValidParameter(queryId);

            var result = await _mediator.Send(new CreateParameterCommand(paramDto));

            Assert.True(result > 0);
        }

        #endregion


        #region 2 Parameter Null

        [Fact]
        public async Task CreatePredefinedQueryParameter_ParameterNull_ThrowValidation()
        {
            var exception = await Assert.ThrowsAsync<ApplicationException>(() =>
                _mediator.Send(new CreateParameterCommand(null)));

            // Optionally verify inner exception
            Assert.IsType<ValidationException>(exception.InnerException);
        }

        #endregion


        #region 3 PredefinedQueriesID Invalid

        [Fact]
        public async Task CreatePredefinedQueryParameter_PredefinedQueriesIDZero_ThrowValidation()
        {
            var paramDto = new PredefinedQueryParameterDto
            {
                PredefinedQueriesID = 0,
                ParamName = "TestParam",
                FieldType = 2,
                DefaultValue = "Default",
                Description = "Test Parameter"
            };

            await Assert.ThrowsAsync<ApplicationException>(() =>
                _mediator.Send(new CreateParameterCommand(paramDto)));
        }

        #endregion

        #region 4 FieldType Invalid

        [Fact]
        public async Task CreatePredefinedQueryParameter_FieldTypeZero_ThrowValidation()
        {
            var queryId = await CreatePredefinedQuery();
            var paramDto = GetValidParameter(queryId);
            paramDto.FieldType = 0;

            await Assert.ThrowsAsync<ApplicationException>(() =>
                _mediator.Send(new CreateParameterCommand(paramDto)));
        }

        #endregion

        #region 5 PredefinedQueriesID Does Not Exist

        [Fact]
        public async Task CreatePredefinedQueryParameter_PredefinedQueriesIDDoesNotExist_ThrowValidation()
        {
            var paramDto = new PredefinedQueryParameterDto
            {
                PredefinedQueriesID = 999999,
                ParamName = "TestParam",
                FieldType = 2,
                DefaultValue = "Default",
                Description = "Test Parameter"
            };

            await Assert.ThrowsAsync<ApplicationException>(() =>
                _mediator.Send(new CreateParameterCommand(paramDto)));
        }

        #endregion


        #region 6 Null Description

        [Fact]
        public async Task CreatePredefinedQueryParameter_NullDescription_ShouldSucceed()
        {
            var queryId = await CreatePredefinedQuery();

            var paramDto = GetValidParameter(queryId);
            paramDto.Description = null;

            var result = await _mediator.Send(new CreateParameterCommand(paramDto));

            Assert.True(result > 0);
        }

        #endregion


        #region 7 Null DefaultValue

        [Fact]
        public async Task CreatePredefinedQueryParameter_NullDefaultValue_ShouldSucceed()
        {
            var queryId = await CreatePredefinedQuery();

            var paramDto = GetValidParameter(queryId);
            paramDto.DefaultValue = null;

            var result = await _mediator.Send(new CreateParameterCommand(paramDto));

            Assert.True(result > 0);
        }

        #endregion


        #region 8 With DetailQueryIds

        [Fact]
        public async Task CreatePredefinedQueryParameter_WithDetailQueryIds_ShouldSucceed()
        {
            var queryId = await CreatePredefinedQuery();

            var paramDto = GetValidParameter(queryId);
            paramDto.DetailQueryIds = new List<int> { 1, 2, 3 };

            var result = await _mediator.Send(new CreateParameterCommand(paramDto));

            Assert.True(result > 0);
        }

        #endregion
    }
}