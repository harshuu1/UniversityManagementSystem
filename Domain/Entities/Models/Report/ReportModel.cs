using Entities.Enums;
using Microsoft.AspNetCore.Http;

namespace Entities.Models.Report
{
    public class ReportModel : CommonFields
    {
        /// <summary>
        /// The unique id of the report.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// The name of the report.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// A description of the report.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// The uploaded file name associated with the report.
        /// </summary>
        public string? FileName { get; set; }

        /// <summary>
        /// The ID of the report category this report belongs to.
        /// </summary>
        public int ReportCategoryId { get; set; }

        /// <summary>
        /// The type of report.
        /// </summary>
        public ReportType? ReportType { get; set; }

        /// <summary>
        /// The uploaded file, used only when a new file is submitted.
        /// </summary>
        public IFormFile? FormFile { get; set; }

        /// <summary>
        /// The name of the report category.
        /// </summary>
        public string? CategoryName { get; set; }

        /// <summary>
        /// List of role IDs that have access to this report.
        /// </summary>
        public List<int> RoleIdList { get; set; } = [];

        /// <summary>
        /// Comma-separated list of role names for display only.
        /// </summary>
        public string? RoleNames { get; set; }

        /// <summary>
        /// The display name of the report (used in UI listings).
        /// </summary>
        public string? ReportName { get; set; }
    }
    }
