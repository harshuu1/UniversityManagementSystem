using DTOs.XmlIntegration;
using Entities.Models.Response;
using Entities.Models.XmlIntegration;

namespace Interfaces
{
    public interface IXmlIntegrationRepository
    {
        Task<int> SaveHeader(XmlIntegration entity);
        Task<int> UpdateHeader(XmlIntegration entity);
        Task<int> SaveDetail(XmlIntegrationDetail detailConfig);
        Task<IEnumerable<XmlIntegrationDto>> GetAllAsync();
        Task<Response> GetXMLIntegration(Entities.Models.Request.Request request);
        Task<XmlIntegrationDto> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
        Task<List<XmlIntegrationDetailDTO>> GetAllDetails();
        Task<Response> GetDetailConfigurations(Entities.Models.Request.Request request, int headerId);
        Task<string> DeleteDetail(int id);
        Task<int> DeleteDetailByHeaderConfiguration(int HeaderConfigurationID);        Task<List<XmlIntegrationDetailDTO>> GetXmlDetailById(int headerConfigurationId);
        Task<IEnumerable<FieldDto>> GetFieldsByTableId(int tableId);
        Task<IEnumerable<EntityDto>> GetEntity();
        Task<IEnumerable<DetailTableDto>> GetDetailTable(int tableId);
        Task<XmlIntegrationDto> GetEntityByIdAsync(int headerId);
        Task<IEnumerable<DetailEntityDto>> GetDetailEntityByheaderId(int headerId);
        Task<int> CheckDuplicateNameAsync(string name, int id = 0);
    }
}