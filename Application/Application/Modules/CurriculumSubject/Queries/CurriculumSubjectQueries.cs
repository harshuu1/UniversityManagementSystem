using DTOs.CurriculumSubject;
using Entities.Models.CurriculumSubject;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.CurriculumSubject.Queries
{
     public sealed record GetAllCurriculumSubjectsQuery() : IRequest<IEnumerable<CurriculumSubjectModel>>;
     public sealed record GetCurriculumSubjectByIdQuery(Int32 Id) : IRequest<CurriculumSubjectModel?>;
     public sealed record GetCurriculumSubjectQuery(Request Request) : IRequest<Response>;
     public sealed record GetCurriculumSubjectListProfileQuery(Request Request) : IRequest<Response>;
}
