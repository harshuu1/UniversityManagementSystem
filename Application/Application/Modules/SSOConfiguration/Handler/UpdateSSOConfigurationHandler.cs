using Application.Modules.SSOConfiguration.Commands;
using AutoMapper;
using DocumentFormat.OpenXml.EMMA;
using Entities.Models.Document;
using Entities.Models.SSOConfiguration;
using Interfaces;
using MediatR;
using Services;
using System.ComponentModel.DataAnnotations;

namespace Application.Modules.SSOConfiguration.Handler
{
    public class UpdateClientHandler(ISSOConfiguration repository, FileService fileService, IMapper mapper) : IRequestHandler<UpdateSSOConfigurationCommand, bool>
    {
        private readonly ISSOConfiguration _repository = repository;
        private readonly FileService _fileService = fileService;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle(
     UpdateSSOConfigurationCommand request,
     CancellationToken cancellationToken)
        {
            var SSO = _mapper.Map<SSOConfigurationModel>(request.SSOConfiguration);

            // ✅ CASE 1 : New file uploaded
            if (request.SSOConfiguration.CertificateFile != null)
            {
                // delete old file if exists
                if (!string.IsNullOrEmpty(request.SSOConfiguration.CertificateFileName))
                {
                    _fileService.DeleteFile(
                        "Documents",
                        request.SSOConfiguration.CertificateFileName
                    );
                }

                // upload new file
                var uploadResult = await _fileService.UploadFile(
                    request.SSOConfiguration.CertificateFile,
                    "Documents",
                    new[]
                    {
                      ".cert"
                    }
                );

                SSO.CertificateFileName = uploadResult.FileName;
            }
            else
            {
                // CASE 2 : No new file then keep old one
                SSO.CertificateFileName =
                    request.SSOConfiguration.CertificateFileName;
            }

            if (request.SSOConfiguration.SSOImageFile != null)
            {
                // delete old file if exists
                if (!string.IsNullOrEmpty(request.SSOConfiguration.SSOImagePath))
                {
                    _fileService.DeleteFile(
                        "Documents",
                        request.SSOConfiguration.SSOImagePath
                    );
                }

                // upload new file
                var uploadResult = await _fileService.UploadFile(
                    request.SSOConfiguration.SSOImageFile,
                    "Documents",
                    new[]
                    {
                ".jpg",".jpeg",".png"
                    }
                );

                SSO.SSOImagePath = uploadResult.FileName;
            }
            else
            {
                // CASE 2 : No new file then keep old one
                SSO.SSOImagePath =
                    request.SSOConfiguration.SSOImagePath;
            }

            return await _repository.UpdateSSOConfigurationAsync(SSO);
        }


    }
}

