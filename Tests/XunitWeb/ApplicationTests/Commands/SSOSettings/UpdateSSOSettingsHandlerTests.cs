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
    public class UpdateSSOSettingsHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public UpdateSSOSettingsHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }
        private static SSOSettingsDto GetValidDto(int id)
        {
            return new SSOSettingsDto
            {
                Id = id,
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

        private Task<int> CreateSsoSettingsAsync(IFormFile? certificateFile = null)
        {
            return _mediator.Send(new CreateSSOSettingsCommand(new SSOSettingsDto
            {
                CertificateStoreLocation = null,
                CertificateThumbprint = $"thumb-{TestDataGenerator.RandomAlphabet(12)}",
                ApplySingleSignOnForAllUsers = true,
                AllowCustomUrlLogin = false,
                Password = "Password@123",
                CertificateFile = certificateFile
            }));
        }

        #region 1 With New File
        [Fact]
        public async Task UpdateSSOSettings_WithNewFile_ShouldReplaceExistingFile()
        {
            var oldFileName = $"{TestDataGenerator.RandomAlphabet(12)}.pfx";
            var newFileName = $"{TestDataGenerator.RandomAlphabet(12)}.pfx";
            var id = await CreateSsoSettingsAsync(CreateFakeFile(oldFileName, new byte[] { 1, 2, 3, 4 }));

            var dto = GetValidDto(id);
            dto.CertificateStoreLocation = oldFileName;
            dto.CertificateFile = CreateFakeFile(newFileName, new byte[] { 1, 2, 3, 4 });

            var result = await _mediator.Send(new UpdateSSOSettingsCommand(dto));

            Assert.True(result);
            Assert.False(File.Exists(Path.Combine(BasePath, "Documents", oldFileName)));
            Assert.True(File.Exists(Path.Combine(BasePath, "Documents", newFileName)));
        }
        #endregion

        #region 2 Without New File
        [Fact]
        public async Task UpdateSSOSettings_WithoutNewFile_ShouldKeepExistingFile()
        {
            var existingFileName = $"{TestDataGenerator.RandomAlphabet(12)}.pfx";
            var id = await CreateSsoSettingsAsync(CreateFakeFile(existingFileName, new byte[] { 1, 2, 3, 4 }));

            var dto = GetValidDto(id);
            dto.CertificateStoreLocation = existingFileName;

            var result = await _mediator.Send(new UpdateSSOSettingsCommand(dto));

            Assert.True(result);
            Assert.True(File.Exists(Path.Combine(BasePath, "Documents", existingFileName)));
        }
        #endregion

        #region 3 Record Does Not Exist
        [Fact]
        public async Task UpdateSSOSettings_WhenRecordDoesNotExist_ShouldReturnFalse()
        {
            var dto = GetValidDto(999999);

            var result = await _mediator.Send(new UpdateSSOSettingsCommand(dto));

            Assert.False(result);
        }
        #endregion

        #region 4 Empty Certificate File
        [Fact]
        public async Task UpdateSSOSettings_EmptyCertificateFile_ThrowValidation()
        {
            var id = await CreateSsoSettingsAsync();

            var dto = GetValidDto(id);
            dto.CertificateStoreLocation = $"{TestDataGenerator.RandomAlphabet(12)}.pfx";
            dto.CertificateFile = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.pfx", Array.Empty<byte>());

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateSSOSettingsCommand(dto)));
        }
        #endregion

        #region 5 Invalid Certificate Extension
        [Fact]
        public async Task UpdateSSOSettings_InvalidCertificateExtension_ThrowValidation()
        {
            var id = await CreateSsoSettingsAsync();

            var dto = GetValidDto(id);
            dto.CertificateStoreLocation = $"{TestDataGenerator.RandomAlphabet(12)}.pfx";
            dto.CertificateFile = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.txt", new byte[] { 1, 2, 3 });

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateSSOSettingsCommand(dto)));
        }
        #endregion



    }
}
