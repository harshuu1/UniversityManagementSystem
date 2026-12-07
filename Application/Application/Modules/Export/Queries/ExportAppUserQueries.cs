using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Application.Modules.Export.Queries
{
    public class ExportAppUserQueries
    {
        // Export App Users
        public sealed record ExportAppUserQuery() : IRequest<FileContentResult>;

    }
}
