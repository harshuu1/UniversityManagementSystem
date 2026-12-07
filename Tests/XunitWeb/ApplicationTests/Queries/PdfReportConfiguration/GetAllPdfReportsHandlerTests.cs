using Application.Modules.PdfReportConfiguration.Queries;
using Dapper;
using DTOs.PdfReportConfiguration;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.PdfReportConfiguration.Queries.PdfReportConfigurationQuerie;

namespace XunitWeb.ApplicationTests.Queries.PdfReportConfiguration
{
    [Collection("PdfReportConfiguration")]
    public class GetAllPdfReportsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;
        private readonly IDbConnection _db;

        public GetAllPdfReportsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
            _db = Services.GetRequiredService<IDbConnection>();
        }

        // =====================================================================
        // Seed: Insert a minimal PdfReportConfiguration row and return its Id
        // =====================================================================
        private async Task<int> SeedPdfReportAsync(string name = "Test Report")
        {
            const string sql = @"
                INSERT INTO [admin].[PdfReportConfiguration]
                (
                    Name,
                    HeaderQuery,
                    DetailQuery,
                    CreatedBy,
                    CreatedDate
                )
                VALUES
                (
                    @Name,
                    @HeaderQuery,
                    @DetailQuery,
                    @CreatedBy,
                    @CreatedDate
                );
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            if (_db.State != ConnectionState.Open)
                _db.Open();

            return await _db.ExecuteScalarAsync<int>(sql, new
            {
                Name = name,
                HeaderQuery = 1,
                DetailQuery = 1,
                CreatedBy = 9999,
                CreatedDate = DateTime.UtcNow
            });
        }

        // =====================================================================
        // Clear: Remove all seeded test rows
        // =====================================================================
        private async Task ClearPdfReportsAsync()
        {
            const string sql = "DELETE FROM [admin].[PdfReportConfiguration] WHERE CreatedBy = @CreatedBy";

            if (_db.State != ConnectionState.Open)
                _db.Open();

            await _db.ExecuteAsync(sql, new { CreatedBy = 9999 });
        }

        // =====================================================================
        // Test 1: Records exist → should return non-empty list
        // =====================================================================
        #region 1 PdfReports Exist

        [Fact]
        public async Task Handle_ShouldReturnAllPdfReports_WhenDbHasRecords()
        {
            // Arrange
            await SeedPdfReportAsync("Test Report");

            var query = new GetPdfReportAllQuery();

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsAssignableFrom<List<PdfReportDto>>(result);
            Assert.NotEmpty(result);

            // Cleanup
            await ClearPdfReportsAsync();
        }

        #endregion

        // =====================================================================
        // Test 2: No records exist → should return empty list, not null
        // =====================================================================
        #region 2 No PdfReports Exist

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenNoPdfReportsExist()
        {
            // Arrange
            await ClearPdfReportsAsync();

            var query = new GetPdfReportAllQuery();

            // Act
            var result = await _mediator.Send(query);

            // Assert
            Assert.NotNull(result);
            Assert.IsAssignableFrom<List<PdfReportDto>>(result);
            Assert.Empty(result);
        }

        #endregion
    }
}