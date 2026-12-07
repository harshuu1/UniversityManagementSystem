using Entities.Models.UI;
using MediatR;

namespace Application.Modules.UserUIPreference.Commands
{
    public sealed record SaveUserUIPreferenceCommand(UserUIPreferenceModel Preference) : IRequest<UserUIPreferenceModel>;
}
