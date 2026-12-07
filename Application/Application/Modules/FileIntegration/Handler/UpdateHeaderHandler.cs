using Application.Modules.FileIntegration.Commands;
using AutoMapper;
using Entities.Models.FileIntegration;
using Interfaces;
using MediatR;
using Microsoft.VisualBasic;
using Services;

public class UpdateHeaderHandler(IFileIntegration _repository, IRecurrenceService _recurrenceService, IMediator _mediator, IFileIntegrationValidationService fileIntegrationValidationService, IMapper mapper) : IRequestHandler<UpdateHeaderCommand, int>
{
    private readonly IMapper _mapper = mapper;

    public async Task<int> Handle(UpdateHeaderCommand request, CancellationToken cancellationToken)
    {
        bool isDuplicate = await _repository.ValidateDuplicateName(request.Config.Name, request.Config.ID);
        if (isDuplicate)
        {
            throw new InvalidOperationException(
                $"An integration with the name '{request.Config.Name}' already exists.");
        }

        var Validation = _mapper.Map<FileIntegrationHeaderModel>(request.Config);
        //// Existing header validation
        var validationMsg = await fileIntegrationValidationService.
            ValidateHeaderConfiguration(Validation);

        if (!string.IsNullOrEmpty(validationMsg))
        {
            throw new ArgumentException(validationMsg);
        }

        if(request.Config.SFTPFolder!=null)
        {
            request.Config.SFTPFolder = request.Config.SFTPFolder.Trim().TrimEnd('/');

            if (!request.Config.SFTPFolder.StartsWith("/"))
                request.Config.SFTPFolder = "/" + request.Config.SFTPFolder;
        }
       

        if (request.Config.StartDate.HasValue)
        {
            if (string.IsNullOrWhiteSpace(request.Config.RecurrenceRule))
            {
                throw new ArgumentException("Recurrence rule is required.", nameof(request.Config.RecurrenceRule));
            }
            request.Config.RecurrenceRuleForProcess = _recurrenceService.GenerateRecurrenceRuleForProcess(
            request.Config.StartDate,
            request.Config.EndDate,
            request.Config.RecurrenceRule
            );
        }

        FileIntegrationHeaderModel Update = _mapper.Map<FileIntegrationHeaderModel>(request.Config);


        if (request.Config.DirectionType == 1 && !string.IsNullOrEmpty(request.Config.FileName))
        {
            var fileValidationMsg = await _mediator.Send(
                new ValidateFileExistsCommand(Update),
                cancellationToken);

            if (!string.IsNullOrEmpty(fileValidationMsg))
            {
                throw new ArgumentException(fileValidationMsg);
            }
        }


        return await _repository.UpdateHeader(Update);
    }
}