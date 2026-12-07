using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.CurriculumSubject;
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
using Application.Modules.CurriculumSubject.Queries;
using Entities.Models.Auth;

using DTOs.CurriculumSubject.List;
using Services.Helper;
namespace Repositories
{
    public class CurriculumSubjectRepository(DbContext context, UserInfo userInfo) : ICurriculumSubject
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<CurriculumSubjectModel?> GetCurriculumSubjectById(Int32  curriculumsubject)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<CurriculumSubjectModel?>(CurriculumSubjectSQLQuery.GetById, new { Id = curriculumsubject });


                return result;
        }
        public async Task<List<CurriculumSubjectModel>> GetAllCurriculumSubject()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<CurriculumSubjectModel>(CurriculumSubjectSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetCurriculumSubject(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "CurriculumSubject.Id",
                ["SubjectId_AcademicSubject"] = "AcademicSubject_alias1.SubjectName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                CurriculumSubjectSQLQuery.BaseQuery,
                CurriculumSubjectSQLQuery.CountQuery,
                orderBy: "CurriculumSubject.Id",
                tableAlias: "CurriculumSubject",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<CurriculumSubjectModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetCurriculumSubject_CurriculumSubjectListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "CurriculumSubject.Id",
                ["SubjectId_AcademicSubject"] = "AcademicSubject_alias1.SubjectName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                CurriculumSubjectSQLQuery.BaseQuery_CurriculumSubjectListProfile,
                CurriculumSubjectSQLQuery.CountQuery_CurriculumSubjectListProfile,
                orderBy: "CurriculumSubject.Id",
                tableAlias: "CurriculumSubject",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<CurriculumSubjectListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateCurriculumSubject(CurriculumSubjectModel curriculumsubject)
        {
            curriculumsubject.CREATEDBY = _userInfo.UserId;
            curriculumsubject.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(CurriculumSubjectSQLQuery.Create, curriculumsubject);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create CurriculumSubject" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateCurriculumSubject(CurriculumSubjectModel curriculumsubject)
        {
            curriculumsubject.MODIFIEDBY = _userInfo.UserId;
            curriculumsubject.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(CurriculumSubjectSQLQuery.Update, curriculumsubject);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = curriculumsubject.ID,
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

        public async Task<bool> DeleteCurriculumSubject(Int32 curriculumsubject)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(CurriculumSubjectSQLQuery.Delete, new { Id = curriculumsubject });
            return rows > 0;
        }

        #endregion

        #region Post & Put for CurriculumSubjectForm
        public async Task<CreationResponseModel<Int32>> CreateCurriculumSubjectForm(CurriculumSubjectModel curriculumsubject)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(CurriculumSubjectSQLQuery.CreateCurriculumSubjectForm, curriculumsubject);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateCurriculumSubjectForm(CurriculumSubjectModel curriculumsubject)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(CurriculumSubjectSQLQuery.UpdateCurriculumSubjectForm, curriculumsubject);
             return new CreationResponseModel<Int32>{Id=curriculumsubject.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<CurriculumSubjectReferenceResponse>> GetCurriculumSubjectReferencesAsync(Int32 curriculumsubjectId)
        {
            var allResponses = new List<CurriculumSubjectReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
