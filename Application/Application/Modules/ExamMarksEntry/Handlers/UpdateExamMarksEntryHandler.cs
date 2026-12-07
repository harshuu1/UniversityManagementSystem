using MediatR;
using Interfaces;
using Application.Modules.ExamMarksEntry.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ExamMarksEntry.Handlers
{
    public class UpdateExamMarksEntryHandler(IExamMarksEntry context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateExamMarksEntryCommand, CreationResponseModel<Int32>>
    {
        private readonly IExamMarksEntry _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateExamMarksEntryCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ExamMarksEntry", request.ExamMarksEntry.ID.ToString()!);
            var existingForPerms = await _context.GetExamMarksEntryById(request.ExamMarksEntry.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ExamMarksEntry, existingForPerms, "ExamMarksEntry");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.ExamMarksEntry, "TotalMarks", "InternalMarks + PracticalMarks + ExternalMarks + ModerationGraceMarks", 2);
            var result = await _context.UpdateExamMarksEntry(request.ExamMarksEntry);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ExamMarksEntry", request.ExamMarksEntry.ID.ToString()!, existingForPerms, request.ExamMarksEntry);
            }
            return result!;
        }
    }
}
