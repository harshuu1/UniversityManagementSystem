using DTOs.Curriculum;
using Entities.Models.Curriculum;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.Curriculum.Queries
{
     public sealed record GetAllCurriculumsQuery() : IRequest<IEnumerable<CurriculumModel>>;
     public sealed record GetCurriculumByIdQuery(Int32 Id) : IRequest<CurriculumModel?>;
     public sealed record GetCurriculumQuery(Request Request) : IRequest<Response>;
     public sealed record GetCurriculumListProfileQuery(Request Request) : IRequest<Response>;
}
