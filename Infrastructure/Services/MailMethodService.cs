using Dapper;
using Entities.Enums;
using static DapperDB.DapperDbContext;

namespace Services
{
    public class MailMethodService(DbContext context, MailService mailService)
    {
        private readonly DbContext _context = context;
        private readonly MailService _mailService = mailService;
        public static readonly string AdminSchema = DatabaseSchema.Admin.ToString();

        private static readonly string EmailBodyByTemplateIdSql =
            $"SELECT TOP 1 Body FROM [{AdminSchema}].EmailTemplate WHERE Id = @Id";

        private static readonly string GetAllEmailsByRoleSql =
            $@"SELECT STRING_AGG(AU.Email, ',')
              FROM [{AdminSchema}].AppUser AU
              WHERE AU.Email IS NOT NULL
                AND AU.RoleId IN (
                    SELECT TRY_CAST(value AS INT)
                    FROM STRING_SPLIT(@EmailRoleId, ',')
                )";
        //Get Email Body By TemplateId
        public async Task<string?> GetEmailBodyByTemplateId(int templateId)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<string>(EmailBodyByTemplateIdSql, new { Id = templateId });
        }

        //Get All  emails 
        public async Task<string> GetAllEmailsByRole(string roleIds)
        {
            using var connection = _context.CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync<string>(GetAllEmailsByRoleSql, new { EmailRoleId = roleIds });
            return result ?? string.Empty;
        }

        public async Task SendEmailByTemplateAsync(int templateId, string roleIds, string subject, bool isIndividual, List<string>? attachments = null)
        {
            var body = await GetEmailBodyByTemplateId(templateId);
            if (string.IsNullOrWhiteSpace(body))
                return;

            var emails = await GetAllEmailsByRole(roleIds);
            if (string.IsNullOrWhiteSpace(emails))
                return;

            await _mailService.SendTemplateEmailAsync(subject, body, emails, isIndividual, attachments);
        }
        private static readonly string GetTemplateInfoSql =
            $@"SELECT ET.Body, 
                      ET.HeaderQueryId,
                      ET.HeaderTableId,
                      PQ.Name AS QueryName,
                      STRING_AGG(DQ.Name, ',') AS DetailQueryNames
               FROM [{AdminSchema}].EmailTemplate ET
               LEFT JOIN [{AdminSchema}].PredefinedQueries PQ ON ET.HeaderQueryId = PQ.Id
               LEFT JOIN [{AdminSchema}].EmailTemplateDetailTables ETDT ON ETDT.EmailTemplateId = ET.ID
               LEFT JOIN [{AdminSchema}].PredefinedQueries DQ ON ETDT.DetailQueryId = DQ.Id
               WHERE ET.Id = @Id
               GROUP BY ET.Body, ET.HeaderQueryId, ET.HeaderTableId, PQ.Name";

        public async Task<(string? Body, string? Type, string? QueryName, List<string> DetailQueryNames)> GetTemplateInfoAsync(int templateId)
        {
            using var connection = _context.CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync(GetTemplateInfoSql, new { Id = templateId });
            if (result == null) return (null, null, null, []);

            string templateType = (result.HeaderQueryId != null) ? "PredefinedQuery" : "Entity";

            List<string> detailQueryNames = [];
            if (result.DetailQueryNames is string dqn && !string.IsNullOrWhiteSpace(dqn))
                detailQueryNames = [.. dqn.Split(',', StringSplitOptions.RemoveEmptyEntries)];

            return (result.Body, templateType, result.QueryName, detailQueryNames);
        }
    }
}
