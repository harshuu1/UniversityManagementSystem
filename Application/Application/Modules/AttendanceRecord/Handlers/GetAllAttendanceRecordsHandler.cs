using MediatR;
using Interfaces;
using Entities.Models.AttendanceRecord;
using Application.Modules.AttendanceRecord.Queries;

namespace Application.Modules.AttendanceRecord.Handlers
{
    public class GetAllAttendanceRecordsHandler(IAttendanceRecord context, IFieldPermission fieldPermission) : IRequestHandler<GetAllAttendanceRecordsQuery, IEnumerable<AttendanceRecordModel>>
    {
        private readonly IAttendanceRecord _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<AttendanceRecordModel>> Handle(GetAllAttendanceRecordsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllAttendanceRecord()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "AttendanceRecord");
            return items;
        }
    }
}
