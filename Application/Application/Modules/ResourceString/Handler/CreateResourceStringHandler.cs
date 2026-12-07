using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Entities.Models.ResourceString;
using Interfaces;
using MediatR;
using static Application.Modules.ResourceString.Commands.ResourceStringCommands;

namespace Application.Modules.ResourceString.Handler
{
    public class CreateResourceStringHandler(IResourceString repository, IMapper mapper) : IRequestHandler<CreateResourceStringCommand, int>
    {
        private readonly IResourceString _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<int> Handle(CreateResourceStringCommand request, CancellationToken cancellationToken)
        {
            // Check if resource string already exists
            if (await _repository.ExistsByResourceStringAsync(request.Model.Resourcestring!, request.Model.ResourceTypeId, request.Model.ID))
            {
                throw new ValidationException($"Resource String '{request.Model.Resourcestring}' already exists for this Resource Type.");
            }
            var ResourceString = _mapper.Map<ResourceStringModel>(request.Model);
            // Create the resource string and return the new ID
            var newId = await _repository.Create(ResourceString);
            if (newId > 0)
            {
                await _repository.MarkLanguageAsUpdatedAsync(ResourceString.LanguageId);
            }
            return newId;
        }
    }

}
