using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.Department;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.Department;
using Application.Modules.Department.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.Department.Handlers
{
    public class UpdateDepartmentFormCommandHandler : IRequestHandler<UpdateDepartmentFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IDepartment _context;
        private readonly DepartmentRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly DepartmentActions _departmentActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateDepartmentFormCommandHandler(
            IDepartment context, DepartmentRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,DepartmentActions departmentActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
        {
            _context = context;
            _rule = rule;
            _mapper = mapper;
            _mailService = mailService;
             _mailMethodService = mailMethodService;
            _env = env;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _reportsService = reportsService;
            _departmentActions = departmentActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateDepartmentFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.department?? throw new ArgumentNullException(nameof(request.department));
            var department = _mapper.Map<DepartmentModel>(dto);
                if (department.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("Department", department.ID.ToString()!);

            await _departmentActions.ExecuteAllActionsAsync(department, "DepartmentForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(department, "DepartmentForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(department.Departmentcode) && department.Departmentcode.Length > 30) throw new InvalidOperationException("Department Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(department.Departmentname) && department.Departmentname.Length > 140) throw new InvalidOperationException("Department Name length exceeded. Maximum allowed is 140 characters.");
            if (!string.IsNullOrWhiteSpace(department.Hodname) && department.Hodname.Length > 120) throw new InvalidOperationException("Head of Department (HOD) length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(department.Departmentemail) && department.Departmentemail.Length > 120) throw new InvalidOperationException("Department Email length exceeded. Maximum allowed is 120 characters.");

            var existingForPerms = await _context.GetDepartmentById(department.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(department, existingForPerms, "Department", 4);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateDepartmentForm(department);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _departmentActions.ExecuteAllActionsAsync(department, "DepartmentForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("Department", result.Id.ToString()!, existingForPerms, department, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
