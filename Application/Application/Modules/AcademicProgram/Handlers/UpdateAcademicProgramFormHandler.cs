using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.AcademicProgram;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.AcademicProgram;
using Application.Modules.AcademicProgram.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.AcademicProgram.Handlers
{
    public class UpdateAcademicProgramFormCommandHandler : IRequestHandler<UpdateAcademicProgramFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IAcademicProgram _context;
        private readonly AcademicProgramRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AcademicProgramActions _academicprogramActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateAcademicProgramFormCommandHandler(
            IAcademicProgram context, AcademicProgramRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,AcademicProgramActions academicprogramActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _academicprogramActions = academicprogramActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAcademicProgramFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.academicprogram?? throw new ArgumentNullException(nameof(request.academicprogram));
            var academicprogram = _mapper.Map<AcademicProgramModel>(dto);
                if (academicprogram.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("AcademicProgram", academicprogram.ID.ToString()!);

            await _academicprogramActions.ExecuteAllActionsAsync(academicprogram, "AcademicProgramForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(academicprogram, "AcademicProgramForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (academicprogram.Minattendancepercent > 999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Minimum Attendance Eligibility (%).");
            if (!string.IsNullOrWhiteSpace(academicprogram.Programcode) && academicprogram.Programcode.Length > 30) throw new InvalidOperationException("Program Code (e.g. BTECH-CSE) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(academicprogram.Programname) && academicprogram.Programname.Length > 150) throw new InvalidOperationException("Program Name (e.g. B.Tech Computer Science) length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(academicprogram.Degreelevel) && academicprogram.Degreelevel.Length > 40) throw new InvalidOperationException("Level (UG / PG / Doctoral / Diploma) length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetAcademicProgramById(academicprogram.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(academicprogram, existingForPerms, "AcademicProgram", 7);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateAcademicProgramForm(academicprogram);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _academicprogramActions.ExecuteAllActionsAsync(academicprogram, "AcademicProgramForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("AcademicProgram", result.Id.ToString()!, existingForPerms, academicprogram, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
