using MediatR;
using Interfaces;
using Application.Modules.AlumniProfile.Queries;
using Entities.Models.Response;

namespace Application.Modules.AlumniProfile.Handlers
{
    public class GetAlumniProfileListProfileHandler(IAlumniProfile context) : IRequestHandler<GetAlumniProfileListProfileQuery, Response>
    {
        private readonly IAlumniProfile _context = context;

        public async Task<Response> Handle(GetAlumniProfileListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAlumniProfile_AlumniProfileListProfile(request.Request);
            return result;
        }
    }
}
