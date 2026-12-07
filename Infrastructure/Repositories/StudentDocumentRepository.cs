using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.StudentDocument;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models.AppUser;
using Entities.Models.Request;
using Entities.Models.Response;
using static DapperDB.DapperDbContext;
using Interfaces;
using System.Text;
using Services;
using Application.Modules.StudentDocument.Queries;
using Entities.Models.Auth;

using DTOs.StudentDocument.List;
using Services.Helper;
namespace Repositories
{
    public class StudentDocumentRepository(DbContext context, UserInfo userInfo) : IStudentDocument
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<StudentDocumentModel?> GetStudentDocumentById(Int32  studentdocument)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<StudentDocumentModel?>(StudentDocumentSQLQuery.GetById, new { Id = studentdocument });


                return result;
        }
        public async Task<List<StudentDocumentModel>> GetAllStudentDocument()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<StudentDocumentModel>(StudentDocumentSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetStudentDocument(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "StudentDocument.Id",
                ["StudentId_StudentProfile"] = "StudentProfile_alias1.StudentIdCode",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                StudentDocumentSQLQuery.BaseQuery,
                StudentDocumentSQLQuery.CountQuery,
                orderBy: "StudentDocument.Id",
                tableAlias: "StudentDocument",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<StudentDocumentModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetStudentDocument_StudentDocumentListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "StudentDocument.Id",
                ["StudentId_StudentProfile"] = "StudentProfile_alias1.StudentIdCode",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                StudentDocumentSQLQuery.BaseQuery_StudentDocumentListProfile,
                StudentDocumentSQLQuery.CountQuery_StudentDocumentListProfile,
                orderBy: "StudentDocument.Id",
                tableAlias: "StudentDocument",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<StudentDocumentListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateStudentDocument(StudentDocumentModel studentdocument)
        {
            studentdocument.CREATEDBY = _userInfo.UserId;
            studentdocument.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(StudentDocumentSQLQuery.Create, studentdocument);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create StudentDocument" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateStudentDocument(StudentDocumentModel studentdocument)
        {
            studentdocument.MODIFIEDBY = _userInfo.UserId;
            studentdocument.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(StudentDocumentSQLQuery.Update, studentdocument);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = studentdocument.ID,
                    Message = "Updated and actions applied successfully"
                };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update the student. Please check if the ID is valid" };

            }
        }

        #endregion

        #region DELETE

        public async Task<bool> DeleteStudentDocument(Int32 studentdocument)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(StudentDocumentSQLQuery.Delete, new { Id = studentdocument });
            return rows > 0;
        }

        #endregion

        #region Post & Put for StudentDocumentForm
        public async Task<CreationResponseModel<Int32>> CreateStudentDocumentForm(StudentDocumentModel studentdocument)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(StudentDocumentSQLQuery.CreateStudentDocumentForm, studentdocument);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateStudentDocumentForm(StudentDocumentModel studentdocument)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(StudentDocumentSQLQuery.UpdateStudentDocumentForm, studentdocument);
             return new CreationResponseModel<Int32>{Id=studentdocument.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<StudentDocumentReferenceResponse>> GetStudentDocumentReferencesAsync(Int32 studentdocumentId)
        {
            var allResponses = new List<StudentDocumentReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
