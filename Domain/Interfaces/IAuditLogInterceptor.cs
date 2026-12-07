using System.Collections.Generic;
using System.Threading.Tasks;
using Entities.Models.Audit;

namespace Interfaces
{
    public interface IAuditLogInterceptor
    {
        Task EnsureAuditSchemaAsync();
        Task LogCreateAsync(string tableName, int recordId, object? newEntity, string? changeReason = null);
        Task LogCreateAsync(string tableName, string recordId, object? newEntity, string? changeReason = null);
        Task LogUpdateDeltaAsync(string tableName, int recordId, object? oldEntity, object? newEntity, string? changeReason = null);
        Task LogUpdateDeltaAsync(string tableName, string recordId, object? oldEntity, object? newEntity, string? changeReason = null);
        Task LogDeleteAsync(string tableName, int recordId, object? oldEntity, string? changeReason = null);
        Task LogDeleteAsync(string tableName, string recordId, object? oldEntity, string? changeReason = null);
        Task<List<AuditDeltaLogModel>> GetHistoryAsync(string tableName, string recordId);
    }
}
