using MediatR;
using Interfaces;
using Entities.Models.AdmissionSession;
using Application.Modules.AdmissionSession.Queries;

namespace Application.Modules.AdmissionSession.Handlers
{
    public class GetAllAdmissionSessionsHandler(IAdmissionSession context, IFieldPermission fieldPermission) : IRequestHandler<GetAllAdmissionSessionsQuery, IEnumerable<AdmissionSessionModel>>
    {
        private readonly IAdmissionSession _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<AdmissionSessionModel>> Handle(GetAllAdmissionSessionsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllAdmissionSession()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "AdmissionSession");
            return items;
        }
    }
}
