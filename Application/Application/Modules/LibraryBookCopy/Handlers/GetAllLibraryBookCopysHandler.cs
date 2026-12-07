using MediatR;
using Interfaces;
using Entities.Models.LibraryBookCopy;
using Application.Modules.LibraryBookCopy.Queries;

namespace Application.Modules.LibraryBookCopy.Handlers
{
    public class GetAllLibraryBookCopysHandler(ILibraryBookCopy context, IFieldPermission fieldPermission) : IRequestHandler<GetAllLibraryBookCopysQuery, IEnumerable<LibraryBookCopyModel>>
    {
        private readonly ILibraryBookCopy _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<LibraryBookCopyModel>> Handle(GetAllLibraryBookCopysQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllLibraryBookCopy()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "LibraryBookCopy");
            return items;
        }
    }
}
