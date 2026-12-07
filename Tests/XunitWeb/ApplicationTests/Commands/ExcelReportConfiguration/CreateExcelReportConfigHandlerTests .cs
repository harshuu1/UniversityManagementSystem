using Application.Modules.ExcelReportConfig.Commands;
using Application.Modules.PredefinedQuery.Commands;
using ClientAdmin.Models.ExcelReportConfiguration;
using DTOs.PredefindQuery;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.ExcelReportConfig.Commands.ExcelReportConfigCommand;

namespace XunitWeb.ApplicationTests.Commands.ExcelReportConfiguration
{
    [Collection("ExcelReportConfig")]
    public class CreateExcelReportConfigHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreateExcelReportConfigHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private async Task<int> CreateValidPredefinedQuery()
        {
            var dto = new PredefinedQueryDto
            {
                Name = "Excel_Query_" + Guid.NewGuid(),
                DynamicQuery = "SELECT Id, Name FROM admin.Documents",
                QueryTypeId = 1, // Report
                PageOffSet = 1,
                PageSize = 10,
                UsageDescription = "Excel Test Query",
                QueryDescription = "Used for Excel tests"
            };

            return await _mediator.Send(
                new PredefinedQueryCommands.CreatePredefinedQueryCommand(dto));
        }

        private async Task<ExcelReportConfigDto> GetValidDto()
        {
            var queryId = await CreateValidPredefinedQuery();

            return new ExcelReportConfigDto
            {
                ReportName = "Test_Report_" + Guid.NewGuid(),
                Description = "Test Desc",
                HeaderQueryId = queryId,
                HeaderFields = new List<string> { "Id", "Name" }
            };
        }

        #region 1 Valid Create

        [Fact]
        public async Task CreateExcelReportConfig_ValidModelProvided_ReturnCreatedId()
        {
            var model = await GetValidDto();

            var result = await _mediator.Send(
                new CreateExcelReportConfigCommand(model));

            Assert.True(result > 0);
        }

        #endregion

        #region 2 Duplicate Name

        [Fact]
        public async Task CreateExcelReportConfig_DuplicateNameProvided_ThrowValidation()
        {
            var model1 = await GetValidDto();

            await _mediator.Send(
                new CreateExcelReportConfigCommand(model1));

            var model2 = await GetValidDto();
            model2.ReportName = model1.ReportName;

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _mediator.Send(new CreateExcelReportConfigCommand(model2)));
        }

        #endregion

        #region 3 Name Empty

        [Fact]
        public async Task CreateExcelReportConfig_NameEmpty_ThrowValidation()
        {
            var model = await GetValidDto();
            model.ReportName = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(model);
                await _mediator.Send(new CreateExcelReportConfigCommand(model));
            });
        }

        #endregion

        #region 4 HeaderQuery Empty

        [Fact]
        public async Task CreateExcelReportConfig_HeaderQueryEmpty_ThrowValidation()
        {
            var model = await GetValidDto();
            model.HeaderQueryId = 0;

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateExcelReportConfigCommand(model)));
        }

        #endregion

        #region 5 HeaderFields Empty

        [Fact]
        public async Task CreateExcelReportConfig_HeaderFieldsEmpty_ThrowValidation()
        {
            var model = await GetValidDto();
            model.HeaderFields = new List<string>();

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateExcelReportConfigCommand(model)));
        }

        #endregion
    }
}