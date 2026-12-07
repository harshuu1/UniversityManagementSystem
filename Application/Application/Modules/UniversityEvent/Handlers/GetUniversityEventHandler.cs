using MediatR;
using Interfaces;
using Application.Modules.UniversityEvent.Queries;
using Entities.Models.Response;

namespace Application.Modules.UniversityEvent.Handlers
{
    public class GetUniversityEventHandler(IUniversityEvent context) : IRequestHandler<GetUniversityEventQuery, Response>
    {
        private readonly IUniversityEvent _context = context;

        public async Task<Response> Handle(GetUniversityEventQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetUniversityEvent(request.Request);
            return result;
        }
    }
}
