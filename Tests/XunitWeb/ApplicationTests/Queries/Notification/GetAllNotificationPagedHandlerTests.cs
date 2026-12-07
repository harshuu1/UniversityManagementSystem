using Application.Modules.Notification.Commands;
using Application.Modules.Notification.Queries;
using Application.Modules.PredefinedQuery.Queries;
using DTOs.Notification;
using Entities.Models.Request;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using Xunit;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.Notification
{
    [Collection("Notification")]
    public class GetAllNotificationPagedHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string NOTIFICATION_QUERY_NAME = "NOTIFICATION_PREDEFINED_QUERY";

        public GetAllNotificationPagedHandlerTests()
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
                Notification = "Paged Test Notification",
                NotificationTitle = TestDataGenerator.NotificationName(),
                PredefinedQueryId = queryId.ToString(),
                StartDate = DateTime.UtcNow,
                RecurrenceRule = "FREQ=DAILY;INTERVAL=1"
            };

            return await _mediator.Send(
                new NotificationCommands.CreateNotificationCommand(dto));
        }

        #region 1 Get Notifications When Records Exist

        [Fact]
        public async Task GetAllNotificationPaged_WhenRecordsExist_ShouldReturnPagedResult()
        {
            await CreateNotification();

            var request = new Request
            {
                Skip = 0,
                Take = 10
            };

            bool isActive = true;

            var result = await _mediator.Send(
                new NotificationQueries.GetAllNotificationPagedQuery(request, isActive));

            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.Count > 0);
        }

        #endregion


        #region 2 Get Notifications When No Records Match

        [Fact]
        public async Task GetAllNotificationPaged_WhenFilterMatchesNothing_ShouldReturnEmptyResult()
        {
            var request = new Request
            {
                Skip = int.MaxValue,
                Take = 10
            };

            bool isActive = true;

            var result = await _mediator.Send(
                new NotificationQueries.GetAllNotificationPagedQuery(request, isActive));

            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data);
        }

        #endregion
    }
}