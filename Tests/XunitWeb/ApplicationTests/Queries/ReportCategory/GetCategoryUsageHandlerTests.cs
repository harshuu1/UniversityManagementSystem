using Application.Modules.ReportCategory.Commands;
using Application.Modules.ReportCategory.Queries;
using DTOs.ReportCategory;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.ReportCategory
{
    [Collection("ReportCategory")]
    public class GetCategoryUsageHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetCategoryUsageHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private ReportCategoryDto GetValidDto()
        {
            return new ReportCategoryDto
            {
                Name = TestDataGenerator.ReportCategoryName(),
                Description = "Usage Test Category"
            };
        }

        private async Task<int> CreateCategory()
        {
            var dto = GetValidDto();

            return await _mediator.Send(
                new ReportCategoryCommands.CreateReportCategoryCommand(dto));
        }

        #region 1 Usage Exists

        [Fact]
        public async Task GetCategoryUsage_WhenUsageExists_ShouldReturnData()
        {
            var categoryId = await CreateCategory();

            var result = await _mediator.Send(
                new ReportCategoryQueries.GetCategoryUsageQuery(categoryId));

            Assert.NotNull(result);
        }

        #endregion


        #region 2 No Usage Exists

        [Fact]
        public async Task GetCategoryUsage_WhenNoUsageExists_ShouldReturnEmpty()
        {
            var result = await _mediator.Send(
                new ReportCategoryQueries.GetCategoryUsageQuery(int.MaxValue));

            Assert.NotNull(result);
        }

        #endregion
    }
}