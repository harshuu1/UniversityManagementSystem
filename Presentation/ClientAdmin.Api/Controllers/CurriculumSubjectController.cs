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
using Entities.Models.CurriculumSubject;
using BusinessRule.CurriculumSubject;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.CurriculumSubject.Queries;
using Application.Modules.CurriculumSubject.Commands;
using DTOs.CurriculumSubject;
using DTOs.CurriculumSubject.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing CurriculumSubject operations
    /// </summary>
    [Route("curriculumsubjects")]
    [ApiController]
    public class CurriculumSubjectController(ICurriculumSubject context, CurriculumSubjectRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ICurriculumSubject _context = context;
        private readonly CurriculumSubjectRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all CurriculumSubject records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllCurriculumSubjectsQuery()));
        }

        /// <summary>
        /// Gets CurriculumSubject by ID
        /// </summary>
        /// <param name="id">The ID of the CurriculumSubject to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCurriculumSubjectById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetCurriculumSubjectByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific curriculumsubject by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetCurriculumSubjectReferences(Int32 id)
        {
          var references = (await _context.GetCurriculumSubjectReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered CurriculumSubject data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetCurriculumSubject([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetCurriculumSubjectQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered CurriculumSubjectListProfile data
        /// </summary>
        [HttpPost("curriculumsubjectlistprofile")]
        public async Task<IActionResult> GetCurriculumSubjectListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetCurriculumSubjectListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new CurriculumSubject
        /// </summary>
        [HttpPost("/curriculumsubject")]
        public async Task<IActionResult> CreateCurriculumSubject([FromBody] CurriculumSubjectModel curriculumsubject)
        {
            return Ok(await _mediator.Send(new CreateCurriculumSubjectCommand(curriculumsubject)));
        }

        /// <summary>
        /// Updates a CurriculumSubject
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateCurriculumSubject([FromBody] CurriculumSubjectModel curriculumsubject)
        {
            return Ok(await _mediator.Send(new UpdateCurriculumSubjectCommand(curriculumsubject)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a CurriculumSubject by ID
        /// </summary>
        /// <param name="id">CurriculumSubject ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteCurriculumSubjectCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates CurriculumSubject for CurriculumSubjectForm form
        /// </summary>
        [HttpPost("/forms/curriculumsubjectform")]
        public async Task<CreationResponseModel<Int32>> CreateCurriculumSubjectForm([FromBody] CurriculumSubjectCardViewProfileDTO curriculumsubject)
        {

            return await _mediator.Send(new CreateCurriculumSubjectFormCommand(curriculumsubject));
        }

        /// <summary>
        /// Updates CurriculumSubject for CurriculumSubjectForm form
        /// </summary>
        [HttpPut("/forms/curriculumsubjectform")]
        public async Task<CreationResponseModel<Int32>> UpdateCurriculumSubjectForm([FromBody] CurriculumSubjectCardViewProfileDTO curriculumsubject)
        {

            return await _mediator.Send(new UpdateCurriculumSubjectFormCommand(curriculumsubject));
        }

        #endregion


    }
}
