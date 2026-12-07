using Application.Modules.Notification.Commands;
using Application.Modules.Notification.Queries;
using Application.Modules.PredefinedQuery.Queries;
using DTOs.Notification;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Notification.Queries.NotificationQueries;

namespace XunitWeb.ApplicationTests.Queries.Notification
{
    [Collection("Notification")]
    public class GetNotificationUsageHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string NOTIFICATION_QUERY_NAME = "NOTIFICATION_PREDEFINED_QUERY";

        public GetNotificationUsageHandlerTests()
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
                Notification = "Usage Test Notification",
                NotificationTitle = TestDataGenerator.NotificationName(),
                PredefinedQueryId = queryId.ToString(),
                StartDate = DateTime.UtcNow,
                RecurrenceRule = "FREQ=DAILY;INTERVAL=1"
            };

            return await _mediator.Send(
                new NotificationCommands.CreateNotificationCommand(dto));
        }

        #region 1 Usage Exists

        [Fact]
        public async Task GetNotificationUsage_WhenUsageExists_ShouldReturnUsageData()
        {
            var notificationId = await CreateNotification();

            var result = await _mediator.Send(
                new GetNotificationUsageQuery(notificationId));

            Assert.NotNull(result);
            Assert.IsAssignableFrom<List<object>>(result);
        }

        #endregion


        #region 2 Usage Does Not Exist

        [Fact]
        public async Task GetNotificationUsage_WhenNoUsageExists_ShouldReturnEmptyList()
        {
            var result = await _mediator.Send(
                new GetNotificationUsageQuery(int.MaxValue));

            Assert.NotNull(result);
            Assert.IsAssignableFrom<List<object>>(result);
            Assert.Empty(result);
        }

        #endregion
    }
}