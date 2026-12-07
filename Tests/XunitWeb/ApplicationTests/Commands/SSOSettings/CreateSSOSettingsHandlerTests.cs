using System.ComponentModel.DataAnnotations;
using DTOs.SSOSettings;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;
using static Application.Modules.SSOSettings.Commands.SSOSettingsCommands;

namespace XunitWeb.ApplicationTests.Commands.SSOSettings
{
    [Collection("SSOSettings")]
    public class CreateSSOSettingsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreateSSOSettingsHandlerTests()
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

        private static IFormFile CreateFakeFile(string fileName, byte[] content)
        {
            var stream = new MemoryStream(content);
            return new FormFile(stream, 0, content.Length, "file", fileName);
        }

        #region 1 Valid Model Without File
        [Fact]
        public async Task CreateSSOSettings_WithoutFile_ShouldCreateRecord()
        {
            var dto = GetValidDto();

            var id = await _mediator.Send(new CreateSSOSettingsCommand(dto));

            Assert.True(id > 0);
        }
        #endregion

        #region 2 Valid Model With File
        [Fact]
        public async Task CreateSSOSettings_WithFile_ShouldCreateRecordAndUploadFile()
        {
            var fileName = $"{TestDataGenerator.RandomAlphabet(12)}.pfx";
            var dto = GetValidDto();
            dto.CertificateFile = CreateFakeFile(fileName, new byte[] { 1, 2, 3, 4 });

            var id = await _mediator.Send(new CreateSSOSettingsCommand(dto));

            Assert.True(id > 0);
            Assert.True(File.Exists(Path.Combine(BasePath, "Documents", fileName)));
        }
        #endregion

        #region 3 Empty Certificate File
        [Fact]
        public async Task CreateSSOSettings_EmptyCertificateFile_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.CertificateFile = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.pfx", Array.Empty<byte>());

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateSSOSettingsCommand(dto)));
        }
        #endregion

        #region 4 Invalid Certificate Extension
        [Fact]
        public async Task CreateSSOSettings_InvalidCertificateExtension_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.CertificateFile = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.txt", new byte[] { 1, 2, 3 });

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateSSOSettingsCommand(dto)));
        }
        #endregion

    }
}
