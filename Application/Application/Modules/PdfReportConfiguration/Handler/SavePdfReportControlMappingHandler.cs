using DTOs.PdfReportConfiguration;
using MediatR;
using Application.Modules.PdfReportConfiguration.Queries;
using Dapper;
using static DapperDB.DapperDbContext;
using static Application.Modules.PdfReportConfiguration.Commands.PdfReportConfigurationCommands;

public class SavePdfReportControlMappingHandler(DbContext context): IRequestHandler<SavePdfReportControlMappingCommand, bool>
{
    public async Task<bool> Handle(SavePdfReportControlMappingCommand r, CancellationToken ct)
    {
        var dto = r.Dto;
        using var conn = context.CreateConnection();
        conn.Open();
        using var tran = conn.BeginTransaction();

        if (dto.EntityId.HasValue)
        {
            if (dto.DetailEntityIds != null && dto.DetailEntityIds.Any())
            {
                foreach (var detailId in dto.DetailEntityIds)
                {
                    await conn.ExecuteAsync(
                        PdfReportConfigurationSQLQuery.InsertMapping,
                        new
                        {
                            ReportId = dto.Id,
                            dto.EntityId,
                            DetailEntityId = detailId,
                            QueryId = (int?)null,
                            DetailQueryId = (int?)null
                        }, tran);
                }
            }
            else
            {
                await conn.ExecuteAsync(
                    PdfReportConfigurationSQLQuery.InsertMapping,
                    new
                    {
                        ReportId = dto.Id,
                        dto.EntityId,
                        DetailEntityId = (int?)null,
                        QueryId = (int?)null,
                        DetailQueryId = (int?)null
                    }, tran);
            }
        }

        if (dto.QueryId.HasValue)
        {
            await conn.ExecuteAsync(
                PdfReportConfigurationSQLQuery.InsertMapping,
                new
                {
                    ReportId = dto.Id,
                    EntityId = (int?)null,
                    DetailEntityId = (int?)null,
                    dto.QueryId,
                    dto.DetailQueryId
                }, tran);
        }

        tran.Commit();
        return true;
    }
}