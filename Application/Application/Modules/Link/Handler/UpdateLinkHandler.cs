using AutoMapper;
using Entities.Models.Link;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.Link.Commands.LinkCommands;

namespace Application.Modules.Link.Handler
{
    public class UpdateLinkHandler(ILink repository, IMapper mapper) : IRequestHandler<UpdateLinkCommand, bool>
    {
        private readonly ILink _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle(UpdateLinkCommand request, CancellationToken cancellationToken)
        {
            if (await _repository.IsLinkExistsAsync(request.FormLink.Name,request.FormLink.ID!.Value))
            {
                throw new ValidationException($"Link with name '{request.FormLink.Name}' already exists.");
            }

            var Link = _mapper.Map<LinkModel>(request.FormLink);
            return await _repository.Update(Link);
        }
    }
}
