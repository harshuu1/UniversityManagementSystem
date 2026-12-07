using MediatR;
using Interfaces;
using Application.Modules.Designation.Queries;
using Entities.Models.Response;

namespace Application.Modules.Designation.Handlers
{
    public class GetDesignationListProfileHandler(IDesignation context) : IRequestHandler<GetDesignationListProfileQuery, Response>
    {
        private readonly IDesignation _context = context;

        public async Task<Response> Handle(GetDesignationListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetDesignation_DesignationListProfile(request.Request);
            return result;
        }
    }
}
