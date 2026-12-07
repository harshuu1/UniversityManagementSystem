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
using Entities.Models.AlumniProfile;
using BusinessRule.AlumniProfile;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.AlumniProfile.Queries;
using Application.Modules.AlumniProfile.Commands;
using DTOs.AlumniProfile;
using DTOs.AlumniProfile.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing AlumniProfile operations
    /// </summary>
    [Route("alumniprofiles")]
    [ApiController]
    public class AlumniProfileController(IAlumniProfile context, AlumniProfileRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IAlumniProfile _context = context;
        private readonly AlumniProfileRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all AlumniProfile records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllAlumniProfilesQuery()));
        }

        /// <summary>
        /// Gets AlumniProfile by ID
        /// </summary>
        /// <param name="id">The ID of the AlumniProfile to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAlumniProfileById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetAlumniProfileByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific alumniprofile by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetAlumniProfileReferences(Int32 id)
        {
          var references = (await _context.GetAlumniProfileReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered AlumniProfile data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetAlumniProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAlumniProfileQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered AlumniProfileListProfile data
        /// </summary>
        [HttpPost("alumniprofilelistprofile")]
        public async Task<IActionResult> GetAlumniProfileListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAlumniProfileListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new AlumniProfile
        /// </summary>
        [HttpPost("/alumniprofile")]
        public async Task<IActionResult> CreateAlumniProfile([FromBody] AlumniProfileModel alumniprofile)
        {
            return Ok(await _mediator.Send(new CreateAlumniProfileCommand(alumniprofile)));
        }

        /// <summary>
        /// Updates a AlumniProfile
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateAlumniProfile([FromBody] AlumniProfileModel alumniprofile)
        {
            return Ok(await _mediator.Send(new UpdateAlumniProfileCommand(alumniprofile)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a AlumniProfile by ID
        /// </summary>
        /// <param name="id">AlumniProfile ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteAlumniProfileCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates AlumniProfile for AlumniProfileForm form
        /// </summary>
        [HttpPost("/forms/alumniprofileform")]
        public async Task<CreationResponseModel<Int32>> CreateAlumniProfileForm([FromBody] AlumniProfileCardViewProfileDTO alumniprofile)
        {

            return await _mediator.Send(new CreateAlumniProfileFormCommand(alumniprofile));
        }

        /// <summary>
        /// Updates AlumniProfile for AlumniProfileForm form
        /// </summary>
        [HttpPut("/forms/alumniprofileform")]
        public async Task<CreationResponseModel<Int32>> UpdateAlumniProfileForm([FromBody] AlumniProfileCardViewProfileDTO alumniprofile)
        {

            return await _mediator.Send(new UpdateAlumniProfileFormCommand(alumniprofile));
        }

        #endregion


    }
}
