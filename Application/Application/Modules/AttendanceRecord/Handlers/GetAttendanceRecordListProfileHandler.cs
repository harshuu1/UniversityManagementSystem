using MediatR;
using Interfaces;
using Application.Modules.AttendanceRecord.Queries;
using Entities.Models.Response;

namespace Application.Modules.AttendanceRecord.Handlers
{
    public class GetAttendanceRecordListProfileHandler(IAttendanceRecord context) : IRequestHandler<GetAttendanceRecordListProfileQuery, Response>
    {
        private readonly IAttendanceRecord _context = context;

        public async Task<Response> Handle(GetAttendanceRecordListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAttendanceRecord_AttendanceRecordListProfile(request.Request);
            return result;
        }
    }
}
