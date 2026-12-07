using Entities.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace DTOs.Report
{
    public class ReportDto
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public required string Name { get; set; }

        public string? Description { get; set; }

        public string? FileName { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public int ReportCategoryId { get; set; }

        public ReportType? ReportType { get; set; }

        public string? ReportName { get; set; }
        public string? categoryName { get; set; }
        public IFormFile? FormFile { get; set; }

        public List<int> RoleIdList { get; set; } = [];
    }
}
            