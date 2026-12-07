using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.PdfReportConfiguration
{
    public class PdfReportDto
    {
        /// <summary>///The unique id of the PdfReportConfiguration./// </summary>
        public int Id { get; set; }

        /// <summary>///The unique name of the PdfReportConfiguration./// </summary>
        [Required(ErrorMessage = "Report name is required")]
        public required string Name { get; set; }

       
    }
}
