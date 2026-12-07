using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.Services;
using Entities.Models.ExamResultRecord;
using BusinessRule.ExamResultRecord;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ExamResultRecord.Queries;
using Application.Modules.ExamResultRecord.Commands;
using DTOs.ExamResultRecord;
using DTOs.ExamResultRecord.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ExamResultRecord operations
    /// </summary>
    [Route("examresultrecords")]
    [ApiController]
    public class ExamResultRecordController(IExamResultRecord context, ExamResultRecordRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IExamResultRecord _context = context;
        private readonly ExamResultRecordRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ExamResultRecord records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllExamResultRecordsQuery()));
        }

        /// <summary>
        /// Gets ExamResultRecord by ID
        /// </summary>
        /// <param name="id">The ID of the ExamResultRecord to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetExamResultRecordById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetExamResultRecordByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific examresultrecord by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetExamResultRecordReferences(Int32 id)
        {
          var references = (await _context.GetExamResultRecordReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ExamResultRecord data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetExamResultRecord([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetExamResultRecordQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ExamResultRecordListProfile data
        /// </summary>
        [HttpPost("examresultrecordlistprofile")]
        public async Task<IActionResult> GetExamResultRecordListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetExamResultRecordListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ExamResultRecord
        /// </summary>
        [HttpPost("/examresultrecord")]
        public async Task<IActionResult> CreateExamResultRecord([FromBody] ExamResultRecordModel examresultrecord)
        {
            return Ok(await _mediator.Send(new CreateExamResultRecordCommand(examresultrecord)));
        }

        /// <summary>
        /// Updates a ExamResultRecord
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateExamResultRecord([FromBody] ExamResultRecordModel examresultrecord)
        {
            return Ok(await _mediator.Send(new UpdateExamResultRecordCommand(examresultrecord)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ExamResultRecord by ID
        /// </summary>
        /// <param name="id">ExamResultRecord ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteExamResultRecordCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ExamResultRecord for ExamResultRecordForm form
        /// </summary>
        [HttpPost("/forms/examresultrecordform")]
        public async Task<CreationResponseModel<Int32>> CreateExamResultRecordForm([FromBody] ExamResultRecordCardViewProfileDTO examresultrecord)
        {

            return await _mediator.Send(new CreateExamResultRecordFormCommand(examresultrecord));
        }

        /// <summary>
        /// Updates ExamResultRecord for ExamResultRecordForm form
        /// </summary>
        [HttpPut("/forms/examresultrecordform")]
        public async Task<CreationResponseModel<Int32>> UpdateExamResultRecordForm([FromBody] ExamResultRecordCardViewProfileDTO examresultrecord)
        {

            return await _mediator.Send(new UpdateExamResultRecordFormCommand(examresultrecord));
        }

        #endregion


    }
}
