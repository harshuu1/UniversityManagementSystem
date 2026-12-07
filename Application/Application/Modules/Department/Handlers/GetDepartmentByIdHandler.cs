using MediatR;
using Interfaces;
using DTOs.Department;
using Application.Modules.Department.Queries;
using Entities.Models.Department;

namespace Application.Modules.Department.Handlers
{
    public class GetDepartmentByIdHandler(IDepartment context, IFieldPermission fieldPermission) : IRequestHandler<GetDepartmentByIdQuery, DepartmentModel?>
    {
        private readonly IDepartment _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<DepartmentModel?> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetDepartmentById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "Department");
            return item;
        }
    }
}
