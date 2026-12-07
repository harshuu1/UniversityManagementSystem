using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.CurriculumSubject;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.CurriculumSubject;
using Application.Modules.CurriculumSubject.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.CurriculumSubject.Handlers
{
    public class UpdateCurriculumSubjectFormCommandHandler : IRequestHandler<UpdateCurriculumSubjectFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ICurriculumSubject _context;
        private readonly CurriculumSubjectRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CurriculumSubjectActions _curriculumsubjectActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateCurriculumSubjectFormCommandHandler(
            ICurriculumSubject context, CurriculumSubjectRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,CurriculumSubjectActions curriculumsubjectActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _curriculumsubjectActions = curriculumsubjectActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateCurriculumSubjectFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.curriculumsubject?? throw new ArgumentNullException(nameof(request.curriculumsubject));
            var curriculumsubject = _mapper.Map<CurriculumSubjectModel>(dto);
                if (curriculumsubject.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("CurriculumSubject", curriculumsubject.ID.ToString()!);

            await _curriculumsubjectActions.ExecuteAllActionsAsync(curriculumsubject, "CurriculumSubjectForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(curriculumsubject, "CurriculumSubjectForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (curriculumsubject.Creditsassigned > 999.9m) throw new InvalidOperationException("Please enter a valid allowed range for Credits.");
            if (!string.IsNullOrWhiteSpace(curriculumsubject.Mappingcode) && curriculumsubject.Mappingcode.Length > 30) throw new InvalidOperationException("Slot Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(curriculumsubject.Prerequisitecode) && curriculumsubject.Prerequisitecode.Length > 30) throw new InvalidOperationException("Prerequisite Course Code length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetCurriculumSubjectById(curriculumsubject.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(curriculumsubject, existingForPerms, "CurriculumSubject", 22);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateCurriculumSubjectForm(curriculumsubject);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _curriculumsubjectActions.ExecuteAllActionsAsync(curriculumsubject, "CurriculumSubjectForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("CurriculumSubject", result.Id.ToString()!, existingForPerms, curriculumsubject, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
