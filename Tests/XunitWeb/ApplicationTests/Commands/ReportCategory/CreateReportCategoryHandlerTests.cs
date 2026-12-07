using Application.Modules.ReportCategory.Commands;
using DTOs.ReportCategory;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.ReportCategory.Commands.ReportCategoryCommands;

namespace XunitWeb.ApplicationTests.Commands.ReportCategory
{
    [Collection("ReportCategory")]
    public class CreateReportCategoryHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreateReportCategoryHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private ReportCategoryDto GetValidDto()
        {
            return new ReportCategoryDto
            {
                Name = TestDataGenerator.ReportCategoryName(),
                Description = "XUnit Test Category",
                ParentId = null
            };
        }

        #region 1 Valid Category

        [Fact]
        public async Task CreateReportCategory_ValidData_ShouldSucceed()
        {
            var dto = GetValidDto();

            var result = await _mediator.Send(
                new CreateReportCategoryCommand(dto));

            Assert.True(result > 0);
        }

        #endregion

        #region 2 Duplicate Category Name

        [Fact]
        public async Task CreateReportCategory_DuplicateName_ThrowValidation()
        {
            var dto = GetValidDto();

            await _mediator.Send(
                new CreateReportCategoryCommand(dto));

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateReportCategoryCommand(dto)));
        }

        #endregion

        #region 3 Name Required

        [Fact]
        public async Task CreateReportCategory_NameMissing_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.Name = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new CreateReportCategoryCommand(dto));
            });
        }

        #endregion
    }
}