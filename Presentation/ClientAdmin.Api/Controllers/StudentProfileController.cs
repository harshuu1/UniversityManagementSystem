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
using Entities.Models.StudentProfile;
using BusinessRule.StudentProfile;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.StudentProfile.Queries;
using Application.Modules.StudentProfile.Commands;
using DTOs.StudentProfile;
using DTOs.StudentProfile.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing StudentProfile operations
    /// </summary>
    [Route("studentprofiles")]
    [ApiController]
    public class StudentProfileController(IStudentProfile context, StudentProfileRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IStudentProfile _context = context;
        private readonly StudentProfileRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all StudentProfile records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllStudentProfilesQuery()));
        }

        /// <summary>
        /// Gets StudentProfile by ID
        /// </summary>
        /// <param name="id">The ID of the StudentProfile to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentProfileById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetStudentProfileByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific studentprofile by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetStudentProfileReferences(Int32 id)
        {
          var references = (await _context.GetStudentProfileReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered StudentProfile data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetStudentProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetStudentProfileQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered StudentProfileListProfile data
        /// </summary>
        [HttpPost("studentprofilelistprofile")]
        public async Task<IActionResult> GetStudentProfileListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetStudentProfileListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new StudentProfile
        /// </summary>
        [HttpPost("/studentprofile")]
        public async Task<IActionResult> CreateStudentProfile([FromBody] StudentProfileModel studentprofile)
        {
            return Ok(await _mediator.Send(new CreateStudentProfileCommand(studentprofile)));
        }

        /// <summary>
        /// Updates a StudentProfile
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateStudentProfile([FromBody] StudentProfileModel studentprofile)
        {
            return Ok(await _mediator.Send(new UpdateStudentProfileCommand(studentprofile)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a StudentProfile by ID
        /// </summary>
        /// <param name="id">StudentProfile ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteStudentProfileCommand(id));
        }

        #endregion 

        #region Lazy Load and Parent-Child Methods
        [HttpGet("department/by-plantid/{id}")]
        public async Task<IActionResult> GetDepartmentByPlantId(Int32 id)
        {
            return Ok(await _mediator.Send(new GetDepartmentByPlantIdQuery(id)));
        }

        [HttpGet("academicprogram/by-departmentid/{id}")]
        public async Task<IActionResult> GetAcademicProgramByDepartmentId(Int32 id)
        {
            return Ok(await _mediator.Send(new GetAcademicProgramByDepartmentIdQuery(id)));
        }

        #endregion
        #region Form Methods

        /// <summary>
        /// Creates StudentProfile for StudentProfileForm form
        /// </summary>
        [HttpPost("/forms/studentprofileform")]
        public async Task<CreationResponseModel<Int32>> CreateStudentProfileForm([FromBody] StudentProfileCardViewProfileDTO studentprofile)
        {

            return await _mediator.Send(new CreateStudentProfileFormCommand(studentprofile));
        }

        /// <summary>
        /// Updates StudentProfile for StudentProfileForm form
        /// </summary>
        [HttpPut("/forms/studentprofileform")]
        public async Task<CreationResponseModel<Int32>> UpdateStudentProfileForm([FromBody] StudentProfileCardViewProfileDTO studentprofile)
        {

            return await _mediator.Send(new UpdateStudentProfileFormCommand(studentprofile));
        }

        #endregion


    }
}
