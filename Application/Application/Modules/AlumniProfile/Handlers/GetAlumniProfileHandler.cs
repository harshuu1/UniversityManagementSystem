using MediatR;
using Interfaces;
using Application.Modules.AlumniProfile.Queries;
using Entities.Models.Response;

namespace Application.Modules.AlumniProfile.Handlers
{
    public class GetAlumniProfileHandler(IAlumniProfile context) : IRequestHandler<GetAlumniProfileQuery, Response>
    {
        private readonly IAlumniProfile _context = context;

        public async Task<Response> Handle(GetAlumniProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAlumniProfile(request.Request);
            return result;
        }
    }
}
