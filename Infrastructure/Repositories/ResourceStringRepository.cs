using Application.Modules.ResourceString;
using Application.Modules.ResourceString.Queries;
using Dapper;
using DTOs.ResourceString;
using Entities.Models.Auth;
using Entities.Models.Request;
using Entities.Models.ResourceString;
using Entities.Models.Response;
using Interfaces;
using Services;
using static DapperDB.DapperDbContext;
using Language = Entities.Models.ResourceString.Language;

namespace Repositories
{
    public class ResourceStringRepository(DbContext context, UserInfo userInfo) : IResourceString
    {
        #region MEMBER VARIABLES
        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;
        #endregion

        #region GET 

        public async Task<List<ResourceStringModel>> GetAllFields()
        {
            using var conn = _context.CreateConnection();
            return (await conn.QueryAsync<ResourceStringModel>(ResourceStringSQLQuery.GetAllFields)).ToList();

        }

        public async Task<ResourceStringDto?> GetById(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<ResourceStringDto>(ResourceStringSQLQuery.GetById, new { Id = id });
        }

        public async Task<Response> GetPagedListAsync(Request request, int languageId = 0)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["resourceTypeName"] = "t.ResourceTypeName",
                ["languageName"] = "l.Name"
            };
            var param = new
            {
                skip = request.Skip,
                take = request.Take,
                languageId
            };
            string sql = GridQueryBuilder.BuildGetAllQuery(request, ResourceStringSQLQuery.BaseQuery, ResourceStringSQLQuery.CountQuery,tableAlias:"rs",fieldMappings:fieldMappings);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, param);
            var data = await multi.ReadAsync<ResourceStringGridDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }
        public async Task<List<ResourceTypeModel>> GetTypes()
        {
            using var connection = _context.CreateConnection();
            return (await connection.QueryAsync<ResourceTypeModel>(ResourceStringSQLQuery.GetTypeDropdown)).ToList();

        }
        public async Task<IEnumerable<Language>> GetLanguage()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Language>(ResourceStringSQLQuery.GetLanguageDropdown);
        }
        public async Task<ResourceStringModel?> GetByTypeAndResource(string TypeName, string resourceString, int languageId)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<ResourceStringModel>(
                ResourceStringSQLQuery.GetByTypeAndResource,
                new { TypeName, ResourceString = resourceString, LanguageId = languageId });
        }
        public async Task<int?> GetTypeIdByName(string typeName)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<int?>(
                ResourceStringSQLQuery.GetTypeIdByName,
                new { ResourceTypeName = typeName });
        }

        public async Task<bool> ExistsByResourceStringAsync(string resourcestring, int resourceTypeId, int? excludeId = null)
        {
            using var connection = _context.CreateConnection();
            var count = await connection.ExecuteScalarAsync<int>(ResourceStringSQLQuery.ExistsByResourceString, new { ResourceString = resourcestring, ResourceTypeId = resourceTypeId, ExcludeId = excludeId });
            return count > 0;
        }

       
        #endregion

        #region POST & PUT
        public async Task<int> Create(ResourceStringModel fields)
        {
            //fields.CREATEDBY = _userInfo.UserId;
            //fields.CREATEDDATE = DateTime.UtcNow;
            using var connection = _context.CreateConnection();
            return await connection.ExecuteScalarAsync<int>(ResourceStringSQLQuery.CreateField, fields);
        }

        public async Task<bool> Update(ResourceStringModel fields)
        {
            //fields.MODIFIEDBY = _userInfo.UserId;
            //fields.MODIFIEDDATE = DateTime.UtcNow;
            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(ResourceStringSQLQuery.UpdateField, fields);
            return rows > 0;
        }
        public async Task MarkLanguageAsUpdatedAsync(int? languageId)
        {
            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(ResourceStringSQLQuery.MarkLanguageAsUpdated, new { languageId });
        }

        #endregion

        #region DELETE
        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            int res = await connection.ExecuteAsync(ResourceStringSQLQuery.DeleteField, new { id });
            return res > 0;
        }

        #endregion
    }

}