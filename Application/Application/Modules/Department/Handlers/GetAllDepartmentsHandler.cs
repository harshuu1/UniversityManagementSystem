using MediatR;
using Interfaces;
using Entities.Models.Department;
using Application.Modules.Department.Queries;

namespace Application.Modules.Department.Handlers
{
    public class GetAllDepartmentsHandler(IDepartment context, IFieldPermission fieldPermission) : IRequestHandler<GetAllDepartmentsQuery, IEnumerable<DepartmentModel>>
    {
        private readonly IDepartment _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<DepartmentModel>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllDepartment()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "Department");
            return items;
        }
    }
}
