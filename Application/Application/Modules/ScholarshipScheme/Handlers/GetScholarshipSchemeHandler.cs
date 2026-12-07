using MediatR;
using Interfaces;
using Application.Modules.ScholarshipScheme.Queries;
using Entities.Models.Response;

namespace Application.Modules.ScholarshipScheme.Handlers
{
    public class GetScholarshipSchemeHandler(IScholarshipScheme context) : IRequestHandler<GetScholarshipSchemeQuery, Response>
    {
        private readonly IScholarshipScheme _context = context;

        public async Task<Response> Handle(GetScholarshipSchemeQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetScholarshipScheme(request.Request);
            return result;
        }
    }
}
