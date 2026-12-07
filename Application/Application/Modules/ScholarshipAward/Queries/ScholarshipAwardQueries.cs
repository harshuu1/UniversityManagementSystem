using DTOs.ScholarshipAward;
using Entities.Models.ScholarshipAward;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ScholarshipAward.Queries
{
     public sealed record GetAllScholarshipAwardsQuery() : IRequest<IEnumerable<ScholarshipAwardModel>>;
     public sealed record GetScholarshipAwardByIdQuery(Int32 Id) : IRequest<ScholarshipAwardModel?>;
     public sealed record GetScholarshipAwardQuery(Request Request) : IRequest<Response>;
     public sealed record GetScholarshipAwardListProfileQuery(Request Request) : IRequest<Response>;
}
