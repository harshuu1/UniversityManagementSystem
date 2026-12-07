using MediatR;
using Interfaces;
using Application.Modules.LibraryBookCopy.Queries;
using Entities.Models.Response;

namespace Application.Modules.LibraryBookCopy.Handlers
{
    public class GetLibraryBookCopyListProfileHandler(ILibraryBookCopy context) : IRequestHandler<GetLibraryBookCopyListProfileQuery, Response>
    {
        private readonly ILibraryBookCopy _context = context;

        public async Task<Response> Handle(GetLibraryBookCopyListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetLibraryBookCopy_LibraryBookCopyListProfile(request.Request);
            return result;
        }
    }
}
