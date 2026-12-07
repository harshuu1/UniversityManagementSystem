using AutoMapper;
using DTOs.ScopeFields;
using Interfaces;
using MediatR;
using static Application.Modules.ScopeField.Commands.ScopeFieldCommand;

namespace Application.Modules.ScopeField.Handler
{
    public class PostSaveScopeHandler(IScopeField repository, IMapper mapper) : IRequestHandler<SaveScopeCommand, bool>
    {
        private readonly IScopeField _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle(SaveScopeCommand request, CancellationToken cancellationToken)
        {
            // ✅ THIS LINE RUNS AuditResolver
            var mappedScopes = _mapper.Map<List<ScopeFieldSaveDTO>>(request.Scopes);

            await _repository.SaveScope(mappedScopes);

            return true;
        }
    }
}