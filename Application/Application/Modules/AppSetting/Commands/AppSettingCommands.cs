using DTOs.AppSetting;
using MediatR;

namespace Application.Modules.AppSetting.Commands
{
    public class AppSettingCommands
    {
        // Create AppSetting
        public sealed record CreateAppSettingCommand(AppSettingDTO AppSetting) : IRequest<int>;
        // Update AppSetting
        public sealed record UpdateAppSettingCommand(AppSettingDTO AppSetting) : IRequest<bool>;
        // Delete AppSetting
        public sealed record DeleteAppSettingCommand(int Id) : IRequest<bool>;
    }
}