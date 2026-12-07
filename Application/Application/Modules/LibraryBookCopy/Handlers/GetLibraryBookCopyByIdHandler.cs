using MediatR;
using Interfaces;
using DTOs.LibraryBookCopy;
using Application.Modules.LibraryBookCopy.Queries;
using Entities.Models.LibraryBookCopy;

namespace Application.Modules.LibraryBookCopy.Handlers
{
    public class GetLibraryBookCopyByIdHandler(ILibraryBookCopy context, IFieldPermission fieldPermission) : IRequestHandler<GetLibraryBookCopyByIdQuery, LibraryBookCopyModel?>
    {
        private readonly ILibraryBookCopy _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<LibraryBookCopyModel?> Handle(GetLibraryBookCopyByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetLibraryBookCopyById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "LibraryBookCopy");
            return item;
        }
    }
}
