using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.University;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.University;
using Application.Modules.University.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.University.Handlers
{
    public class UpdateUniversityFormCommandHandler : IRequestHandler<UpdateUniversityFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IUniversity _context;
        private readonly UniversityRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UniversityActions _universityActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateUniversityFormCommandHandler(
            IUniversity context, UniversityRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,UniversityActions universityActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _universityActions = universityActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateUniversityFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.university?? throw new ArgumentNullException(nameof(request.university));
            var university = _mapper.Map<UniversityModel>(dto);

            if (!string.IsNullOrEmpty(university.UniversitylogoImageBase64))
            {
                try
                {
                    var base64Data = university.UniversitylogoImageBase64.Contains(",")
                        ? university.UniversitylogoImageBase64.Split(',')[1]
                        : university.UniversitylogoImageBase64;

                    university.Universitylogo = Convert.FromBase64String(base64Data);
                }
                catch (Exception ex)
                {
                    return new CreationResponseModel<Int32>
                    {
                        Id = (Int32)0,
                        Message = "Image processing failed: " + ex.Message
                    };
                }
            }
                if (university.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("University", university.ID.ToString()!);

            await _universityActions.ExecuteAllActionsAsync(university, "UniversityForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(university, "UniversityForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(university.Universitycode) && university.Universitycode.Length > 30) throw new InvalidOperationException("University Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(university.Universityname) && university.Universityname.Length > 160) throw new InvalidOperationException("University / Group Name length exceeded. Maximum allowed is 160 characters.");
            if (!string.IsNullOrWhiteSpace(university.Universitytype) && university.Universitytype.Length > 60) throw new InvalidOperationException("Institution Type (Central / State / Deemed / Private / Autonomous) length exceeded. Maximum allowed is 60 characters.");
            if (!string.IsNullOrWhiteSpace(university.Chancellorname) && university.Chancellorname.Length > 120) throw new InvalidOperationException("Chancellor / President length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(university.Vicechancellorname) && university.Vicechancellorname.Length > 120) throw new InvalidOperationException("Vice Chancellor length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(university.Ugcaccreditationid) && university.Ugcaccreditationid.Length > 80) throw new InvalidOperationException("UGC / Statutory Recognition ID length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(university.Officialemail) && university.Officialemail.Length > 120) throw new InvalidOperationException("Registrar Email length exceeded. Maximum allowed is 120 characters.");

            var existingForPerms = await _context.GetUniversityById(university.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(university, existingForPerms, "University", 1);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateUniversityForm(university);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _universityActions.ExecuteAllActionsAsync(university, "UniversityForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("University", result.Id.ToString()!, existingForPerms, university, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
