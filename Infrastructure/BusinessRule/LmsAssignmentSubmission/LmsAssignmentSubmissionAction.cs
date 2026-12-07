using Entities.Models.LmsAssignmentSubmission;
using Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using Entities.Models.RuleCriteria;

namespace BusinessRule.LmsAssignmentSubmission
{
    public class LmsAssignmentSubmissionActions
    {
        private readonly Interfaces.ILmsAssignmentSubmission _context;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IReportsService _reportsService;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly EmailTemplateBuilderService _emailTemplateBuilder;
        private readonly LmsAssignmentSubmissionRule _rule;
        private readonly SequenceFormatService _sequenceService;

        public LmsAssignmentSubmissionActions(Interfaces.ILmsAssignmentSubmission context, IConfiguration configuration, MailService mailService,MailMethodService mailMethodService, IWebHostEnvironment env, IReportsService reportsService, IHttpContextAccessor httpContextAccessor, EmailTemplateBuilderService emailTemplateBuilder, LmsAssignmentSubmissionRule rule, SequenceFormatService sequenceService)
        {
            _context = context;
            _configuration = configuration;
            _mailService = mailService;
            _mailMethodService = mailMethodService;
            _env = env;
            _reportsService = reportsService;
            _httpContextAccessor = httpContextAccessor;
            _emailTemplateBuilder = emailTemplateBuilder;
            _rule = rule;
            _sequenceService = sequenceService;
        }

         private bool IsRulePassed_All(List<ValidationModel> results)  => results.All(r => r.Success);
         private bool IsRulePassed_Any(List<ValidationModel> results) => results.Any(r => r.Success);
         private static bool ShouldExecute(int? executeOn, bool isCreateOperation)
         {
             return executeOn switch
             {
                 0 => isCreateOperation,
                 1 => !isCreateOperation,
                 2 => true,
                 _ => true
             };
         }

        // CONTROLLER ONLY THIS METHOD CALLS
        public async Task<List<string>> ExecuteAllActionsAsync(LmsAssignmentSubmissionModel lmsassignmentsubmission, string formName, bool afterSave, bool isCreateOperation)
        {
            List<string> reportNames = new();

            var formKey = formName?.Trim().ToUpperInvariant();
            switch (formKey)
            {
                default:
                {
                    break;
                }
            }

            await Task.CompletedTask;
            return reportNames;
        }


    }
}
