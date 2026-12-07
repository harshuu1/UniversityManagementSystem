using Application.Modules.ReportCategory.Commands;
using DTOs.ReportCategory;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.ReportCategory.Commands.ReportCategoryCommands;

namespace XunitWeb.ApplicationTests.Commands.ReportCategory
{
    [Collection("ReportCategory")]
    public class DeleteReportCategoryHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeleteReportCategoryHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private ReportCategoryDto GetValidDto()
        {
            return new ReportCategoryDto
            {
                Name = TestDataGenerator.ReportCategoryName(),
                Description = "Delete Test Category"
            };
        }

        private async Task<int> CreateCategory()
        {
            var dto = GetValidDto();

            return await _mediator.Send(
                new CreateReportCategoryCommand(dto));
        }

        #region 1 Delete Category Successfully

        [Fact]
        public async Task DeleteReportCategory_ValidId_ShouldReturnTrue()
        {
            var id = await CreateCategory();

            var result = await _mediator.Send(
                new DeleteReportCategoryCommand(id));

            Assert.True(result);
        }

        #endregion

        #region 2 Delete Category Invalid Id

        [Fact]
        public async Task DeleteReportCategory_InvalidId_ShouldReturnFalse()
        {
            var result = await _mediator.Send(
                new DeleteReportCategoryCommand(int.MaxValue));

            Assert.False(result);
        }

        #endregion
    }
}