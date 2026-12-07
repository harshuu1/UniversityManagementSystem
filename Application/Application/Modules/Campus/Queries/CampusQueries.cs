using DTOs.Campus;
using Entities.Models.Campus;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.Campus.Queries
{
     public sealed record GetAllCampussQuery() : IRequest<IEnumerable<CampusModel>>;
     public sealed record GetCampusByIdQuery(Int32 Id) : IRequest<CampusModel?>;
     public sealed record GetCampusQuery(Request Request) : IRequest<Response>;
     public sealed record GetCampusListProfileQuery(Request Request) : IRequest<Response>;
}
