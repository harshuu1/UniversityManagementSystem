using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.SystemNotification;
using DTOs.SystemNotification;

namespace Interfaces
    {
    public interface ISystemNotification
    {
        Task<Response>GetSystemNotification(Request request);
        Task<List<SystemNotificationModel>> GetAllSystemNotification();
        Task<SystemNotificationModel?> GetSystemNotificationById(Int32 id);
        Task<Response> GetSystemNotification_SystemNotificationListProfile(Request request);
        Task<IEnumerable<SystemNotificationReferenceResponse>> GetSystemNotificationReferencesAsync(Int32 systemnotificationId);
        Task<CreationResponseModel<Int32>>CreateSystemNotification(SystemNotificationModel systemnotification);
        Task<CreationResponseModel<Int32>>UpdateSystemNotification(SystemNotificationModel systemnotification);
        Task<bool>DeleteSystemNotification(Int32 id);

        // Campus Mapping Methods
        Task DeleteSystemNotification_TargetCampusesMappingsBySystemNotificationId(Int32 systemnotificationId);
        Task SaveSystemNotification_TargetCampusesMappings(List<SystemNotification_TargetCampusesModel> mappings);

        Task<CreationResponseModel<Int32>>CreateSystemNotificationForm(SystemNotificationModel systemnotification);
        Task<CreationResponseModel<Int32>>UpdateSystemNotificationForm(SystemNotificationModel systemnotification);
    }
}
