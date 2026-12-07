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
using Entities.Models.Curriculum;
using BusinessRule.Curriculum;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.Curriculum.Queries;
using Application.Modules.Curriculum.Commands;
using DTOs.Curriculum;
using DTOs.Curriculum.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing Curriculum operations
    /// </summary>
    [Route("curriculums")]
    [ApiController]
    public class CurriculumController(ICurriculum context, CurriculumRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ICurriculum _context = context;
        private readonly CurriculumRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all Curriculum records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllCurriculumsQuery()));
        }

        /// <summary>
        /// Gets Curriculum by ID
        /// </summary>
        /// <param name="id">The ID of the Curriculum to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCurriculumById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetCurriculumByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific curriculum by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetCurriculumReferences(Int32 id)
        {
          var references = (await _context.GetCurriculumReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered Curriculum data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetCurriculum([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetCurriculumQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered CurriculumListProfile data
        /// </summary>
        [HttpPost("curriculumlistprofile")]
        public async Task<IActionResult> GetCurriculumListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetCurriculumListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new Curriculum
        /// </summary>
        [HttpPost("/curriculum")]
        public async Task<IActionResult> CreateCurriculum([FromBody] CurriculumModel curriculum)
        {
            return Ok(await _mediator.Send(new CreateCurriculumCommand(curriculum)));
        }

        /// <summary>
        /// Updates a Curriculum
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateCurriculum([FromBody] CurriculumModel curriculum)
        {
            return Ok(await _mediator.Send(new UpdateCurriculumCommand(curriculum)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a Curriculum by ID
        /// </summary>
        /// <param name="id">Curriculum ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteCurriculumCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates Curriculum for CurriculumForm form
        /// </summary>
        [HttpPost("/forms/curriculumform")]
        public async Task<CreationResponseModel<Int32>> CreateCurriculumForm([FromBody] CurriculumCardViewProfileDTO curriculum)
        {

            return await _mediator.Send(new CreateCurriculumFormCommand(curriculum));
        }

        /// <summary>
        /// Updates Curriculum for CurriculumForm form
        /// </summary>
        [HttpPut("/forms/curriculumform")]
        public async Task<CreationResponseModel<Int32>> UpdateCurriculumForm([FromBody] CurriculumCardViewProfileDTO curriculum)
        {

            return await _mediator.Send(new UpdateCurriculumFormCommand(curriculum));
        }

        #endregion


    }
}
