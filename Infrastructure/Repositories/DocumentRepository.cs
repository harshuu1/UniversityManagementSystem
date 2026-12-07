using Application.Modules.Document.Queries;
using Dapper;
using DTOs.Document;
using Entities.Models.Auth;
using Entities.Models.Document;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using Services;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class DocumentRepository(DbContext context, UserInfo userInfo) : IDocument
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<DocumentDto?> GetById(int id)
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QueryFirstOrDefaultAsync<DocumentDto>(
                DocumentSQLQuery.GetById, new { id });

            return result;
        }

        /// Determines whether a Document with the given name already exists.
        public async Task<bool> IsDocumentExistsAsync(string name, int id)
        {
            using var connection = _context.CreateConnection();

            int count = await connection.ExecuteScalarAsync<int>(DocumentSQLQuery.CheckDocumentExists,new { Name = name, Id = id });

            return count > 0;
        }


        #endregion

        #region POST & PUT

        public async Task<Response> GetPagedListAsync(Request request)
        {
            var sql = GridQueryBuilder.BuildGetAllQuery(request, DocumentSQLQuery.BaseQuery, DocumentSQLQuery.CountQuery);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<GridDocumentDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        public async Task<int> Create(DocumentModel document)
        {
            document.CREATEDBY = _userInfo.UserId;
            document.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            return await connection.QuerySingleAsync<int>(DocumentSQLQuery.Create, document);
        }



        public async Task<bool> Update(DocumentModel document)
        {
            document.UPDATEDBY = _userInfo.UserId;

            document.UPDATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();

            var affectedRows = await connection.ExecuteAsync(DocumentSQLQuery.Update, document);

            return affectedRows > 0;

        }



        #endregion

        #region DELETE

        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();

            // Delete the database record only
            var result = await connection.ExecuteAsync(DocumentSQLQuery.Delete, new { id });
            return result > 0;
        }

        #endregion

    }
}
