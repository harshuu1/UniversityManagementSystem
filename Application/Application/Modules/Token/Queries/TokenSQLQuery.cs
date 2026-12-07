using Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Modules.Token.Queries
{
    public class TokenSQLQuery
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();
public static string IsValidTokenQuery => 
       $@"SELECT
           COUNT(1)
             FROM
             [{AdminSchema}].UserSessions
           WHERE
           JwtToken = @Token
           AND IsActive = 1
           AND ExpiryDate > GETUTCDATE();
";
    }

}