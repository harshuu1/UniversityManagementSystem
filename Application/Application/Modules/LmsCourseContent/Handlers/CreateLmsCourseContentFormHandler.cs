using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.LmsCourseContent;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.LmsCourseContent.Commands;
using AutoMapper;
using Entities.Models.LmsCourseContent;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.LmsCourseContent.Handlers
{
    public class CreateLmsCourseContentFormCommandHandler : IRequestHandler<CreateLmsCourseContentFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ILmsCourseContent _context;
        private readonly LmsCourseContentRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LmsCourseContentActions _lmscoursecontentActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateLmsCourseContentFormCommandHandler(
            ILmsCourseContent context, LmsCourseContentRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,LmsCourseContentActions lmscoursecontentActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _lmscoursecontentActions = lmscoursecontentActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateLmsCourseContentFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.lmscoursecontent?? throw new ArgumentNullException(nameof(request.lmscoursecontent));
            var lmscoursecontent = _mapper.Map<LmsCourseContentModel>(dto);

            await _lmscoursecontentActions.ExecuteAllActionsAsync(lmscoursecontent, "LmsCourseContentForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(lmscoursecontent, "LmsCourseContentForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (lmscoursecontent.Maxscore > 9999.9m)
                throw new InvalidOperationException("Please enter a valid allowed range for Max Marks (if Quiz/Assignment).");
            if (!string.IsNullOrWhiteSpace(lmscoursecontent.Modulecode) && lmscoursecontent.Modulecode.Length > 40)
                throw new InvalidOperationException("LMS Unit Code length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(lmscoursecontent.Contenttitle) && lmscoursecontent.Contenttitle.Length > 160)
                throw new InvalidOperationException("Lecture / Assignment Title length exceeded. Maximum allowed is 160 characters.");
            if (!string.IsNullOrWhiteSpace(lmscoursecontent.Contenttype) && lmscoursecontent.Contenttype.Length > 40)
                throw new InvalidOperationException("Format (VideoLecture / Notes / Assignment / Quiz) length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(lmscoursecontent, "LmsCourseContent", 49);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateLmsCourseContentForm(lmscoursecontent);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            lmscoursecontent.ID = result.Id;

            List<string> reportNames = await _lmscoursecontentActions.ExecuteAllActionsAsync(lmscoursecontent, "LmsCourseContentForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(49, "LmsCourseContent", result.Id.ToString()!, lmscoursecontent.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("LmsCourseContent", result.Id.ToString()!, lmscoursecontent, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
