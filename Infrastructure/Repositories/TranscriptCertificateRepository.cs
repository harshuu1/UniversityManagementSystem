using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.TranscriptCertificate;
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
using Application.Modules.TranscriptCertificate.Queries;
using Entities.Models.Auth;

using DTOs.TranscriptCertificate.List;
using Services.Helper;
namespace Repositories
{
    public class TranscriptCertificateRepository(DbContext context, UserInfo userInfo) : ITranscriptCertificate
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<TranscriptCertificateModel?> GetTranscriptCertificateById(Int32  transcriptcertificate)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<TranscriptCertificateModel?>(TranscriptCertificateSQLQuery.GetById, new { Id = transcriptcertificate });


                return result;
        }
        public async Task<List<TranscriptCertificateModel>> GetAllTranscriptCertificate()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<TranscriptCertificateModel>(TranscriptCertificateSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetTranscriptCertificate(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "TranscriptCertificate.Id",
                ["StudentId_StudentProfile"] = "StudentProfile_alias1.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                TranscriptCertificateSQLQuery.BaseQuery,
                TranscriptCertificateSQLQuery.CountQuery,
                orderBy: "TranscriptCertificate.Id",
                tableAlias: "TranscriptCertificate",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<TranscriptCertificateModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetTranscriptCertificate_TranscriptCertificateListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "TranscriptCertificate.Id",
                ["StudentId_StudentProfile"] = "StudentProfile_alias1.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                TranscriptCertificateSQLQuery.BaseQuery_TranscriptCertificateListProfile,
                TranscriptCertificateSQLQuery.CountQuery_TranscriptCertificateListProfile,
                orderBy: "TranscriptCertificate.Id",
                tableAlias: "TranscriptCertificate",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<TranscriptCertificateListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateTranscriptCertificate(TranscriptCertificateModel transcriptcertificate)
        {
            transcriptcertificate.CREATEDBY = _userInfo.UserId;
            transcriptcertificate.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(TranscriptCertificateSQLQuery.Create, transcriptcertificate);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create TranscriptCertificate" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateTranscriptCertificate(TranscriptCertificateModel transcriptcertificate)
        {
            transcriptcertificate.MODIFIEDBY = _userInfo.UserId;
            transcriptcertificate.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(TranscriptCertificateSQLQuery.Update, transcriptcertificate);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = transcriptcertificate.ID,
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

        public async Task<bool> DeleteTranscriptCertificate(Int32 transcriptcertificate)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(TranscriptCertificateSQLQuery.Delete, new { Id = transcriptcertificate });
            return rows > 0;
        }

        #endregion

        #region Post & Put for TranscriptCertificateForm
        public async Task<CreationResponseModel<Int32>> CreateTranscriptCertificateForm(TranscriptCertificateModel transcriptcertificate)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(TranscriptCertificateSQLQuery.CreateTranscriptCertificateForm, transcriptcertificate);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateTranscriptCertificateForm(TranscriptCertificateModel transcriptcertificate)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(TranscriptCertificateSQLQuery.UpdateTranscriptCertificateForm, transcriptcertificate);
             return new CreationResponseModel<Int32>{Id=transcriptcertificate.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<TranscriptCertificateReferenceResponse>> GetTranscriptCertificateReferencesAsync(Int32 transcriptcertificateId)
        {
            var allResponses = new List<TranscriptCertificateReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
