using Application.Modules.ReportCategory.Commands;
using Application.Modules.ReportCategory.Queries;
using DTOs.ReportCategory;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.ReportCategory
{
    [Collection("ReportCategory")]
    public class GetReportCategoryByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetReportCategoryByIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private ReportCategoryDto GetValidDto()
        {
            return new ReportCategoryDto
            {
                Name = TestDataGenerator.ReportCategoryName(),
                Description = "GetById Test Category"
            };
        }

        private async Task<int> CreateCategory()
        {
            var dto = GetValidDto();

            return await _mediator.Send(
                new ReportCategoryCommands.CreateReportCategoryCommand(dto));
        }

        #region 1 Category Exists

        [Fact]
        public async Task GetReportCategoryById_WhenCategoryExists_ShouldReturnCategory()
        {
            var id = await CreateCategory();

            var result = await _mediator.Send(
                new ReportCategoryQueries.GetReportCategoryByIdQuery(id));

            Assert.NotNull(result);
            Assert.Equal(id, result.ID);
        }

        #endregion


        #region 2 Category Not Found

        [Fact]
        public async Task GetReportCategoryById_WhenCategoryNotFound_ShouldThrowKeyNotFoundException()
        {
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _mediator.Send(new ReportCategoryQueries.GetReportCategoryByIdQuery(int.MaxValue)));
        }

        #endregion
    }
}