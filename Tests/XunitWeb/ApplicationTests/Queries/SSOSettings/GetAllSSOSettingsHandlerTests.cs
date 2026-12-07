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
    public class GetAllSSOSettingsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetAllSSOSettingsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }
        private static SSOSettingsDto GetValidDto()
        {
            return new SSOSettingsDto
            {
                CertificateThumbprint = $"thumb-{TestDataGenerator.RandomAlphabet()}",
                ApplySingleSignOnForAllUsers = true,
                AllowCustomUrlLogin = false,
                Password = "Password@123"
            };
        }

        #region 1 Records Exist
        [Fact]
        public async Task GetAllSSOSettings_WhenRecordsExist_ShouldReturnList()
        {
            var id = await _mediator.Send(new CreateSSOSettingsCommand(GetValidDto()));

            var result = await _mediator.Send(new GetAllSSOSettingsQuery());

            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.Contains(result, x => x.Id == id);
        }
        #endregion

    }
}
