using DTOs.PdfReportConfiguration;
using Entities.Models.AppUser;
using Entities.Models.PdfReportConfiguration;
using Interfaces;
using MediatR;
using static Application.Modules.AppUser.Queries.AppUserQueries;
using static Application.Modules.PdfReportConfiguration.Queries.PdfReportConfigurationQuerie;

namespace Application.Modules.PdfReportConfiguration.Handler;

public class GetPdfReportConfigurationAllHandler(IPdfReportConfiguration repository)
            : IRequestHandler<GetPdfReportAllQuery, List<PdfReportDto>>
{


    public async Task<List<PdfReportDto>> Handle(GetPdfReportAllQuery request, CancellationToken cancellationToken) => [.. (await repository.GetAll())];


}


