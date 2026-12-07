using System.ComponentModel.DataAnnotations;

namespace DTOs.Link
{
    public class LinkDto
    {
        /// <summary> The unique id of the Link.</summary>
        public int? ID { get; set; }

        /// <summary> The Url of the Link.</summary>
        [Required(ErrorMessage = "Url is required")]
        public required string Url { get; set; }

        /// <summary> The Name of the Link.</summary>
        [Required(ErrorMessage = "Name is required")]
        public required string Name { get; set; }

        /// <summary> The ToolTip of the Link.</summary>
        [Required(ErrorMessage = "ToolTip is required")]
        public required string ToolTip { get; set; } 

    }
}
