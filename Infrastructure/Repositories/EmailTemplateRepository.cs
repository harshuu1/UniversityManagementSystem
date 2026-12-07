using Application.Modules.EmailTemplate.Queries;
using Dapper;
using DTOs.EmailTemplate;
using Entities.Models.EmailTemplate;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using Services;
using System.Data;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class EmailTemplateRepository(DbContext context) : IEmailTemplate
    {
        #region MEMBER VARIABLES
        private readonly DbContext _context = context;
        #endregion

        #region GET

        public async Task<List<GetAllTemplateDTO>> GetAll()
        {
            using var connection = _context.CreateConnection();
            var templates = await connection.QueryAsync<GetAllTemplateDTO>(EmailTemplateSQLQuery.GetAll);

            return templates.AsList();
        }

        public async Task<Response> GetPagedListAsync(Request request)
        {
            string sql  = GridQueryBuilder.BuildGetAllQuery(request, EmailTemplateSQLQuery.BaseQuery,EmailTemplateSQLQuery.CountQuery);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<GridEmailTemplateDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        public async Task<EmailTemplateDTO?> GetById(int id)
        {
            using var connection = _context.CreateConnection();
            //return await connection.QueryFirstOrDefaultAsync<EmailTemplateDTO>(EmailTemplateSQLQuery.GetById, new { id });
            using var multi = await connection.QueryMultipleAsync(
                EmailTemplateSQLQuery.GetById, new { id });

            var template = await multi.ReadSingleOrDefaultAsync<EmailTemplateDTO>();
            if (template == null) return null;

            template.DetailTableIds = (await multi.ReadAsync<int>()).ToList();
            template.DetailQueryIds = (await multi.ReadAsync<int>()).ToList();
            return template;
        }        


        /// Determines whether a EmailTemplate with the given name already exists.
        public async Task<bool> IsEmailTemplateExistsAsync(string name, int id)
        {
            using var connection = _context.CreateConnection();

            int count = await connection.ExecuteScalarAsync<int>(EmailTemplateSQLQuery.CheckEmailTemplateExists,new { Name = name, Id = id });

            return count > 0;
        }



        #endregion

        #region GetUsage    

        public async Task<int> GetUsage(int emailTemplateId)
        {
            using var connection = _context.CreateConnection();
            var counts = await connection.QueryAsync<int>(EmailTemplateSQLQuery.GetUsage,new { EmailTemplateId = emailTemplateId });
            return counts.Sum();
        }

        public async Task ClearMappings(int emailTemplateId)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync( EmailTemplateSQLQuery.ClearMappings,new { Id = emailTemplateId });
        }

        #endregion

        #region POST
        private async Task SaveDetailTablesAsync(EmailTemplateModel emailTemplate)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(EmailTemplateSQLQuery.DeleteByTemplateId,new { EmailTemplateId = emailTemplate.ID });           
            if (emailTemplate.HeaderTableId.HasValue && emailTemplate.DetailTableIds?.Any() == true)
            {
                await connection.ExecuteAsync(EmailTemplateSQLQuery.InsertEntity,emailTemplate.DetailTableIds
                        .Where(x => x > 0)             
                        .Distinct()
                        .Select(id => new
                        {
                            EmailTemplateId = emailTemplate.ID,
                            DetailTableId = id,
                            CreatedBy = emailTemplate.CREATEDBY,
                            CreatedDate = emailTemplate.CREATEDDATE
                        })
                );
            }
            if (emailTemplate.HeaderQueryId.HasValue && emailTemplate.DetailQueryIds?.Any() == true)
            {
                await connection.ExecuteAsync(EmailTemplateSQLQuery.InsertQuery,emailTemplate.DetailQueryIds
                        .Where(x => x > 0)            
                        .Distinct()
                        .Select(id => new
                        {
                            EmailTemplateId = emailTemplate.ID,
                            DetailQueryId = id,
                            CreatedBy = emailTemplate.CREATEDBY,
                            CreatedDate = emailTemplate.CREATEDDATE
                        })
                );
            }
        }

        public async Task<int> Create(EmailTemplateModel emailTemplate)
        {
            using var connection = _context.CreateConnection();
            emailTemplate.ID = await connection.ExecuteScalarAsync<int>(EmailTemplateSQLQuery.Create, emailTemplate);
            await SaveDetailTablesAsync(emailTemplate);
            return emailTemplate.ID;
        }
        public async Task<bool> Update(EmailTemplateModel emailTemplate)
        {
            using var connection = _context.CreateConnection();
            int rows= await connection.ExecuteAsync(EmailTemplateSQLQuery.Update, emailTemplate);
            await SaveDetailTablesAsync(emailTemplate);
            return rows > 0;
        }

        #endregion

        #region DELETE
        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            int res = await connection.ExecuteAsync(EmailTemplateSQLQuery.Delete, new { id });
            return res > 0;
        }
        #endregion
    }
}

