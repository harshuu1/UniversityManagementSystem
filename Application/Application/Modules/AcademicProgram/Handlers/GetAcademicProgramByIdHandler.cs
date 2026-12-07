using MediatR;
using Interfaces;
using DTOs.AcademicProgram;
using Application.Modules.AcademicProgram.Queries;
using Entities.Models.AcademicProgram;

namespace Application.Modules.AcademicProgram.Handlers
{
    public class GetAcademicProgramByIdHandler(IAcademicProgram context, IFieldPermission fieldPermission) : IRequestHandler<GetAcademicProgramByIdQuery, AcademicProgramModel?>
    {
        private readonly IAcademicProgram _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<AcademicProgramModel?> Handle(GetAcademicProgramByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetAcademicProgramById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "AcademicProgram");
            return item;
        }
    }
}
