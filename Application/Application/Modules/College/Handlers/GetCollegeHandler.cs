using MediatR;
using Interfaces;
using Application.Modules.College.Queries;
using Entities.Models.Response;

namespace Application.Modules.College.Handlers
{
    public class GetCollegeHandler(ICollege context) : IRequestHandler<GetCollegeQuery, Response>
    {
        private readonly ICollege _context = context;

        public async Task<Response> Handle(GetCollegeQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetCollege(request.Request);
            return result;
        }
    }
}
