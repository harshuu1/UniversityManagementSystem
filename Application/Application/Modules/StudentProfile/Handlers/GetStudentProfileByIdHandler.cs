using MediatR;
using Interfaces;
using DTOs.StudentProfile;
using Application.Modules.StudentProfile.Queries;
using Entities.Models.StudentProfile;

namespace Application.Modules.StudentProfile.Handlers
{
    public class GetStudentProfileByIdHandler(IStudentProfile context, IFieldPermission fieldPermission) : IRequestHandler<GetStudentProfileByIdQuery, StudentProfileModel?>
    {
        private readonly IStudentProfile _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<StudentProfileModel?> Handle(GetStudentProfileByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetStudentProfileById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "StudentProfile");
            return item;
        }
    }
}
