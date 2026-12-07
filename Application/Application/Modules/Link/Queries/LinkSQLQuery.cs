using Entities.Enums;

namespace Application.Modules.Link.Queries
{
    public static class LinkSQLQuery
    {
        private static string AdminSchema = DatabaseSchema.Admin.ToString();

        #region GET

       
public static string GetById =>
    $@"SELECT *
      FROM [{AdminSchema}].Link
      WHERE ID = @Id
    ";
        //-- LinkSQLQuery.CheckLinkExists
      
public static string CheckLinkExists =>
    $@"SELECT COUNT(1)
      FROM [{AdminSchema}].Link
      WHERE Name = @Name
      AND Id != @Id
    ";

        
public static string GetAll =>
    $@"SELECT *
      FROM [{AdminSchema}].Link
    ";

        
public static string GetDashboard =>
    $@"SELECT
        DL.Id AS DashboardLinkId,
        DL.DashboardProfileId,
        L.Id AS ID,
        L.Name,
        L.Url,
        L.ToolTip
      FROM [{AdminSchema}].DashboardLink DL
      INNER JOIN [{AdminSchema}].Link L
        ON DL.LinkId = L.Id
      WHERE DL.DashboardProfileId = @Id
    ";
       
public static string GetUsage =>
    $@"SELECT
        DL.Id,
        DP.Name AS DashboardProfileName,
        DL.LinkId
      FROM [{AdminSchema}].DashboardLink DL
      INNER JOIN [{AdminSchema}].DashboardProfile DP
        ON DL.DashboardProfileId = DP.Id
      WHERE DL.LinkId = @LinkId
    ";
        #region Filteration Query

       
public static string CountQuery =>
    $@"SELECT COUNT(*)
      FROM [{AdminSchema}].Link
    ";
      
public static string BaseQuery =>
    $@"SELECT
        Id,
        Name,
        Url,
        ToolTip
      FROM [{AdminSchema}].Link
    ";
        #endregion Filteration Query

        #endregion

        #region POST & PUT


public static string Create => 
    $@"INSERT INTO
        [{AdminSchema}].Link
        (
            Name,
            Url,
            ToolTip,
            CreatedBy,
            CreatedDate
        )
     VALUES
        (
            @Name,
            @Url,
            @ToolTip,
            @CreatedBy,
            @CreatedDate
        );

     SELECT
        CAST(SCOPE_IDENTITY() AS INT);
";

      
public static string UpdateLink => 
    $@"UPDATE
        [{AdminSchema}].Link
     SET
        Name         = @Name,
        Url          = @Url,
        ToolTip      = @ToolTip,
        ModifiedBy   = @MODIFIEDBY,
        ModifiedDate = @MODIFIEDDATE
     WHERE
        ID = @ID
";

        #endregion

        #region DELETE


public static string Delete => 
    $@" DELETE 
            FROM 
            [{AdminSchema}].Link 
        WHERE 
            Id = @Id";

        #endregion

    }
}
