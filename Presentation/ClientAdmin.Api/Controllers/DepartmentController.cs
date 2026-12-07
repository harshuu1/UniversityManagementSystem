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
using Entities.Models.Department;
using BusinessRule.Department;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.Department.Queries;
using Application.Modules.Department.Commands;
using DTOs.Department;
using DTOs.Department.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing Department operations
    /// </summary>
    [Route("departments")]
    [ApiController]
    public class DepartmentController(IDepartment context, DepartmentRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IDepartment _context = context;
        private readonly DepartmentRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all Department records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllDepartmentsQuery()));
        }

        /// <summary>
        /// Gets Department by ID
        /// </summary>
        /// <param name="id">The ID of the Department to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartmentById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetDepartmentByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific department by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetDepartmentReferences(Int32 id)
        {
          var references = (await _context.GetDepartmentReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered Department data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetDepartment([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetDepartmentQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered DepartmentListProfile data
        /// </summary>
        [HttpPost("departmentlistprofile")]
        public async Task<IActionResult> GetDepartmentListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetDepartmentListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new Department
        /// </summary>
        [HttpPost("/department")]
        public async Task<IActionResult> CreateDepartment([FromBody] DepartmentModel department)
        {
            return Ok(await _mediator.Send(new CreateDepartmentCommand(department)));
        }

        /// <summary>
        /// Updates a Department
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateDepartment([FromBody] DepartmentModel department)
        {
            return Ok(await _mediator.Send(new UpdateDepartmentCommand(department)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a Department by ID
        /// </summary>
        /// <param name="id">Department ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteDepartmentCommand(id));
        }

        #endregion 

        #region Lazy Load and Parent-Child Methods
        [HttpGet("college/by-plantid/{id}")]
        public async Task<IActionResult> GetCollegeByPlantId(Int32 id)
        {
            return Ok(await _mediator.Send(new GetCollegeByPlantIdQuery(id)));
        }

        #endregion
        #region Form Methods

        /// <summary>
        /// Creates Department for DepartmentForm form
        /// </summary>
        [HttpPost("/forms/departmentform")]
        public async Task<CreationResponseModel<Int32>> CreateDepartmentForm([FromBody] DepartmentCardViewProfileDTO department)
        {

            return await _mediator.Send(new CreateDepartmentFormCommand(department));
        }

        /// <summary>
        /// Updates Department for DepartmentForm form
        /// </summary>
        [HttpPut("/forms/departmentform")]
        public async Task<CreationResponseModel<Int32>> UpdateDepartmentForm([FromBody] DepartmentCardViewProfileDTO department)
        {

            return await _mediator.Send(new UpdateDepartmentFormCommand(department));
        }

        #endregion


    }
}
