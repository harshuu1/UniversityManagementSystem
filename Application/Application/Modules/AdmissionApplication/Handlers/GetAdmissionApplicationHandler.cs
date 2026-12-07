using MediatR;
using Interfaces;
using Application.Modules.AdmissionApplication.Queries;
using Entities.Models.Response;

namespace Application.Modules.AdmissionApplication.Handlers
{
    public class GetAdmissionApplicationHandler(IAdmissionApplication context) : IRequestHandler<GetAdmissionApplicationQuery, Response>
    {
        private readonly IAdmissionApplication _context = context;

        public async Task<Response> Handle(GetAdmissionApplicationQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAdmissionApplication(request.Request);
            return result;
        }
    }
}
