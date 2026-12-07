using Application.Modules.Notification.Commands;
using Application.Modules.Notification.Queries;
using Application.Modules.PredefinedQuery.Queries;
using DTOs.Notification;
using Entities.Models.Notification;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.Notification
{
    [Collection("Notification")]
    public class GetAllNotificationsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string NOTIFICATION_QUERY_NAME = "NOTIFICATION_PREDEFINED_QUERY";

        public GetAllNotificationsHandlerTests()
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
                Notification = "GetAll Test Notification",
                NotificationTitle = TestDataGenerator.NotificationName(),
                PredefinedQueryId = queryId.ToString(),
                StartDate = DateTime.UtcNow,
                RecurrenceRule = "FREQ=DAILY;INTERVAL=1"
            };

            return await _mediator.Send(
                new NotificationCommands.CreateNotificationCommand(dto));
        }

        #region 1 Get All Notifications When Records Exist

        [Fact]
        public async Task GetAllNotifications_WhenRecordsExist_ShouldReturnList()
        {
            await CreateNotification();

            var result = await _mediator.Send(
                new NotificationQueries.GetAllNotificationsQuery());

            Assert.NotNull(result);
            Assert.IsAssignableFrom<List<NotificationModel>>(result);
            Assert.True(result.Count > 0);
        }

        #endregion


        #region 2 Get All Notifications When No Data Exists

        [Fact]
        public async Task GetAllNotifications_WhenCalled_ShouldReturnList()
        {
            // Ensure DB state is valid
            await CreateNotification();

            var result = await _mediator.Send(
                new NotificationQueries.GetAllNotificationsQuery());

            Assert.NotNull(result);
            Assert.IsAssignableFrom<List<NotificationModel>>(result);
        }
        #endregion
    }
}