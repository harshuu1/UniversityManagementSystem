//using Application.Modules.EmailTemplate.Commands;
//using Application.Modules.RestPushIntegration.Handler;
//using DTOs.EmailTemplate;
//using DTOs.RestPushIntegration;
//using Entities.Models.RestPushIntegration;
//using Interfaces;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using Moq;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

//namespace XunitWeb.ApplicationTests.Commands.RestPushIntegration
//{

//    public class UpdateRestPushIntegrationHandlerTests : BaseTest
//    {
//        [Fact]
//        public async Task CanUpdateIntegration_WhenValidDataProvided()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var model = new RestPushIntegrationDTO
//            {
//                ID = 1002,
//                Name = "ValidIntegration",
//                Description = "Update Description",
//                jsonFileName = "Template.json",
//                AuthenticationType = Entities.Enums.AuthenticationType.ApiKey,
//                APIURL = "https://api.test.com/push",
//                APIKeyName = "Y-api-key",
//                APIKeyValue = "updatekey123",
//                ParameterType = 1,
//                BasicAuthUsername = "testuser",
//                BasicAuthPassword = "password123",
//                KeyNameOfPassword = "password",
//                KeyValueOfPassword = "password123",
//                Entity = 1,
//                TaskEnabled = false
//            };

//            var command = new UpdateRestPushIntegrationCommand(model);

//            var result = await mediator.Send(command);

//            Assert.Equal(model.ID, result);
//        }

//        [Fact]
//        public async Task CannotUpdateIntegration_WhenIntegrationIsNull()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var command = new UpdateRestPushIntegrationCommand(null!);

//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                mediator.Send(command));

//            Assert.Equal("Integration data is required.", ex.Message);
//        }

//        [Fact]
//        public async Task CannotUpdateIntegration_WhenDuplicateIntegrationNameExists()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var model = new RestPushIntegrationDTO
//            {
//                ID = 1002,
//                Name = "Integration",
//                APIURL = "https://api.test.com",
//                RequestJsonTemplate = "{}"
//            };

//            var command = new UpdateRestPushIntegrationCommand(model);

//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                mediator.Send(command));

//            Assert.Contains("already exists", ex.Message);
//        }

//        [Fact]
//        public async Task CannotUpdateIntegration_WhenIntegrationDoesNotExist()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var model = new RestPushIntegrationDTO
//            {
//                ID = 9999,
//                Name = "DoesNotExist",
//                APIURL = "https://api.test.com",
//                RequestJsonTemplate = "{}"
//            };

//            var command = new UpdateRestPushIntegrationCommand(model);

//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                mediator.Send(command));

//            Assert.Contains("not found", ex.Message);
//        }

//        [Fact]
//        public async Task CannotUpdateIntegration_WhenApiUrlChangedAndDetailsExist()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var model = new RestPushIntegrationDTO
//            {
//                ID = 1002,
//                Name = "Existing Integration",
//                APIURL = "https://site.com"
//            };

//            var command = new UpdateRestPushIntegrationCommand(model);

//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                mediator.Send(command));

//            Assert.Equal("Cannot change API URL because field mappings exist.", ex.Message);
//        }

//        [Fact]
//        public async Task CannotUpdateIntegration_WhenRequestTemplateChangedAndDetailsExist()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var model = new RestPushIntegrationDTO
//            {
//                ID = 1002,
//                Name = "Existing Integration",
//                APIURL = "https://aaaa.com",
//                RequestJsonTemplate = "{ \"new\": \"structure\" }"
//            };

//            var command = new UpdateRestPushIntegrationCommand(model);

//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                mediator.Send(command));

//            Assert.Equal("Cannot change response structure because field mappings exist.", ex.Message);
//        }

//        [Fact]
//        public async Task CanUpdateIntegration_WhenApiUrlChangedAndNoDetailsExist()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var model = new RestPushIntegrationDTO
//            {
//                ID = 1004,
//                Name = "ValidIntegration",
//                APIURL = "https://new.api.com",
//                RequestJsonTemplate = "{}"
//            };

//            var command = new UpdateRestPushIntegrationCommand(model);

//            var result = await mediator.Send(command);

//            Assert.Equal(model.ID, result);
//        }

//        [Fact]
//        public async Task CanUpdateIntegration_WhenTemplateChangedAndNoDetailsExist()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var model = new RestPushIntegrationDTO
//            {
//                ID = 1004,
//                Name = "Integration Without Details",
//                APIURL = "https://same.api.com",
//                RequestJsonTemplate = "{ \"changed\": true }"
//            };

//            var command = new UpdateRestPushIntegrationCommand(model);

//            var result = await mediator.Send(command);

//            Assert.Equal(model.ID, result);
//        }   
//    }

//}