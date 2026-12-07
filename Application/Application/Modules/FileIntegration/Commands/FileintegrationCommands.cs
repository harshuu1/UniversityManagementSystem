using Entities.Models.FileIntegration;
using MediatR;
using DTOs.FileIntegrations;

namespace Application.Modules.FileIntegration.Commands
{
    //CREATE HEADER
    public sealed record CreateHeaderCommand(CreateHeaderDTO Config) : IRequest<int>;
    //CREATE DETAIL
    public sealed record CreateDetailConfigurationCommand(CreateDetailDTO DetailConfig) : IRequest<int>;

    //UPDATE  HEADER
    public sealed record UpdateHeaderCommand(UpdateHeaderDTO Config) : IRequest<int>;
    //UPDATE  DETAIL
    public sealed record UpdateDetailConfigurationCommand(CreateDetailDTO DetailConfig) : IRequest<int>;
    //DELETE DETAIL
    public sealed record DeleteDetailConfigurationCommand(int Id) : IRequest<bool>;
    //DELETE BYHEADERID
    public sealed record DeleteDetailConfigurationsByHeaderIdCommand(int HeaderId) : IRequest<bool>;
    //DELETE HEADER
    public sealed record DeleteHeaderCommand(int Id) : IRequest<bool>;
    //VALIDATE FILE EXISTS
    public sealed record ValidateFileExistsCommand(FileIntegrationHeaderModel Config) : IRequest<string>;
}