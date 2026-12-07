using Application.Modules.ReportCategory.Queries;
using Dapper;
using DTOs.ReportCategory;
using Entities.Models.ReportCategory;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using Services;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class ReportCategoryRepository(DbContext _context) : IReportCategory
    {

        #region GET
        public async Task<ReportCategoryModel?> GetByName(string? name)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<ReportCategoryModel>(
                ReportCategorySQLQuery.CheckExistingName,
                new { Name = name });

        }
        public async Task<IEnumerable<ReportCategoryDto>> GetAll()
        {
            using var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<ReportCategoryDto>(ReportCategorySQLQuery.GetAll);
            return result;
        }

        public async Task<IEnumerable<ParentCategoryDto>> GetParentCategories(int? currentId = null)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<ParentCategoryDto>(ReportCategorySQLQuery.GetParentCategories(currentId), new { currentId });
        }


        public async Task<Response> GetPagedListAsync(Request request)
        {
            string sql = GridQueryBuilder.BuildGetAllQuery(request, ReportCategorySQLQuery.BaseQuery, ReportCategorySQLQuery.CountQuery,"rc.id");
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<ReportCategoryDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }


        public async Task<ReportCategoryDto?> GetById(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<ReportCategoryDto>(
                ReportCategorySQLQuery.GetById, new { id });

        }


        public async Task<List<Dictionary<string, object>>> GetCategoryUsage(int categoryId)
        {
            using var connection = _context.CreateConnection();
            var result = await connection.QueryAsync(ReportCategorySQLQuery.GetCategoryUsage, new { CategoryId = categoryId });

            return result
                .Select(row => ((IDictionary<string, object>)row)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value))
                .ToList();
        }
        #endregion

        #region POST & PUT 
        public async Task<int> Create(ReportCategoryModel report)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleAsync<int>(ReportCategorySQLQuery.Create, report);
        }

        public async Task<bool> Update(ReportCategoryModel report)
        {
            int Id=report.ID;  
            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(ReportCategorySQLQuery.Update, report);
            return rows > 0;
        }
        #endregion

        #region DELETE
        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open(); 
            using var transaction = connection.BeginTransaction();

            try
            {
                //Clear parent-child relation
                await connection.ExecuteAsync(ReportCategorySQLQuery.ClearParentChildRelation,new { Id = id },transaction);

                //Delete parent category
                int rows = await connection.ExecuteAsync(ReportCategorySQLQuery.Delete, new { Id = id },transaction);

                transaction.Commit();
                return rows > 0;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        #endregion

    }
}