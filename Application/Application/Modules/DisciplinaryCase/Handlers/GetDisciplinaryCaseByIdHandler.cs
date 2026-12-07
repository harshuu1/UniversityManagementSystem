using MediatR;
using Interfaces;
using DTOs.DisciplinaryCase;
using Application.Modules.DisciplinaryCase.Queries;
using Entities.Models.DisciplinaryCase;

namespace Application.Modules.DisciplinaryCase.Handlers
{
    public class GetDisciplinaryCaseByIdHandler(IDisciplinaryCase context, IFieldPermission fieldPermission) : IRequestHandler<GetDisciplinaryCaseByIdQuery, DisciplinaryCaseModel?>
    {
        private readonly IDisciplinaryCase _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<DisciplinaryCaseModel?> Handle(GetDisciplinaryCaseByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetDisciplinaryCaseById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "DisciplinaryCase");
            return item;
        }
    }
}
