using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.RoomVenue;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.RoomVenue.Commands;
using AutoMapper;
using Entities.Models.RoomVenue;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.RoomVenue.Handlers
{
    public class CreateRoomVenueFormCommandHandler : IRequestHandler<CreateRoomVenueFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IRoomVenue _context;
        private readonly RoomVenueRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly RoomVenueActions _roomvenueActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateRoomVenueFormCommandHandler(
            IRoomVenue context, RoomVenueRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,RoomVenueActions roomvenueActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _roomvenueActions = roomvenueActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateRoomVenueFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.roomvenue?? throw new ArgumentNullException(nameof(request.roomvenue));
            var roomvenue = _mapper.Map<RoomVenueModel>(dto);

            await _roomvenueActions.ExecuteAllActionsAsync(roomvenue, "RoomVenueForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(roomvenue, "RoomVenueForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(roomvenue.Roomcode) && roomvenue.Roomcode.Length > 30)
                throw new InvalidOperationException("Room / Hall Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(roomvenue.Roomname) && roomvenue.Roomname.Length > 120)
                throw new InvalidOperationException("Room / Lab / Exam Center Name length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(roomvenue.Venuetype) && roomvenue.Venuetype.Length > 40)
                throw new InvalidOperationException("Type (LectureHall / ComputerLab / ExamCenter / Auditorium) length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(roomvenue, "RoomVenue", 10);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateRoomVenueForm(roomvenue);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            roomvenue.ID = result.Id;

            List<string> reportNames = await _roomvenueActions.ExecuteAllActionsAsync(roomvenue, "RoomVenueForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(10, "RoomVenue", result.Id.ToString()!, roomvenue.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("RoomVenue", result.Id.ToString()!, roomvenue, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
