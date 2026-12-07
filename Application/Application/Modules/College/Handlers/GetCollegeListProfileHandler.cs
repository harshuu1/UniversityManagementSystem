using MediatR;
using Interfaces;
using Application.Modules.College.Queries;
using Entities.Models.Response;

namespace Application.Modules.College.Handlers
{
    public class GetCollegeListProfileHandler(ICollege context) : IRequestHandler<GetCollegeListProfileQuery, Response>
    {
        private readonly ICollege _context = context;

        public async Task<Response> Handle(GetCollegeListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetCollege_CollegeListProfile(request.Request);
            return result;
        }
    }
}
