using System.ComponentModel.DataAnnotations;
using Application.Modules.SSOConfiguration.Commands;
using DTOs.SSOConfiguration;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using XunitWeb.TestInfrastructures;

namespace XunitWeb.ApplicationTests.Commands.SSOConfiguration
{
    [Collection("SSOConfiguration")]
    public class UpdateSSOConfigurationHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;
        private static readonly byte[] DefaultFileBytes = new byte[] { 1, 2, 3, 4 };

        public UpdateSSOConfigurationHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }

        private static string NewFileName(string extensionWithoutDot) =>
            $"{TestDataGenerator.RandomAlphabet(12)}.{extensionWithoutDot}";

        private string DocumentPath(string fileName) =>
            Path.Combine(BasePath, "Documents", fileName);

        private void AssertDocumentExists(string fileName) =>
            Assert.True(File.Exists(DocumentPath(fileName)));

        private void AssertDocumentMissing(string fileName) =>
            Assert.False(File.Exists(DocumentPath(fileName)));

        private Task<int> CreateSsoConfigurationAsync(IFormFile? certificateFile = null, IFormFile? imageFile = null)
        {
            return _mediator.Send(new CreateSSOConfigurationCommand(new SSOConfigurationDto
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
                CertificateFile = certificateFile,
                SSOImageFile = imageFile
            }));
        }
        private static SSOConfigurationDto GetValidDto(int id)
        {
            return new SSOConfigurationDto
            {
                Id = id,
                Name = $"SSO-{TestDataGenerator.RandomAlphabet()}",
                IDPUrl = "https://idp.example.com",
                SSOServiceUrl = "https://sp.example.com/sso",
                IsEnable = true,
                IsSignAuthRequest = true,
                IsSignLogoutRequest = false,
                WantAssertionSigned = true,
                WantAssertionEncrypted = false,
                WantLogoutResponseSigned = true
            };
        }

        private static IFormFile CreateFakeFile(string fileName, byte[] content)
        {
            var stream = new MemoryStream(content);
            return new FormFile(stream, 0, content.Length, "file", fileName);
        }

        #region 1 With New Files
        [Fact]
        public async Task UpdateSSOConfiguration_WithNewFiles_ShouldReplaceExistingFiles()
        {
            var oldCertificateName = NewFileName("cert");
            var oldImageName = NewFileName("png");
            var id = await CreateSsoConfigurationAsync(
                CreateFakeFile(oldCertificateName, DefaultFileBytes),
                CreateFakeFile(oldImageName, DefaultFileBytes));

            var newCertificateName = NewFileName("cert");
            var newImageName = NewFileName("jpg");
            var dto = GetValidDto(id);
            dto.CertificateFileName = oldCertificateName;
            dto.SSOImagePath = oldImageName;
            dto.CertificateFile = CreateFakeFile(newCertificateName, DefaultFileBytes);
            dto.SSOImageFile = CreateFakeFile(newImageName, DefaultFileBytes);

            Assert.True(await _mediator.Send(new UpdateSSOConfigurationCommand(dto)));
            AssertDocumentMissing(oldCertificateName);
            AssertDocumentMissing(oldImageName);
            AssertDocumentExists(newCertificateName);
            AssertDocumentExists(newImageName);
        }
        #endregion

        #region 2 Without New Files
        [Fact]
        public async Task UpdateSSOConfiguration_WithoutNewFiles_ShouldKeepExistingFiles()
        {
            var certificateName = NewFileName("cert");
            var imageName = NewFileName("png");
            var id = await CreateSsoConfigurationAsync(
                CreateFakeFile(certificateName, DefaultFileBytes),
                CreateFakeFile(imageName, DefaultFileBytes));

            var dto = GetValidDto(id);
            dto.CertificateFileName = certificateName;
            dto.SSOImagePath = imageName;

            Assert.True(await _mediator.Send(new UpdateSSOConfigurationCommand(dto)));
            AssertDocumentExists(certificateName);
            AssertDocumentExists(imageName);
        }
        #endregion

        #region 3 Name Is Null
        [Fact]
        public async Task UpdateSSOConfiguration_NameIsNull_ThrowValidation()
        {
            var dto = GetValidDto(1);
            dto.Name = null!;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new UpdateSSOConfigurationCommand(dto));
            });
        }
        #endregion

        #region 4 Name Is Empty
        [Fact]
        public async Task UpdateSSOConfiguration_NameIsEmpty_ThrowValidation()
        {
            var dto = GetValidDto(1);
            dto.Name = string.Empty;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new UpdateSSOConfigurationCommand(dto));
            });
        }
        #endregion

        #region 5 Record Does Not Exist
        [Fact]
        public async Task UpdateSSOConfiguration_WhenRecordDoesNotExist_ShouldReturnFalse()
        {
            var dto = GetValidDto(999999);

            var result = await _mediator.Send(new UpdateSSOConfigurationCommand(dto));

            Assert.False(result);
        }
        #endregion

        #region 6 Empty Certificate File
        [Fact]
        public async Task UpdateSSOConfiguration_EmptyCertificateFile_ThrowValidation()
        {
            var id = await CreateSsoConfigurationAsync();

            var dto = GetValidDto(id);
            dto.CertificateFileName = $"{TestDataGenerator.RandomAlphabet(12)}.cert";
            dto.CertificateFile = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.cert", Array.Empty<byte>());

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateSSOConfigurationCommand(dto)));
        }
        #endregion

        #region 7 Empty Image File
        [Fact]
        public async Task UpdateSSOConfiguration_EmptyImageFile_ThrowValidation()
        {
            var id = await CreateSsoConfigurationAsync();

            var dto = GetValidDto(id);
            dto.SSOImagePath = $"{TestDataGenerator.RandomAlphabet(12)}.png";
            dto.SSOImageFile = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.png", Array.Empty<byte>());

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateSSOConfigurationCommand(dto)));
        }
        #endregion

        #region 8 Invalid Certificate Extension
        [Fact]
        public async Task UpdateSSOConfiguration_InvalidCertificateExtension_ThrowValidation()
        {
            var id = await CreateSsoConfigurationAsync();

            var dto = GetValidDto(id);
            dto.CertificateFileName = $"{TestDataGenerator.RandomAlphabet(12)}.cert";
            dto.CertificateFile = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.txt", new byte[] { 1, 2, 3 });

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateSSOConfigurationCommand(dto)));
        }
        #endregion

        #region 9 Invalid Image Extension
        [Fact]
        public async Task UpdateSSOConfiguration_InvalidImageExtension_ThrowValidation()
        {
            var id = await CreateSsoConfigurationAsync();

            var dto = GetValidDto(id);
            dto.SSOImagePath = $"{TestDataGenerator.RandomAlphabet(12)}.png";
            dto.SSOImageFile = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.gif", new byte[] { 1, 2, 3 });

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new UpdateSSOConfigurationCommand(dto)));
        }
        #endregion
    }
}
