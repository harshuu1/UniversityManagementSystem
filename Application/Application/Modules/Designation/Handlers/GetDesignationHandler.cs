using MediatR;
using Interfaces;
using Application.Modules.Designation.Queries;
using Entities.Models.Response;

namespace Application.Modules.Designation.Handlers
{
    public class GetDesignationHandler(IDesignation context) : IRequestHandler<GetDesignationQuery, Response>
    {
        private readonly IDesignation _context = context;

        public async Task<Response> Handle(GetDesignationQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetDesignation(request.Request);
            return result;
        }
    }
}
