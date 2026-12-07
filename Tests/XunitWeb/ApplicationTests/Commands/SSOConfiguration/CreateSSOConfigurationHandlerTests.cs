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
    public class CreateSSOConfigurationHandlerTests : BaseTest
    {
        private readonly IMediator _mediator;

        public CreateSSOConfigurationHandlerTests()
        {
            _mediator = Services.GetRequiredService<IMediator>();
        }
        private static SSOConfigurationDto GetValidDto()
        {
            return new SSOConfigurationDto
            {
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

        #region 1 Valid Model With Files
        [Fact]
        public async Task CreateSSOConfiguration_WithFiles_ShouldCreateRecordAndUploadFiles()
        {
            var certificateName = $"{TestDataGenerator.RandomAlphabet(12)}.cert";
            var imageName = $"{TestDataGenerator.RandomAlphabet(12)}.png";
            var dto = GetValidDto();
            dto.CertificateFile = CreateFakeFile(certificateName, new byte[] { 1, 2, 3, 4 });
            dto.SSOImageFile = CreateFakeFile(imageName, new byte[] { 4, 5, 6, 7 });

            var id = await _mediator.Send(new CreateSSOConfigurationCommand(dto));

            Assert.True(id > 0);
            Assert.True(File.Exists(Path.Combine(BasePath, "Documents", certificateName)));
            Assert.True(File.Exists(Path.Combine(BasePath, "Documents", imageName)));
        }
        #endregion

        //#region 2 Valid Model Without Files
        //[Fact]
        //public async Task CreateSSOConfiguration_WithoutFiles_ShouldCreateRecord()
        //{
        //    var dto = GetValidDto();
        //    dto.CertificateFile = null;
        //    dto.SSOImageFile = null;

        //    var id = await _mediator.Send(new CreateSSOConfigurationCommand(dto));

        //    Assert.True(id > 0);
        //}
        //#endregion

        #region 2 Name Is Null
        [Fact]
        public async Task CreateSSOConfiguration_NameIsNull_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.Name = null!;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new CreateSSOConfigurationCommand(dto));
            });
        }
        #endregion

        #region 3 Name Is Empty
        [Fact]
        public async Task CreateSSOConfiguration_NameIsEmpty_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.Name = string.Empty;

            await Assert.ThrowsAsync<ValidationException>(async () =>
            {
                ValidateDto(dto);
                await _mediator.Send(new CreateSSOConfigurationCommand(dto));
            });
        }
        #endregion

        #region 4 Empty Certificate File
        [Fact]
        public async Task CreateSSOConfiguration_EmptyCertificateFile_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.CertificateFile = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.cert", Array.Empty<byte>());

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateSSOConfigurationCommand(dto)));
        }
        #endregion

        #region 5 Empty Image File
        [Fact]
        public async Task CreateSSOConfiguration_EmptyImageFile_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.SSOImageFile = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.png", Array.Empty<byte>());

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateSSOConfigurationCommand(dto)));
        }
        #endregion

        #region 6 Invalid Certificate Extension
        [Fact]
        public async Task CreateSSOConfiguration_InvalidCertificateExtension_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.CertificateFile = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.txt", new byte[] { 1, 2, 3 });

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateSSOConfigurationCommand(dto)));
        }
        #endregion

        #region 7 Invalid Image Extension
        [Fact]
        public async Task CreateSSOConfiguration_InvalidImageExtension_ThrowValidation()
        {
            var dto = GetValidDto();
            dto.SSOImageFile = CreateFakeFile($"{TestDataGenerator.RandomAlphabet(12)}.gif", new byte[] { 1, 2, 3 });

            await Assert.ThrowsAsync<ValidationException>(() =>
                _mediator.Send(new CreateSSOConfigurationCommand(dto)));
        }
        #endregion  

        #region 8 Certificate Only
        [Fact]
        public async Task CreateSSOConfiguration_WithCertificateOnly_ShouldCreateRecordAndUploadCertificate()
        {
            var certificateName = $"{TestDataGenerator.RandomAlphabet(12)}.cert";
            var dto = GetValidDto();
            dto.CertificateFile = CreateFakeFile(certificateName, new byte[] { 1, 2, 3, 4 });
            dto.SSOImageFile = null;

            var id = await _mediator.Send(new CreateSSOConfigurationCommand(dto));

            Assert.True(id > 0);
            Assert.True(File.Exists(Path.Combine(BasePath, "Documents", certificateName)));
        }
        #endregion   

    }
}
