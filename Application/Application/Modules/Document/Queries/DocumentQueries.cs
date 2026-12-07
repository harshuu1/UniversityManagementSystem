using DTOs.Document;
using Entities.Models.Document;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Application.Modules.Document.Queries
{
    public class DocumentQueries
    {
        // Used to retrieve a paginated or filtered list of documents.
        public sealed record GetDocumentsQuery(Request Request) : IRequest<Response>;

        // Used to retrieve a single document by id.
        public sealed record GetDocumentByIdQuery(int Id) : IRequest<DocumentDto?>;

        // Used to download a document file.
        public sealed record DownloadDocumentQuery(string FileName) : IRequest<(byte[] Content, string FileName)>;
    }
}
