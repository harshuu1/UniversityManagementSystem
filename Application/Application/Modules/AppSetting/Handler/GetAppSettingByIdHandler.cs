using DTOs.AppSetting;
using Entities.Models.AppSetting;
using Interfaces;
using MediatR;
using static Application.Modules.AppSetting.Queries.AppSettingQueries;

namespace Application.Modules.AppSetting.Handler
{
    public class GetAppSettingByIdHandler(IAppSetting _repository) : IRequestHandler<GetAppSettingByIdQuery, AppSettingDTO?>
    {

        public async Task<AppSettingDTO?> Handle(GetAppSettingByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetById(request.Id);
        }
    }
}