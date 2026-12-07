using System.ComponentModel.DataAnnotations;

namespace DTOs.ResourceString
{
    public class ResourceStringDto
    {
        /// <summary> The unique id of ResourceString.</summary>
        public int ID { get; set; }

        /// <summary> The unique LanguageId of ResourceString.</summary>
        public int LanguageId { get; set; } // foreign key

        /// <summary> The resource Type Id of ResourceString </summary>    
        [Required(ErrorMessage = "Resource type is required")]
        public int ResourceTypeId { get; set; }

        /// <summary> The unique name of ResourceString.</summary>
        [Required(ErrorMessage = "Resource string is required")]
        public required string Resourcestring { get; set; }

        public string? LanguageName { get; set; }

        public string? resourceTypeName { get; set; }

        /// <summary> The unique name of Translation.</summary>
        public string? Translation { get; set; }


        
    }
}
