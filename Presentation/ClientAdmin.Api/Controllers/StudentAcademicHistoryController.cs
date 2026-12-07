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
using Entities.Models.StudentAcademicHistory;
using BusinessRule.StudentAcademicHistory;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.StudentAcademicHistory.Queries;
using Application.Modules.StudentAcademicHistory.Commands;
using DTOs.StudentAcademicHistory;
using DTOs.StudentAcademicHistory.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing StudentAcademicHistory operations
    /// </summary>
    [Route("studentacademichistorys")]
    [ApiController]
    public class StudentAcademicHistoryController(IStudentAcademicHistory context, StudentAcademicHistoryRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IStudentAcademicHistory _context = context;
        private readonly StudentAcademicHistoryRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all StudentAcademicHistory records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllStudentAcademicHistorysQuery()));
        }

        /// <summary>
        /// Gets StudentAcademicHistory by ID
        /// </summary>
        /// <param name="id">The ID of the StudentAcademicHistory to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentAcademicHistoryById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetStudentAcademicHistoryByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific studentacademichistory by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetStudentAcademicHistoryReferences(Int32 id)
        {
          var references = (await _context.GetStudentAcademicHistoryReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered StudentAcademicHistory data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetStudentAcademicHistory([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetStudentAcademicHistoryQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered StudentAcademicHistoryListProfile data
        /// </summary>
        [HttpPost("studentacademichistorylistprofile")]
        public async Task<IActionResult> GetStudentAcademicHistoryListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetStudentAcademicHistoryListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new StudentAcademicHistory
        /// </summary>
        [HttpPost("/studentacademichistory")]
        public async Task<IActionResult> CreateStudentAcademicHistory([FromBody] StudentAcademicHistoryModel studentacademichistory)
        {
            return Ok(await _mediator.Send(new CreateStudentAcademicHistoryCommand(studentacademichistory)));
        }

        /// <summary>
        /// Updates a StudentAcademicHistory
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateStudentAcademicHistory([FromBody] StudentAcademicHistoryModel studentacademichistory)
        {
            return Ok(await _mediator.Send(new UpdateStudentAcademicHistoryCommand(studentacademichistory)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a StudentAcademicHistory by ID
        /// </summary>
        /// <param name="id">StudentAcademicHistory ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteStudentAcademicHistoryCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates StudentAcademicHistory for StudentAcademicHistoryForm form
        /// </summary>
        [HttpPost("/forms/studentacademichistoryform")]
        public async Task<CreationResponseModel<Int32>> CreateStudentAcademicHistoryForm([FromBody] StudentAcademicHistoryCardViewProfileDTO studentacademichistory)
        {

            return await _mediator.Send(new CreateStudentAcademicHistoryFormCommand(studentacademichistory));
        }

        /// <summary>
        /// Updates StudentAcademicHistory for StudentAcademicHistoryForm form
        /// </summary>
        [HttpPut("/forms/studentacademichistoryform")]
        public async Task<CreationResponseModel<Int32>> UpdateStudentAcademicHistoryForm([FromBody] StudentAcademicHistoryCardViewProfileDTO studentacademichistory)
        {

            return await _mediator.Send(new UpdateStudentAcademicHistoryFormCommand(studentacademichistory));
        }

        #endregion


    }
}
