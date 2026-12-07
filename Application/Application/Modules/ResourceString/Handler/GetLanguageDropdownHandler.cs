using Entities.Models.ResourceString;
using Interfaces;
using MediatR;
using static Application.Modules.ResourceString.Queries.ResourceStringQueries;

namespace Application.Modules.ResourceString.Handler
{
    public class GetLanguageDropdownHandler(IResourceString repository) : IRequestHandler<GetLanguageDropdownQuery, IEnumerable<Language>>
    {
        private readonly IResourceString _repository = repository;

        public async Task<IEnumerable<Language>> Handle( GetLanguageDropdownQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetLanguage();
        }
    }
}
