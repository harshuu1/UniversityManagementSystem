using MediatR;
using Interfaces;
using Application.Modules.AdmissionSession.Queries;
using Entities.Models.Response;

namespace Application.Modules.AdmissionSession.Handlers
{
    public class GetAdmissionSessionHandler(IAdmissionSession context) : IRequestHandler<GetAdmissionSessionQuery, Response>
    {
        private readonly IAdmissionSession _context = context;

        public async Task<Response> Handle(GetAdmissionSessionQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAdmissionSession(request.Request);
            return result;
        }
    }
}
