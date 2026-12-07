using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Entities.Models.ResourceString;
using Interfaces;
using MediatR;
using static Application.Modules.ResourceString.Commands.ResourceStringCommands;

namespace Application.Modules.ResourceString.Handler
{
    public class UpdateResourceStringHandler(IResourceString repository,IMapper mapper) : IRequestHandler<UpdateResourceStringCommand, bool>
    {
        private readonly IResourceString _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle(UpdateResourceStringCommand request, CancellationToken cancellationToken)
        {
            var ResourceString = _mapper.Map<ResourceStringModel>(request.Model);
            var model = request.Model;
            int id = model.ID;

            // Check exists
            if (await _repository.ExistsByResourceStringAsync(model.Resourcestring!, model.ResourceTypeId, id))
            {
                throw new ValidationException($"Resource String '{request.Model.Resourcestring}' already exists for this Resource Type.");
            }

            model.ID = id;
            var result = await _repository.Update(ResourceString);
            if (result)
            {
                await _repository.MarkLanguageAsUpdatedAsync(ResourceString.LanguageId);
            }
            return result;
        }
    }
}
