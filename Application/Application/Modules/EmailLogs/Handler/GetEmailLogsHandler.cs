using Entities.Models.Auth;
using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.EmailLogs.Queries.EmailLogsQueries;

namespace Application.Modules.EmailLogs.Handler
{
    public class GetEmailLogsHandler(IEmailLogs repo) : IRequestHandler<GetEmailLogsQuery, Response>
    {
        private readonly IEmailLogs _repo = repo;

        public async Task<Response> Handle(GetEmailLogsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetPagedListAsync(request.Request);
        }
    }
}
