using MediatR;
using Interfaces;
using Entities.Models.RecruiterCompany;
using Application.Modules.RecruiterCompany.Queries;

namespace Application.Modules.RecruiterCompany.Handlers
{
    public class GetAllRecruiterCompanysHandler(IRecruiterCompany context, IFieldPermission fieldPermission) : IRequestHandler<GetAllRecruiterCompanysQuery, IEnumerable<RecruiterCompanyModel>>
    {
        private readonly IRecruiterCompany _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<RecruiterCompanyModel>> Handle(GetAllRecruiterCompanysQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllRecruiterCompany()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "RecruiterCompany");
            return items;
        }
    }
}
