using MediatR;
using Interfaces;
using DTOs.AdmissionApplication;
using Application.Modules.AdmissionApplication.Queries;
using Entities.Models.AdmissionApplication;

namespace Application.Modules.AdmissionApplication.Handlers
{
    public class GetAdmissionApplicationByIdHandler(IAdmissionApplication context, IFieldPermission fieldPermission) : IRequestHandler<GetAdmissionApplicationByIdQuery, AdmissionApplicationModel?>
    {
        private readonly IAdmissionApplication _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<AdmissionApplicationModel?> Handle(GetAdmissionApplicationByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetAdmissionApplicationById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "AdmissionApplication");
            return item;
        }
    }
}
