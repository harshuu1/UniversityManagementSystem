using MediatR;
using Interfaces;
using Entities.Models.ExamSession;
using Application.Modules.ExamSession.Queries;

namespace Application.Modules.ExamSession.Handlers
{
    public class GetAllExamSessionsHandler(IExamSession context, IFieldPermission fieldPermission) : IRequestHandler<GetAllExamSessionsQuery, IEnumerable<ExamSessionModel>>
    {
        private readonly IExamSession _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ExamSessionModel>> Handle(GetAllExamSessionsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllExamSession()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ExamSession");
            return items;
        }
    }
}
