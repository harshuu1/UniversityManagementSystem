using MediatR;
using Interfaces;
using Application.Modules.ScholarshipAward.Queries;
using Entities.Models.Response;

namespace Application.Modules.ScholarshipAward.Handlers
{
    public class GetScholarshipAwardListProfileHandler(IScholarshipAward context) : IRequestHandler<GetScholarshipAwardListProfileQuery, Response>
    {
        private readonly IScholarshipAward _context = context;

        public async Task<Response> Handle(GetScholarshipAwardListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetScholarshipAward_ScholarshipAwardListProfile(request.Request);
            return result;
        }
    }
}
