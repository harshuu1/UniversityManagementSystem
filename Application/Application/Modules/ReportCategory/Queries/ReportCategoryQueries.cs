using DTOs.ReportCategory;
using Entities.Models.AppSetting;
using Entities.Models.ReportCategory;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Modules.ReportCategory.Queries
{
    public class ReportCategoryQueries
    {
        // Get all report categories
        public sealed record GetAllReportCategoriesQuery() : IRequest<IEnumerable<ReportCategoryDto>>;
        // Get parent categories 
        public sealed record GetParentCategoriesQuery(int? CurrentId) : IRequest<IEnumerable<ParentCategoryDto>>;
        // Get a single ReportCategory by ID
        public sealed record GetReportCategoryByIdQuery(int Id) : IRequest<ReportCategoryDto?>;
        //  Get all ReportCategory with server-side pagination, sorting, and filtering
        public sealed record GetReportCategoriesQuery(Request Request) : IRequest<Response>;
        // Get category usage information
        public sealed record GetCategoryUsageQuery(int CategoryId) : IRequest<object>;
    }
}
