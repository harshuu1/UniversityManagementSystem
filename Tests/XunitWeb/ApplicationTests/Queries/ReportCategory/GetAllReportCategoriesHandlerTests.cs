using Application.Modules.ReportCategory.Commands;
using Application.Modules.ReportCategory.Queries;
using DTOs.ReportCategory;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.ReportCategory
{
    [Collection("ReportCategory")]
    public class GetAllReportCategoriesHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllReportCategoriesHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private ReportCategoryDto GetValidDto()
        {
            return new ReportCategoryDto
            {
                Name = TestDataGenerator.ReportCategoryName(),
                Description = "GetAll Test Category"
            };
        }

        private async Task<int> CreateCategory()
        {
            var dto = GetValidDto();

            return await _mediator.Send(
                new ReportCategoryCommands.CreateReportCategoryCommand(dto));
        }

        #region 1 Categories Exist

        [Fact]
        public async Task GetAllReportCategories_WhenRecordsExist_ShouldReturnList()
        {
            await CreateCategory();

            var result = await _mediator.Send(
                new ReportCategoryQueries.GetAllReportCategoriesQuery());

            Assert.NotNull(result);
            Assert.True(result.Any());
        }

        #endregion

        #region 2 No Categories

        [Fact]
        public async Task GetAllReportCategories_WhenNoData_ShouldReturnList()
        {
            var result = await _mediator.Send(
                new ReportCategoryQueries.GetAllReportCategoriesQuery());

            Assert.NotNull(result);
            Assert.IsAssignableFrom<IEnumerable<ReportCategoryDto>>(result);
        }

        #endregion
    }
}