using DTOs.AlumniProfile;
using Entities.Models.AlumniProfile;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.AlumniProfile.Queries
{
     public sealed record GetAllAlumniProfilesQuery() : IRequest<IEnumerable<AlumniProfileModel>>;
     public sealed record GetAlumniProfileByIdQuery(Int32 Id) : IRequest<AlumniProfileModel?>;
     public sealed record GetAlumniProfileQuery(Request Request) : IRequest<Response>;
     public sealed record GetAlumniProfileListProfileQuery(Request Request) : IRequest<Response>;
}
