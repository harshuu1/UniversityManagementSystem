using Dapper;
using Entities.Models.EmailOutbox;
using Interfaces;
using static DapperDB.DapperDbContext;
using Application.Modules.AppUser.Queries;

namespace Repositories;
public class EmailOutboxRepository(DbContext context) : IEmailOutbox
{
    #region MEMBER VARIABLES

    private readonly DbContext _context = context;

    #endregion

    #region POST (ENQUEUE EMAIL)

    public async Task<int> EnqueueAsync(int userId, string email, string subject, string payloadJson)
    {
        using var connection = _context.CreateConnection();

        return await connection.ExecuteScalarAsync<int>(
            EmailOutboxSqlQueries.InsertEmailOutbox,
            new
            {
                UserId = userId,
                Email = email,
                Subject = subject,
                PayloadJson = payloadJson
            });
    }

    #endregion

    #region GET (CLAIM EMAILS FOR WORKER)

    public async Task<List<EmailOutboxItem>> ClaimDueAsync(int take)
    {
        using var connection = _context.CreateConnection();

        var result = await connection.QueryAsync<EmailOutboxItem>(
            EmailOutboxSqlQueries.ClaimDueEmails,
            new { take });

        return result.ToList();
    }

    #endregion

    #region PUT (STATUS UPDATES)

    public async Task MarkSentAsync(int id)
    {
        using var connection = _context.CreateConnection();

        await connection.ExecuteAsync(
            EmailOutboxSqlQueries.MarkEmailSent,
            new { id });
    }

    public async Task MarkRetryAsync(int id, int attemptCount, DateTime nextAttemptAtUtc, string error)
    {
        using var connection = _context.CreateConnection();

        await connection.ExecuteAsync(
            EmailOutboxSqlQueries.MarkEmailRetry,
            new
            {
                id,
                attemptCount,
                nextAttemptAtUtc,
                error
            });
    }

    public async Task MarkFailedAsync(int id, string error)
    {
        using var connection = _context.CreateConnection();

        await connection.ExecuteAsync(
            EmailOutboxSqlQueries.MarkEmailFailed,
            new { id, error });
    }

    #endregion
}