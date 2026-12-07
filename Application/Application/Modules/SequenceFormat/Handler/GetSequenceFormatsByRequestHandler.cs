using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.SequenceFormat.Queries.SequenceFormatQueries;

namespace Application.Modules.SequenceFormat.Handler
{
    public class GetSequenceFormatsByRequestHandler(ISequenceFormat repository) : IRequestHandler<GetSequenceFormatsByRequestQuery, Response>
    {
        private readonly ISequenceFormat _repository = repository;

        public async Task<Response> Handle(GetSequenceFormatsByRequestQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetPagedListAsync(request.Request);
        }
    }
}
