using MediatR;
using Interfaces;
using Entities.Models.UniversityEvent;
using Application.Modules.UniversityEvent.Queries;

namespace Application.Modules.UniversityEvent.Handlers
{
    public class GetAllUniversityEventsHandler(IUniversityEvent context, IFieldPermission fieldPermission) : IRequestHandler<GetAllUniversityEventsQuery, IEnumerable<UniversityEventModel>>
    {
        private readonly IUniversityEvent _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<UniversityEventModel>> Handle(GetAllUniversityEventsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllUniversityEvent()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "UniversityEvent");
            return items;
        }
    }
}
