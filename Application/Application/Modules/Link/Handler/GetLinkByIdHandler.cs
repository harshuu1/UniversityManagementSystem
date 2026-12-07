using DTOs.Link;
using Entities.Models.Link;
using Interfaces;
using MediatR;
using static Application.Modules.Link.Queries.LinkQueries;

namespace Application.Modules.Link.Handler
{
    public class GetLinkByIdHandler(ILink repository) : IRequestHandler<GetLinkByIdQuery, LinkDto?>
    {
        private readonly ILink _repository = repository;

        public async Task<LinkDto?> Handle(GetLinkByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetById(request.Id);
        }
    }
}
