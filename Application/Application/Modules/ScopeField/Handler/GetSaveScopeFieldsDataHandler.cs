using DTOs.ScopeFields;
using Interfaces;
using MediatR;
using static Application.Modules.ScopeField.Queries.ScopeFieldQueries;

namespace Application.Modules.ScopeField.Handler
{
    public class GetSaveScopeFieldsDataHandler(IScopeField repository) : IRequestHandler<GetSaveScopeFieldDataQuery, List<ScopeFieldSaveDTO>>
    {
        private readonly IScopeField _repository = repository;

        public async Task<List<ScopeFieldSaveDTO>> Handle(GetSaveScopeFieldDataQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetSavedScopeByUserIdAsync(request.userId);
        }
    }
}
