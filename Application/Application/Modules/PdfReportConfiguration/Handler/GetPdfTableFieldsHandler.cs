using DTOs.PdfReportConfiguration;
using MediatR;
using Services;
using static Application.Modules.PdfReportConfiguration.Queries.PdfReportConfigurationQuerie;

namespace Application.Modules.PdfReportConfiguration.Handler
{
    public class GetPdfFieldsHandler(IPdfReportConfiguration repo) : IRequestHandler<GetPdfFieldsQuery, IEnumerable<PdfFieldDto>>
    {
        public Task<IEnumerable<PdfFieldDto>> Handle(GetPdfFieldsQuery r, CancellationToken ct)
            => repo.GetPdfFields(r.ReportId);
    }
}