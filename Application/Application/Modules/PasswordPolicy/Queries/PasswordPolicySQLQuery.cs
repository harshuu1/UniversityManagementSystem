using Entities.Enums;

namespace Application.Modules.PasswordPolicy.Queries
{
    public class PasswordPolicySQLQuery
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        #region GET

        
public static string GetById => 
             $@"SELECT
                 *
                FROM
                 [{AdminSchema}].PasswordPolicy
                WHERE
                 ID = @id
";

        #region Filteration Query
public static string CountQuery => 
             $@"SELECT
                COUNT(*)
                 FROM
                 [{AdminSchema}].PasswordPolicy
";
       
public static string BaseQuery => 
             $@"SELECT
                   id,
                   duration,
                   minlength,
                   maxlength,
                   number,
                   uppercase,
                   lowercase,
                   specialchar,
                   lastpassword
               FROM
                   [{AdminSchema}].PasswordPolicy
";


        #endregion Filteration Query 

        #endregion

        #region POST & PUT


public static string Create => 
            $@"INSERT INTO
                   [{AdminSchema}].PasswordPolicy
                   (
                       Duration,
                       MinLength,
                       MaxLength,
                       Number,
                       UpperCase,
                       LowerCase,
                       SpecialChar,
                       LastPassword,
                       CreatedBy,
                       CreatedDate
                   )
               VALUES
                   (
                       @Duration,
                       @MinLength,
                       @MaxLength,
                       @Number,
                       @UpperCase,
                       @LowerCase,
                       @SpecialChar,
                       @LastPassword,
                       @CreatedBy,
                       @CreatedDate
                   );
               
               SELECT
                   CAST(SCOPE_IDENTITY() AS INT)
";

public static string Update => 
            $@"UPDATE
                     [{AdminSchema}].PasswordPolicy
                     SET
                     Duration     = @Duration,
                     MinLength    = @MinLength,
                     MaxLength    = @MaxLength,
                     Number       = @Number,
                     UpperCase    = @UpperCase,
                     LowerCase    = @LowerCase,
                     SpecialChar  = @SpecialChar,
                     LastPassword = @LastPassword,
                     ModifiedBy   = @ModifiedBy,
                     ModifiedDate = @ModifiedDate
                     WHERE
                     ID = @ID
";


        #endregion

        #region DELETE

public static string Delete => 
            $@"DELETE
                FROM
                    [{AdminSchema}].PasswordPolicy
                WHERE
                    ID = @id
";


        #endregion
    }
}
