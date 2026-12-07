using Application.Modules.SSOConfiguration.Commands;
using Application.Modules.SSOConfiguration.Queries;
using DTOs.SSOConfiguration;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.SSOConfiguration
{
    [Collection("SSOConfiguration")]
    public class GetSSOConfigurationHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetSSOConfigurationHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private static SSOConfigurationDto GetValidDto(string? name = null)
        {
            return new SSOConfigurationDto
            {
                Name = name ?? $"SSO-{TestDataGenerator.RandomAlphabet()}",
                IDPUrl = "https://seed-idp.example.com",
                SSOServiceUrl = "https://seed-sp.example.com/sso",
                IsEnable = true,
                IsSignAuthRequest = true,
                IsSignLogoutRequest = false,
                WantAssertionSigned = true,
                WantAssertionEncrypted = false,
                WantLogoutResponseSigned = true,
                CertificateFile = null,
                SSOImageFile = null
            };
        }

        #region 1 Valid Request
        [Fact]
        public async Task GetSSOConfiguration_WhenValidRequestProvided_ShouldReturnPagedResponse()
        {
            var id = await _mediator.Send(new CreateSSOConfigurationCommand(GetValidDto()));

            var result = await _mediator.Send(new GetSSOConfigurationQuery(new Request
            {
                Skip = 0,
                Take = 10
            }));

            Assert.NotNull(result);
            Assert.IsType<Response>(result);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.Count > 0);
        }
        #endregion
    }
}
