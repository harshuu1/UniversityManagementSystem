
using AutoMapper;
using Entities.Models.SSOSettings;
using Interfaces;
using MediatR;
using Services;
using System.Runtime.Intrinsics.X86;
using static Application.Modules.SSOSettings.Commands.SSOSettingsCommands;


namespace Application.Modules.SSOSettings.Handler
{
    public class UpdateSSOSettingsHandler(
     ISSOSettings repository, FileService fileService, IMapper mapper): IRequestHandler<UpdateSSOSettingsCommand, bool>
    {
        private readonly ISSOSettings _repository = repository;
        private readonly FileService _fileService = fileService;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle(
        UpdateSSOSettingsCommand request,
            CancellationToken cancellationToken)
        {
            var ssoSettings = _mapper.Map<SSOSettingsModel>(request.Dto);

            if (request.Dto.CertificateFile != null)
            {
                // delete old file if exists
                if (!string.IsNullOrEmpty(request.Dto.CertificateStoreLocation))
                {
                    _fileService.DeleteFile(
                        "Documents",
                        request.Dto.CertificateStoreLocation
                    );
                }

                // upload new file
                var uploadResult = await _fileService.UploadFile(
                    request.Dto.CertificateFile,
                    "Documents",
                    new[]
                    {
                      ".pfx"
                    }
                );

                ssoSettings.CertificateStoreLocation = uploadResult.FileName;
            }
            else
            {
                //  CASE 2 : No new file → keep old one
                ssoSettings.CertificateStoreLocation =
                    request.Dto.CertificateStoreLocation;
            }

            return await _repository.UpdateSSOSettings(ssoSettings);
        }
    }

}
