using MediatR;
using Interfaces;
using Application.Modules.RecruiterCompany.Queries;
using Entities.Models.Response;

namespace Application.Modules.RecruiterCompany.Handlers
{
    public class GetRecruiterCompanyHandler(IRecruiterCompany context) : IRequestHandler<GetRecruiterCompanyQuery, Response>
    {
        private readonly IRecruiterCompany _context = context;

        public async Task<Response> Handle(GetRecruiterCompanyQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetRecruiterCompany(request.Request);
            return result;
        }
    }
}
