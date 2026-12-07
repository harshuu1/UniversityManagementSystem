using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.EmailTemplate
{
   public class GridEmailTemplateDto
    {
        /// <summary>The unique id of the EmailTemplate.</summary>
        public int ID { get; set; }

        /// <summary>Name of the email template.</summary>
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        /// <summary>Provides additional context or usage information.</summary>
        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        /// <summary> the subject line of the email.</summary>
        //[Required(ErrorMessage = "Subject is required")]
        //public required string Subject { get; set; }

        ///// <summary> the list of recipients for the email.</summary>
        //[Required(ErrorMessage = "Recipients are required")]
        //public required string Recipients { get; set; }

    }
}
