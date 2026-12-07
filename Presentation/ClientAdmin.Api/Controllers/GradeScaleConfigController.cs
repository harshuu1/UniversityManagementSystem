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
using Entities.Models.GradeScaleConfig;
using BusinessRule.GradeScaleConfig;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.GradeScaleConfig.Queries;
using Application.Modules.GradeScaleConfig.Commands;
using DTOs.GradeScaleConfig;
using DTOs.GradeScaleConfig.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing GradeScaleConfig operations
    /// </summary>
    [Route("gradescaleconfigs")]
    [ApiController]
    public class GradeScaleConfigController(IGradeScaleConfig context, GradeScaleConfigRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IGradeScaleConfig _context = context;
        private readonly GradeScaleConfigRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all GradeScaleConfig records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllGradeScaleConfigsQuery()));
        }

        /// <summary>
        /// Gets GradeScaleConfig by ID
        /// </summary>
        /// <param name="id">The ID of the GradeScaleConfig to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGradeScaleConfigById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetGradeScaleConfigByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific gradescaleconfig by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetGradeScaleConfigReferences(Int32 id)
        {
          var references = (await _context.GetGradeScaleConfigReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered GradeScaleConfig data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetGradeScaleConfig([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetGradeScaleConfigQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered GradeScaleConfigListProfile data
        /// </summary>
        [HttpPost("gradescaleconfiglistprofile")]
        public async Task<IActionResult> GetGradeScaleConfigListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetGradeScaleConfigListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new GradeScaleConfig
        /// </summary>
        [HttpPost("/gradescaleconfig")]
        public async Task<IActionResult> CreateGradeScaleConfig([FromBody] GradeScaleConfigModel gradescaleconfig)
        {
            return Ok(await _mediator.Send(new CreateGradeScaleConfigCommand(gradescaleconfig)));
        }

        /// <summary>
        /// Updates a GradeScaleConfig
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateGradeScaleConfig([FromBody] GradeScaleConfigModel gradescaleconfig)
        {
            return Ok(await _mediator.Send(new UpdateGradeScaleConfigCommand(gradescaleconfig)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a GradeScaleConfig by ID
        /// </summary>
        /// <param name="id">GradeScaleConfig ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteGradeScaleConfigCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates GradeScaleConfig for GradeScaleConfigForm form
        /// </summary>
        [HttpPost("/forms/gradescaleconfigform")]
        public async Task<CreationResponseModel<Int32>> CreateGradeScaleConfigForm([FromBody] GradeScaleConfigCardViewProfileDTO gradescaleconfig)
        {

            return await _mediator.Send(new CreateGradeScaleConfigFormCommand(gradescaleconfig));
        }

        /// <summary>
        /// Updates GradeScaleConfig for GradeScaleConfigForm form
        /// </summary>
        [HttpPut("/forms/gradescaleconfigform")]
        public async Task<CreationResponseModel<Int32>> UpdateGradeScaleConfigForm([FromBody] GradeScaleConfigCardViewProfileDTO gradescaleconfig)
        {

            return await _mediator.Send(new UpdateGradeScaleConfigFormCommand(gradescaleconfig));
        }

        #endregion


    }
}
