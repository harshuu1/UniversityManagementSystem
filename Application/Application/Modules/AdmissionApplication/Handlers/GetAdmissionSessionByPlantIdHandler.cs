using MediatR;
using Interfaces;
using Entities.Models.AdmissionSession;
using Application.Modules.AdmissionApplication.Queries;

namespace Application.Modules.AdmissionApplication.Handlers
{
    public class GetAdmissionSessionByPlantIdHandler(IAdmissionApplication context) : IRequestHandler<GetAdmissionSessionByPlantIdQuery, IEnumerable<AdmissionSessionModel>>
    {
        private readonly IAdmissionApplication _context = context;

        public async Task<IEnumerable<AdmissionSessionModel>> Handle(GetAdmissionSessionByPlantIdQuery request, CancellationToken cancellationToken)
        {
            var response = await _context.GetAdmissionSessionByPlantId(request.Id);

            if (response == null)
            {
                throw new KeyNotFoundException($"{nameof(response)} not found.");
            }

            return response;
        }
    }
}
