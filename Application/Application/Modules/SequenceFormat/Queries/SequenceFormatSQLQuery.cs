using Entities.Enums;

namespace Application.Modules.SequenceFormat.Queries
{
    public class SequenceFormatSQLQuery
    {

        private static string AdminSchema = DatabaseSchema.Admin.ToString();

        #region GET

public static string GetById => 
               $@"SELECT *
                   FROM [{AdminSchema}].SequenceFormat
                   WHERE ID = @Id
";
       
public static string GetAll => 
               $@"SELECT *
                     FROM [{AdminSchema}].SequenceFormat
";

public static string GetSequenceFormatName => 
               $@"SELECT COUNT(1)
                      FROM [{AdminSchema}].SequenceFormat
                      WHERE SequenceName = @SequenceName";

        #endregion

        #region POST & PUT

public static string Create => 
              $@"INSERT INTO [{AdminSchema}].SequenceFormat
                      (
                          SequenceName,
                          FormatPrefix,
                          SequentialCounter,
                          StartValue,
                          FormatSuffix,
                          PaddingCharacter,
                          PaddingCharacterLength,
                          AddYearPrefix,
                          ResetWhenYearChanges,
                          CreatedBy,
                          CreatedDate,
                          SequenceType,
                          LastGeneratedYear
                      )
                      VALUES
                      (
                          @SequenceName,
                          @FormatPrefix,
                          @SequentialCounter,
                          @StartValue,
                          @FormatSuffix,
                          @PaddingCharacter,
                          @PaddingCharacterLength,
                          @AddYearPrefix,
                          @ResetWhenYearChanges,
                          @CreatedBy,
                          @CreatedDate,
                          @SequenceType,
                          YEAR(GETDATE())
                      );
                      
                      SELECT CAST(SCOPE_IDENTITY() AS INT);
";


public static string Update => 
              $@"UPDATE [{AdminSchema}].SequenceFormat
                          SET
                          SequenceName = @SequenceName,
                          FormatPrefix = @FormatPrefix,
                          SequentialCounter = @SequentialCounter,
                          StartValue = @StartValue,
                          FormatSuffix = @FormatSuffix,
                          PaddingCharacter = @PaddingCharacter,
                          PaddingCharacterLength = @PaddingCharacterLength,
                          AddYearPrefix = @AddYearPrefix,
                          ResetWhenYearChanges = @ResetWhenYearChanges,
                          ModifiedBy = @ModifiedBy,
                          ModifiedDate = @ModifiedDate,
                          SequenceType = @SequenceType
                          WHERE Id = @Id;";

        #endregion

        #region DELETE

        
public static string Delete => 
              $@"DELETE
                   FROM [{AdminSchema}].SequenceFormat
                   WHERE ID = @Id";

        #endregion

        #region Filteration Query
public static string BaseQuery =>   
               $@"SELECT
                     id,
                     sequencename,
                     SequenceType,
                     StartValue,
                     SequentialCounter,
                     FormatPrefix,
                     FormatSuffix,
                     PaddingCharacterLength,
                     PaddingCharacter,
                     AddYearPrefix,
                     ResetWhenYearChanges,
                     LastGeneratedYear
                     FROM
                     [{AdminSchema}].SequenceFormat";


public static string CountQuery =>
             $@"SELECT COUNT(*)
                      FROM [{AdminSchema}].SequenceFormat;";
        #endregion Filteration Query
    }
}
