using DTOs.EmailTemplate;
using DTOs.FieldDefination;
using Entities.Models.EmailTemplate;
using Entities.Models.Request;
using Entities.Models.Response;

namespace Interfaces
{
    public interface IEmailTemplate
    {
        public Task<List<GetAllTemplateDTO>> GetAll();
        public Task<Response> GetPagedListAsync(Request request);
        public Task<EmailTemplateDTO?> GetById(int id);
        Task<bool> IsEmailTemplateExistsAsync(string name, int id);
        public Task<int> Create(EmailTemplateModel emailTemplate);
        public Task<bool> Update(EmailTemplateModel emailTemplate);
        public Task<bool> Delete(int id);   
        Task<int> GetUsage(int emailTemplateId);
        Task ClearMappings(int emailTemplateId);

    }
}
