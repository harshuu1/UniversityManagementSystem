using MediatR;
using Interfaces;
using Application.Modules.LibraryCirculation.Queries;
using Entities.Models.Response;

namespace Application.Modules.LibraryCirculation.Handlers
{
    public class GetLibraryCirculationHandler(ILibraryCirculation context) : IRequestHandler<GetLibraryCirculationQuery, Response>
    {
        private readonly ILibraryCirculation _context = context;

        public async Task<Response> Handle(GetLibraryCirculationQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetLibraryCirculation(request.Request);
            return result;
        }
    }
}
