//using DTOs.RestPushIntegration;
//using Entities.Enums;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPushIntegration.Commands.RestPushIntegrationCommand;

//namespace XunitWeb.ApplicationTests.Commands.RestPushIntegration
//{

//    public class CreateRequestParameterHandlerTests : BaseTest
//    {
//        [Fact]
//        public async Task RequestParameter_CanBeCreated()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var model = new RequestParameterDTO
//            {
//                HeaderID = 1002,
//                ParameterType = "Query",
//                ParameterName = "requestPayload",
//                ParameterValue = "{ \"userId\": 123, \"action\": \"push\" }",
//                RequestParameterType = "https://api.test.com/push",
//                Description = "x-api-key",
//                GraphQLQuery = "mutation PushData($input: PushInput!) { pushData(input: $input) { success message } }",
//                GraphQLVariables = "{ \"input\": { \"userId\": 123, \"action\": \"push\" } }",
//                RawBodyType = RawBodyType.Json
//            };

//            var command = new SaveRequestParameterCommand(model);

//            // Act
//            var result = await mediator.Send(command);

//            // Assert
//            Assert.True(result > 0);
//        }
//        [Fact]
//        public async Task RequestParameter_CanBeUpdated_WhenIDExist()
//        {
//            var mediator = Services.GetRequiredService<IMediator>();

//            var model = new RequestParameterDTO
//            {
//                ID = 1,
//                HeaderID = 1002,
//                ParameterType = "Query",
//                ParameterName = "requestPayload",
//                ParameterValue = "{ \"userId\": 123, \"action\": \"push\" }",
//                RequestParameterType = "https://api.test.com/push",
//                Description = "x-api-key",
//                GraphQLQuery = "mutation PushData($input: PushInput!) { pushData(input: $input) { success message } }",
//                GraphQLVariables = "{ \"input\": { \"userId\": 123, \"action\": \"push\" } }",
//                RawBodyType = RawBodyType.Json
//            };

//            var command = new SaveRequestParameterCommand(model);

//            // Act
//            var result = await mediator.Send(command);

//            // Assert
//            Assert.True(result > 0);
//        }
//    }
//}