using Application.Modules.Notification.Commands;
using Application.Modules.Notification.Queries;
using Application.Modules.PredefinedQuery.Queries;
using DTOs.Notification;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Xunit;
using XunitWeb.TestInfrastructures;
using static Application.Modules.Notification.Commands.NotificationCommands;

namespace XunitWeb.ApplicationTests.Commands.Notification
{
    [Collection("Notification")]
    public class UpdateNotificationHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string NOTIFICATION_QUERY_NAME = "NOTIFICATION_PREDEFINED_QUERY";

        public UpdateNotificationHandlerTests()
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
                Notification = "Initial Notification",
                NotificationTitle = TestDataGenerator.NotificationName(),
                PredefinedQueryId = queryId.ToString(),
                StartDate = DateTime.UtcNow,
                RecurrenceRule = "FREQ=DAILY;INTERVAL=1"
            };

            return await _mediator.Send(
                new NotificationCommands.CreateNotificationCommand(dto));
        }

        #region 1 Update Notification Successfully

        [Fact]
        public async Task UpdateNotification_ValidModel_ShouldUpdateRecord()
        {
            var notificationId = await CreateNotification();
            var queryId = await GetNotificationPredefinedQueryId();

            var dto = new NotificationDto
            {
                ID = notificationId,
                Notification = "Updated Notification Text",
                NotificationTitle = TestDataGenerator.NotificationName(),
                PredefinedQueryId = queryId.ToString(),
                StartDate = DateTime.UtcNow,
                RecurrenceRule = "FREQ=WEEKLY;INTERVAL=1"
            };

            var result = await _mediator.Send(new UpdateNotificationCommand(dto));

            Assert.True(result);

            var updated = await _mediator.Send(
                new NotificationQueries.GetNotificationByIdQuery(notificationId));

            Assert.NotNull(updated);
            Assert.Equal(notificationId, updated.ID);
            Assert.Equal("Updated Notification Text", updated.Notification);
        }

        #endregion

        #region 2 Duplicate NotificationTitle

        [Fact]
        public async Task UpdateNotification_DuplicateTitle_ThrowValidation()
        {
            var id1 = await CreateNotification();
            var id2 = await CreateNotification();

            var queryId = await GetNotificationPredefinedQueryId();

            var existing = await _mediator.Send(
                new NotificationQueries.GetNotificationByIdQuery(id1));

            var dto = new NotificationDto
            {
                ID = id2,
                Notification = "Updated Notification",
                NotificationTitle = existing.NotificationTitle,
                PredefinedQueryId = queryId.ToString(),
                StartDate = DateTime.UtcNow
            };

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateNotificationCommand(dto)));
        }

        #endregion

        #region 3 Update Non Existing Notification

        [Fact]
        public async Task UpdateNotification_InvalidId_ShouldReturnFalse()
        {
            var queryId = await GetNotificationPredefinedQueryId();

            var dto = new NotificationDto
            {
                ID = int.MaxValue,
                Notification = "Invalid Update",
                NotificationTitle = TestDataGenerator.NotificationName(),
                PredefinedQueryId = queryId.ToString(),
                StartDate = DateTime.UtcNow
            };

            var result = await _mediator.Send(new UpdateNotificationCommand(dto));

            Assert.False(result);
        }

        #endregion
    }
}