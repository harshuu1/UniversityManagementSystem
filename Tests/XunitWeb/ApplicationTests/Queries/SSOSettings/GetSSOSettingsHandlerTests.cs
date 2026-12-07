using DTOs.SSOSettings;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.SSOSettings.Commands.SSOSettingsCommands;
using static Application.Modules.SSOSettings.Queries.SSOSettingsQueries;

namespace XunitWeb.ApplicationTests.Queries.SSOSettings
{
    [Collection("SSOSettings")]
    public class GetSSOSettingsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public GetSSOSettingsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private SSOSettingsDto GetValidDto(string? thumbprint = null)
        {
            return new SSOSettingsDto
            {
                CertificateStoreLocation = null,
                CertificateThumbprint = thumbprint ?? $"thumb-{TestDataGenerator.RandomAlphabet(12)}",
                ApplySingleSignOnForAllUsers = true,
                AllowCustomUrlLogin = false,
                Password = "Password@123"
            };
        }

        #region 1 Valid Request
        [Fact]
        public async Task GetSSOSettings_WhenValidRequestProvided_ShouldReturnPagedResponse()
        {
            var dto = GetValidDto();
            var id = await _mediator.Send(new CreateSSOSettingsCommand(dto));

            var result = await _mediator.Send(new GetSSOSettingsQuery(new Request
            {
                Skip = 0,
                Take = 10,
                Sort = new List<Sort>
                {
                    new Sort { Field = "Id", Dir = "desc" }
                }
            }));

            Assert.NotNull(result);
            Assert.IsType<Response>(result);
            Assert.NotNull(result.Data);
            Assert.Contains(result.Data.Cast<SSOSettingsDto>(), x => x.Id == id && x.CertificateThumbprint == dto.CertificateThumbprint);
        }
        #endregion
    }
}
