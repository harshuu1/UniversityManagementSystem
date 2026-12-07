using System.ComponentModel.DataAnnotations;

namespace DTOs.AppSetting
{
    public class AppSettingDTO
    {
        /// <summary> The unique id of the application setting.</summary>
        public int ID { get; set; }

        /// <summary> The unique name of the application setting.</summary>
        [Required(ErrorMessage = "AppSetting name is required")]
        public required string Name { get; set; }

        /// <summary> The integer value assigned to the setting (can represent flags, toggles, limits, etc.).</summary>
        [Required(ErrorMessage = "AppSetting value is required")]
        public int value { get; set; }

        /// <summary> A brief description explaining the purpose or effect of the setting.</summary>
        public string Description { get; set; } = string.Empty;
    }
}
