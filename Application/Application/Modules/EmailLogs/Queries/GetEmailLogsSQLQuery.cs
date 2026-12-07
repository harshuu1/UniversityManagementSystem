using Entities.Enums;

namespace Application.Modules.EmailLogs.Queries
{
    public class GetEmailLogsSQLQuery
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();

        #region GET

public static string GetById = 
           $@"SELECT *
               FROM [{AdminSchema}].EmailLog
                WHERE Id = @Id;";

        #endregion

        #region GRID FILTER

public static string CountQuery = 
           $@"SELECT COUNT(*)
                 FROM [{AdminSchema}].EmailLog EL";

public static string BaseQuery = 
           $@"SELECT EL.Id,
               EL.UserId,
               EL.EmailTo,
               EL.Subject,
               EL.Status,
               EL.ErrorMessage,
               EL.SentAt
               FROM [{AdminSchema}].EmailLog EL";

        #endregion

        #region INSERT

      
public static string Insert = 
           $@"INSERT INTO [{AdminSchema}].EmailLog
               (
                   UserId,
                   EmailTo,
                   Subject,
                   Status,
                   ErrorMessage,
                   SentAt
               )
               VALUES
               (
                   @UserId,
                   @EmailTo,
                   @Subject,
                   @Status,
                   @ErrorMessage,
                   @SentAt
               );
               
               SELECT CAST(SCOPE_IDENTITY() AS INT);";
        #endregion

    }
}
