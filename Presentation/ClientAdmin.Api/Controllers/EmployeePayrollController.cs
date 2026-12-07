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
using Entities.Models.EmployeePayroll;
using BusinessRule.EmployeePayroll;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.EmployeePayroll.Queries;
using Application.Modules.EmployeePayroll.Commands;
using DTOs.EmployeePayroll;
using DTOs.EmployeePayroll.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing EmployeePayroll operations
    /// </summary>
    [Route("employeepayrolls")]
    [ApiController]
    public class EmployeePayrollController(IEmployeePayroll context, EmployeePayrollRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IEmployeePayroll _context = context;
        private readonly EmployeePayrollRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all EmployeePayroll records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllEmployeePayrollsQuery()));
        }

        /// <summary>
        /// Gets EmployeePayroll by ID
        /// </summary>
        /// <param name="id">The ID of the EmployeePayroll to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeePayrollById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetEmployeePayrollByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific employeepayroll by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetEmployeePayrollReferences(Int32 id)
        {
          var references = (await _context.GetEmployeePayrollReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered EmployeePayroll data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetEmployeePayroll([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetEmployeePayrollQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered EmployeePayrollListProfile data
        /// </summary>
        [HttpPost("employeepayrolllistprofile")]
        public async Task<IActionResult> GetEmployeePayrollListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetEmployeePayrollListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new EmployeePayroll
        /// </summary>
        [HttpPost("/employeepayroll")]
        public async Task<IActionResult> CreateEmployeePayroll([FromBody] EmployeePayrollModel employeepayroll)
        {
            return Ok(await _mediator.Send(new CreateEmployeePayrollCommand(employeepayroll)));
        }

        /// <summary>
        /// Updates a EmployeePayroll
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateEmployeePayroll([FromBody] EmployeePayrollModel employeepayroll)
        {
            return Ok(await _mediator.Send(new UpdateEmployeePayrollCommand(employeepayroll)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a EmployeePayroll by ID
        /// </summary>
        /// <param name="id">EmployeePayroll ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteEmployeePayrollCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates EmployeePayroll for EmployeePayrollForm form
        /// </summary>
        [HttpPost("/forms/employeepayrollform")]
        public async Task<CreationResponseModel<Int32>> CreateEmployeePayrollForm([FromBody] EmployeePayrollCardViewProfileDTO employeepayroll)
        {

            return await _mediator.Send(new CreateEmployeePayrollFormCommand(employeepayroll));
        }

        /// <summary>
        /// Updates EmployeePayroll for EmployeePayrollForm form
        /// </summary>
        [HttpPut("/forms/employeepayrollform")]
        public async Task<CreationResponseModel<Int32>> UpdateEmployeePayrollForm([FromBody] EmployeePayrollCardViewProfileDTO employeepayroll)
        {

            return await _mediator.Send(new UpdateEmployeePayrollFormCommand(employeepayroll));
        }

        #endregion


    }
}
