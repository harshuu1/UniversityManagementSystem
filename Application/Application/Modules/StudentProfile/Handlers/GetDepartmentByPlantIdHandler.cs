using MediatR;
using Interfaces;
using Entities.Models.Department;
using Application.Modules.StudentProfile.Queries;

namespace Application.Modules.StudentProfile.Handlers
{
    public class GetDepartmentByPlantIdHandler(IStudentProfile context) : IRequestHandler<GetDepartmentByPlantIdQuery, IEnumerable<DepartmentModel>>
    {
        private readonly IStudentProfile _context = context;

        public async Task<IEnumerable<DepartmentModel>> Handle(GetDepartmentByPlantIdQuery request, CancellationToken cancellationToken)
        {
            var response = await _context.GetDepartmentByPlantId(request.Id);

            if (response == null)
            {
                throw new KeyNotFoundException($"{nameof(response)} not found.");
            }

            return response;
        }
    }
}
