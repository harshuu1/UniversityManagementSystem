using MediatR;
using Interfaces;
using Entities.Models.StudentProfile;
using Application.Modules.StudentProfile.Queries;

namespace Application.Modules.StudentProfile.Handlers
{
    public class GetAllStudentProfilesHandler(IStudentProfile context, IFieldPermission fieldPermission) : IRequestHandler<GetAllStudentProfilesQuery, IEnumerable<StudentProfileModel>>
    {
        private readonly IStudentProfile _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<StudentProfileModel>> Handle(GetAllStudentProfilesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllStudentProfile()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "StudentProfile");
            return items;
        }
    }
}
