using Application.Modules.UserUIPreference.Commands;
using Entities.Models.Auth;
using Entities.Models.UI;
using Interfaces;
using MediatR;

namespace Application.Modules.UserUIPreference.Handler
{
    public class SaveUserUIPreferenceHandler(IUserUIPreference repository, IUserInfo userInfo)
        : IRequestHandler<SaveUserUIPreferenceCommand, UserUIPreferenceModel>
    {
        private readonly IUserUIPreference _repository = repository;
        private readonly IUserInfo _userInfo = userInfo;

        public async Task<UserUIPreferenceModel> Handle(SaveUserUIPreferenceCommand request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(request.Preference);

            var userId = _userInfo.UserId ?? 0;
            if (userId <= 0)
                throw new UnauthorizedAccessException("Authenticated user ID could not be resolved.");

            return await _repository.UpsertAsync(userId, request.Preference);
        }
    }
}
