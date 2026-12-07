using DTOs.PdfReportConfiguration;
using MediatR;
using Services;
using static Application.Modules.PdfReportConfiguration.Queries.PdfReportConfigurationQuerie;
 
namespace Application.Modules.PdfReportConfiguration.Handler
{
    public class GetPdfTableFieldsHandler(IPdfReportConfiguration repo) : IRequestHandler<GetPdfTableFieldsQuery, IEnumerable<PdfFieldDto>>
    {
        public Task<IEnumerable<PdfFieldDto>> Handle(GetPdfTableFieldsQuery r, CancellationToken ct)
            => repo.GetTableFields(r.TableId);
    }
}
