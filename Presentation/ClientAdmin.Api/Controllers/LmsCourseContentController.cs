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
using Entities.Models.LmsCourseContent;
using BusinessRule.LmsCourseContent;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.LmsCourseContent.Queries;
using Application.Modules.LmsCourseContent.Commands;
using DTOs.LmsCourseContent;
using DTOs.LmsCourseContent.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing LmsCourseContent operations
    /// </summary>
    [Route("lmscoursecontents")]
    [ApiController]
    public class LmsCourseContentController(ILmsCourseContent context, LmsCourseContentRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ILmsCourseContent _context = context;
        private readonly LmsCourseContentRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all LmsCourseContent records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllLmsCourseContentsQuery()));
        }

        /// <summary>
        /// Gets LmsCourseContent by ID
        /// </summary>
        /// <param name="id">The ID of the LmsCourseContent to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLmsCourseContentById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetLmsCourseContentByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific lmscoursecontent by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetLmsCourseContentReferences(Int32 id)
        {
          var references = (await _context.GetLmsCourseContentReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered LmsCourseContent data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetLmsCourseContent([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetLmsCourseContentQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered LmsCourseContentListProfile data
        /// </summary>
        [HttpPost("lmscoursecontentlistprofile")]
        public async Task<IActionResult> GetLmsCourseContentListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetLmsCourseContentListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new LmsCourseContent
        /// </summary>
        [HttpPost("/lmscoursecontent")]
        public async Task<IActionResult> CreateLmsCourseContent([FromBody] LmsCourseContentModel lmscoursecontent)
        {
            return Ok(await _mediator.Send(new CreateLmsCourseContentCommand(lmscoursecontent)));
        }

        /// <summary>
        /// Updates a LmsCourseContent
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateLmsCourseContent([FromBody] LmsCourseContentModel lmscoursecontent)
        {
            return Ok(await _mediator.Send(new UpdateLmsCourseContentCommand(lmscoursecontent)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a LmsCourseContent by ID
        /// </summary>
        /// <param name="id">LmsCourseContent ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteLmsCourseContentCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates LmsCourseContent for LmsCourseContentForm form
        /// </summary>
        [HttpPost("/forms/lmscoursecontentform")]
        public async Task<CreationResponseModel<Int32>> CreateLmsCourseContentForm([FromBody] LmsCourseContentCardViewProfileDTO lmscoursecontent)
        {

            return await _mediator.Send(new CreateLmsCourseContentFormCommand(lmscoursecontent));
        }

        /// <summary>
        /// Updates LmsCourseContent for LmsCourseContentForm form
        /// </summary>
        [HttpPut("/forms/lmscoursecontentform")]
        public async Task<CreationResponseModel<Int32>> UpdateLmsCourseContentForm([FromBody] LmsCourseContentCardViewProfileDTO lmscoursecontent)
        {

            return await _mediator.Send(new UpdateLmsCourseContentFormCommand(lmscoursecontent));
        }

        #endregion


    }
}
