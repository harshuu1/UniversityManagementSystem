namespace Application.Modules.AdmissionApplicationFormDocument.Queries
{
    public static class AdmissionApplicationFormDocumentSQLQuery
    {

        #region GET

        public static string GetById => "SELECT SD.Id AS Id, D.Id AS DocumentId, D.Name, D.FileName, D.Description FROM [app].AdmissionApplicationFormDocument AS SD INNER JOIN [admin].Documents AS D ON SD.DocumentID = D.Id WHERE SD.ID = @Id";
        public static string GetFileNameById => "SELECT FileName FROM [admin].Documents WHERE Id = @Id";
        public static string GetAll => "SELECT d.Id AS DocumentId, d.Name, d.FileName FROM [app].AdmissionApplicationFormDocument t INNER JOIN [admin].Documents d ON t.DocumentID = d.Id WHERE t.AdmissionApplicationFormID = @Id";
        public static string GetDocumentCount => "SELECT COUNT(1) FROM [admin].Documents WHERE Id = @Id";
        public static string QueryByDocumentId => "SELECT SD.ID, D.Id AS DocumentId, D.Name, D.FileName, SD.AdmissionApplicationFormID AS FormId FROM [app].AdmissionApplicationFormDocument AS SD INNER JOIN [admin].Documents AS D ON SD.DocumentID = D.Id WHERE D.Id = @Id";

        #endregion

        #region POST & PUT

        public static string Create => "INSERT INTO [admin].Documents (Name, Description, FileName, CreatedBy, CreatedDate, FormId) VALUES (@Name, @Description, @FileName, @CreatedBy, GETDATE(), @FormId); SELECT CAST(SCOPE_IDENTITY() AS INT);";
        public static string InsertAdmissionApplicationFormDocument => "INSERT INTO [app].AdmissionApplicationFormDocument (AdmissionApplicationFormID, DocumentID) VALUES (@AdmissionApplicationFormID, @DocumentID);";
        public static string UpdateDocument => "UPDATE [admin].Documents SET Name=@Name, Description=@Description, FileName=@FileName, ModifiedBy=@ModifiedBy, ModifiedDate=@ModifiedDate WHERE Id=@Id";
        public static string UpdateMapping => "SELECT D.FileName, D.Id AS DocumentId FROM [app].AdmissionApplicationFormDocument T INNER JOIN [admin].Documents D ON T.DocumentID = D.Id WHERE T.Id = @Id";
        #endregion

        #region DELETE
        public static string Deletemapping => "DELETE FROM [app].AdmissionApplicationFormDocument WHERE DocumentID = @Id";
        public static string DeleteDocument => "DELETE FROM [admin].Documents WHERE Id = @Id";

        #endregion

    }
}
