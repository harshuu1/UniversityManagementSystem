using Application.AuditResolver;
using AutoMapper;
using Entities.Models.SystemNotification;

namespace Mappings.SystemNotification
{
    public class SystemNotificationProfile : Profile
    {
        public SystemNotificationProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.SystemNotification.CardView.SystemNotificationCardViewProfileDTO, SystemNotificationModel>()
                .AfterMap<AuditResolver<DTOs.SystemNotification.CardView.SystemNotificationCardViewProfileDTO, SystemNotificationModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<SystemNotificationModel, DTOs.SystemNotification.List.SystemNotificationListProfileDTO>();

            #endregion
        }
    }
}
