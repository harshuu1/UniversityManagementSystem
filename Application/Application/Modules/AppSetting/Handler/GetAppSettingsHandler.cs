using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.AppSetting.Queries.AppSettingQueries;

namespace Application.Modules.AppSetting.Handler
{
    public class GetAppSettingsHandler(IAppSetting repository) : IRequestHandler<GetAppSettingsQuery, Response>
    {
        private readonly IAppSetting _repository = repository;

        public async Task<Response> Handle(GetAppSettingsQuery request, CancellationToken cancellationToken)
        {
            var response = await _repository.GetPagedListAsync(request.Request);
            return response;
        }
    }
}