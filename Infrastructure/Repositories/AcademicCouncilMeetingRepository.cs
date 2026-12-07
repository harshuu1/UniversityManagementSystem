using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.AcademicCouncilMeeting;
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
using Application.Modules.AcademicCouncilMeeting.Queries;
using Entities.Models.Auth;

using DTOs.AcademicCouncilMeeting.List;
using Services.Helper;
namespace Repositories
{
    public class AcademicCouncilMeetingRepository(DbContext context, UserInfo userInfo) : IAcademicCouncilMeeting
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<AcademicCouncilMeetingModel?> GetAcademicCouncilMeetingById(Int32  academiccouncilmeeting)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<AcademicCouncilMeetingModel?>(AcademicCouncilMeetingSQLQuery.GetById, new { Id = academiccouncilmeeting });


                return result;
        }
        public async Task<List<AcademicCouncilMeetingModel>> GetAllAcademicCouncilMeeting()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<AcademicCouncilMeetingModel>(AcademicCouncilMeetingSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetAcademicCouncilMeeting(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AcademicCouncilMeeting.Id",
                ["UniversityId_University"] = "University_alias1.UniversityName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AcademicCouncilMeetingSQLQuery.BaseQuery,
                AcademicCouncilMeetingSQLQuery.CountQuery,
                orderBy: "AcademicCouncilMeeting.Id",
                tableAlias: "AcademicCouncilMeeting",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<AcademicCouncilMeetingModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetAcademicCouncilMeeting_AcademicCouncilMeetingListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AcademicCouncilMeeting.Id",
                ["UniversityId_University"] = "University_alias1.UniversityName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AcademicCouncilMeetingSQLQuery.BaseQuery_AcademicCouncilMeetingListProfile,
                AcademicCouncilMeetingSQLQuery.CountQuery_AcademicCouncilMeetingListProfile,
                orderBy: "AcademicCouncilMeeting.Id",
                tableAlias: "AcademicCouncilMeeting",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<AcademicCouncilMeetingListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateAcademicCouncilMeeting(AcademicCouncilMeetingModel academiccouncilmeeting)
        {
            academiccouncilmeeting.CREATEDBY = _userInfo.UserId;
            academiccouncilmeeting.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(AcademicCouncilMeetingSQLQuery.Create, academiccouncilmeeting);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create AcademicCouncilMeeting" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateAcademicCouncilMeeting(AcademicCouncilMeetingModel academiccouncilmeeting)
        {
            academiccouncilmeeting.MODIFIEDBY = _userInfo.UserId;
            academiccouncilmeeting.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(AcademicCouncilMeetingSQLQuery.Update, academiccouncilmeeting);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = academiccouncilmeeting.ID,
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

        public async Task<bool> DeleteAcademicCouncilMeeting(Int32 academiccouncilmeeting)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(AcademicCouncilMeetingSQLQuery.Delete, new { Id = academiccouncilmeeting });
            return rows > 0;
        }

        #endregion

        #region Post & Put for AcademicCouncilMeetingForm
        public async Task<CreationResponseModel<Int32>> CreateAcademicCouncilMeetingForm(AcademicCouncilMeetingModel academiccouncilmeeting)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(AcademicCouncilMeetingSQLQuery.CreateAcademicCouncilMeetingForm, academiccouncilmeeting);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateAcademicCouncilMeetingForm(AcademicCouncilMeetingModel academiccouncilmeeting)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(AcademicCouncilMeetingSQLQuery.UpdateAcademicCouncilMeetingForm, academiccouncilmeeting);
             return new CreationResponseModel<Int32>{Id=academiccouncilmeeting.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<AcademicCouncilMeetingReferenceResponse>> GetAcademicCouncilMeetingReferencesAsync(Int32 academiccouncilmeetingId)
        {
            var allResponses = new List<AcademicCouncilMeetingReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
