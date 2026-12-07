using MediatR;
using Interfaces;
using Entities.Models.College;
using Application.Modules.Department.Queries;

namespace Application.Modules.Department.Handlers
{
    public class GetCollegeByPlantIdHandler(IDepartment context) : IRequestHandler<GetCollegeByPlantIdQuery, IEnumerable<CollegeModel>>
    {
        private readonly IDepartment _context = context;

        public async Task<IEnumerable<CollegeModel>> Handle(GetCollegeByPlantIdQuery request, CancellationToken cancellationToken)
        {
            var response = await _context.GetCollegeByPlantId(request.Id);

            if (response == null)
            {
                throw new KeyNotFoundException($"{nameof(response)} not found.");
            }

            return response;
        }
    }
}
