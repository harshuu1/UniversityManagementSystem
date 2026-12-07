using MediatR;
using Interfaces;
using Application.Modules.AdmissionSession.Queries;
using Entities.Models.Response;

namespace Application.Modules.AdmissionSession.Handlers
{
    public class GetAdmissionSessionListProfileHandler(IAdmissionSession context) : IRequestHandler<GetAdmissionSessionListProfileQuery, Response>
    {
        private readonly IAdmissionSession _context = context;

        public async Task<Response> Handle(GetAdmissionSessionListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAdmissionSession_AdmissionSessionListProfile(request.Request);
            return result;
        }
    }
}
