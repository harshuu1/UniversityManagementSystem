using Application.AuditResolver;
using AutoMapper;
using DTOs.Notification;
using Entities.Models.Notification;

namespace Mappings.Notification
{
    public class NotificationProfile : Profile
    {
        public NotificationProfile()
        {
            #region POST & PUT Dto Mapping

            //mapping of original model with create and update dto
            CreateMap<NotificationDto, NotificationModel>()
                .AfterMap<AuditResolver<NotificationDto, NotificationModel>>();

            #endregion

        }
    }
}
