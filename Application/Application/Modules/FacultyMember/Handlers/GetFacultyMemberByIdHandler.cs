using MediatR;
using Interfaces;
using DTOs.FacultyMember;
using Application.Modules.FacultyMember.Queries;
using Entities.Models.FacultyMember;

namespace Application.Modules.FacultyMember.Handlers
{
    public class GetFacultyMemberByIdHandler(IFacultyMember context, IFieldPermission fieldPermission) : IRequestHandler<GetFacultyMemberByIdQuery, FacultyMemberModel?>
    {
        private readonly IFacultyMember _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<FacultyMemberModel?> Handle(GetFacultyMemberByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetFacultyMemberById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "FacultyMember");
            return item;
        }
    }
}
