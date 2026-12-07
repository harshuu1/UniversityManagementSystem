using Entities.Models.Campus;
using DTOs.College;
using Entities.Models.College;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.College.Queries
{
     public sealed record GetAllCollegesQuery() : IRequest<IEnumerable<CollegeModel>>;
     public sealed record GetCollegeByIdQuery(Int32 Id) : IRequest<CollegeModel?>;
     public sealed record GetCollegeQuery(Request Request) : IRequest<Response>;
     public sealed record GetCampusByUniversityIdQuery(Int32 Id) : IRequest<IEnumerable<CampusModel>>;
     public sealed record GetCollegeListProfileQuery(Request Request) : IRequest<Response>;
}
