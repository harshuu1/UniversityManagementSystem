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
using Entities.Models.RecruiterCompany;
using BusinessRule.RecruiterCompany;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.RecruiterCompany.Queries;
using Application.Modules.RecruiterCompany.Commands;
using DTOs.RecruiterCompany;
using DTOs.RecruiterCompany.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing RecruiterCompany operations
    /// </summary>
    [Route("recruitercompanys")]
    [ApiController]
    public class RecruiterCompanyController(IRecruiterCompany context, RecruiterCompanyRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IRecruiterCompany _context = context;
        private readonly RecruiterCompanyRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all RecruiterCompany records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllRecruiterCompanysQuery()));
        }

        /// <summary>
        /// Gets RecruiterCompany by ID
        /// </summary>
        /// <param name="id">The ID of the RecruiterCompany to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRecruiterCompanyById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetRecruiterCompanyByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific recruitercompany by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetRecruiterCompanyReferences(Int32 id)
        {
          var references = (await _context.GetRecruiterCompanyReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered RecruiterCompany data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetRecruiterCompany([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetRecruiterCompanyQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered RecruiterCompanyListProfile data
        /// </summary>
        [HttpPost("recruitercompanylistprofile")]
        public async Task<IActionResult> GetRecruiterCompanyListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetRecruiterCompanyListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new RecruiterCompany
        /// </summary>
        [HttpPost("/recruitercompany")]
        public async Task<IActionResult> CreateRecruiterCompany([FromBody] RecruiterCompanyModel recruitercompany)
        {
            return Ok(await _mediator.Send(new CreateRecruiterCompanyCommand(recruitercompany)));
        }

        /// <summary>
        /// Updates a RecruiterCompany
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateRecruiterCompany([FromBody] RecruiterCompanyModel recruitercompany)
        {
            return Ok(await _mediator.Send(new UpdateRecruiterCompanyCommand(recruitercompany)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a RecruiterCompany by ID
        /// </summary>
        /// <param name="id">RecruiterCompany ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteRecruiterCompanyCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates RecruiterCompany for RecruiterCompanyForm form
        /// </summary>
        [HttpPost("/forms/recruitercompanyform")]
        public async Task<CreationResponseModel<Int32>> CreateRecruiterCompanyForm([FromBody] RecruiterCompanyCardViewProfileDTO recruitercompany)
        {

            return await _mediator.Send(new CreateRecruiterCompanyFormCommand(recruitercompany));
        }

        /// <summary>
        /// Updates RecruiterCompany for RecruiterCompanyForm form
        /// </summary>
        [HttpPut("/forms/recruitercompanyform")]
        public async Task<CreationResponseModel<Int32>> UpdateRecruiterCompanyForm([FromBody] RecruiterCompanyCardViewProfileDTO recruitercompany)
        {

            return await _mediator.Send(new UpdateRecruiterCompanyFormCommand(recruitercompany));
        }

        #endregion


    }
}
