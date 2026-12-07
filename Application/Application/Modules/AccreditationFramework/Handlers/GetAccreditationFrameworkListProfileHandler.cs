using MediatR;
using Interfaces;
using Application.Modules.AccreditationFramework.Queries;
using Entities.Models.Response;

namespace Application.Modules.AccreditationFramework.Handlers
{
    public class GetAccreditationFrameworkListProfileHandler(IAccreditationFramework context) : IRequestHandler<GetAccreditationFrameworkListProfileQuery, Response>
    {
        private readonly IAccreditationFramework _context = context;

        public async Task<Response> Handle(GetAccreditationFrameworkListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAccreditationFramework_AccreditationFrameworkListProfile(request.Request);
            return result;
        }
    }
}
