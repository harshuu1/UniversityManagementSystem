using Application.Modules.SSOConfiguration.Commands;
using Application.Modules.SSOConfiguration.Queries;
using DTOs.SSOConfiguration;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Queries.SSOConfiguration
{
    [Collection("SSOConfiguration")]
    public class GetSSOConfigurationByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetSSOConfigurationByIdHandlerTests()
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

        #region 1 Record Exists
        [Fact]
        public async Task GetSSOConfigurationById_WhenRecordExists_ShouldReturnDto()
        {
            var id = await _mediator.Send(new CreateSSOConfigurationCommand(GetValidDto()));

            var result = await _mediator.Send(new GetSSOConfigurationByIdQuery(id));

            Assert.NotNull(result);
            Assert.Equal(id, result.Id);
        }
        #endregion

        #region 2 Record Does Not Exist
        [Fact]
        public async Task GetSSOConfigurationById_WhenRecordDoesNotExist_ShouldReturnNull()
        {
            var result = await _mediator.Send(new GetSSOConfigurationByIdQuery(999999));

            Assert.Null(result);
        }
        #endregion

     

    }
}
