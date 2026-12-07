using MediatR;
using Interfaces;
using Entities.Models.StudentAcademicHistory;
using Application.Modules.StudentAcademicHistory.Queries;

namespace Application.Modules.StudentAcademicHistory.Handlers
{
    public class GetAllStudentAcademicHistorysHandler(IStudentAcademicHistory context, IFieldPermission fieldPermission) : IRequestHandler<GetAllStudentAcademicHistorysQuery, IEnumerable<StudentAcademicHistoryModel>>
    {
        private readonly IStudentAcademicHistory _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<StudentAcademicHistoryModel>> Handle(GetAllStudentAcademicHistorysQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllStudentAcademicHistory()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "StudentAcademicHistory");
            return items;
        }
    }
}
