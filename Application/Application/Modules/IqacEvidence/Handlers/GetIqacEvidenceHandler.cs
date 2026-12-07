using MediatR;
using Interfaces;
using Application.Modules.IqacEvidence.Queries;
using Entities.Models.Response;

namespace Application.Modules.IqacEvidence.Handlers
{
    public class GetIqacEvidenceHandler(IIqacEvidence context) : IRequestHandler<GetIqacEvidenceQuery, Response>
    {
        private readonly IIqacEvidence _context = context;

        public async Task<Response> Handle(GetIqacEvidenceQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetIqacEvidence(request.Request);
            return result;
        }
    }
}
