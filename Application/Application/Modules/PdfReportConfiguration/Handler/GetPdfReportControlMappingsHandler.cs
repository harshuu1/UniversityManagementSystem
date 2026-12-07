using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTOs.PdfReportConfiguration;
using MediatR;
using static Application.Modules.PdfReportConfiguration.Queries.PdfReportConfigurationQuerie;


public class GetPdfReportControlMappingsHandler(IPdfReportConfiguration repo): IRequestHandler<GetPdfReportControlMappingsQuery, IEnumerable<PRCMappingDto>>
{
    public Task<IEnumerable<PRCMappingDto>> Handle(GetPdfReportControlMappingsQuery r, CancellationToken ct)
        => repo.GetMappings(r.ReportId);
}
