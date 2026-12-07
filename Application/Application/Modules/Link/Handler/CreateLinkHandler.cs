using AutoMapper;
using Entities.Models.Link;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.Link.Commands.LinkCommands;

namespace Application.Modules.Link.Handler
{
    public class CreateLinkHandler(ILink repository, IMapper mapper) : IRequestHandler<CreateLinkCommand, int>
    {
        private readonly ILink _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<int> Handle(CreateLinkCommand request, CancellationToken cancellationToken)
        {

            Validator.ValidateObject(request.FormLink,new ValidationContext(request.FormLink),true);

            // Duplicate name validation
            if (await _repository.IsLinkExistsAsync(request.FormLink.Name, 0))
            {
                throw new ValidationException($"Link with name '{request.FormLink.Name}' already exists.");
            }

            var Link = _mapper.Map<LinkModel>(request.FormLink);
            return await _repository.Create(Link);
        }
    }
}
