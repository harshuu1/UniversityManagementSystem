using DTOs.Document;
using Entities.Models.Document;
using Interfaces;
using MediatR;
using static Application.Modules.Document.Queries.DocumentQueries;

namespace Application.Modules.Document.Handler
{
    public class GetDocumentByIdHandler(IDocument repository) : IRequestHandler<GetDocumentByIdQuery, DocumentDto?>
    {
        private readonly IDocument _repository = repository;

        public async Task<DocumentDto?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetById(request.Id);
        }
    }
}
