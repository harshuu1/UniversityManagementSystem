using Entities.Models.StudentAcademicHistory;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.StudentAcademicHistory.CardView;

namespace Application.Modules.StudentAcademicHistory.Commands
{
     public sealed record CreateStudentAcademicHistoryCommand(StudentAcademicHistoryModel StudentAcademicHistory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateStudentAcademicHistoryCommand(StudentAcademicHistoryModel StudentAcademicHistory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteStudentAcademicHistoryCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateStudentAcademicHistoryFormCommand(StudentAcademicHistoryCardViewProfileDTO studentacademichistory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateStudentAcademicHistoryFormCommand(StudentAcademicHistoryCardViewProfileDTO studentacademichistory) : IRequest<CreationResponseModel<Int32>>;
}
