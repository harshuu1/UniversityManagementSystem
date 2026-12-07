using DTOs.Link;
using Entities.Models.Link;
using Entities.Models.Request;
using Entities.Models.Response;

namespace Interfaces
{
    public interface ILink
    {
        Task<int> Create(LinkModel formLink);
        Task<LinkDto?> GetById(int id);
        Task<Response> GetPagedListAsync(Request request);
        Task<List<LinkModel>> GetAll();
        Task<List<LinkModel>> GetDashboard(int id);
        Task<List<object>> GetUsage(int linkId);
        Task<bool> IsLinkExistsAsync(string name, int id);
        Task<bool> Update(LinkModel formLink);
        Task<bool> Delete(int id);

    }
}

