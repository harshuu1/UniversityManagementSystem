using MediatR;
using Interfaces;
using DTOs.StudentAcademicHistory;
using Application.Modules.StudentAcademicHistory.Queries;
using Entities.Models.StudentAcademicHistory;

namespace Application.Modules.StudentAcademicHistory.Handlers
{
    public class GetStudentAcademicHistoryByIdHandler(IStudentAcademicHistory context, IFieldPermission fieldPermission) : IRequestHandler<GetStudentAcademicHistoryByIdQuery, StudentAcademicHistoryModel?>
    {
        private readonly IStudentAcademicHistory _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<StudentAcademicHistoryModel?> Handle(GetStudentAcademicHistoryByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetStudentAcademicHistoryById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "StudentAcademicHistory");
            return item;
        }
    }
}
