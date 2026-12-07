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
    public class GetParentCategoriesHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetParentCategoriesHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private ReportCategoryDto GetValidDto()
        {
            return new ReportCategoryDto
            {
                Name = TestDataGenerator.ReportCategoryName(),
                Description = "Parent Category Test"
            };
        }

        private async Task<int> CreateCategory(int? parentId = null)
        {
            var dto = GetValidDto();
            dto.ParentId = parentId;

            return await _mediator.Send(
                new ReportCategoryCommands.CreateReportCategoryCommand(dto));
        }

        #region 1 Parent Categories Exist

        [Fact]
        public async Task GetParentCategories_WhenParentsExist_ShouldReturnList()
        {
            var parentId = await CreateCategory();
            var childId = await CreateCategory(parentId);

            var result = await _mediator.Send(
                new ReportCategoryQueries.GetParentCategoriesQuery(childId));

            Assert.NotNull(result);
            Assert.True(result.Any());
        }

        #endregion


        #region 2 No Parent Categories

        [Fact]
        public async Task GetParentCategories_WhenNoParents_ShouldReturnEmptyList()
        {
            var categoryId = await CreateCategory();

            var result = await _mediator.Send(
                new ReportCategoryQueries.GetParentCategoriesQuery(categoryId));

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion
    }
}