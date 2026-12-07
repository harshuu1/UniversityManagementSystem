using Application.Modules.SSOConfiguration.Commands;
using Application.Modules.SSOConfiguration.Queries;
using DTOs.SSOConfiguration;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.SSOConfiguration
{
    [Collection("SSOConfiguration")]
    public class GetAllSSOConfigurationHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllSSOConfigurationHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private static SSOConfigurationDto GetValidDto()
        {
            return new SSOConfigurationDto
            {
                Name = $"SSO-{TestDataGenerator.RandomAlphabet()}",
                IDPUrl = "https://seed-idp.example.com",
                SSOServiceUrl = "https://seed-sp.example.com/sso",
                IsEnable = true,
                IsSignAuthRequest = true,
                IsSignLogoutRequest = false,
                WantAssertionSigned = true,
                WantAssertionEncrypted = false,
                WantLogoutResponseSigned = true
            };
        }

        #region 1 Records Exist
        [Fact]
        public async Task GetAllSSOConfiguration_WhenRecordsExist_ShouldReturnList()
        {
            var id = await _mediator.Send(new CreateSSOConfigurationCommand(GetValidDto()));

            var result = await _mediator.Send(new GetAllSSOConfigurationQuery());

            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }
        #endregion

      

    }
}
