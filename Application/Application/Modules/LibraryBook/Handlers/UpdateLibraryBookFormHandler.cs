using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.LibraryBook;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.LibraryBook;
using Application.Modules.LibraryBook.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.LibraryBook.Handlers
{
    public class UpdateLibraryBookFormCommandHandler : IRequestHandler<UpdateLibraryBookFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ILibraryBook _context;
        private readonly LibraryBookRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LibraryBookActions _librarybookActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateLibraryBookFormCommandHandler(
            ILibraryBook context, LibraryBookRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,LibraryBookActions librarybookActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _librarybookActions = librarybookActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateLibraryBookFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.librarybook?? throw new ArgumentNullException(nameof(request.librarybook));
            var librarybook = _mapper.Map<LibraryBookModel>(dto);
                if (librarybook.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("LibraryBook", librarybook.ID.ToString()!);

            await _librarybookActions.ExecuteAllActionsAsync(librarybook, "LibraryBookForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(librarybook, "LibraryBookForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(librarybook.Isbnnumber) && librarybook.Isbnnumber.Length > 30) throw new InvalidOperationException("ISBN-13 length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(librarybook.Booktitle) && librarybook.Booktitle.Length > 160) throw new InvalidOperationException("Book / E-Book Title length exceeded. Maximum allowed is 160 characters.");
            if (!string.IsNullOrWhiteSpace(librarybook.Authorname) && librarybook.Authorname.Length > 120) throw new InvalidOperationException("Author(s) length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(librarybook.Publishername) && librarybook.Publishername.Length > 120) throw new InvalidOperationException("Publisher length exceeded. Maximum allowed is 120 characters.");

            var existingForPerms = await _context.GetLibraryBookById(librarybook.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(librarybook, existingForPerms, "LibraryBook", 36);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateLibraryBookForm(librarybook);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _librarybookActions.ExecuteAllActionsAsync(librarybook, "LibraryBookForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("LibraryBook", result.Id.ToString()!, existingForPerms, librarybook, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
