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
using Entities.Models.TranscriptCertificate;
using BusinessRule.TranscriptCertificate;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.TranscriptCertificate.Queries;
using Application.Modules.TranscriptCertificate.Commands;
using DTOs.TranscriptCertificate;
using DTOs.TranscriptCertificate.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing TranscriptCertificate operations
    /// </summary>
    [Route("transcriptcertificates")]
    [ApiController]
    public class TranscriptCertificateController(ITranscriptCertificate context, TranscriptCertificateRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ITranscriptCertificate _context = context;
        private readonly TranscriptCertificateRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all TranscriptCertificate records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllTranscriptCertificatesQuery()));
        }

        /// <summary>
        /// Gets TranscriptCertificate by ID
        /// </summary>
        /// <param name="id">The ID of the TranscriptCertificate to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTranscriptCertificateById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetTranscriptCertificateByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific transcriptcertificate by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetTranscriptCertificateReferences(Int32 id)
        {
          var references = (await _context.GetTranscriptCertificateReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered TranscriptCertificate data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetTranscriptCertificate([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetTranscriptCertificateQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered TranscriptCertificateListProfile data
        /// </summary>
        [HttpPost("transcriptcertificatelistprofile")]
        public async Task<IActionResult> GetTranscriptCertificateListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetTranscriptCertificateListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new TranscriptCertificate
        /// </summary>
        [HttpPost("/transcriptcertificate")]
        public async Task<IActionResult> CreateTranscriptCertificate([FromBody] TranscriptCertificateModel transcriptcertificate)
        {
            return Ok(await _mediator.Send(new CreateTranscriptCertificateCommand(transcriptcertificate)));
        }

        /// <summary>
        /// Updates a TranscriptCertificate
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateTranscriptCertificate([FromBody] TranscriptCertificateModel transcriptcertificate)
        {
            return Ok(await _mediator.Send(new UpdateTranscriptCertificateCommand(transcriptcertificate)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a TranscriptCertificate by ID
        /// </summary>
        /// <param name="id">TranscriptCertificate ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteTranscriptCertificateCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates TranscriptCertificate for TranscriptCertificateForm form
        /// </summary>
        [HttpPost("/forms/transcriptcertificateform")]
        public async Task<CreationResponseModel<Int32>> CreateTranscriptCertificateForm([FromBody] TranscriptCertificateCardViewProfileDTO transcriptcertificate)
        {

            return await _mediator.Send(new CreateTranscriptCertificateFormCommand(transcriptcertificate));
        }

        /// <summary>
        /// Updates TranscriptCertificate for TranscriptCertificateForm form
        /// </summary>
        [HttpPut("/forms/transcriptcertificateform")]
        public async Task<CreationResponseModel<Int32>> UpdateTranscriptCertificateForm([FromBody] TranscriptCertificateCardViewProfileDTO transcriptcertificate)
        {

            return await _mediator.Send(new UpdateTranscriptCertificateFormCommand(transcriptcertificate));
        }

        #endregion


    }
}
