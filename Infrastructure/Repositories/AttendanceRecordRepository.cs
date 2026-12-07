using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.AttendanceRecord;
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
using Application.Modules.AttendanceRecord.Queries;
using Entities.Models.Auth;

using DTOs.AttendanceRecord.List;
using Services.Helper;
namespace Repositories
{
    public class AttendanceRecordRepository(DbContext context, UserInfo userInfo) : IAttendanceRecord
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<AttendanceRecordModel?> GetAttendanceRecordById(Int32  attendancerecord)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(AttendanceRecordSQLQuery.GetById, "AttendanceRecord", userPlantId) : AttendanceRecordSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<AttendanceRecordModel?>(sqlById, new { Id = attendancerecord, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<AttendanceRecordModel>> GetAllAttendanceRecord()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(AttendanceRecordSQLQuery.Get, "AttendanceRecord", userPlantId) : AttendanceRecordSQLQuery.Get;
               var result= await connection.QueryAsync<AttendanceRecordModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetAttendanceRecord(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AttendanceRecord.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
                ["SubjectId_AcademicSubject"] = "AcademicSubject_alias3.SubjectName",
                ["FacultyId_FacultyMember"] = "FacultyMember_alias4.FullName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[AttendanceRecord].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AttendanceRecordSQLQuery.BaseQuery,
                AttendanceRecordSQLQuery.CountQuery,
                orderBy: "AttendanceRecord.Id",
                tableAlias: "AttendanceRecord",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<AttendanceRecordModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetAttendanceRecord_AttendanceRecordListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AttendanceRecord.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
                ["SubjectId_AcademicSubject"] = "AcademicSubject_alias3.SubjectName",
                ["FacultyId_FacultyMember"] = "FacultyMember_alias4.FullName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[AttendanceRecord].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AttendanceRecordSQLQuery.BaseQuery_AttendanceRecordListProfile,
                AttendanceRecordSQLQuery.CountQuery_AttendanceRecordListProfile,
                orderBy: "AttendanceRecord.Id",
                tableAlias: "AttendanceRecord",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<AttendanceRecordListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateAttendanceRecord(AttendanceRecordModel attendancerecord)
        {
            attendancerecord.CREATEDBY = _userInfo.UserId;
            attendancerecord.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(attendancerecord, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(AttendanceRecordSQLQuery.Create, attendancerecord);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create AttendanceRecord" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateAttendanceRecord(AttendanceRecordModel attendancerecord)
        {
            attendancerecord.MODIFIEDBY = _userInfo.UserId;
            attendancerecord.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(AttendanceRecordSQLQuery.GetById, "AttendanceRecord", userPlantId), new { Id = attendancerecord.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(attendancerecord, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(AttendanceRecordSQLQuery.Update, attendancerecord);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = attendancerecord.ID,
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

        public async Task<bool> DeleteAttendanceRecord(Int32 attendancerecord)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(AttendanceRecordSQLQuery.Delete, "", userPlantId) : AttendanceRecordSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = attendancerecord, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for AttendanceRecordForm
        public async Task<CreationResponseModel<Int32>> CreateAttendanceRecordForm(AttendanceRecordModel attendancerecord)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(attendancerecord, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(AttendanceRecordSQLQuery.CreateAttendanceRecordForm, attendancerecord);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateAttendanceRecordForm(AttendanceRecordModel attendancerecord)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(AttendanceRecordSQLQuery.GetById, "AttendanceRecord", userPlantId), new { Id = attendancerecord.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(attendancerecord, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(AttendanceRecordSQLQuery.UpdateAttendanceRecordForm, attendancerecord);
             return new CreationResponseModel<Int32>{Id=attendancerecord.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<AttendanceRecordReferenceResponse>> GetAttendanceRecordReferencesAsync(Int32 attendancerecordId)
        {
            var allResponses = new List<AttendanceRecordReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
