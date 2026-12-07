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
using Entities.Models.PlacementOffer;
using BusinessRule.PlacementOffer;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.PlacementOffer.Queries;
using Application.Modules.PlacementOffer.Commands;
using DTOs.PlacementOffer;
using DTOs.PlacementOffer.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing PlacementOffer operations
    /// </summary>
    [Route("placementoffers")]
    [ApiController]
    public class PlacementOfferController(IPlacementOffer context, PlacementOfferRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IPlacementOffer _context = context;
        private readonly PlacementOfferRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all PlacementOffer records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllPlacementOffersQuery()));
        }

        /// <summary>
        /// Gets PlacementOffer by ID
        /// </summary>
        /// <param name="id">The ID of the PlacementOffer to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlacementOfferById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetPlacementOfferByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific placementoffer by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetPlacementOfferReferences(Int32 id)
        {
          var references = (await _context.GetPlacementOfferReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered PlacementOffer data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetPlacementOffer([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPlacementOfferQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered PlacementOfferListProfile data
        /// </summary>
        [HttpPost("placementofferlistprofile")]
        public async Task<IActionResult> GetPlacementOfferListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPlacementOfferListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new PlacementOffer
        /// </summary>
        [HttpPost("/placementoffer")]
        public async Task<IActionResult> CreatePlacementOffer([FromBody] PlacementOfferModel placementoffer)
        {
            return Ok(await _mediator.Send(new CreatePlacementOfferCommand(placementoffer)));
        }

        /// <summary>
        /// Updates a PlacementOffer
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdatePlacementOffer([FromBody] PlacementOfferModel placementoffer)
        {
            return Ok(await _mediator.Send(new UpdatePlacementOfferCommand(placementoffer)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a PlacementOffer by ID
        /// </summary>
        /// <param name="id">PlacementOffer ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeletePlacementOfferCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates PlacementOffer for PlacementOfferForm form
        /// </summary>
        [HttpPost("/forms/placementofferform")]
        public async Task<CreationResponseModel<Int32>> CreatePlacementOfferForm([FromBody] PlacementOfferCardViewProfileDTO placementoffer)
        {

            return await _mediator.Send(new CreatePlacementOfferFormCommand(placementoffer));
        }

        /// <summary>
        /// Updates PlacementOffer for PlacementOfferForm form
        /// </summary>
        [HttpPut("/forms/placementofferform")]
        public async Task<CreationResponseModel<Int32>> UpdatePlacementOfferForm([FromBody] PlacementOfferCardViewProfileDTO placementoffer)
        {

            return await _mediator.Send(new UpdatePlacementOfferFormCommand(placementoffer));
        }

        #endregion


    }
}
