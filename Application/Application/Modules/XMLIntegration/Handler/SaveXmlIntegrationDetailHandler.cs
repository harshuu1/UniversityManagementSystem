using AutoMapper;
using Entities.Models.XmlIntegration;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.XMLIntegration.Commands.XMLIntegrationCommands;

namespace Application.Modules.XMLIntegration.Handler
{
    public class SaveXmlIntegrationDetailHandler(IXmlIntegrationRepository repository, IMapper mapper) : IRequestHandler<CreateXmlIntegrationDetailCommand, int>
    {
        public async Task<int> Handle(CreateXmlIntegrationDetailCommand request, CancellationToken cancellationToken)
        {
            if (request.XmlIntegrationDetailDto is null)
                throw new ValidationException($"{nameof(request.XmlIntegrationDetailDto)} cannot be null.");

            //if (request.XmlIntegrationDetailDto.EntityId <= 0)
            //{
            //    throw new ValidationException("Entity is required.");
            //}

            var entity = mapper.Map<XmlIntegrationDetail>(request.XmlIntegrationDetailDto);
            return await repository.SaveDetail(entity);
        }
    }
}
