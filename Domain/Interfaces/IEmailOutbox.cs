using Entities.Models.EmailOutbox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IEmailOutbox
    {
        Task<int> EnqueueAsync(int userId, string email, string subject, string payloadJson);
        Task<List<EmailOutboxItem>> ClaimDueAsync(int take);
        Task MarkSentAsync(int id);
        Task MarkRetryAsync(int id, int attemptCount, DateTime nextAttemptAtUtc, string error);
        Task MarkFailedAsync(int id, string message);
    }
}