using Entities.Models.AttendanceRecord;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.AttendanceRecord.CardView;

namespace Application.Modules.AttendanceRecord.Commands
{
     public sealed record CreateAttendanceRecordCommand(AttendanceRecordModel AttendanceRecord) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAttendanceRecordCommand(AttendanceRecordModel AttendanceRecord) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteAttendanceRecordCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateAttendanceRecordFormCommand(AttendanceRecordCardViewProfileDTO attendancerecord) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAttendanceRecordFormCommand(AttendanceRecordCardViewProfileDTO attendancerecord) : IRequest<CreationResponseModel<Int32>>;
}
