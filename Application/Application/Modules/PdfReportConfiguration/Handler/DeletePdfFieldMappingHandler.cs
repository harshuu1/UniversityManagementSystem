using MediatR;
using Services;
using static Application.Modules.PdfReportConfiguration.Commands.PdfReportConfigurationCommands;

namespace Application.Modules.PdfReportConfiguration.Handler
{
    public class DeletePdfFieldMappingHandler(IPdfReportConfiguration repo) : IRequestHandler<DeletePdfFieldMappingCommand, bool>
    {
        public Task<bool> Handle(DeletePdfFieldMappingCommand r, CancellationToken ct)
            => repo.DeleteFieldMapping(r.Id);
    }
}