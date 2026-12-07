using MediatR;
using Interfaces;
using DTOs.AttendanceRecord;
using Application.Modules.AttendanceRecord.Queries;
using Entities.Models.AttendanceRecord;

namespace Application.Modules.AttendanceRecord.Handlers
{
    public class GetAttendanceRecordByIdHandler(IAttendanceRecord context, IFieldPermission fieldPermission) : IRequestHandler<GetAttendanceRecordByIdQuery, AttendanceRecordModel?>
    {
        private readonly IAttendanceRecord _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<AttendanceRecordModel?> Handle(GetAttendanceRecordByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetAttendanceRecordById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "AttendanceRecord");
            return item;
        }
    }
}
