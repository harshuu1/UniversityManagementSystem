using MediatR;
using Interfaces;
using Application.Modules.LibraryCirculation.Queries;
using Entities.Models.Response;

namespace Application.Modules.LibraryCirculation.Handlers
{
    public class GetLibraryCirculationListProfileHandler(ILibraryCirculation context) : IRequestHandler<GetLibraryCirculationListProfileQuery, Response>
    {
        private readonly ILibraryCirculation _context = context;

        public async Task<Response> Handle(GetLibraryCirculationListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetLibraryCirculation_LibraryCirculationListProfile(request.Request);
            return result;
        }
    }
}
