using Application.Modules.ReportCategory.Commands;
using Application.Modules.ReportCategory.Queries;
using DTOs.ReportCategory;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.ReportCategory
{
    [Collection("ReportCategory")]
    public class GetReportCategoriesHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetReportCategoriesHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private ReportCategoryDto GetValidDto()
        {
            return new ReportCategoryDto
            {
                Name = TestDataGenerator.ReportCategoryName(),
                Description = "Paged Category Test"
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
        public async Task GetReportCategories_WhenRecordsExist_ShouldReturnResponse()
        {
            await CreateCategory();

            var req = new Request
            {
                Skip = 0,
                Take = 10
            };

            var result = await _mediator.Send(
                new ReportCategoryQueries.GetReportCategoriesQuery(req));

            Assert.NotNull(result);
            Assert.IsAssignableFrom<Response>(result);
            Assert.NotNull(result.Data);
        }

        #endregion


        #region 2 No Categories Match Filter

        [Fact]
        public async Task GetReportCategories_WhenNoData_ShouldReturnEmptyResponse()
        {
            var req = new Request
            {
                Skip = int.MaxValue,
                Take = 10
            };

            var result = await _mediator.Send(
                new ReportCategoryQueries.GetReportCategoriesQuery(req));

            Assert.NotNull(result);
            Assert.IsAssignableFrom<Response>(result);
        }

        #endregion
    }
}