using Application.Modules.FileIntegration.Commands;
using Entities.Models.FileIntegration;
using Interfaces;
using MediatR;
using Services;

namespace Application.Modules.FileIntegration.Handler
{
    public class ValidateFileExistsHandler(IFileColumnReaderService _fileColumnReaderService , IFileIntegration repository) : IRequestHandler<ValidateFileExistsCommand, string>
    {
        private readonly IFileIntegration _repository = repository;
        public async Task<string> Handle(ValidateFileExistsCommand request, CancellationToken cancellationToken)
        {
            var configWithCreds = request.Config;

            var fileRequest = new FileIntegrationHeaderModel.FileColumnsRequest
            {
                FileName = request.Config.FileName,
                NetworkFolder = request.Config.NetworkFolder,
                SFTPFolder = request.Config.SFTPFolder,
                SFTPHostName = request.Config.SFTPHostName,
                SFTPUserName = request.Config.SFTPUserName,
                SFTPPassword = request.Config.SFTPPassword
            };

            // Use the existing FileColumnReaderService
            var (IsSuccess, Result)= await _fileColumnReaderService.GetFileColumnsAsync(fileRequest);

            if (!IsSuccess)
            {
                return $" {Result}";
            }

            return string.Empty;
        }
    }
}