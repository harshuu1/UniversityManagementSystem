using DTOs.Notification;
using Entities.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.Notification.Commands.NotificationCommands;
using static Application.Modules.Notification.Queries.NotificationQueries;

namespace ClientAdmin.Api.Controllers
{
    [Authorize]
    [Route("notifications")]
    [ApiController]
    public class NotificationController(ISender sender) : ControllerBase
    {

        #region MEMBER VARIABLES

        private readonly ISender _sender = sender;

        #endregion

        #region GET

        /// <summary>
        /// Get  all Notification.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _sender.Send(new GetAllNotificationsQuery()));
        }

        /// <summary>
        /// Retrieves filtered Notification data.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetAll([FromBody] Request request, [FromQuery] bool isActive = false)
        {
            return Ok(await _sender.Send(new GetAllNotificationPagedQuery(request, isActive)));
        }

        /// <summary>Gets a specific notification by ID.</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _sender.Send(new GetNotificationByIdQuery(id)));
        }

        /// <summary>Retrieves usage of notification in dashboard profiles.</summary>
        [HttpGet("{notificationId}/usage")]
        public async Task<IActionResult> GetUsage(int notificationId)
        {
            return Ok(await _sender.Send(new GetNotificationUsageQuery(notificationId)));
        }

        #endregion

        #region POST & PUT
       
        /// <summary>Creates a new notification.</summary>
        [HttpPost("/notification")]
        public async Task<int> Create([FromBody] NotificationDto notification)
        {
            return await _sender.Send(new CreateNotificationCommand(notification));
        }

        /// <summary>Updates an existing notification by ID.</summary>
        [HttpPut]
        public async Task<bool> Update([FromBody] NotificationDto notification)
        {
            return await _sender.Send(new UpdateNotificationCommand(notification));
        }

        #endregion

        #region DELETE

        /// <summary>Deletes a notification by ID.</summary>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(int id)
        {
            return await _sender.Send(new DeleteNotificationCommand(id));
        }

        #endregion

    }
}
