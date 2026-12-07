using MediatR;
using Interfaces;
using Application.Modules.ClassTimetable.Queries;
using Entities.Models.Response;

namespace Application.Modules.ClassTimetable.Handlers
{
    public class GetClassTimetableHandler(IClassTimetable context) : IRequestHandler<GetClassTimetableQuery, Response>
    {
        private readonly IClassTimetable _context = context;

        public async Task<Response> Handle(GetClassTimetableQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetClassTimetable(request.Request);
            return result;
        }
    }
}
