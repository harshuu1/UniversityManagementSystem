using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using static Application.Modules.PdfReportConfiguration.Commands.PdfReportConfigurationCommands;


public class DeletePdfReportControlMappingHandler(IPdfReportConfiguration repo) : IRequestHandler<DeletePdfReportControlMappingCommand, bool>
{
    public Task<bool> Handle(DeletePdfReportControlMappingCommand r, CancellationToken ct)
        => repo.DeleteMapping(r.Id);
}
