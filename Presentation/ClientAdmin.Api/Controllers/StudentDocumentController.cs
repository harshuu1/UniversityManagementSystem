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
using Entities.Models.StudentDocument;
using BusinessRule.StudentDocument;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.StudentDocument.Queries;
using Application.Modules.StudentDocument.Commands;
using DTOs.StudentDocument;
using DTOs.StudentDocument.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing StudentDocument operations
    /// </summary>
    [Route("studentdocuments")]
    [ApiController]
    public class StudentDocumentController(IStudentDocument context, StudentDocumentRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IStudentDocument _context = context;
        private readonly StudentDocumentRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all StudentDocument records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllStudentDocumentsQuery()));
        }

        /// <summary>
        /// Gets StudentDocument by ID
        /// </summary>
        /// <param name="id">The ID of the StudentDocument to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentDocumentById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetStudentDocumentByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific studentdocument by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetStudentDocumentReferences(Int32 id)
        {
          var references = (await _context.GetStudentDocumentReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered StudentDocument data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetStudentDocument([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetStudentDocumentQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered StudentDocumentListProfile data
        /// </summary>
        [HttpPost("studentdocumentlistprofile")]
        public async Task<IActionResult> GetStudentDocumentListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetStudentDocumentListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new StudentDocument
        /// </summary>
        [HttpPost("/studentdocument")]
        public async Task<IActionResult> CreateStudentDocument([FromBody] StudentDocumentModel studentdocument)
        {
            return Ok(await _mediator.Send(new CreateStudentDocumentCommand(studentdocument)));
        }

        /// <summary>
        /// Updates a StudentDocument
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateStudentDocument([FromBody] StudentDocumentModel studentdocument)
        {
            return Ok(await _mediator.Send(new UpdateStudentDocumentCommand(studentdocument)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a StudentDocument by ID
        /// </summary>
        /// <param name="id">StudentDocument ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteStudentDocumentCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates StudentDocument for StudentDocumentForm form
        /// </summary>
        [HttpPost("/forms/studentdocumentform")]
        public async Task<CreationResponseModel<Int32>> CreateStudentDocumentForm([FromBody] StudentDocumentCardViewProfileDTO studentdocument)
        {

            return await _mediator.Send(new CreateStudentDocumentFormCommand(studentdocument));
        }

        /// <summary>
        /// Updates StudentDocument for StudentDocumentForm form
        /// </summary>
        [HttpPut("/forms/studentdocumentform")]
        public async Task<CreationResponseModel<Int32>> UpdateStudentDocumentForm([FromBody] StudentDocumentCardViewProfileDTO studentdocument)
        {

            return await _mediator.Send(new UpdateStudentDocumentFormCommand(studentdocument));
        }

        #endregion


    }
}
