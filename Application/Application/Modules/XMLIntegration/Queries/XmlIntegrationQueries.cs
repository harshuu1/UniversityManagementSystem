using DTOs.XmlIntegration;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using Entities.Models;

namespace Application.Modules.XMLIntegration.Queries
{
    public class XmlIntegrationQueries
    {
        public sealed record GetXmlIntegrationByIdQuery(int Id) : IRequest<XmlIntegrationDto>;
        public sealed record GetEntityByIdQuery(int Id) : IRequest<XmlIntegrationDto>;
        public sealed record GetdetailEntityByIdQuery(int Id) : IRequest<IEnumerable<DetailEntityDto>>;
        public sealed record GetXmlDetailByIdQuery(int headerConfigurationId) : IRequest<List<XmlIntegrationDetailDTO>>;       
        public sealed record GetFieldsByTableIdForIntegrationQuery(int tableId) : IRequest<IEnumerable<FieldDto>>;
        public sealed record GetDetailConfigurationsXmlIntegrationQuery(Request Request, int headerId) : IRequest<Response>;
        public sealed record GetDetailTableQuery(int TableId) : IRequest<IEnumerable<DetailTableDto>>;
        public sealed record GetXmlIntegrationQuery(Request Request) : IRequest<Response>;
        public sealed record GetAllXmlIntegrationQuery() : IRequest<IEnumerable<XmlIntegrationDto>>;
        public sealed record GetDetailXmlIntegrationQuery() : IRequest<List<XmlIntegrationDetailDTO>>;
        public sealed record GetEntityForIntegrationQuery() : IRequest<IEnumerable<EntityDto>>;
    }
}