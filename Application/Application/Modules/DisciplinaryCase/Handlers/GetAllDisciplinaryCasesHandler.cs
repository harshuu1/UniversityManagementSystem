using MediatR;
using Interfaces;
using Entities.Models.DisciplinaryCase;
using Application.Modules.DisciplinaryCase.Queries;

namespace Application.Modules.DisciplinaryCase.Handlers
{
    public class GetAllDisciplinaryCasesHandler(IDisciplinaryCase context, IFieldPermission fieldPermission) : IRequestHandler<GetAllDisciplinaryCasesQuery, IEnumerable<DisciplinaryCaseModel>>
    {
        private readonly IDisciplinaryCase _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<DisciplinaryCaseModel>> Handle(GetAllDisciplinaryCasesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllDisciplinaryCase()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "DisciplinaryCase");
            return items;
        }
    }
}
