using Application.Modules.SSOConfiguration.Commands;
using DTOs.SSOConfiguration;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.SSOConfiguration
{
    [Collection("SSOConfiguration")]
    public class DeleteSSOConfigurationHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public DeleteSSOConfigurationHandlerTests()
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
                WantLogoutResponseSigned = true,
                CertificateFile = null,
                SSOImageFile = null
            };
        }

        #region 1 Valid Id
        [Fact]
        public async Task DeleteSSOConfiguration_WhenValidIdProvided_ShouldReturnTrue()
        {
            var id = await _mediator.Send(new CreateSSOConfigurationCommand(GetValidDto()));

            var result = await _mediator.Send(new DeleteSSOConfigurationCommand(id));

            Assert.True(result);


            var deletedAgain = await _mediator.Send(new DeleteSSOConfigurationCommand(id));
            Assert.False(deletedAgain);
        }
        #endregion

        #region 2 Record Does Not Exist
        [Fact]
        public async Task DeleteSSOConfiguration_WhenRecordDoesNotExist_ShouldReturnFalse()
        {
            var result = await _mediator.Send(new DeleteSSOConfigurationCommand(999999));

            Assert.False(result);
        }
        #endregion

  
    }
}
