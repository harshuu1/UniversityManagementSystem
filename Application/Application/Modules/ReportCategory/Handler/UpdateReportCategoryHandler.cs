using AutoMapper;
using Entities.Models.ReportCategory;
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.AppSetting.Commands.AppSettingCommands;
using static Application.Modules.ReportCategory.Commands.ReportCategoryCommands;

namespace Application.Modules.ReportCategory.Handler
{
    public class UpdateReportCategoryHandler(IReportCategory _repository, IMapper _mapper) : IRequestHandler<UpdateReportCategoryCommand, bool>
    {
        public async Task<bool> Handle(UpdateReportCategoryCommand request, CancellationToken cancellationToken)
        {
            // Check if category name already exists
            var existing = await _repository.GetByName(request.ReportCategory.Name);
            if (existing != null && existing.ID != request.ReportCategory.ID)
            {
                throw new ValidationException(
                    $"Report Category with name '{request.ReportCategory.Name}' already exists."
                );
            }
            var reportCategory = _mapper.Map<ReportCategoryModel>(request.ReportCategory);
            return await _repository.Update(reportCategory);
        }
    }
}
