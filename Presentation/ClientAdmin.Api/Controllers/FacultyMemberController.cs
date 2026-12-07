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
using Entities.Models.FacultyMember;
using BusinessRule.FacultyMember;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.FacultyMember.Queries;
using Application.Modules.FacultyMember.Commands;
using DTOs.FacultyMember;
using DTOs.FacultyMember.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing FacultyMember operations
    /// </summary>
    [Route("facultymembers")]
    [ApiController]
    public class FacultyMemberController(IFacultyMember context, FacultyMemberRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IFacultyMember _context = context;
        private readonly FacultyMemberRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all FacultyMember records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllFacultyMembersQuery()));
        }

        /// <summary>
        /// Gets FacultyMember by ID
        /// </summary>
        /// <param name="id">The ID of the FacultyMember to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFacultyMemberById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetFacultyMemberByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific facultymember by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetFacultyMemberReferences(Int32 id)
        {
          var references = (await _context.GetFacultyMemberReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered FacultyMember data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetFacultyMember([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFacultyMemberQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered FacultyMemberListProfile data
        /// </summary>
        [HttpPost("facultymemberlistprofile")]
        public async Task<IActionResult> GetFacultyMemberListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFacultyMemberListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new FacultyMember
        /// </summary>
        [HttpPost("/facultymember")]
        public async Task<IActionResult> CreateFacultyMember([FromBody] FacultyMemberModel facultymember)
        {
            return Ok(await _mediator.Send(new CreateFacultyMemberCommand(facultymember)));
        }

        /// <summary>
        /// Updates a FacultyMember
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateFacultyMember([FromBody] FacultyMemberModel facultymember)
        {
            return Ok(await _mediator.Send(new UpdateFacultyMemberCommand(facultymember)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a FacultyMember by ID
        /// </summary>
        /// <param name="id">FacultyMember ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteFacultyMemberCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates FacultyMember for FacultyMemberForm form
        /// </summary>
        [HttpPost("/forms/facultymemberform")]
        public async Task<CreationResponseModel<Int32>> CreateFacultyMemberForm([FromBody] FacultyMemberCardViewProfileDTO facultymember)
        {

            return await _mediator.Send(new CreateFacultyMemberFormCommand(facultymember));
        }

        /// <summary>
        /// Updates FacultyMember for FacultyMemberForm form
        /// </summary>
        [HttpPut("/forms/facultymemberform")]
        public async Task<CreationResponseModel<Int32>> UpdateFacultyMemberForm([FromBody] FacultyMemberCardViewProfileDTO facultymember)
        {

            return await _mediator.Send(new UpdateFacultyMemberFormCommand(facultymember));
        }

        #endregion


    }
}
