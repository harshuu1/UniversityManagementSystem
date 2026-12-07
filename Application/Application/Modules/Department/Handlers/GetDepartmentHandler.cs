using MediatR;
using Interfaces;
using Application.Modules.Department.Queries;
using Entities.Models.Response;

namespace Application.Modules.Department.Handlers
{
    public class GetDepartmentHandler(IDepartment context) : IRequestHandler<GetDepartmentQuery, Response>
    {
        private readonly IDepartment _context = context;

        public async Task<Response> Handle(GetDepartmentQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetDepartment(request.Request);
            return result;
        }
    }
}
