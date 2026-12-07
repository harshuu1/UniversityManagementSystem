using MediatR;
using Interfaces;
using Entities.Models.LibraryBook;
using Application.Modules.LibraryBook.Queries;

namespace Application.Modules.LibraryBook.Handlers
{
    public class GetAllLibraryBooksHandler(ILibraryBook context, IFieldPermission fieldPermission) : IRequestHandler<GetAllLibraryBooksQuery, IEnumerable<LibraryBookModel>>
    {
        private readonly ILibraryBook _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<LibraryBookModel>> Handle(GetAllLibraryBooksQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllLibraryBook()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "LibraryBook");
            return items;
        }
    }
}
