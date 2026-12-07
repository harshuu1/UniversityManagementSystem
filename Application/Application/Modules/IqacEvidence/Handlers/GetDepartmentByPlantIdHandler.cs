using MediatR;
using Interfaces;
using Entities.Models.Department;
using Application.Modules.IqacEvidence.Queries;

namespace Application.Modules.IqacEvidence.Handlers
{
    public class GetDepartmentByPlantIdHandler(IIqacEvidence context) : IRequestHandler<GetDepartmentByPlantIdQuery, IEnumerable<DepartmentModel>>
    {
        private readonly IIqacEvidence _context = context;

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
