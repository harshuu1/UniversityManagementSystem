using DTOs.AcademicSubject;
using Entities.Models.AcademicSubject;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.AcademicSubject.Queries
{
     public sealed record GetAllAcademicSubjectsQuery() : IRequest<IEnumerable<AcademicSubjectModel>>;
     public sealed record GetAcademicSubjectByIdQuery(Int32 Id) : IRequest<AcademicSubjectModel?>;
     public sealed record GetAcademicSubjectQuery(Request Request) : IRequest<Response>;
     public sealed record GetAcademicSubjectListProfileQuery(Request Request) : IRequest<Response>;
}
