using Entities.Models.ClassTimetable;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ClassTimetable.CardView;

namespace Application.Modules.ClassTimetable.Commands
{
     public sealed record CreateClassTimetableCommand(ClassTimetableModel ClassTimetable) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateClassTimetableCommand(ClassTimetableModel ClassTimetable) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteClassTimetableCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateClassTimetableFormCommand(ClassTimetableCardViewProfileDTO classtimetable) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateClassTimetableFormCommand(ClassTimetableCardViewProfileDTO classtimetable) : IRequest<CreationResponseModel<Int32>>;
}
