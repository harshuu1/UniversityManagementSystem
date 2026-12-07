using Application.Modules.Link.Queries;
using Dapper;
using DTOs.Link;
using Entities.Models.Link;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using Services;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class LinkRepository(DbContext context) : ILink
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        #endregion

        #region GET

        public async Task<List<LinkModel>> GetAll()
        {
            using var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<LinkModel>(LinkSQLQuery.GetAll);
            return result.ToList();
        }

        public async Task<Response> GetPagedListAsync(Request request)
        {
            string sql = GridQueryBuilder.BuildGetAllQuery(request,LinkSQLQuery.BaseQuery,LinkSQLQuery.CountQuery);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<LinkDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        public async Task<LinkDto?> GetById(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<LinkDto>(LinkSQLQuery.GetById, new { Id = id });
        }

       
        public async Task<List<LinkModel>> GetDashboard(int id)
        {
            using var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<LinkModel>( LinkSQLQuery.GetDashboard,new { Id = id });

            return result.ToList();
        }

        public async Task<List<object>> GetUsage(int linkId)
        {
            using var connection = _context.CreateConnection();

            var list = (await connection.QueryAsync(LinkSQLQuery.GetUsage,new { LinkId = linkId })).Cast<object>().ToList();

            int maxVisible = 3;
            if (list.Count > maxVisible)
            {
                int remaining = list.Count - maxVisible;
                var visibleList = list.Take(maxVisible).ToList();

                visibleList.Add(new
                {
                    Id = (int?)null,
                    DashboardProfileName = $"+{remaining} more...",
                    LinkId = linkId
                });

                return visibleList.Cast<object>().ToList();
            }

            return list.Cast<object>().ToList();
        }

        /// Determines whether a Link with the given name already exists.
        public async Task<bool> IsLinkExistsAsync(string name, int id)
        {
            using var connection = _context.CreateConnection();

            int count = await connection.ExecuteScalarAsync<int>(LinkSQLQuery.CheckLinkExists,new { Name = name, Id = id });

            return count > 0;
        }



        #endregion

        #region POST & PUT

        public async Task<int> Create(LinkModel formLink)
        {
            //formLink.CREATEDBY = _userInfo.UserId;
            //formLink.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();

            // Return new Link ID
            int newId = await connection.ExecuteScalarAsync<int>( LinkSQLQuery.Create, formLink );

            return newId;
        }

        public async Task<bool> Update(LinkModel formLink)
        {          
            //formLink.MODIFIEDBY = _userInfo.UserId;
            //formLink.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();

            int rows = await connection.ExecuteAsync(LinkSQLQuery.UpdateLink, formLink);
            return rows > 0;
        }


        #endregion

        #region DELETE

        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();

            int rows = await connection.ExecuteAsync( LinkSQLQuery.Delete, new { Id = id } );

            return rows > 0;
        }

        #endregion

    }
}
