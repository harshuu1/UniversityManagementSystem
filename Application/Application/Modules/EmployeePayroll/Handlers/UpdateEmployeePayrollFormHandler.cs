using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.EmployeePayroll;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.EmployeePayroll;
using Application.Modules.EmployeePayroll.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.EmployeePayroll.Handlers
{
    public class UpdateEmployeePayrollFormCommandHandler : IRequestHandler<UpdateEmployeePayrollFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IEmployeePayroll _context;
        private readonly EmployeePayrollRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly EmployeePayrollActions _employeepayrollActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateEmployeePayrollFormCommandHandler(
            IEmployeePayroll context, EmployeePayrollRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,EmployeePayrollActions employeepayrollActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _employeepayrollActions = employeepayrollActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateEmployeePayrollFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.employeepayroll?? throw new ArgumentNullException(nameof(request.employeepayroll));
            var employeepayroll = _mapper.Map<EmployeePayrollModel>(dto);
                if (employeepayroll.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("EmployeePayroll", employeepayroll.ID.ToString()!);

            await _employeepayrollActions.ExecuteAllActionsAsync(employeepayroll, "EmployeePayrollForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(employeepayroll, "EmployeePayrollForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(employeepayroll.Payslipcode) && employeepayroll.Payslipcode.Length > 40) throw new InvalidOperationException("Payslip Ref No length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(employeepayroll.Paymonth) && employeepayroll.Paymonth.Length > 30) throw new InvalidOperationException("Pay Month (e.g. Nov-2026) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(employeepayroll.Payrollstatus) && employeepayroll.Payrollstatus.Length > 30) throw new InvalidOperationException("Status (Processed / Paid) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetEmployeePayrollById(employeepayroll.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(employeepayroll, existingForPerms, "EmployeePayroll", 52);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(employeepayroll, "NetSalary", "BasicPay + HraAllowance + DaAllowance - TaxDeduction - PfDeduction", null);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateEmployeePayrollForm(employeepayroll);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _employeepayrollActions.ExecuteAllActionsAsync(employeepayroll, "EmployeePayrollForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("EmployeePayroll", result.Id.ToString()!, existingForPerms, employeepayroll, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
