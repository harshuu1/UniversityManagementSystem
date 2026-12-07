using Application.Modules.Notification.Commands;
using Application.Modules.Notification.Queries;
using Application.Modules.PredefinedQuery.Queries;
using DTOs.Notification;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Notification.Commands.NotificationCommands;

namespace XunitWeb.ApplicationTests.Commands.Notification
{
    [Collection("Notification")]
    public class DeleteNotificationHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string NOTIFICATION_QUERY_NAME = "NOTIFICATION_PREDEFINED_QUERY";

        public DeleteNotificationHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private async Task<int> GetNotificationPredefinedQueryId()
        {
            var queries = await _mediator.Send(
                new PredefinedQueryQueries.GetAllPredefinedQueries(null));

            var query = queries.First(q => q.Name == NOTIFICATION_QUERY_NAME);

            return query.ID;
        }

        private async Task<int> CreateNotification()
        {
            var queryId = await GetNotificationPredefinedQueryId();

            var dto = new NotificationDto
            {
                Notification = "Delete Test Notification",
                NotificationTitle = TestDataGenerator.NotificationName(),
                PredefinedQueryId = queryId.ToString(),
                StartDate = DateTime.UtcNow,
                RecurrenceRule = "FREQ=DAILY;INTERVAL=1"
            };

            return await _mediator.Send(
                new NotificationCommands.CreateNotificationCommand(dto));
        }

        #region 1 Delete Notification Successfully

        [Fact]
        public async Task DeleteNotification_ValidId_ShouldReturnTrue()
        {
            var notificationId = await CreateNotification();

            var result = await _mediator.Send(
                new DeleteNotificationCommand(notificationId));

            Assert.True(result);
        }

        #endregion

        #region 2 Delete Notification Invalid Id

        [Fact]
        public async Task DeleteNotification_InvalidId_ShouldReturnFalse()
        {
            var result = await _mediator.Send(
                new DeleteNotificationCommand(int.MaxValue));

            Assert.False(result);
        }

        #endregion
    }
}