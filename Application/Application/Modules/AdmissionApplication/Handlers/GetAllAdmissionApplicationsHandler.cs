using MediatR;
using Interfaces;
using Entities.Models.AdmissionApplication;
using Application.Modules.AdmissionApplication.Queries;

namespace Application.Modules.AdmissionApplication.Handlers
{
    public class GetAllAdmissionApplicationsHandler(IAdmissionApplication context, IFieldPermission fieldPermission) : IRequestHandler<GetAllAdmissionApplicationsQuery, IEnumerable<AdmissionApplicationModel>>
    {
        private readonly IAdmissionApplication _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<AdmissionApplicationModel>> Handle(GetAllAdmissionApplicationsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllAdmissionApplication()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "AdmissionApplication");
            return items;
        }
    }
}
