using AutoMapper;
using Entities.Models;
using Entities.Models.Auth;

namespace Application.AuditResolver
{
    public class AuditResolver<TSource, TDestination>(UserInfo userInfo) : IMappingAction<TSource, TDestination> where TDestination : CommonFields
    {
        private readonly IUserInfo _userInfo = userInfo;

        public void Process(TSource source, TDestination destination, ResolutionContext context)
        {
            var id = destination.GetType().GetProperty("ID");

            bool isCreate = id != null && Convert.ToInt32(id.GetValue(destination) ?? 0) == 0;
            if (isCreate)
            {
                // CREATE case
                destination.CREATEDBY = _userInfo.UserId;
                destination.CREATEDDATE = DateTime.UtcNow;
            }
            else
            {
                // UPDATE case
                destination.MODIFIEDBY = _userInfo.UserId;
                destination.MODIFIEDDATE = DateTime.UtcNow;
            }
        }


    }

}


