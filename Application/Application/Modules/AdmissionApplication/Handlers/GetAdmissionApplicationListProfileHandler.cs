using MediatR;
using Interfaces;
using Application.Modules.AdmissionApplication.Queries;
using Entities.Models.Response;

namespace Application.Modules.AdmissionApplication.Handlers
{
    public class GetAdmissionApplicationListProfileHandler(IAdmissionApplication context) : IRequestHandler<GetAdmissionApplicationListProfileQuery, Response>
    {
        private readonly IAdmissionApplication _context = context;

        public async Task<Response> Handle(GetAdmissionApplicationListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAdmissionApplication_AdmissionApplicationListProfile(request.Request);
            return result;
        }
    }
}
