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
using Entities.Models.ExamMarksEntry;
using BusinessRule.ExamMarksEntry;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ExamMarksEntry.Queries;
using Application.Modules.ExamMarksEntry.Commands;
using DTOs.ExamMarksEntry;
using DTOs.ExamMarksEntry.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ExamMarksEntry operations
    /// </summary>
    [Route("exammarksentrys")]
    [ApiController]
    public class ExamMarksEntryController(IExamMarksEntry context, ExamMarksEntryRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IExamMarksEntry _context = context;
        private readonly ExamMarksEntryRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ExamMarksEntry records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllExamMarksEntrysQuery()));
        }

        /// <summary>
        /// Gets ExamMarksEntry by ID
        /// </summary>
        /// <param name="id">The ID of the ExamMarksEntry to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetExamMarksEntryById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetExamMarksEntryByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific exammarksentry by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetExamMarksEntryReferences(Int32 id)
        {
          var references = (await _context.GetExamMarksEntryReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ExamMarksEntry data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetExamMarksEntry([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetExamMarksEntryQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ExamMarksEntryListProfile data
        /// </summary>
        [HttpPost("exammarksentrylistprofile")]
        public async Task<IActionResult> GetExamMarksEntryListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetExamMarksEntryListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ExamMarksEntry
        /// </summary>
        [HttpPost("/exammarksentry")]
        public async Task<IActionResult> CreateExamMarksEntry([FromBody] ExamMarksEntryModel exammarksentry)
        {
            return Ok(await _mediator.Send(new CreateExamMarksEntryCommand(exammarksentry)));
        }

        /// <summary>
        /// Updates a ExamMarksEntry
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateExamMarksEntry([FromBody] ExamMarksEntryModel exammarksentry)
        {
            return Ok(await _mediator.Send(new UpdateExamMarksEntryCommand(exammarksentry)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ExamMarksEntry by ID
        /// </summary>
        /// <param name="id">ExamMarksEntry ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteExamMarksEntryCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ExamMarksEntry for ExamMarksEntryForm form
        /// </summary>
        [HttpPost("/forms/exammarksentryform")]
        public async Task<CreationResponseModel<Int32>> CreateExamMarksEntryForm([FromBody] ExamMarksEntryCardViewProfileDTO exammarksentry)
        {

            return await _mediator.Send(new CreateExamMarksEntryFormCommand(exammarksentry));
        }

        /// <summary>
        /// Updates ExamMarksEntry for ExamMarksEntryForm form
        /// </summary>
        [HttpPut("/forms/exammarksentryform")]
        public async Task<CreationResponseModel<Int32>> UpdateExamMarksEntryForm([FromBody] ExamMarksEntryCardViewProfileDTO exammarksentry)
        {

            return await _mediator.Send(new UpdateExamMarksEntryFormCommand(exammarksentry));
        }

        #endregion


    }
}
