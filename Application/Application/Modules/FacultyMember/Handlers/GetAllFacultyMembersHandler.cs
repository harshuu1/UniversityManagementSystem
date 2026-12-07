using MediatR;
using Interfaces;
using Entities.Models.FacultyMember;
using Application.Modules.FacultyMember.Queries;

namespace Application.Modules.FacultyMember.Handlers
{
    public class GetAllFacultyMembersHandler(IFacultyMember context, IFieldPermission fieldPermission) : IRequestHandler<GetAllFacultyMembersQuery, IEnumerable<FacultyMemberModel>>
    {
        private readonly IFacultyMember _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<FacultyMemberModel>> Handle(GetAllFacultyMembersQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllFacultyMember()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "FacultyMember");
            return items;
        }
    }
}
