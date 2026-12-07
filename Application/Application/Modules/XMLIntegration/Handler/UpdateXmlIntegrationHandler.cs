using AutoMapper;
using DTOs.XmlIntegration;
using Entities.Enums;
using Entities.Models.XmlIntegration;
using Interfaces;
using MediatR;
using Services;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.XMLIntegration.Commands.XMLIntegrationCommands;

namespace Application.Modules.XMLIntegration.Handler
{
    public class UpdateXmlIntegrationHandler(IXmlIntegrationRepository repository, IRecurrenceService _recurrenceService, IMapper mapper, IXmlIntegrationValidationService validationService) : IRequestHandler<UpdateXmlIntegrationCommand, int>
    {
        public async Task<int> Handle(UpdateXmlIntegrationCommand request, CancellationToken cancellationToken)
        {
            if (request.XmlIntegrationDto is null)
                throw new ValidationException(nameof(request.XmlIntegrationDto));

            var dto = request.XmlIntegrationDto;
            if (request.XmlIntegrationDto.Id <= 0)
                throw new ArgumentOutOfRangeException("Invalid ID for update operation.");

            var existingRecord = await repository.GetByIdAsync(request.XmlIntegrationDto.Id);
            if (existingRecord == null)
                throw new KeyNotFoundException("XML Integration not found.");

            var duplicateCount = await repository.CheckDuplicateNameAsync(request.XmlIntegrationDto.Name!, request.XmlIntegrationDto.Id);

            if (!string.IsNullOrWhiteSpace(request.XmlIntegrationDto.FileName))
            {
                var ext = Path.GetExtension(request.XmlIntegrationDto.FileName)?.ToLowerInvariant();
                if (string.IsNullOrEmpty(ext) || ext != ".xml")
                    throw new ValidationException("Only .xml files are supported.");
            }

            if (duplicateCount > 0)
            throw new InvalidOperationException($"An XML Integration with the name '{request.XmlIntegrationDto.Name}' already exists.");


            // Network folder
            if (dto.LocationType == ExportFolderLocation.NetworkFolder)
            {
                if (string.IsNullOrWhiteSpace(dto.NetworkFolder))
                    throw new ValidationException("Network folder is required.");

                if (string.IsNullOrWhiteSpace(dto.FileName))
                    throw new ValidationException("File name is required.");
            }

            // SFTP folder
            if (dto.LocationType == ExportFolderLocation.SFTPFolder)
            {
                if (string.IsNullOrWhiteSpace(dto.SftpFolder))
                    throw new ValidationException("Folder name is required.");

                if (string.IsNullOrWhiteSpace(dto.FileName))
                    throw new ValidationException("File name is required.");

                if (string.IsNullOrWhiteSpace(dto.FtpHostName))
                    throw new ValidationException("Host name is required.");

                if (string.IsNullOrWhiteSpace(dto.FtpUserName))
                    throw new ValidationException("User name is required.");

                if (string.IsNullOrWhiteSpace(dto.FtpPasswordOrKeyFile))
                    throw new ValidationException("Password is required.");
            }

            // Start date validation – ONLY when provided (last tab)
            //if (dto.StartDate.HasValue)
            //{
            //    if (dto.StartDate.Value.Date < DateTime.UtcNow.Date)
            //        throw new ValidationException("Start date cannot be null and cannot be in the past.");

            //    dto.RecurrenceRuleForProcess = _recurrenceService.GenerateRecurrenceRuleForProcess(
            //        dto.StartDate,
            //        dto.EndDate,
            //        dto.RecurrenceRule
            //    );
            //}

            if (request.XmlIntegrationDto.StartDate.HasValue)
            {
                request.XmlIntegrationDto.RecurrenceRuleForProcess = _recurrenceService.GenerateRecurrenceRuleForProcess(
                    request.XmlIntegrationDto.StartDate,
                    request.XmlIntegrationDto.EndDate,
                    request.XmlIntegrationDto.RecurrenceRule!
                );
            }

            var xmlIntegration = mapper.Map<XmlIntegration>(request.XmlIntegrationDto);
            await validationService.ValidateSftpAsync(xmlIntegration);
            return await repository.UpdateHeader(xmlIntegration);
        }
    }
}




