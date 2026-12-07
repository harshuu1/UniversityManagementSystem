using Entities.Models.Response;
using MediatR;
using static Application.Modules.PdfReportConfiguration.Queries.PdfReportConfigurationQuerie;

namespace Application.Modules.PdfReportConfiguration.Handler
{
    public class GetFieldMappingsPagedHandler(IPdfReportConfiguration repo)
        : IRequestHandler<GetFieldMappingsPagedQuery, Response>
    {
        public Task<Response> Handle(GetFieldMappingsPagedQuery r, CancellationToken ct)
            => repo.GetFieldMappingsPagedAsync(r.Request);
    }
}