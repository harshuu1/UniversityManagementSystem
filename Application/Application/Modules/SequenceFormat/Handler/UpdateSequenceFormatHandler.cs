using AutoMapper;
using Entities.Enums;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.SequenceFormat.Commands.SequenceFormatCommands;

namespace Application.Modules.SequenceFormat.Handler
{
    public class UpdateSequenceFormatHandler : IRequestHandler<UpdateSequenceFormatCommand, bool>
    {
        private readonly ISequenceFormat _repository;
        private readonly IMapper _mapper;

        public UpdateSequenceFormatHandler(ISequenceFormat repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(UpdateSequenceFormatCommand request, CancellationToken cancellationToken)
        {
            if (await _repository.ExistsByName(request.Model.SequenceName, request.Id))
                throw new ValidationException($"Sequence Format with name '{request.Model.SequenceName}' already exists.");

            var existing = await _repository.GetById(request.Id);
            if (existing == null)
                throw new ValidationException("Sequence Format not found.");

            var sequenceType = request.Model.SequenceType;

            _mapper.Map(request.Model, existing);
            return await _repository.Update(existing);
        }
    }
}
