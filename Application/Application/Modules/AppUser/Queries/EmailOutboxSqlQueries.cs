using Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Modules.AppUser.Queries
{
    public static class EmailOutboxSqlQueries
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();

       
        // INSERT QUERIES      
public static string InsertEmailOutbox => 
        $@"INSERT INTO [{AdminSchema}].EmailOutbox
            (
                UserId,
                Email,
                Subject,
                PayloadJson
            )
            VALUES
            (
                @UserId,
                @Email,
                @Subject,
                @PayloadJson
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);
    ";

      
        // GET / CLAIM QUERIES      
public static string ClaimDueEmails => $@"
        ;WITH cte AS
        (
            SELECT TOP (@take) *
            FROM [{AdminSchema}].EmailOutbox WITH (UPDLOCK, READPAST, ROWLOCK)
            WHERE 
            (
                Status = 'Pending'
                OR (Status = 'Processing' AND LockedUntil < SYSUTCDATETIME())
            )   
            AND AttemptCount < 10
            AND NextAttemptAt <= SYSUTCDATETIME()
            ORDER BY NextAttemptAt, CreatedAt
        )
        UPDATE cte
        SET Status = 'Processing',
            AttemptCount = AttemptCount + 1,
            LockedUntil = DATEADD(MINUTE, 5, SYSUTCDATETIME())
        OUTPUT
            INSERTED.ID,
            INSERTED.UserId,
            INSERTED.Email,
            INSERTED.Subject,
            INSERTED.PayloadJson,
            INSERTED.AttemptCount;
    ";


        // UPDATE QUERIES
public static string MarkEmailSent => 
            $@"UPDATE [{AdminSchema}].EmailOutbox
            SET 
            Status = 'Sent',
            SentAt = SYSUTCDATETIME(),
            LastError = NULL
            WHERE ID = @id;
    ";

public static string MarkEmailRetry => 
            $@"UPDATE [{AdminSchema}].EmailOutbox
            SET 
            Status = 'Pending',
            AttemptCount = @attemptCount,
            NextAttemptAt = @nextAttemptAtUtc,
            LastError = @error
            WHERE ID = @id;
    ";
        
public static string MarkEmailFailed => 
            $@"UPDATE [{AdminSchema}].EmailOutbox
            SET Status = 'Failed',
            LastError = @error,
            LockedUntil = NULL
            WHERE ID = @id;
    ";

    }
}
