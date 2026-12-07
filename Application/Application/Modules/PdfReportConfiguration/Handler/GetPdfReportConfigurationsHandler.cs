using Application.Modules.PdfReportConfiguration.Queries;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.PdfReportConfiguration.Handler
{
    public class GetPdfReportConfigurationHandler(IPdfReportConfiguration repository) : IRequestHandler<PdfReportConfigurationQuerie.GetPdfReportConfigurationQuery, Response>
    {
        private readonly IPdfReportConfiguration _repository = repository;

        public async Task<Response> Handle(PdfReportConfigurationQuerie.GetPdfReportConfigurationQuery request,CancellationToken cancellationToken)
        {
            return await _repository.GetPagedListAsync(request.Request);
        }
    }
}
