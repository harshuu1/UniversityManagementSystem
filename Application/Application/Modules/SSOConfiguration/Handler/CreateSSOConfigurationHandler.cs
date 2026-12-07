using Application.Modules.SSOConfiguration.Commands;
using AutoMapper;
using DocumentFormat.OpenXml.Vml;
using Entities.Models.Document;

using Entities.Models.SSOConfiguration;
using Interfaces;
using MediatR;
using Services;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.Link.Commands.LinkCommands;


namespace Application.Modules.SSOConfiguration.Handler
{
    public class CreateSSOConfigurationHandler(ISSOConfiguration repository, FileService fileService, IMapper mapper) : IRequestHandler<CreateSSOConfigurationCommand, int>
    {
        private readonly ISSOConfiguration _repository = repository;
        private readonly IMapper _mapper = mapper;
        private readonly FileService _fileService = fileService;

        public async Task<int> Handle(
    CreateSSOConfigurationCommand request,
    CancellationToken cancellationToken)
        {
            string? fileName = null;
            string? imagename = null;

            // ✅ Upload only if file exists
            if (request.SSOConfiguration.CertificateFile != null)
            {
                var uploadResult = await _fileService.UploadFile(
                    request.SSOConfiguration.CertificateFile,
                    "Documents",
                    new[]
                    {
                       ".cert"
                    }
                );

                fileName = uploadResult.FileName;
            }

            if (request.SSOConfiguration.SSOImageFile != null)
            {
                var uploadResult = await _fileService.UploadFile(
                    request.SSOConfiguration.SSOImageFile,
                    "Documents",
                    new[]
                    {
                      ".jpg",".jpeg",".png"
                    }
                );

                imagename = uploadResult.FileName;
            }

            var SSO = _mapper.Map<SSOConfigurationModel>(request.SSOConfiguration);

            // ✅ assign saved filename
            SSO.CertificateFileName = fileName;
            SSO.SSOImagePath = imagename;

            return await _repository.CreateSSOConfigurationAsync(SSO);
        }



    }

}

