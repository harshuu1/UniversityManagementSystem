using MediatR;
using Interfaces;
using DTOs.LibraryBook;
using Application.Modules.LibraryBook.Queries;
using Entities.Models.LibraryBook;

namespace Application.Modules.LibraryBook.Handlers
{
    public class GetLibraryBookByIdHandler(ILibraryBook context, IFieldPermission fieldPermission) : IRequestHandler<GetLibraryBookByIdQuery, LibraryBookModel?>
    {
        private readonly ILibraryBook _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<LibraryBookModel?> Handle(GetLibraryBookByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetLibraryBookById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "LibraryBook");
            return item;
        }
    }
}
