using MediatR;
using Interfaces;
using Application.Modules.IqacEvidence.Queries;
using Entities.Models.Response;

namespace Application.Modules.IqacEvidence.Handlers
{
    public class GetIqacEvidenceListProfileHandler(IIqacEvidence context) : IRequestHandler<GetIqacEvidenceListProfileQuery, Response>
    {
        private readonly IIqacEvidence _context = context;

        public async Task<Response> Handle(GetIqacEvidenceListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetIqacEvidence_IqacEvidenceListProfile(request.Request);
            return result;
        }
    }
}
