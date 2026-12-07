using Entities.Models.UI;
using MediatR;

namespace Application.Modules.UserUIPreference.Queries
{
    public sealed record GetUserUIPreferenceQuery() : IRequest<UserUIPreferenceModel>;
}
