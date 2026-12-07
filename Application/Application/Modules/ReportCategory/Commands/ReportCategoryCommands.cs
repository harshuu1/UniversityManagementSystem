using Entities.Models.AppSetting;
using Entities.Models.ReportCategory;
using MediatR;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTOs.ReportCategory;

namespace Application.Modules.ReportCategory.Commands
{

    public class ReportCategoryCommands
    {
        // Create ReportCategory
        public sealed record CreateReportCategoryCommand(ReportCategoryDto ReportCategory) : IRequest<int>;
        // Update ReportCategory
        public sealed record UpdateReportCategoryCommand(ReportCategoryDto ReportCategory) : IRequest<bool>;
        // Delete ReportCategory
        public sealed record DeleteReportCategoryCommand(int Id) : IRequest<bool>;
    }
}
