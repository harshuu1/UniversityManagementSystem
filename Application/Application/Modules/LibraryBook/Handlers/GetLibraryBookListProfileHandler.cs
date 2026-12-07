using MediatR;
using Interfaces;
using Application.Modules.LibraryBook.Queries;
using Entities.Models.Response;

namespace Application.Modules.LibraryBook.Handlers
{
    public class GetLibraryBookListProfileHandler(ILibraryBook context) : IRequestHandler<GetLibraryBookListProfileQuery, Response>
    {
        private readonly ILibraryBook _context = context;

        public async Task<Response> Handle(GetLibraryBookListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetLibraryBook_LibraryBookListProfile(request.Request);
            return result;
        }
    }
}
