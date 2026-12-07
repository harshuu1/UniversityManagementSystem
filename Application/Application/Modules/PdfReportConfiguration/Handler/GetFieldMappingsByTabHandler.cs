using DTOs.PdfReportConfiguration;
using MediatR;
using Services;
using static Application.Modules.PdfReportConfiguration.Queries.PdfReportConfigurationQuerie;

namespace Application.Modules.PdfReportConfiguration.Handler
{
    public class GetFieldMappingsByTabHandler(IPdfReportConfiguration repo) : IRequestHandler<GetFieldMappingsByTabQuery, IEnumerable<PRCMappingDto>>
    {
        public Task<IEnumerable<PRCMappingDto>> Handle(GetFieldMappingsByTabQuery r, CancellationToken ct)
            => repo.GetFieldMappingsByTab(
                r.ReportId,
                r.TabIndex,
                r.DetailEntityId,
                r.DetailQueryId
            );
    }
}