using DTOs.ValueMapper;
using Entities.Models.ValueMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.ValueMapper.Queries.GetValueMapperQueries;

namespace ClientAdmin.Api.Controllers
{
    
    [Route("value-mappers")]
    [ApiController]
    public class ValueMapperController(ISender sender) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ISender _sender = sender;

        #endregion

        #region POST

        /// <summary>
        /// Retrieves mapped values based on the provided ValueMapperModel.
        /// </summary>
        /// <param name="valueMapper">Contains table name and mapping configuration.</param>
        /// <returns>Returns a list of mapped values.</returns>
        [HttpPost]
        public async Task<IActionResult> GetValueMapperAsync([FromBody] ValueMapperDTO valueMapper)
        {
            return Ok(await _sender.Send(new GetValuesMapper(valueMapper)));
        }

        #endregion
    }
}
