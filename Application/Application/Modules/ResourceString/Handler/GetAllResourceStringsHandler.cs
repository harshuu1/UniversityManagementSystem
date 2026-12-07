using Entities.Models.ResourceString;
using Interfaces;
using MediatR;
using static Application.Modules.ResourceString.Queries.ResourceStringQueries;

namespace Application.Modules.ResourceString.Handler
{
    public class GetAllResourceStringsHandler(IResourceString repository) : IRequestHandler<GetAllResourceStringsQuery, IEnumerable<ResourceStringModel>>
    {
        private readonly IResourceString _repository = repository;

        public async Task<IEnumerable<ResourceStringModel>> Handle(GetAllResourceStringsQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAllFields();
        }
    }

}
