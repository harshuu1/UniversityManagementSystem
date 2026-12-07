using Application.Modules.Notification.Commands;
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
    public class CreateNotificationHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        private const string NOTIFICATION_QUERY_NAME = "NOTIFICATION_PREDEFINED_QUERY";

        public CreateNotificationHandlerTests()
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

        private NotificationDto GetValidDto(int queryId)
        {
            return new NotificationDto
            {
                Notification = "XUnit Notification Message",
                NotificationTitle = TestDataGenerator.NotificationName(),
                PredefinedQueryId = queryId.ToString(),
                StartDate = DateTime.UtcNow,
                RecurrenceRule = "FREQ=DAILY;INTERVAL=1"
            };
        }

        #region 1 Valid Notification

        [Fact]
        public async Task CreateNotification_ValidData_ShouldSucceed()
        {
            var queryId = await GetNotificationPredefinedQueryId();

            var dto = GetValidDto(queryId);

            var result = await _mediator.Send(new CreateNotificationCommand(dto));

            Assert.True(result > 0);
        }

        #endregion

        #region 2 Duplicate NotificationTitle

        [Fact]
        public async Task CreateNotification_DuplicateTitle_ThrowValidation()
        {
            var queryId = await GetNotificationPredefinedQueryId();

            var dto = GetValidDto(queryId);

            await _mediator.Send(new CreateNotificationCommand(dto));

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateNotificationCommand(dto)));
        }

        #endregion

        #region 3 Notification Message Required

        [Fact]
        public async Task CreateNotification_MessageRequired_ThrowValidation()
        {
            var queryId = await GetNotificationPredefinedQueryId();

            var dto = GetValidDto(queryId);
            dto.Notification = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new CreateNotificationCommand(dto));
            });
        }

        #endregion

        #region 4 Notification Title Required

        [Fact]
        public async Task CreateNotification_TitleRequired_ThrowValidation()
        {
            var queryId = await GetNotificationPredefinedQueryId();

            var dto = GetValidDto(queryId);
            dto.NotificationTitle = "";

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new CreateNotificationCommand(dto));
            });
        }

        #endregion

        #region 5 PredefinedQueryId Invalid

        [Fact]
        public async Task CreateNotification_InvalidPredefinedQueryId_ThrowValidation()
        {
            var dto = GetValidDto(0);

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateNotificationCommand(dto)));
        }

        #endregion
    }
}