using Entities.Enums;

namespace Application.Modules.PredefinedQuery.Queries
{
    public static class PredefinedQueryParameterSQLQuery
    {

        private static string AdminSchema = DatabaseSchema.Admin.ToString();
        #region GET

public static  string GetAll = 
           $@"SELECT * 
              FROM [{AdminSchema}].PredefinedQueryParameters";

public static readonly string GetByQueryId = 
           $@"SELECT * 
             FROM [{AdminSchema}].PredefinedQueryParameters
             WHERE PredefinedQueriesID = @QueryId";

public static  string GetById = 
           $@"SELECT * 
              FROM [{AdminSchema}].PredefinedQueryParameters
              WHERE ID = @ID";

public static  string CheckExists = 
           $@"SELECT COUNT(1)
              FROM [{AdminSchema}].PredefinedQueryParameters
               WHERE ID = @ID AND ID > 0";

public static string GetMergedParameter = 
           $@"SELECT
               FieldType,
               DefaultValue,
               Description
              FROM [{AdminSchema}].PredefinedQueryParameters
              WHERE ID = @MergeWith";

        #endregion

        #region PUT & POST


public static string Create = 
           $@"INSERT INTO [{AdminSchema}].PredefinedQueryParameters
              (
                  PredefinedQueriesID,
                  ParamName,
                  FieldType,
                  Description,
                  DefaultValue,
                  MissingParameter
              )
              VALUES
              (
                  @PredefinedQueriesID,
                  @ParamName,
                  @FieldType,
                  @Description,
                  @DefaultValue,
                  @MissingParameter
              );
              
              SELECT CAST(SCOPE_IDENTITY() AS INT);";
public static  string UpdateMerged = 
           $@" UPDATE [{AdminSchema}].PredefinedQueryParameters
                SET 
                FieldType = @FieldType,
                DefaultValue = @DefaultValue,
                Description = @Description
                WHERE ID = @ID";

public static  string Update = 
           $@"UPDATE [{AdminSchema}].PredefinedQueryParameters
                SET 
                ParamName = @ParamName,
                FieldType = @FieldType,
                Description = @Description,
                DefaultValue = @DefaultValue,
                MissingParameter = @MissingParameter,
                PredefinedQueriesID = @PredefinedQueriesID
                WHERE ID = @ID";

public static  string BulkUpdate = 
           $@"UPDATE [{AdminSchema}].PredefinedQueryParameters
                SET 
                ParamName = @ParamName,
                FieldType = @FieldType,
                Description = @Description,
                DefaultValue = @DefaultValue,
                PredefinedQueriesID = @PredefinedQueriesID,
                MissingParameter = @MissingParameter
                WHERE ID = @ID";

      
public static string BulkInsert = 
           $@"INSERT INTO [{AdminSchema}].PredefinedQueryParameters
               (
                   ParamName,
                   FieldType,
                   Description,
                   DefaultValue,
                   PredefinedQueriesID,
                   MissingParameter
               )
               VALUES
               (
                   @ParamName,
                   @FieldType,
                   @Description,
                   @DefaultValue,
                   @PredefinedQueriesID,
                   @MissingParameter
               )";

        #endregion

        #region DELETE

public static  string Delete = 
           $@"DELETE
                 FROM [{AdminSchema}].PredefinedQueryParameters
                 WHERE ID = @ID";

public static  string DeleteExcept = 
           $@"DELETE 
                  FROM [{AdminSchema}].PredefinedQueryParameters
                  WHERE PredefinedQueriesID = @PredefinedQueriesID
                  AND ID NOT IN @KeepIds
                  AND MissingParameter = 1";

        #endregion
    }
}
