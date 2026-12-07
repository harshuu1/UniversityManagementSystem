using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.AlumniProfile;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.AlumniProfile;
using Application.Modules.AlumniProfile.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.AlumniProfile.Handlers
{
    public class UpdateAlumniProfileFormCommandHandler : IRequestHandler<UpdateAlumniProfileFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IAlumniProfile _context;
        private readonly AlumniProfileRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AlumniProfileActions _alumniprofileActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateAlumniProfileFormCommandHandler(
            IAlumniProfile context, AlumniProfileRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,AlumniProfileActions alumniprofileActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _alumniprofileActions = alumniprofileActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAlumniProfileFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.alumniprofile?? throw new ArgumentNullException(nameof(request.alumniprofile));
            var alumniprofile = _mapper.Map<AlumniProfileModel>(dto);
                if (alumniprofile.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("AlumniProfile", alumniprofile.ID.ToString()!);

            await _alumniprofileActions.ExecuteAllActionsAsync(alumniprofile, "AlumniProfileForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(alumniprofile, "AlumniProfileForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(alumniprofile.Alumnicode) && alumniprofile.Alumnicode.Length > 40) throw new InvalidOperationException("Alumni ID length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(alumniprofile.Fullname) && alumniprofile.Fullname.Length > 140) throw new InvalidOperationException("Alumnus Name length exceeded. Maximum allowed is 140 characters.");
            if (!string.IsNullOrWhiteSpace(alumniprofile.Currentorganization) && alumniprofile.Currentorganization.Length > 140) throw new InvalidOperationException("Current Employer length exceeded. Maximum allowed is 140 characters.");

            var existingForPerms = await _context.GetAlumniProfileById(alumniprofile.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(alumniprofile, existingForPerms, "AlumniProfile", 55);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateAlumniProfileForm(alumniprofile);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _alumniprofileActions.ExecuteAllActionsAsync(alumniprofile, "AlumniProfileForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("AlumniProfile", result.Id.ToString()!, existingForPerms, alumniprofile, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
