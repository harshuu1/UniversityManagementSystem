//using DTOs.RestPullIntegration;
//using Entities.Enums;
//using MediatR;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Commands.RestPullIntegrationCommands;


//namespace XunitWeb.ApplicationTests.Commands.RestPullIntegration
//{
//    public class SaveRestPullRequestParameterHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public SaveRestPullRequestParameterHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task RequestParameter_CanBeCreated()
//        {
//            var model = new RequestParameterDto
//            {
//                HeaderID = 4,
//                ParameterType = "Query",
//                ParameterName = "requestPayload",
//                ParameterValue = "{ \"userId\": 123, \"action\": \"push\" }",
//                RequestParameterType = "https://api.test.com/push",
//                Description = "x-api-key",
//                GraphQLQuery = "mutation PushData($input: PushInput!) { pushData(input: $input) { success message } }",
//                GraphQLVariables = "{ \"input\": { \"userId\": 123, \"action\": \"push\" } }",
//                RawBodyType = RawBodyType.Json
//            };

//            var command = new SaveRestPullRequestParameterCommand(model);

//            // Act
//            var result = await _mediator.Send(command);

//            // Assert
//            Assert.True(result > 0);
//        }

//        [Fact]
//        public async Task RequestParameter_CanBeUpdated_WhenIDExist()
//        {           
//            var model = new RequestParameterDto
//            {
//                ID = 10,
//                HeaderID = 4,
//                ParameterType = "Query",
//                ParameterName = "requestPayload",
//                ParameterValue = "{ \"userId\": 123, \"action\": \"pull\" }",
//                RequestParameterType = "https://api.test.com/push",
//                Description = "x-api-key",
//                GraphQLQuery = "mutation PullData($input: PushInput!) { pushData(input: $input) { success message } }",
//                GraphQLVariables = "{ \"input\": { \"userId\": 123, \"action\": \"pull\" } }",
//                RawBodyType = RawBodyType.Json
//            };

//            var command = new SaveRestPullRequestParameterCommand(model);

//            // Act
//            var result = await _mediator.Send(command);

//            // Assert
//            Assert.True(result > 0);
//        }
//    }
//}