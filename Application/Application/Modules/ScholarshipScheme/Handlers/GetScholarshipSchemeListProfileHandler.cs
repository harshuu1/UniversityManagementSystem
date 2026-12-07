using MediatR;
using Interfaces;
using Application.Modules.ScholarshipScheme.Queries;
using Entities.Models.Response;

namespace Application.Modules.ScholarshipScheme.Handlers
{
    public class GetScholarshipSchemeListProfileHandler(IScholarshipScheme context) : IRequestHandler<GetScholarshipSchemeListProfileQuery, Response>
    {
        private readonly IScholarshipScheme _context = context;

        public async Task<Response> Handle(GetScholarshipSchemeListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetScholarshipScheme_ScholarshipSchemeListProfile(request.Request);
            return result;
        }
    }
}
