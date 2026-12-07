using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.LibraryBook;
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
using Application.Modules.LibraryBook.Queries;
using Entities.Models.Auth;

using DTOs.LibraryBook.List;
using Services.Helper;
namespace Repositories
{
    public class LibraryBookRepository(DbContext context, UserInfo userInfo) : ILibraryBook
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<LibraryBookModel?> GetLibraryBookById(Int32  librarybook)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(LibraryBookSQLQuery.GetById, "LibraryBook", userPlantId) : LibraryBookSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<LibraryBookModel?>(sqlById, new { Id = librarybook, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<LibraryBookModel>> GetAllLibraryBook()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(LibraryBookSQLQuery.Get, "LibraryBook", userPlantId) : LibraryBookSQLQuery.Get;
               var result= await connection.QueryAsync<LibraryBookModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetLibraryBook(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "LibraryBook.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["DepartmentId_Department"] = "Department_alias2.DepartmentName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[LibraryBook].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                LibraryBookSQLQuery.BaseQuery,
                LibraryBookSQLQuery.CountQuery,
                orderBy: "LibraryBook.Id",
                tableAlias: "LibraryBook",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<LibraryBookModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetLibraryBook_LibraryBookListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "LibraryBook.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["DepartmentId_Department"] = "Department_alias2.DepartmentName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[LibraryBook].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                LibraryBookSQLQuery.BaseQuery_LibraryBookListProfile,
                LibraryBookSQLQuery.CountQuery_LibraryBookListProfile,
                orderBy: "LibraryBook.Id",
                tableAlias: "LibraryBook",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<LibraryBookListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateLibraryBook(LibraryBookModel librarybook)
        {
            librarybook.CREATEDBY = _userInfo.UserId;
            librarybook.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(librarybook, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(LibraryBookSQLQuery.Create, librarybook);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create LibraryBook" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateLibraryBook(LibraryBookModel librarybook)
        {
            librarybook.MODIFIEDBY = _userInfo.UserId;
            librarybook.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(LibraryBookSQLQuery.GetById, "LibraryBook", userPlantId), new { Id = librarybook.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(librarybook, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(LibraryBookSQLQuery.Update, librarybook);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = librarybook.ID,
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

        public async Task<bool> DeleteLibraryBook(Int32 librarybook)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(LibraryBookSQLQuery.Delete, "", userPlantId) : LibraryBookSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = librarybook, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for LibraryBookForm
        public async Task<CreationResponseModel<Int32>> CreateLibraryBookForm(LibraryBookModel librarybook)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(librarybook, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(LibraryBookSQLQuery.CreateLibraryBookForm, librarybook);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateLibraryBookForm(LibraryBookModel librarybook)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(LibraryBookSQLQuery.GetById, "LibraryBook", userPlantId), new { Id = librarybook.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(librarybook, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(LibraryBookSQLQuery.UpdateLibraryBookForm, librarybook);
             return new CreationResponseModel<Int32>{Id=librarybook.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<LibraryBookReferenceResponse>> GetLibraryBookAllControlReferencesAsync(Int32 librarybookId)
         {
             using var connection = _context.CreateConnection();
             var response = new LibraryBookReferenceResponse
             {
                LibraryBookId = librarybookId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("LibraryBookCopy","LibraryBookId","LibraryBook","BookTitle","Catalog Title","LibraryBookCopyForm"),
               ("LibraryCirculation","LibraryBookId","LibraryBook","BookTitle","Book Title","LibraryCirculationForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @librarybookId";

               var values = (await connection.QueryAsync<string>(sql, new { librarybookId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @librarybookId";

               var values = (await connection.QueryAsync<string>(sql, new { librarybookId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<LibraryBookReferenceResponse> { response };
         }
         private static void InitResponseBuckets(LibraryBookReferenceResponse response,string formName,string uiLabel)
         {
             if (!response.ChildTableNames.Contains(formName))
               response.ChildTableNames.Add(formName);

             if (!response.ParentFieldByTable.ContainsKey(formName))
               response.ParentFieldByTable[formName] = new List<string>();

             if (!response.ParentFieldByTable[formName].Contains(uiLabel))
               response.ParentFieldByTable[formName].Add(uiLabel);

             if (!response.NamesByTable.ContainsKey(formName))
               response.NamesByTable[formName] = new List<string>();
         }
        public async Task<IEnumerable<LibraryBookReferenceResponse>> GetLibraryBookReferencesAsync(Int32 librarybookId)
        {
            var allResponses = new List<LibraryBookReferenceResponse>();

            var checkboxResponses = await GetLibraryBookAllControlReferencesAsync(librarybookId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetLibraryBookAllControlReferencesAsync(librarybookId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
