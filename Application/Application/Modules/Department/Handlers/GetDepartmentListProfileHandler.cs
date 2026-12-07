using MediatR;
using Interfaces;
using Application.Modules.Department.Queries;
using Entities.Models.Response;

namespace Application.Modules.Department.Handlers
{
    public class GetDepartmentListProfileHandler(IDepartment context) : IRequestHandler<GetDepartmentListProfileQuery, Response>
    {
        private readonly IDepartment _context = context;

        public async Task<Response> Handle(GetDepartmentListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetDepartment_DepartmentListProfile(request.Request);
            return result;
        }
    }
}
