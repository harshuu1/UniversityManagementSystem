using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.LibraryBookCopy;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.LibraryBookCopy;
using Application.Modules.LibraryBookCopy.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.LibraryBookCopy.Handlers
{
    public class UpdateLibraryBookCopyFormCommandHandler : IRequestHandler<UpdateLibraryBookCopyFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ILibraryBookCopy _context;
        private readonly LibraryBookCopyRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LibraryBookCopyActions _librarybookcopyActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateLibraryBookCopyFormCommandHandler(
            ILibraryBookCopy context, LibraryBookCopyRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,LibraryBookCopyActions librarybookcopyActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _librarybookcopyActions = librarybookcopyActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateLibraryBookCopyFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.librarybookcopy?? throw new ArgumentNullException(nameof(request.librarybookcopy));
            var librarybookcopy = _mapper.Map<LibraryBookCopyModel>(dto);
                if (librarybookcopy.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("LibraryBookCopy", librarybookcopy.ID.ToString()!);

            await _librarybookcopyActions.ExecuteAllActionsAsync(librarybookcopy, "LibraryBookCopyForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(librarybookcopy, "LibraryBookCopyForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(librarybookcopy.Accessionnumber) && librarybookcopy.Accessionnumber.Length > 40) throw new InvalidOperationException("Accession / Copy ID length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(librarybookcopy.Shelflocation) && librarybookcopy.Shelflocation.Length > 60) throw new InvalidOperationException("Rack / Shelf Bay length exceeded. Maximum allowed is 60 characters.");
            if (!string.IsNullOrWhiteSpace(librarybookcopy.Copystatus) && librarybookcopy.Copystatus.Length > 30) throw new InvalidOperationException("Status (Available / Issued / Reserved / Damaged) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetLibraryBookCopyById(librarybookcopy.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(librarybookcopy, existingForPerms, "LibraryBookCopy", 37);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateLibraryBookCopyForm(librarybookcopy);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _librarybookcopyActions.ExecuteAllActionsAsync(librarybookcopy, "LibraryBookCopyForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("LibraryBookCopy", result.Id.ToString()!, existingForPerms, librarybookcopy, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
