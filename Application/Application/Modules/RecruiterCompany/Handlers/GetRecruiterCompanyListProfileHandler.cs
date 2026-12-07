using MediatR;
using Interfaces;
using Application.Modules.RecruiterCompany.Queries;
using Entities.Models.Response;

namespace Application.Modules.RecruiterCompany.Handlers
{
    public class GetRecruiterCompanyListProfileHandler(IRecruiterCompany context) : IRequestHandler<GetRecruiterCompanyListProfileQuery, Response>
    {
        private readonly IRecruiterCompany _context = context;

        public async Task<Response> Handle(GetRecruiterCompanyListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetRecruiterCompany_RecruiterCompanyListProfile(request.Request);
            return result;
        }
    }
}
