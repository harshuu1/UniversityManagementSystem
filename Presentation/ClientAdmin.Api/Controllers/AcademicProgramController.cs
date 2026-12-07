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
using Entities.Models.AcademicProgram;
using BusinessRule.AcademicProgram;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.AcademicProgram.Queries;
using Application.Modules.AcademicProgram.Commands;
using DTOs.AcademicProgram;
using DTOs.AcademicProgram.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing AcademicProgram operations
    /// </summary>
    [Route("academicprograms")]
    [ApiController]
    public class AcademicProgramController(IAcademicProgram context, AcademicProgramRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IAcademicProgram _context = context;
        private readonly AcademicProgramRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all AcademicProgram records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllAcademicProgramsQuery()));
        }

        /// <summary>
        /// Gets AcademicProgram by ID
        /// </summary>
        /// <param name="id">The ID of the AcademicProgram to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAcademicProgramById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetAcademicProgramByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific academicprogram by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetAcademicProgramReferences(Int32 id)
        {
          var references = (await _context.GetAcademicProgramReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered AcademicProgram data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetAcademicProgram([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAcademicProgramQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered AcademicProgramListProfile data
        /// </summary>
        [HttpPost("academicprogramlistprofile")]
        public async Task<IActionResult> GetAcademicProgramListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAcademicProgramListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new AcademicProgram
        /// </summary>
        [HttpPost("/academicprogram")]
        public async Task<IActionResult> CreateAcademicProgram([FromBody] AcademicProgramModel academicprogram)
        {
            return Ok(await _mediator.Send(new CreateAcademicProgramCommand(academicprogram)));
        }

        /// <summary>
        /// Updates a AcademicProgram
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateAcademicProgram([FromBody] AcademicProgramModel academicprogram)
        {
            return Ok(await _mediator.Send(new UpdateAcademicProgramCommand(academicprogram)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a AcademicProgram by ID
        /// </summary>
        /// <param name="id">AcademicProgram ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteAcademicProgramCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates AcademicProgram for AcademicProgramForm form
        /// </summary>
        [HttpPost("/forms/academicprogramform")]
        public async Task<CreationResponseModel<Int32>> CreateAcademicProgramForm([FromBody] AcademicProgramCardViewProfileDTO academicprogram)
        {

            return await _mediator.Send(new CreateAcademicProgramFormCommand(academicprogram));
        }

        /// <summary>
        /// Updates AcademicProgram for AcademicProgramForm form
        /// </summary>
        [HttpPut("/forms/academicprogramform")]
        public async Task<CreationResponseModel<Int32>> UpdateAcademicProgramForm([FromBody] AcademicProgramCardViewProfileDTO academicprogram)
        {

            return await _mediator.Send(new UpdateAcademicProgramFormCommand(academicprogram));
        }

        #endregion


    }
}
