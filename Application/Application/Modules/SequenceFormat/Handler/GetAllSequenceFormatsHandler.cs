using Entities.Models.SequenceFormat;
using Interfaces;
using MediatR;
using static Application.Modules.SequenceFormat.Queries.SequenceFormatQueries;

namespace Application.Modules.SequenceFormat.Handler
{
    public class GetAllSequenceFormatsHandler(ISequenceFormat repository) : IRequestHandler<GetAllSequenceFormatsQuery, IEnumerable<SequenceFormatModel>>
    {
        private readonly ISequenceFormat _repository = repository;

        public async Task<IEnumerable<SequenceFormatModel>> Handle(GetAllSequenceFormatsQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAll();
        }
    }
}
