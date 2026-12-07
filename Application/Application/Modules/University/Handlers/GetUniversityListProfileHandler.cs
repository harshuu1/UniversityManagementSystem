using MediatR;
using Interfaces;
using Application.Modules.University.Queries;
using Entities.Models.Response;

namespace Application.Modules.University.Handlers
{
    public class GetUniversityListProfileHandler(IUniversity context) : IRequestHandler<GetUniversityListProfileQuery, Response>
    {
        private readonly IUniversity _context = context;

        public async Task<Response> Handle(GetUniversityListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetUniversity_UniversityListProfile(request.Request);
            return result;
        }
    }
}
