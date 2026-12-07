using DTOs.AppSetting;
using Entities.Models.AppSetting;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.AppSetting.Queries
{
    public class AppSettingQueries
    {
        // Get AppSetting By Id
        public sealed record GetAppSettingByIdQuery(int Id) : IRequest<AppSettingDTO>;
        // Get All AppSettings (Server Side Pagination) 
        public sealed record GetAppSettingsQuery(Request Request) : IRequest<Response>;
    }
}