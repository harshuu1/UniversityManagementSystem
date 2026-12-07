using DTOs.University;
using Entities.Models.University;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.University.Queries
{
     public sealed record GetAllUniversitysQuery() : IRequest<IEnumerable<UniversityModel>>;
     public sealed record GetUniversityByIdQuery(Int32 Id) : IRequest<UniversityModel?>;
     public sealed record GetUniversityQuery(Request Request) : IRequest<Response>;
     public sealed record GetUniversityListProfileQuery(Request Request) : IRequest<Response>;
}
