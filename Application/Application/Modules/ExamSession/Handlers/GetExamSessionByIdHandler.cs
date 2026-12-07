using MediatR;
using Interfaces;
using DTOs.ExamSession;
using Application.Modules.ExamSession.Queries;
using Entities.Models.ExamSession;

namespace Application.Modules.ExamSession.Handlers
{
    public class GetExamSessionByIdHandler(IExamSession context, IFieldPermission fieldPermission) : IRequestHandler<GetExamSessionByIdQuery, ExamSessionModel?>
    {
        private readonly IExamSession _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ExamSessionModel?> Handle(GetExamSessionByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetExamSessionById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ExamSession");
            return item;
        }
    }
}
