using Interfaces;
using MediatR;
using static Application.Modules.EmailLogs.Queries.EmailLogsQueries;

namespace Application.Modules.EmailLogs.Handler
{
    public class DownloadErrorLogHandler(IEmailLogs repository) : IRequestHandler<DownloadErrorLogQuery, string>
    {
        private readonly IEmailLogs _repository = repository;

        public async Task<string> Handle(DownloadErrorLogQuery request, CancellationToken cancellationToken)
        {
            var log = await _repository.GetByIdAsync(request.Id);

            return log == null ? throw new Exception("Email log not found") : log.ErrorMessage ?? "No error message available.";
        }
    }
}
