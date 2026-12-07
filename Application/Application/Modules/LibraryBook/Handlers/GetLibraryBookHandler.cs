using MediatR;
using Interfaces;
using Application.Modules.LibraryBook.Queries;
using Entities.Models.Response;

namespace Application.Modules.LibraryBook.Handlers
{
    public class GetLibraryBookHandler(ILibraryBook context) : IRequestHandler<GetLibraryBookQuery, Response>
    {
        private readonly ILibraryBook _context = context;

        public async Task<Response> Handle(GetLibraryBookQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetLibraryBook(request.Request);
            return result;
        }
    }
}
