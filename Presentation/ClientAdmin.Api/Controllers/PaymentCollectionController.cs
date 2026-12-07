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
using Entities.Models.PaymentCollection;
using BusinessRule.PaymentCollection;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.PaymentCollection.Queries;
using Application.Modules.PaymentCollection.Commands;
using DTOs.PaymentCollection;
using DTOs.PaymentCollection.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing PaymentCollection operations
    /// </summary>
    [Route("paymentcollections")]
    [ApiController]
    public class PaymentCollectionController(IPaymentCollection context, PaymentCollectionRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IPaymentCollection _context = context;
        private readonly PaymentCollectionRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all PaymentCollection records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllPaymentCollectionsQuery()));
        }

        /// <summary>
        /// Gets PaymentCollection by ID
        /// </summary>
        /// <param name="id">The ID of the PaymentCollection to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPaymentCollectionById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetPaymentCollectionByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific paymentcollection by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetPaymentCollectionReferences(Int32 id)
        {
          var references = (await _context.GetPaymentCollectionReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered PaymentCollection data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetPaymentCollection([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPaymentCollectionQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered PaymentCollectionListProfile data
        /// </summary>
        [HttpPost("paymentcollectionlistprofile")]
        public async Task<IActionResult> GetPaymentCollectionListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPaymentCollectionListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new PaymentCollection
        /// </summary>
        [HttpPost("/paymentcollection")]
        public async Task<IActionResult> CreatePaymentCollection([FromBody] PaymentCollectionModel paymentcollection)
        {
            return Ok(await _mediator.Send(new CreatePaymentCollectionCommand(paymentcollection)));
        }

        /// <summary>
        /// Updates a PaymentCollection
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdatePaymentCollection([FromBody] PaymentCollectionModel paymentcollection)
        {
            return Ok(await _mediator.Send(new UpdatePaymentCollectionCommand(paymentcollection)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a PaymentCollection by ID
        /// </summary>
        /// <param name="id">PaymentCollection ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeletePaymentCollectionCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates PaymentCollection for PaymentCollectionForm form
        /// </summary>
        [HttpPost("/forms/paymentcollectionform")]
        public async Task<CreationResponseModel<Int32>> CreatePaymentCollectionForm([FromBody] PaymentCollectionCardViewProfileDTO paymentcollection)
        {

            return await _mediator.Send(new CreatePaymentCollectionFormCommand(paymentcollection));
        }

        /// <summary>
        /// Updates PaymentCollection for PaymentCollectionForm form
        /// </summary>
        [HttpPut("/forms/paymentcollectionform")]
        public async Task<CreationResponseModel<Int32>> UpdatePaymentCollectionForm([FromBody] PaymentCollectionCardViewProfileDTO paymentcollection)
        {

            return await _mediator.Send(new UpdatePaymentCollectionFormCommand(paymentcollection));
        }

        #endregion


    }
}
