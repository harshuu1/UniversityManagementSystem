using MediatR;
using Interfaces;
using Application.Modules.University.Queries;
using Entities.Models.Response;

namespace Application.Modules.University.Handlers
{
    public class GetUniversityHandler(IUniversity context) : IRequestHandler<GetUniversityQuery, Response>
    {
        private readonly IUniversity _context = context;

        public async Task<Response> Handle(GetUniversityQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetUniversity(request.Request);
            return result;
        }
    }
}
