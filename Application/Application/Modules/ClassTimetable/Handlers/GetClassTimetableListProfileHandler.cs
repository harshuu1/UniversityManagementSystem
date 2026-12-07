using MediatR;
using Interfaces;
using Application.Modules.ClassTimetable.Queries;
using Entities.Models.Response;

namespace Application.Modules.ClassTimetable.Handlers
{
    public class GetClassTimetableListProfileHandler(IClassTimetable context) : IRequestHandler<GetClassTimetableListProfileQuery, Response>
    {
        private readonly IClassTimetable _context = context;

        public async Task<Response> Handle(GetClassTimetableListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetClassTimetable_ClassTimetableListProfile(request.Request);
            return result;
        }
    }
}
