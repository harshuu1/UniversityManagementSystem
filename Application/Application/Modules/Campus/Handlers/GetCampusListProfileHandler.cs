using MediatR;
using Interfaces;
using Application.Modules.Campus.Queries;
using Entities.Models.Response;

namespace Application.Modules.Campus.Handlers
{
    public class GetCampusListProfileHandler(ICampus context) : IRequestHandler<GetCampusListProfileQuery, Response>
    {
        private readonly ICampus _context = context;

        public async Task<Response> Handle(GetCampusListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetCampus_CampusListProfile(request.Request);
            return result;
        }
    }
}
