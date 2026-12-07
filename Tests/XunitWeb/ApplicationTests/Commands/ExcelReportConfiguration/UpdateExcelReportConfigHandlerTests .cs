using Application.Modules.ExcelReportConfig.Commands;
using ClientAdmin.Models.ExcelReportConfiguration;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.ExcelReportConfig.Commands.ExcelReportConfigCommand;

namespace XunitWeb.ApplicationTests.Commands.ExcelReportConfiguration
{
    [Collection("ExcelReportConfig")]
    public class UpdateExcelReportConfigHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdateExcelReportConfigHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private async Task<int> CreateRecord()
        {
            var dto = new ExcelReportConfigDto
            {
                ReportName = "Update_Test_" + Guid.NewGuid(),
                HeaderQueryId = 1,
                HeaderFields = new List<string> { "Field1" }
            };

            return await _mediator.Send(new CreateExcelReportConfigCommand(dto));
        }

        #region 1 Valid Update

        [Fact]
        public async Task UpdateExcelReportConfig_Valid_ShouldSucceed()
        {
            var id = await CreateRecord();

            var dto = new ExcelReportConfigDto
            {
                Id = id,
                ReportName = "Updated_" + Guid.NewGuid(),
                HeaderQueryId = 1,
                HeaderFields = new List<string> { "Field1" }
            };

            var result = await _mediator.Send(new UpdateExcelReportConfigCommand(dto));

            Assert.True(result);
        }

        #endregion

        #region 2 Invalid Id

        [Fact]
        public async Task UpdateExcelReportConfig_InvalidId_ShouldThrow()
        {
            var dto = new ExcelReportConfigDto
            {
                Id = 0,
                ReportName = "Test",
                HeaderQueryId = 1,
                HeaderFields = new List<string> { "Field1" }
            };

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateExcelReportConfigCommand(dto)));
        }

        #endregion

        #region 3 Duplicate Name

        [Fact]
        public async Task UpdateExcelReportConfig_DuplicateName_ShouldThrow()
        {
            var id1 = await CreateRecord();
            var id2 = await CreateRecord();

            var dto = new ExcelReportConfigDto
            {
                Id = id2,
                ReportName = "SameName",
                HeaderQueryId = 1,
                HeaderFields = new List<string> { "Field1" }
            };

            await _mediator.Send(new UpdateExcelReportConfigCommand(
                new ExcelReportConfigDto
                {
                    Id = id1,
                    ReportName = "SameName",
                    HeaderQueryId = 1,
                    HeaderFields = new List<string> { "Field1" }
                }));

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _mediator.Send(new UpdateExcelReportConfigCommand(dto)));
        }

        #endregion
    }
}
