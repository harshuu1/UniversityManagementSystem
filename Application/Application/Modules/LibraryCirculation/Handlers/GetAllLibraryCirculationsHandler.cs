using MediatR;
using Interfaces;
using Entities.Models.LibraryCirculation;
using Application.Modules.LibraryCirculation.Queries;

namespace Application.Modules.LibraryCirculation.Handlers
{
    public class GetAllLibraryCirculationsHandler(ILibraryCirculation context, IFieldPermission fieldPermission) : IRequestHandler<GetAllLibraryCirculationsQuery, IEnumerable<LibraryCirculationModel>>
    {
        private readonly ILibraryCirculation _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<LibraryCirculationModel>> Handle(GetAllLibraryCirculationsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllLibraryCirculation()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "LibraryCirculation");
            return items;
        }
    }
}
