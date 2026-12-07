using MediatR;
using Interfaces;
using Entities.Models.LibraryBookCopy;
using Application.Modules.LibraryCirculation.Queries;

namespace Application.Modules.LibraryCirculation.Handlers
{
    public class GetLibraryBookCopyByLibraryBookIdHandler(ILibraryCirculation context) : IRequestHandler<GetLibraryBookCopyByLibraryBookIdQuery, IEnumerable<LibraryBookCopyModel>>
    {
        private readonly ILibraryCirculation _context = context;

        public async Task<IEnumerable<LibraryBookCopyModel>> Handle(GetLibraryBookCopyByLibraryBookIdQuery request, CancellationToken cancellationToken)
        {
            var response = await _context.GetLibraryBookCopyByLibraryBookId(request.Id);

            if (response == null)
            {
                throw new KeyNotFoundException($"{nameof(response)} not found.");
            }

            return response;
        }
    }
}
