using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Entities.Models.SequenceFormat;
using Interfaces;
using MediatR;
using static Application.Modules.SequenceFormat.Commands.SequenceFormatCommands;

namespace Application.Modules.SequenceFormat.Handler
{
    public class CreateSequenceFormatHandler(ISequenceFormat repository, IMapper mapper): IRequestHandler<CreateSequenceFormatCommand, int>
    {
        private readonly ISequenceFormat _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<int> Handle(CreateSequenceFormatCommand request, CancellationToken cancellationToken)
        {
            if (await _repository.ExistsByName(request.Model.SequenceName))
                throw new ValidationException($"Sequence Format with name '{request.Model.SequenceName}' already exists.");

            var sequenceFormat = _mapper.Map<SequenceFormatModel>(request.Model);
            return await _repository.Create(sequenceFormat);
        }
    }
}
