using Application.Modules.UserUIPreference.Queries;
using Entities.Models.Auth;
using Entities.Models.UI;
using Interfaces;
using MediatR;

namespace Application.Modules.UserUIPreference.Handler
{
    public class GetUserUIPreferenceHandler(IUserUIPreference repository, IUserInfo userInfo)
        : IRequestHandler<GetUserUIPreferenceQuery, UserUIPreferenceModel>
    {
        private readonly IUserUIPreference _repository = repository;
        private readonly IUserInfo _userInfo = userInfo;

        public async Task<UserUIPreferenceModel> Handle(GetUserUIPreferenceQuery request, CancellationToken cancellationToken)
        {
            var userId = _userInfo.UserId ?? 0;
            if (userId <= 0)
                throw new UnauthorizedAccessException("Authenticated user ID could not be resolved.");

            return await _repository.GetByUserIdAsync(userId);
        }
    }
}
