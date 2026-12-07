using MediatR;
using Interfaces;
using Application.Modules.ScholarshipAward.Queries;
using Entities.Models.Response;

namespace Application.Modules.ScholarshipAward.Handlers
{
    public class GetScholarshipAwardHandler(IScholarshipAward context) : IRequestHandler<GetScholarshipAwardQuery, Response>
    {
        private readonly IScholarshipAward _context = context;

        public async Task<Response> Handle(GetScholarshipAwardQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetScholarshipAward(request.Request);
            return result;
        }
    }
}
