using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.AlumniProfile;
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
using Application.Modules.AlumniProfile.Queries;
using Entities.Models.Auth;

using DTOs.AlumniProfile.List;
using Services.Helper;
namespace Repositories
{
    public class AlumniProfileRepository(DbContext context, UserInfo userInfo) : IAlumniProfile
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<AlumniProfileModel?> GetAlumniProfileById(Int32  alumniprofile)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<AlumniProfileModel?>(AlumniProfileSQLQuery.GetById, new { Id = alumniprofile });


                return result;
        }
        public async Task<List<AlumniProfileModel>> GetAllAlumniProfile()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<AlumniProfileModel>(AlumniProfileSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetAlumniProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AlumniProfile.Id",
                ["ProgramId_AcademicProgram"] = "AcademicProgram_alias1.ProgramName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AlumniProfileSQLQuery.BaseQuery,
                AlumniProfileSQLQuery.CountQuery,
                orderBy: "AlumniProfile.Id",
                tableAlias: "AlumniProfile",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<AlumniProfileModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetAlumniProfile_AlumniProfileListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AlumniProfile.Id",
                ["ProgramId_AcademicProgram"] = "AcademicProgram_alias1.ProgramName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AlumniProfileSQLQuery.BaseQuery_AlumniProfileListProfile,
                AlumniProfileSQLQuery.CountQuery_AlumniProfileListProfile,
                orderBy: "AlumniProfile.Id",
                tableAlias: "AlumniProfile",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<AlumniProfileListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateAlumniProfile(AlumniProfileModel alumniprofile)
        {
            alumniprofile.CREATEDBY = _userInfo.UserId;
            alumniprofile.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(AlumniProfileSQLQuery.Create, alumniprofile);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create AlumniProfile" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateAlumniProfile(AlumniProfileModel alumniprofile)
        {
            alumniprofile.MODIFIEDBY = _userInfo.UserId;
            alumniprofile.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(AlumniProfileSQLQuery.Update, alumniprofile);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = alumniprofile.ID,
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

        public async Task<bool> DeleteAlumniProfile(Int32 alumniprofile)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(AlumniProfileSQLQuery.Delete, new { Id = alumniprofile });
            return rows > 0;
        }

        #endregion

        #region Post & Put for AlumniProfileForm
        public async Task<CreationResponseModel<Int32>> CreateAlumniProfileForm(AlumniProfileModel alumniprofile)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(AlumniProfileSQLQuery.CreateAlumniProfileForm, alumniprofile);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateAlumniProfileForm(AlumniProfileModel alumniprofile)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(AlumniProfileSQLQuery.UpdateAlumniProfileForm, alumniprofile);
             return new CreationResponseModel<Int32>{Id=alumniprofile.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<AlumniProfileReferenceResponse>> GetAlumniProfileReferencesAsync(Int32 alumniprofileId)
        {
            var allResponses = new List<AlumniProfileReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
