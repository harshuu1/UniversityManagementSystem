
using AutoMapper;
using DTOs.XmlIntegration;
using Entities.Models.XmlIntegration;
using Interfaces;
using MediatR;
using Services;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.XMLIntegration.Commands.XMLIntegrationCommands;

namespace Application.Modules.XMLIntegration.Handler
{
    public class AddXmlIntegrationHandler(IXmlIntegrationRepository repository, IMapper mapper, IXmlIntegrationValidationService validationService) : IRequestHandler<AddXmlIntegrationCommand, int>
    {
        public async Task<int> Handle(AddXmlIntegrationCommand request, CancellationToken cancellationToken)
        {

            if (string.IsNullOrWhiteSpace(request.XmlIntegrationDto.Name))
                throw new ValidationException("Name is required.");

            if (request.XmlIntegrationDto is null)
                throw new ValidationException(nameof(request.XmlIntegrationDto));

            var duplicateCount = await repository.CheckDuplicateNameAsync(request.XmlIntegrationDto.Name, 0);

            if (duplicateCount > 0)
                throw new InvalidOperationException($"An XML Integration with the name '{request.XmlIntegrationDto.Name}' already exists.");

            var xmlIntegration = mapper.Map<XmlIntegration>(request.XmlIntegrationDto);
            await validationService.ValidateSftpAsync(xmlIntegration);
            return await repository.SaveHeader(xmlIntegration);
        }
    }
}
