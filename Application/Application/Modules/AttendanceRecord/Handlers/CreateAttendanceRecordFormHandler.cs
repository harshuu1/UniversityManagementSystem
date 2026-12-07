using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.AttendanceRecord;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.AttendanceRecord.Commands;
using AutoMapper;
using Entities.Models.AttendanceRecord;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.AttendanceRecord.Handlers
{
    public class CreateAttendanceRecordFormCommandHandler : IRequestHandler<CreateAttendanceRecordFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IAttendanceRecord _context;
        private readonly AttendanceRecordRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AttendanceRecordActions _attendancerecordActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateAttendanceRecordFormCommandHandler(
            IAttendanceRecord context, AttendanceRecordRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,AttendanceRecordActions attendancerecordActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _attendancerecordActions = attendancerecordActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateAttendanceRecordFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.attendancerecord?? throw new ArgumentNullException(nameof(request.attendancerecord));
            var attendancerecord = _mapper.Map<AttendanceRecordModel>(dto);

            await _attendancerecordActions.ExecuteAllActionsAsync(attendancerecord, "AttendanceRecordForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(attendancerecord, "AttendanceRecordForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (attendancerecord.Conductedclasses > 99999.9m)
                throw new InvalidOperationException("Please enter a valid allowed range for Classes Conducted.");
            if (attendancerecord.Attendedclasses > 99999.9m)
                throw new InvalidOperationException("Please enter a valid allowed range for Classes Attended.");
            if (attendancerecord.Attendancepercent > 999.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for Attendance % (Auto Formula).");
            if (!string.IsNullOrWhiteSpace(attendancerecord.Attendancecode) && attendancerecord.Attendancecode.Length > 40)
                throw new InvalidOperationException("Attendance Log ID length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(attendancerecord.Capturesource) && attendancerecord.Capturesource.Length > 30)
                throw new InvalidOperationException("Mode (Manual / Biometric / RFID) length exceeded. Maximum allowed is 30 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(attendancerecord, "AttendanceRecord", 25);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(attendancerecord, "AttendancePercent", "ROUND((AttendedClasses * 100.0) / ConductedClasses, 2)", 2);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateAttendanceRecordForm(attendancerecord);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            attendancerecord.ID = result.Id;

            List<string> reportNames = await _attendancerecordActions.ExecuteAllActionsAsync(attendancerecord, "AttendanceRecordForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(25, "AttendanceRecord", result.Id.ToString()!, attendancerecord.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("AttendanceRecord", result.Id.ToString()!, attendancerecord, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
