using MediatR;
using Interfaces;
using Application.Modules.AttendanceRecord.Queries;
using Entities.Models.Response;

namespace Application.Modules.AttendanceRecord.Handlers
{
    public class GetAttendanceRecordHandler(IAttendanceRecord context) : IRequestHandler<GetAttendanceRecordQuery, Response>
    {
        private readonly IAttendanceRecord _context = context;

        public async Task<Response> Handle(GetAttendanceRecordQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAttendanceRecord(request.Request);
            return result;
        }
    }
}
