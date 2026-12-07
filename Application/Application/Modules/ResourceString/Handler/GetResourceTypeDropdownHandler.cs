using Entities.Models.ResourceString;
using Interfaces;
using MediatR;
using static Application.Modules.ResourceString.Queries.ResourceStringQueries;

namespace Application.Modules.ResourceString.Handler
{
    public class GetResourceTypeDropdownHandler(IResourceString repository) : IRequestHandler<GetResourceTypeDropdownQuery, IEnumerable<ResourceTypeModel>>
    {
        private readonly IResourceString _repository = repository;

        public async Task<IEnumerable<ResourceTypeModel>> Handle(GetResourceTypeDropdownQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetTypes();
        }
    }

}
