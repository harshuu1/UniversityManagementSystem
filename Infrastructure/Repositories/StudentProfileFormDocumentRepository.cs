using Application.Modules.StudentProfileFormDocument.Queries;
using Dapper;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.AppUser;
using Entities.Models.StudentProfile;
using Interfaces;
using DTOs.StudentProfileFormDocument;
using static DapperDB.DapperDbContext;
using Entities.Models.Auth;

namespace Repositories
{
    public class StudentProfileFormDocumentRepository(DbContext context, UserInfo userInfo) : IStudentProfileFormDocument
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<StudentProfileFormDocumentDTO?> GetById(int id)
        {
            using var connection = _context.CreateConnection();

            // Try treating `id` as mapping row id: SD.ID
            var result = await connection.QueryFirstOrDefaultAsync<StudentProfileFormDocumentDTO>(
                StudentProfileFormDocumentSQLQuery.GetById, new { Id = id });

            if (result != null)
                return result;

            result = await connection.QueryFirstOrDefaultAsync<StudentProfileFormDocumentDTO>(
                StudentProfileFormDocumentSQLQuery.QueryByDocumentId, new { Id = id });

            return result;
        }

        public async Task<Response> GetAll(Request request, int id)
        {
            string whereClause = "";
            if (request.Filter != null)
            {
                var dynamicClause = new Filter().BuildWhereClause(request.Filter);
                if (!string.IsNullOrWhiteSpace(dynamicClause))
                    whereClause += " AND " + dynamicClause;
            }

            var baseWhere = "WHERE SD.StudentProfileFormID = @id";
            if (!string.IsNullOrWhiteSpace(whereClause))
                baseWhere += whereClause;

            var totalCountQuery = $@"
                SELECT COUNT(*)
                FROM [app].StudentProfileFormDocument AS SD
                INNER JOIN [admin].Documents AS D ON SD.DocumentID = D.Id
                {baseWhere}";

            var baseQuery = $@"
                SELECT SD.ID, D.Id AS DocumentId, D.Name, D.FileName
                FROM [app].StudentProfileFormDocument AS SD
                INNER JOIN [admin].Documents AS D ON SD.DocumentID = D.Id
                {baseWhere}
                ORDER BY " +
                (request.Sort != null && request.Sort.Any()
                    ? string.Join(',', request.Sort.Select(s => $"{s.Field} {s.Dir}"))
                    : "SD.ID") + @"
                OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY;";

                using var connection = _context.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("id", id);
                parameters.Add("skip", request.Skip);
                parameters.Add("take", request.Take);

                var total = await connection.ExecuteScalarAsync<int>(totalCountQuery, parameters);
                var result = await connection.QueryAsync<StudentProfileFormDocumentModel>(baseQuery, parameters);
                var aggregates = new Dictionary<string, Dictionary<string, string>>();
                return new Response(result.ToList(), aggregates, total, isGrouped: false);
        }

        #endregion

        #region POST & PUT

        public async Task<int> Create(StudentProfileFormDocumentModel document)
        {
            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                // 1. Insert into Documents table
                var documentId = await connection.QuerySingleAsync<int>(StudentProfileFormDocumentSQLQuery.Create, document, transaction);

                // 2. Insert into FormNameDocument mapping table
                await connection.ExecuteAsync(StudentProfileFormDocumentSQLQuery.InsertStudentProfileFormDocument, new { StudentProfileFormID = document.FormId, DocumentID = documentId }, transaction);

                transaction.Commit();
                return documentId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> Update(StudentProfileFormDocumentModel document)
        {
            using var connection = _context.CreateConnection();

            // Fetch existing document mapping
            var existing = await connection.QueryFirstOrDefaultAsync<(string FileName, int DocumentId)>(StudentProfileFormDocumentSQLQuery.UpdateMapping, new { Id = document.Id });

            if (existing.DocumentId == 0)
                return false;

            document.MODIFIEDBY = _userInfo.UserId;
            document.MODIFIEDDATE = DateTime.UtcNow;

            // Use existing values if no new file provided
            string fileName = string.IsNullOrWhiteSpace(document.FileName) ? existing.FileName : document.FileName;

            // Update database
            var rows = await connection.ExecuteAsync(
                StudentProfileFormDocumentSQLQuery.UpdateDocument,
                new
                {
                    document.Name,
                    document.Description,
                    FileName = fileName,
                    document.MODIFIEDBY,
                    document.MODIFIEDDATE,
                    Id = existing.DocumentId
                }
            );

            return rows > 0;
        }

        #endregion

        #region DELETE

        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();

            // Check if document exists
            var exists = await connection.ExecuteScalarAsync<bool>(
                StudentProfileFormDocumentSQLQuery.GetDocumentCount,
                new { Id = id });

            if (!exists)
                return false;

            // Delete mapping row
            await connection.ExecuteAsync(
                StudentProfileFormDocumentSQLQuery.Deletemapping,
                new { Id = id });

            // Delete the actual document
            var rowsAffected = await connection.ExecuteAsync(
                StudentProfileFormDocumentSQLQuery.DeleteDocument,
                new { Id = id });

            return rowsAffected > 0;
        }

        #endregion

    }
}
