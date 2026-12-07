using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Entities.Models.Report;
using Entities.Models.ReportCategory;
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using static Application.Modules.ReportCategory.Commands.ReportCategoryCommands;

namespace Application.Modules.ReportCategory.Handler
{
    public class CreateReportCategoryHandler(IReportCategory _repository,IMapper _mapper) : IRequestHandler<CreateReportCategoryCommand, int>
    {

        public async Task<int> Handle(CreateReportCategoryCommand request, CancellationToken cancellationToken)
        {
            // Check if category name already exists
            var existing = await _repository.GetByName(request.ReportCategory.Name);

            if (existing != null)
            {
                throw new ValidationException(
                    $"Report Category with name '{request.ReportCategory.Name}' already exists."
                );
            }
            var reportCategory = _mapper.Map<ReportCategoryModel>(request.ReportCategory);

            return await _repository.Create(reportCategory);
        }
    }
}
