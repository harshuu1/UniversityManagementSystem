using MediatR;
using Interfaces;
using Application.Modules.ExamMarksEntry.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ExamMarksEntry.Handlers
{
    public class CreateExamMarksEntryHandler(IExamMarksEntry context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateExamMarksEntryCommand, CreationResponseModel<Int32>>
    {
        private readonly IExamMarksEntry _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateExamMarksEntryCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ExamMarksEntry, "ExamMarksEntry");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.ExamMarksEntry, "TotalMarks", "InternalMarks + PracticalMarks + ExternalMarks + ModerationGraceMarks", 2);
            var result = await _context.CreateExamMarksEntry(request.ExamMarksEntry);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ExamMarksEntry", result.Id.ToString()!, request.ExamMarksEntry.CREATEDBY);
                await _auditLog.LogCreateAsync("ExamMarksEntry", result.Id.ToString()!, request.ExamMarksEntry);
            }
            return result!;
        }
    }
}
