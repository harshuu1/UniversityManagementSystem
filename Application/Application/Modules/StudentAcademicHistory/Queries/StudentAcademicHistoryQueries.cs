using DTOs.StudentAcademicHistory;
using Entities.Models.StudentAcademicHistory;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.StudentAcademicHistory.Queries
{
     public sealed record GetAllStudentAcademicHistorysQuery() : IRequest<IEnumerable<StudentAcademicHistoryModel>>;
     public sealed record GetStudentAcademicHistoryByIdQuery(Int32 Id) : IRequest<StudentAcademicHistoryModel?>;
     public sealed record GetStudentAcademicHistoryQuery(Request Request) : IRequest<Response>;
     public sealed record GetStudentAcademicHistoryListProfileQuery(Request Request) : IRequest<Response>;
}
