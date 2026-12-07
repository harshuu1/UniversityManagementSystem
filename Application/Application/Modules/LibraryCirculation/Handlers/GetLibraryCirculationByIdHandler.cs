using MediatR;
using Interfaces;
using DTOs.LibraryCirculation;
using Application.Modules.LibraryCirculation.Queries;
using Entities.Models.LibraryCirculation;

namespace Application.Modules.LibraryCirculation.Handlers
{
    public class GetLibraryCirculationByIdHandler(ILibraryCirculation context, IFieldPermission fieldPermission) : IRequestHandler<GetLibraryCirculationByIdQuery, LibraryCirculationModel?>
    {
        private readonly ILibraryCirculation _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<LibraryCirculationModel?> Handle(GetLibraryCirculationByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetLibraryCirculationById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "LibraryCirculation");
            return item;
        }
    }
}
