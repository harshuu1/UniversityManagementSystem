using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.ResourceString.Queries.ResourceStringQueries;

namespace Application.Modules.ResourceString.Handler
{
    public class GetAllFieldHandler(IResourceString repository) : IRequestHandler<GetAllFieldQuery, Response>
    {
        private readonly IResourceString _repository = repository;

        public async Task<Response> Handle(GetAllFieldQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetPagedListAsync(request.Request, request.languageId);
        }
    }
}
