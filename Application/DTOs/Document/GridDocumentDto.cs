using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.Document
{
    public class GridDocumentDto
    {

        public int ID { get; set; }

        
        /// <summary>
        /// Gets or sets the stored file name of the document.
        /// </summary>
        public string? FileName { get; set; }

        /// <summary>
        /// Gets or sets the display name of the document.
        /// </summary>
        [Required(ErrorMessage = "Document name is required")]
        public required string Name { get; set; }

    }
}
