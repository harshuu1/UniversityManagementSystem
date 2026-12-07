using MediatR;
using Interfaces;
using DTOs.AdmissionSession;
using Application.Modules.AdmissionSession.Queries;
using Entities.Models.AdmissionSession;

namespace Application.Modules.AdmissionSession.Handlers
{
    public class GetAdmissionSessionByIdHandler(IAdmissionSession context, IFieldPermission fieldPermission) : IRequestHandler<GetAdmissionSessionByIdQuery, AdmissionSessionModel?>
    {
        private readonly IAdmissionSession _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<AdmissionSessionModel?> Handle(GetAdmissionSessionByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetAdmissionSessionById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "AdmissionSession");
            return item;
        }
    }
}
