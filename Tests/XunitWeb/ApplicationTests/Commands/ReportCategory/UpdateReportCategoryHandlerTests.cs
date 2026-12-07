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
    public class UpdateReportCategoryHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdateReportCategoryHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private ReportCategoryDto GetValidDto()
        {
            return new ReportCategoryDto
            {
                Name = TestDataGenerator.ReportCategoryName(),
                Description = "XUnit Test Category"
            };
        }

        private async Task<int> CreateCategory()
        {
            var dto = GetValidDto();

            return await _mediator.Send(
                new CreateReportCategoryCommand(dto));
        }

        #region 1 Valid Update

        [Fact]
        public async Task UpdateReportCategory_ValidData_ShouldReturnTrue()
        {
            var id = await CreateCategory();

            var dto = new ReportCategoryDto
            {
                ID = id,
                Name = TestDataGenerator.ReportCategoryName(),
                Description = "Updated Description"
            };

            var result = await _mediator.Send(
                new UpdateReportCategoryCommand(dto));

            Assert.True(result);
        }

        #endregion

        #region 2 Duplicate Name

        [Fact]
        public async Task UpdateReportCategory_DuplicateName_ThrowValidation()
        {
            // Create first category with specific name
            var dto1 = GetValidDto();
            dto1.Name = "UniqueCategory123";
            var id1 = await _mediator.Send(new CreateReportCategoryCommand(dto1));

            // Create second category
            var id2 = await CreateCategory();

            // Try to update second category to have first category's name
            var updateDto = new ReportCategoryDto
            {
                ID = id2,
                Name = "UniqueCategory123" 
            };

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateReportCategoryCommand(updateDto)));
        }

        #endregion

        #region 3 Invalid Id

        [Fact]
        public async Task UpdateReportCategory_InvalidId_ShouldReturnFalse()
        {
            var dto = new ReportCategoryDto
            {
                ID = int.MaxValue,
                Name = TestDataGenerator.ReportCategoryName()
            };

            var result = await _mediator.Send(
                new UpdateReportCategoryCommand(dto));

            Assert.False(result);
        }

        #endregion

        #region 4 Name Required

        [Fact]
        public async Task UpdateReportCategory_NameMissing_ThrowValidation()
        {
            var id = await CreateCategory();

            var dto = new ReportCategoryDto
            {
                ID = id,
                Name = ""
            };

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new UpdateReportCategoryCommand(dto));
            });
        }

        #endregion
    }
}