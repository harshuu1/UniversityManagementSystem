using MediatR;
using Interfaces;
using Application.Modules.UniversityEvent.Queries;
using Entities.Models.Response;

namespace Application.Modules.UniversityEvent.Handlers
{
    public class GetUniversityEventListProfileHandler(IUniversityEvent context) : IRequestHandler<GetUniversityEventListProfileQuery, Response>
    {
        private readonly IUniversityEvent _context = context;

        public async Task<Response> Handle(GetUniversityEventListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetUniversityEvent_UniversityEventListProfile(request.Request);
            return result;
        }
    }
}
