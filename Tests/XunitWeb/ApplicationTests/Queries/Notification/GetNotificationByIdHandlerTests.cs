using Application.Modules.Notification.Commands;
using Application.Modules.Notification.Queries;
using Application.Modules.PredefinedQuery.Queries;
using DTOs.Notification;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.Notification
{
    [Collection("Notification")]
    public class GetNotificationByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string NOTIFICATION_QUERY_NAME = "NOTIFICATION_PREDEFINED_QUERY";

        public GetNotificationByIdHandlerTests()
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
                Notification = "GetById Test Notification",
                NotificationTitle = TestDataGenerator.NotificationName(),
                PredefinedQueryId = queryId.ToString(),
                StartDate = DateTime.UtcNow,
                RecurrenceRule = "FREQ=DAILY;INTERVAL=1"
            };

            return await _mediator.Send(
                new NotificationCommands.CreateNotificationCommand(dto));
        }

        #region 1 Get Notification By Valid Id

        [Fact]
        public async Task GetNotificationById_WhenValidIdProvided_ShouldReturnNotification()
        {
            var notificationId = await CreateNotification();

            var result = await _mediator.Send(
                new NotificationQueries.GetNotificationByIdQuery(notificationId));

            Assert.NotNull(result);
            Assert.Equal(notificationId, result.ID);
        }

        #endregion


        #region 2 Get Notification By Invalid Id

        [Fact]
        public async Task GetNotificationById_WhenInvalidIdProvided_ShouldReturnNull()
        {
            var result = await _mediator.Send(
                new NotificationQueries.GetNotificationByIdQuery(int.MaxValue));

            Assert.Null(result);
        }

        #endregion
    }
}