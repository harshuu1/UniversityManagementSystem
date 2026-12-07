//using DTOs.RestPullIntegration;
//using Entities.Enums;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;

//namespace XunitWeb.ApplicationTests.Commands.RestPullIntegration
//{
//    public class UpdateRestPullIntegrationHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public UpdateRestPullIntegrationHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task CanUpdateRestPullIntegration_WhenValidDataProvided()
//        {
//            var model = new RestPullIntegrationHeaderDto
//            {
//                ID = 1008,
//                Name = "ValidRestPullIntegration",
//                Description = "Updated description",
//                APIURL = "https://api.test.com/pull",
//                AuthenticationType = AuthenticationType.NoAuth,
//                ResponseMode = ResponseMode.Upload,
//                ResponseTemplate = "{}",
//                TaskEnabled = false,
//                RequestParameters = new List<RequestParameterDto>()
//            };

//            var command = new UpdateRestPullIntegrationCommand(model);

//            var result = await _mediator.Send(command);

//            Assert.Equal(model.ID, result);
//        }

//        [Fact]
//        public async Task Update_ShouldThrow_WhenIntegrationIsNull()
//        {
//            var command = new UpdateRestPullIntegrationCommand(null!);

//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(command));

//            Assert.Equal("Integration data is required.", ex.Message);
//        }

//        [Fact]
//        public async Task Integration_CanNotUpdated_WhenIntegrationNameIsDuplicate()
//        {
//            var model = new RestPullIntegrationHeaderDto
//            {
//                ID = 1003, // different ID
//                Name = "ValidRestPullIntegration", // name already exists (1002)
//                APIURL = "https://api.test.com/pull",
//                ResponseMode = ResponseMode.Upload,
//                ResponseTemplate = "{}"
//            };

//            var command = new UpdateRestPullIntegrationCommand(model);

//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(command));

//            Assert.Contains("already exists", ex.Message);
//        }

//        [Fact]
//        public async Task Update_ShouldThrow_WhenIntegrationNotFound()
//        {
//            var model = new RestPullIntegrationHeaderDto
//            {
//                ID = 99999, // non-existing ID
//                Name = "NonExistingIntegration",
//                APIURL = "https://api.test.com/pull",
//                ResponseMode = ResponseMode.Upload,
//                ResponseTemplate = "{}"
//            };

//            var command = new UpdateRestPullIntegrationCommand(model);

//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(command));

//            Assert.Contains("not found", ex.Message);
//        }

//        [Fact]
//        public async Task Update_ShouldThrow_WhenApiUrlChanged_AndDetailMappingsExist()
//        {
//            var model = new RestPullIntegrationHeaderDto
//            {
//                ID = 4, // seeded integration WITH detail mappings
//                Name = "IntegrationWithDetails",
//                APIURL = "https://api.changed.com",
//                ResponseMode = ResponseMode.Upload,
//                ResponseTemplate = "{}"
//            };

//            var command = new UpdateRestPullIntegrationCommand(model);

//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(command));

//            Assert.Equal(
//                "Cannot change API URL because field mappings exist.",
//                ex.Message);
//        }

//        [Fact]
//        public async Task Update_ShouldThrow_WhenResponseModeChanged_AndMappingsExist()
//        {
//            var model = new RestPullIntegrationHeaderDto
//            {
//                ID = 1009, // MUST have detail mappings in DB
//                Name = "Validintegration",
//                APIURL = "https://api.test.com/pull",
//                ResponseMode = ResponseMode.ApiCall, 
//                ResponseTemplate = "{}"
//            };

//            var command = new UpdateRestPullIntegrationCommand(model);

//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(command));

//            Assert.Equal(
//                "Cannot change response structure because field mappings exist.",
//                ex.Message);
//        }
//    }
//}