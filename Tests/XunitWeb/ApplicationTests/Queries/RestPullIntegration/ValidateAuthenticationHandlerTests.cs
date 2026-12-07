//using Entities.Enums;
//using Entities.Models.RestPullIntegration;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.DependencyInjection;
//using XunitWeb.TestInfrastructures;
//using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

//namespace XunitWeb.ApplicationTests.Queries.RestPullIntegration
//{
//    public class ValidateAuthenticationHandlerTests : BaseTest
//    {
//        private readonly IMediator _mediator;

//        public ValidateAuthenticationHandlerTests()
//        {
//            _mediator = Services.GetRequiredService<IMediator>();
//        }

//        [Fact]
//        public async Task ReturnOk_WhenValidRequest()
//        {
//            var requestModel = new RestPullIntegrationHeaderModel
//            {
//                Name = "TestIntegration",
//                APIURL = "https://dummyjson.com/users",  // Valid API URL
//                AuthenticationType = AuthenticationType.NoAuth,
//                ApiUrlverb = "GET"
//            };

//            var query = new ValidateAuthenticationQuery(requestModel);

//            var result = await _mediator.Send(query);

//            var okResult = Assert.IsType<OkObjectResult>(result);
//            var response = Assert.IsType<AuthenticationValidationResponse>(okResult.Value);
//            Assert.True(response.IsValid);
//        }

//        [Fact]
//        public async Task ThrowException_WhenApiUrlMissing()
//        {
//            var requestModel = new RestPullIntegrationHeaderModel
//            {
//                Name = "TestIntegration",
//                APIURL = null
//            };

//            var query = new ValidateAuthenticationQuery(requestModel);

//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(query));

//            Assert.Equal("API URL is required.", ex.Message);
//        }

//        [Fact]
//        public async Task ThrowException_WhenApiUrlInvalid()
//        {
//            var requestModel = new RestPullIntegrationHeaderModel
//            {
//                Name = "TestIntegration",
//                APIURL = "invalid_url"
//            };

//            var query = new ValidateAuthenticationQuery(requestModel);

//            var ex = await Assert.ThrowsAsync<ApplicationException>(() =>
//                _mediator.Send(query));

//            Assert.Equal("Invalid API URL format.", ex.Message);
//        }

//        [Fact]
//        public async Task ReturnFailure_WhenApiKeyInvalid()
//        {
//            var requestModel = new RestPullIntegrationHeaderModel
//            {
//                Name = "TestIntegration",
//                APIURL = "https://example.com",
//                AuthenticationType = AuthenticationType.ApiKey
//            };

//            var query = new ValidateAuthenticationQuery(requestModel);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            var okResult = Assert.IsType<OkObjectResult>(result);
//            var response = Assert.IsType<AuthenticationValidationResponse>(okResult.Value);
//            Assert.False(response.IsValid);
//            Assert.Contains("API Key Name and Value are required", response.Message);
//        }

//        [Fact]
//        public async Task ReturnFailure_WhenOAuthFails()
//        {
//            // Arrange
//            var requestModel = new RestPullIntegrationHeaderModel
//            {
//                Name = "TestIntegration",
//                APIURL = "https://example.com",
//                AuthenticationType = AuthenticationType.OAuth,
//                AccessTokenURL = "https://oauthserver.com/token",
//                ClientID = "invalid_client_id",
//                ClientSecret = "invalid_client_secret",
//                GrantType = "client_credentials"
//            };

//            var query = new ValidateAuthenticationQuery(requestModel);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            var okResult = Assert.IsType<OkObjectResult>(result);
//            var response = Assert.IsType<AuthenticationValidationResponse>(okResult.Value);
//            Assert.False(response.IsValid);
//            Assert.Contains("OAuth token request failed", response.Message);
//        }

//        [Fact]
//        public async Task ReturnFailure_WhenUsernamePasswordFails()
//        {
//            // Arrange
//            var requestModel = new RestPullIntegrationHeaderModel
//            {
//                Name = "TestIntegration",
//                APIURL = "https://example.com",
//                AuthenticationType = AuthenticationType.UserNamePassword,
//                LoginAPIURL = "https://example.com/login",
//                KeyNameOfUserName = "username",
//                KeyValueOfUserName = "invalid_user",
//                KeyNameOfPassword = "password",
//                KeyValueOfPassword = "invalid_password",
//                TokenKeyNameAfterLogin = "access_token"
//            };

//            var query = new ValidateAuthenticationQuery(requestModel);

//            // Act
//            var result = await _mediator.Send(query);

//            // Assert
//            var okResult = Assert.IsType<OkObjectResult>(result);
//            var response = Assert.IsType<AuthenticationValidationResponse>(okResult.Value);
//            Assert.False(response.IsValid);
//            Assert.Contains("Login failed", response.Message);
//        }
//    }
//}