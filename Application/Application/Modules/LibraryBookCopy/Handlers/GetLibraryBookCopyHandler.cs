using MediatR;
using Interfaces;
using Application.Modules.LibraryBookCopy.Queries;
using Entities.Models.Response;

namespace Application.Modules.LibraryBookCopy.Handlers
{
    public class GetLibraryBookCopyHandler(ILibraryBookCopy context) : IRequestHandler<GetLibraryBookCopyQuery, Response>
    {
        private readonly ILibraryBookCopy _context = context;

        public async Task<Response> Handle(GetLibraryBookCopyQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetLibraryBookCopy(request.Request);
            return result;
        }
    }
}
