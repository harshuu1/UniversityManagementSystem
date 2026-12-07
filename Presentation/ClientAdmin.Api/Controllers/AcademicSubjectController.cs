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
using Entities.Models.AcademicSubject;
using BusinessRule.AcademicSubject;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.AcademicSubject.Queries;
using Application.Modules.AcademicSubject.Commands;
using DTOs.AcademicSubject;
using DTOs.AcademicSubject.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing AcademicSubject operations
    /// </summary>
    [Route("academicsubjects")]
    [ApiController]
    public class AcademicSubjectController(IAcademicSubject context, AcademicSubjectRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IAcademicSubject _context = context;
        private readonly AcademicSubjectRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all AcademicSubject records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllAcademicSubjectsQuery()));
        }

        /// <summary>
        /// Gets AcademicSubject by ID
        /// </summary>
        /// <param name="id">The ID of the AcademicSubject to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAcademicSubjectById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetAcademicSubjectByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific academicsubject by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetAcademicSubjectReferences(Int32 id)
        {
          var references = (await _context.GetAcademicSubjectReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered AcademicSubject data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetAcademicSubject([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAcademicSubjectQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered AcademicSubjectListProfile data
        /// </summary>
        [HttpPost("academicsubjectlistprofile")]
        public async Task<IActionResult> GetAcademicSubjectListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAcademicSubjectListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new AcademicSubject
        /// </summary>
        [HttpPost("/academicsubject")]
        public async Task<IActionResult> CreateAcademicSubject([FromBody] AcademicSubjectModel academicsubject)
        {
            return Ok(await _mediator.Send(new CreateAcademicSubjectCommand(academicsubject)));
        }

        /// <summary>
        /// Updates a AcademicSubject
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateAcademicSubject([FromBody] AcademicSubjectModel academicsubject)
        {
            return Ok(await _mediator.Send(new UpdateAcademicSubjectCommand(academicsubject)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a AcademicSubject by ID
        /// </summary>
        /// <param name="id">AcademicSubject ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteAcademicSubjectCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates AcademicSubject for AcademicSubjectForm form
        /// </summary>
        [HttpPost("/forms/academicsubjectform")]
        public async Task<CreationResponseModel<Int32>> CreateAcademicSubjectForm([FromBody] AcademicSubjectCardViewProfileDTO academicsubject)
        {

            return await _mediator.Send(new CreateAcademicSubjectFormCommand(academicsubject));
        }

        /// <summary>
        /// Updates AcademicSubject for AcademicSubjectForm form
        /// </summary>
        [HttpPut("/forms/academicsubjectform")]
        public async Task<CreationResponseModel<Int32>> UpdateAcademicSubjectForm([FromBody] AcademicSubjectCardViewProfileDTO academicsubject)
        {

            return await _mediator.Send(new UpdateAcademicSubjectFormCommand(academicsubject));
        }

        #endregion


    }
}
