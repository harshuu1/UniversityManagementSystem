using MediatR;
using Interfaces;
using DTOs.AcademicSession;
using Application.Modules.AcademicSession.Queries;
using Entities.Models.AcademicSession;

namespace Application.Modules.AcademicSession.Handlers
{
    public class GetAcademicSessionByIdHandler(IAcademicSession context, IFieldPermission fieldPermission) : IRequestHandler<GetAcademicSessionByIdQuery, AcademicSessionModel?>
    {
        private readonly IAcademicSession _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<AcademicSessionModel?> Handle(GetAcademicSessionByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetAcademicSessionById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "AcademicSession");
            return item;
        }
    }
}
