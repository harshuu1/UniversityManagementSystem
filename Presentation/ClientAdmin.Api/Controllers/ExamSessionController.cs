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
using Entities.Models.ExamSession;
using BusinessRule.ExamSession;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ExamSession.Queries;
using Application.Modules.ExamSession.Commands;
using DTOs.ExamSession;
using DTOs.ExamSession.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ExamSession operations
    /// </summary>
    [Route("examsessions")]
    [ApiController]
    public class ExamSessionController(IExamSession context, ExamSessionRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IExamSession _context = context;
        private readonly ExamSessionRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ExamSession records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllExamSessionsQuery()));
        }

        /// <summary>
        /// Gets ExamSession by ID
        /// </summary>
        /// <param name="id">The ID of the ExamSession to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetExamSessionById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetExamSessionByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific examsession by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetExamSessionReferences(Int32 id)
        {
          var references = (await _context.GetExamSessionReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ExamSession data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetExamSession([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetExamSessionQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ExamSessionListProfile data
        /// </summary>
        [HttpPost("examsessionlistprofile")]
        public async Task<IActionResult> GetExamSessionListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetExamSessionListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ExamSession
        /// </summary>
        [HttpPost("/examsession")]
        public async Task<IActionResult> CreateExamSession([FromBody] ExamSessionModel examsession)
        {
            return Ok(await _mediator.Send(new CreateExamSessionCommand(examsession)));
        }

        /// <summary>
        /// Updates a ExamSession
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateExamSession([FromBody] ExamSessionModel examsession)
        {
            return Ok(await _mediator.Send(new UpdateExamSessionCommand(examsession)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ExamSession by ID
        /// </summary>
        /// <param name="id">ExamSession ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteExamSessionCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ExamSession for ExamSessionForm form
        /// </summary>
        [HttpPost("/forms/examsessionform")]
        public async Task<CreationResponseModel<Int32>> CreateExamSessionForm([FromBody] ExamSessionCardViewProfileDTO examsession)
        {

            return await _mediator.Send(new CreateExamSessionFormCommand(examsession));
        }

        /// <summary>
        /// Updates ExamSession for ExamSessionForm form
        /// </summary>
        [HttpPut("/forms/examsessionform")]
        public async Task<CreationResponseModel<Int32>> UpdateExamSessionForm([FromBody] ExamSessionCardViewProfileDTO examsession)
        {

            return await _mediator.Send(new UpdateExamSessionFormCommand(examsession));
        }

        #endregion


    }
}
