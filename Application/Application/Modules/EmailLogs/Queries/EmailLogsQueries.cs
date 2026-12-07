using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.EmailLogs.Queries
{
    public class EmailLogsQueries
    {
        public sealed record GetEmailLogsQuery(Request Request) : IRequest<Response>;
        //public sealed record GetEmailLogByIdQuery(int Id) : IRequest<EmailLog?>;
        public sealed record DownloadErrorLogQuery(int Id) : IRequest<string>;
    }
}
