using MediatR;
using Application.Modules.PdfReportConfiguration.Queries;
using Dapper;
using static DapperDB.DapperDbContext;
using static Application.Modules.PdfReportConfiguration.Commands.PdfReportConfigurationCommands;

namespace Application.Modules.PdfReportConfiguration.Handler
{
    public class SavePdfFieldMappingHandler(DbContext context) : IRequestHandler<SavePdfFieldMappingCommand, int>
    {
        public async Task<int> Handle(SavePdfFieldMappingCommand r, CancellationToken ct)
        {
            var dto = r.Dto;
            using var conn = context.CreateConnection();

            var pdfExists = await conn.ExecuteScalarAsync<int>(
                PdfReportConfigurationSQLQuery.CheckDuplicateFieldMapping,
                new { dto.ReportId, dto.PdfFieldName });

            if (pdfExists > 0)
                throw new InvalidOperationException(
                    $"PDF field '{dto.PdfFieldName}' is already mapped. Please select a different field.");

            if (dto.EntityFieldId.HasValue)
            {
                var entityExists = await conn.ExecuteScalarAsync<int>(
                    PdfReportConfigurationSQLQuery.CheckDuplicateEntityFieldMapping,
                    new { dto.ReportId, dto.EntityFieldId, dto.DetailEntityId });

                if (entityExists > 0)
                    throw new InvalidOperationException(
                        $"Entity field is already mapped. Please select a different field.");
            }

            if (!string.IsNullOrWhiteSpace(dto.QueryFieldName))
            {
                var queryExists = await conn.ExecuteScalarAsync<int>(
                    PdfReportConfigurationSQLQuery.CheckDuplicateQueryFieldMapping,
                    new { dto.ReportId, dto.QueryFieldName, dto.DetailQueryId });

                if (queryExists > 0)
                    throw new InvalidOperationException(
                        $"Query field '{dto.QueryFieldName}' is already mapped. Please select a different field.");
            }

            return await conn.QuerySingleAsync<int>(
                PdfReportConfigurationSQLQuery.InsertFieldMapping,
                new
                {
                    dto.ReportId,
                    dto.EntityId,
                    dto.DetailEntityId,
                    dto.QueryId,
                    dto.DetailQueryId,
                    dto.PdfFieldName,
                    dto.EntityFieldId,
                    dto.QueryFieldName
                });
        }
    }
}