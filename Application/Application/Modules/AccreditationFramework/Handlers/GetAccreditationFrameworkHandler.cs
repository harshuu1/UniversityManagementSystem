using MediatR;
using Interfaces;
using Application.Modules.AccreditationFramework.Queries;
using Entities.Models.Response;

namespace Application.Modules.AccreditationFramework.Handlers
{
    public class GetAccreditationFrameworkHandler(IAccreditationFramework context) : IRequestHandler<GetAccreditationFrameworkQuery, Response>
    {
        private readonly IAccreditationFramework _context = context;

        public async Task<Response> Handle(GetAccreditationFrameworkQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAccreditationFramework(request.Request);
            return result;
        }
    }
}
