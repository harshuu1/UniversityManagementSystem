using MediatR;
using Interfaces;
using Entities.Models.AcademicSession;
using Application.Modules.AcademicSession.Queries;

namespace Application.Modules.AcademicSession.Handlers
{
    public class GetAllAcademicSessionsHandler(IAcademicSession context, IFieldPermission fieldPermission) : IRequestHandler<GetAllAcademicSessionsQuery, IEnumerable<AcademicSessionModel>>
    {
        private readonly IAcademicSession _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<AcademicSessionModel>> Handle(GetAllAcademicSessionsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllAcademicSession()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "AcademicSession");
            return items;
        }
    }
}
