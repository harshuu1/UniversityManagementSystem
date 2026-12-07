using AutoMapper;
using Entities.Models.SSOSettings;
using Interfaces;
using MediatR;
using Services;
using System.Runtime.Intrinsics.X86;
using static Application.Modules.SSOSettings.Commands.SSOSettingsCommands;

namespace Application.Modules.SSOSettings.Handler
{


    public class CreateSSOSettingsHandler(ISSOSettings repository, FileService fileService, IMapper mapper) : IRequestHandler<CreateSSOSettingsCommand, int>
    {
        private readonly ISSOSettings _repository = repository;
        private readonly IMapper _mapper = mapper;
        private readonly FileService _fileService = fileService;

        public async Task<int> Handle(
            CreateSSOSettingsCommand request,
            CancellationToken cancellationToken1)
        {
            string? fileName = null;

            // Upload only if file exists
            if (request.Dto.CertificateFile != null)
            {
                var uploadResult = await _fileService.UploadFile(
                    request.Dto.CertificateFile,
                    "Documents",
                    new[]
                    {
                     ".pfx"
                    }
                );

                fileName = uploadResult.FileName;
            }
            var SSO = _mapper.Map<SSOSettingsModel>(request.Dto);

            SSO.CertificateStoreLocation = fileName;

            return await _repository.CreateSSOSettings(SSO);
        }
    }

}
