using DTOs.AttendanceRecord;
using Entities.Models.AttendanceRecord;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.AttendanceRecord.Queries
{
     public sealed record GetAllAttendanceRecordsQuery() : IRequest<IEnumerable<AttendanceRecordModel>>;
     public sealed record GetAttendanceRecordByIdQuery(Int32 Id) : IRequest<AttendanceRecordModel?>;
     public sealed record GetAttendanceRecordQuery(Request Request) : IRequest<Response>;
     public sealed record GetAttendanceRecordListProfileQuery(Request Request) : IRequest<Response>;
}
