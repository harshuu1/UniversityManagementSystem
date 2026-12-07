using DTOs.PdfReportConfiguration;
using MediatR;
using static Application.Modules.PdfReportConfiguration.Queries.PdfReportConfigurationQuerie;



namespace Application.Modules.PdfReportConfiguration.Handler
{
    public class GetPdfReportConfigurationByIdHandler(IPdfReportConfiguration repository) : IRequestHandler<GetPdfReportConfigurationByIdQuery, PRCDto?>
    {
        private readonly IPdfReportConfiguration _repository = repository;

        public async Task<PRCDto?> Handle(GetPdfReportConfigurationByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetById(request.Id);
        }
    }
}
