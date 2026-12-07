using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ResearchPublication;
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
using Application.Modules.ResearchPublication.Queries;
using Entities.Models.Auth;

using DTOs.ResearchPublication.List;
using Services.Helper;
namespace Repositories
{
    public class ResearchPublicationRepository(DbContext context, UserInfo userInfo) : IResearchPublication
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ResearchPublicationModel?> GetResearchPublicationById(Int32  researchpublication)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<ResearchPublicationModel?>(ResearchPublicationSQLQuery.GetById, new { Id = researchpublication });


                return result;
        }
        public async Task<List<ResearchPublicationModel>> GetAllResearchPublication()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<ResearchPublicationModel>(ResearchPublicationSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetResearchPublication(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ResearchPublication.Id",
                ["FacultyId_FacultyMember"] = "FacultyMember_alias1.FullName",
                ["ResearchProjectId_ResearchProject"] = "ResearchProject_alias2.ProjectTitle",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ResearchPublicationSQLQuery.BaseQuery,
                ResearchPublicationSQLQuery.CountQuery,
                orderBy: "ResearchPublication.Id",
                tableAlias: "ResearchPublication",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ResearchPublicationModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetResearchPublication_ResearchPublicationListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ResearchPublication.Id",
                ["FacultyId_FacultyMember"] = "FacultyMember_alias1.FullName",
                ["ResearchProjectId_ResearchProject"] = "ResearchProject_alias2.ProjectTitle",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ResearchPublicationSQLQuery.BaseQuery_ResearchPublicationListProfile,
                ResearchPublicationSQLQuery.CountQuery_ResearchPublicationListProfile,
                orderBy: "ResearchPublication.Id",
                tableAlias: "ResearchPublication",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ResearchPublicationListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateResearchPublication(ResearchPublicationModel researchpublication)
        {
            researchpublication.CREATEDBY = _userInfo.UserId;
            researchpublication.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ResearchPublicationSQLQuery.Create, researchpublication);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ResearchPublication" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateResearchPublication(ResearchPublicationModel researchpublication)
        {
            researchpublication.MODIFIEDBY = _userInfo.UserId;
            researchpublication.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ResearchPublicationSQLQuery.Update, researchpublication);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = researchpublication.ID,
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

        public async Task<bool> DeleteResearchPublication(Int32 researchpublication)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(ResearchPublicationSQLQuery.Delete, new { Id = researchpublication });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ResearchPublicationForm
        public async Task<CreationResponseModel<Int32>> CreateResearchPublicationForm(ResearchPublicationModel researchpublication)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ResearchPublicationSQLQuery.CreateResearchPublicationForm, researchpublication);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateResearchPublicationForm(ResearchPublicationModel researchpublication)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ResearchPublicationSQLQuery.UpdateResearchPublicationForm, researchpublication);
             return new CreationResponseModel<Int32>{Id=researchpublication.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<ResearchPublicationReferenceResponse>> GetResearchPublicationReferencesAsync(Int32 researchpublicationId)
        {
            var allResponses = new List<ResearchPublicationReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
