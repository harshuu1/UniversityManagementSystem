using MediatR;
using Interfaces;
using DTOs.RecruiterCompany;
using Application.Modules.RecruiterCompany.Queries;
using Entities.Models.RecruiterCompany;

namespace Application.Modules.RecruiterCompany.Handlers
{
    public class GetRecruiterCompanyByIdHandler(IRecruiterCompany context, IFieldPermission fieldPermission) : IRequestHandler<GetRecruiterCompanyByIdQuery, RecruiterCompanyModel?>
    {
        private readonly IRecruiterCompany _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<RecruiterCompanyModel?> Handle(GetRecruiterCompanyByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetRecruiterCompanyById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "RecruiterCompany");
            return item;
        }
    }
}
