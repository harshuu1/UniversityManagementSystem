using MediatR;
using Interfaces;
using DTOs.College;
using Application.Modules.College.Queries;
using Entities.Models.College;

namespace Application.Modules.College.Handlers
{
    public class GetCollegeByIdHandler(ICollege context, IFieldPermission fieldPermission) : IRequestHandler<GetCollegeByIdQuery, CollegeModel?>
    {
        private readonly ICollege _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<CollegeModel?> Handle(GetCollegeByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetCollegeById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "College");
            return item;
        }
    }
}
