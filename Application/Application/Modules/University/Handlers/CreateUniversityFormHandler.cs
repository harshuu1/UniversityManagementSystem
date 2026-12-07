using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.University;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.University.Commands;
using AutoMapper;
using Entities.Models.University;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.University.Handlers
{
    public class CreateUniversityFormCommandHandler : IRequestHandler<CreateUniversityFormCommand, CreationResponseModel<Int32>>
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

        public CreateUniversityFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(CreateUniversityFormCommand request, CancellationToken cancellationToken)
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

            await _universityActions.ExecuteAllActionsAsync(university, "UniversityForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(university, "UniversityForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(university.Universitycode) && university.Universitycode.Length > 30)
                throw new InvalidOperationException("University Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(university.Universityname) && university.Universityname.Length > 160)
                throw new InvalidOperationException("University / Group Name length exceeded. Maximum allowed is 160 characters.");
            if (!string.IsNullOrWhiteSpace(university.Universitytype) && university.Universitytype.Length > 60)
                throw new InvalidOperationException("Institution Type (Central / State / Deemed / Private / Autonomous) length exceeded. Maximum allowed is 60 characters.");
            if (!string.IsNullOrWhiteSpace(university.Chancellorname) && university.Chancellorname.Length > 120)
                throw new InvalidOperationException("Chancellor / President length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(university.Vicechancellorname) && university.Vicechancellorname.Length > 120)
                throw new InvalidOperationException("Vice Chancellor length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(university.Ugcaccreditationid) && university.Ugcaccreditationid.Length > 80)
                throw new InvalidOperationException("UGC / Statutory Recognition ID length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(university.Officialemail) && university.Officialemail.Length > 120)
                throw new InvalidOperationException("Registrar Email length exceeded. Maximum allowed is 120 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(university, "University", 1);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateUniversityForm(university);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            university.ID = result.Id;

            List<string> reportNames = await _universityActions.ExecuteAllActionsAsync(university, "UniversityForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1, "University", result.Id.ToString()!, university.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("University", result.Id.ToString()!, university, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
