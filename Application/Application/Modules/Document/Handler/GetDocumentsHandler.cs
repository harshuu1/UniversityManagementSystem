using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.Document.Queries.DocumentQueries;

namespace Application.Modules.Document.Handler
{
    public class GetDocumentsHandler(IDocument repository) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IDocument _repository = repository;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetPagedListAsync(request.Request);
        }
    }
}
