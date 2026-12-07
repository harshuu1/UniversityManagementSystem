using MediatR;
using Interfaces;
using Application.Modules.FeeHead.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FeeHead.Handlers
{
    public class UpdateFeeHeadHandler(IFeeHead context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateFeeHeadCommand, CreationResponseModel<Int32>>
    {
        private readonly IFeeHead _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFeeHeadCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("FeeHead", request.FeeHead.ID.ToString()!);
            var existingForPerms = await _context.GetFeeHeadById(request.FeeHead.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.FeeHead, existingForPerms, "FeeHead");
            var result = await _context.UpdateFeeHead(request.FeeHead);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("FeeHead", request.FeeHead.ID.ToString()!, existingForPerms, request.FeeHead);
            }
            return result!;
        }
    }
}
