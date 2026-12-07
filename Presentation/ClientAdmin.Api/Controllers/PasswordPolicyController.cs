using DTOs.PasswordPolicy;
using Entities.Models.PasswordPolicy;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.PasswordPolicy.Commands.PasswordPolicyCommands;
using static Application.Modules.PasswordPolicy.Queries.PasswordPolicyQueries;

namespace ClientAdmin.Api.Controllers
{
    //[Authorize]
    [Route("password-policies")]
    [ApiController]
    public class PasswordPolicyController(ISender sender) : ControllerBase
    {
        #region MEMBER VARIABLES

        private readonly ISender _sender = sender;

        #endregion

        #region GET

        /// <summary>
        /// Gets PasswordPolicy by ID.
        /// </summary>
        /// <param name="id">The unique ID of the PasswordPolicy.</param>
   
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _sender.Send(new GetPasswordPolicyByIdQuery(id)));
        }

        #endregion

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered PasswordPolicy data.
        /// </summary>
        [Authorize(Policy = "AllowAllAuthenticated")]
        [HttpPost]
        public async Task<IActionResult> GetAll([FromBody] Request request)
        {
            return Ok(await _sender.Send(new GetPasswordPoliciesQuery(request)));
        }
        //TODO : NOT USED
       
        //[Authorize]
        //[HttpPost("/password-policy")]
        //public async Task<IActionResult> Create([FromBody] PasswordPolicyModel passwordPolicy)
        //{
        //    // Send DTO to handler
        //    return Ok (await _sender.Send(new CreatePasswordPolicyCommand(passwordPolicy)));
        //}

        /// <summary>
        /// Updates a PasswordPolicy by ID.
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] PasswordPolicyDto passwordPolicy)
        {
            // Send DTO to handler
            return Ok (await _sender.Send(new UpdatePasswordPolicyCommand(passwordPolicy)));
           
        }

        #endregion

        #region DELETE
        // TODO : NOT USED
      
        //[HttpDelete("{id}")]
        //public async Task<bool> Delete(int id)
        //{
        //    return await _sender.Send(new DeletePasswordPolicyCommand(id));
        //}

        #endregion


    }
}
