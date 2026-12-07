using Application.Modules.SSOSettings.Commands;
using DTOs.SSOSettings;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.SSOSettings.Queries.SSOSettingsQueries;
using static Application.Modules.SSOSettings.Commands.SSOSettingsCommands;

namespace XunitWeb.ApplicationTests.Queries.SSOSettings
{
    [Collection("SSOSettings")]
    public class GetSSOSettingsByIdHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetSSOSettingsByIdHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }
        private static SSOSettingsDto GetValidDto()
        {
            return new SSOSettingsDto
            {
                CertificateThumbprint = $"thumb-{TestDataGenerator.RandomAlphabet(12)}",
                ApplySingleSignOnForAllUsers = true,
                AllowCustomUrlLogin = false,
                Password = "Password@123"
            };
        }

        #region 1 Record Exists
        [Fact]
        public async Task GetSSOSettingsById_WhenRecordExists_ShouldReturnDto()
        {
            var id = await _mediator.Send(new CreateSSOSettingsCommand(GetValidDto()));

            var result = await _mediator.Send(new GetSSOSettingsByIdQuery(id));

            Assert.NotNull(result);
            Assert.Equal(id, result!.Id);
        }
        #endregion

        #region 2 Record Does Not Exist
        [Fact]
        public async Task GetSSOSettingsById_WhenRecordDoesNotExist_ShouldReturnNull()
        {
            var result = await _mediator.Send(new GetSSOSettingsByIdQuery(999999));

            Assert.Null(result);
        }
        #endregion

       

    }
}
