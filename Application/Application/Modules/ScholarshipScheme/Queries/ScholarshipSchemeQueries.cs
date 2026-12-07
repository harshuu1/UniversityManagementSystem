using DTOs.ScholarshipScheme;
using Entities.Models.ScholarshipScheme;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ScholarshipScheme.Queries
{
     public sealed record GetAllScholarshipSchemesQuery() : IRequest<IEnumerable<ScholarshipSchemeModel>>;
     public sealed record GetScholarshipSchemeByIdQuery(Int32 Id) : IRequest<ScholarshipSchemeModel?>;
     public sealed record GetScholarshipSchemeQuery(Request Request) : IRequest<Response>;
     public sealed record GetScholarshipSchemeListProfileQuery(Request Request) : IRequest<Response>;
}
