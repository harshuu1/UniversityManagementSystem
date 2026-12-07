using MediatR;
using Interfaces;
using Entities.Models.AcademicProgram;
using Application.Modules.AcademicProgram.Queries;

namespace Application.Modules.AcademicProgram.Handlers
{
    public class GetAllAcademicProgramsHandler(IAcademicProgram context, IFieldPermission fieldPermission) : IRequestHandler<GetAllAcademicProgramsQuery, IEnumerable<AcademicProgramModel>>
    {
        private readonly IAcademicProgram _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<AcademicProgramModel>> Handle(GetAllAcademicProgramsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllAcademicProgram()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "AcademicProgram");
            return items;
        }
    }
}
