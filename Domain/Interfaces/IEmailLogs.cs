using Entities.Models.Auth;
using Entities.Models.EmailLog;
using Entities.Models.Request;
using Entities.Models.Response;

namespace Interfaces
{
    public interface IEmailLogs
    {
        Task<int> AddAsync(EmailLog entity);

        Task<Response> GetPagedListAsync(Request request);

        Task<EmailLog?> GetByIdAsync(int id);
    }
}
