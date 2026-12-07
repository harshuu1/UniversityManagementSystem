using MediatR;
using Interfaces;
using DTOs.UniversityEvent;
using Application.Modules.UniversityEvent.Queries;
using Entities.Models.UniversityEvent;

namespace Application.Modules.UniversityEvent.Handlers
{
    public class GetUniversityEventByIdHandler(IUniversityEvent context, IFieldPermission fieldPermission) : IRequestHandler<GetUniversityEventByIdQuery, UniversityEventModel?>
    {
        private readonly IUniversityEvent _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<UniversityEventModel?> Handle(GetUniversityEventByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetUniversityEventById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "UniversityEvent");
            return item;
        }
    }
}
