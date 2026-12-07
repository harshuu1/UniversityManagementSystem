namespace Entities.Models.AppSetting
{
    public class AppSettingModel : CommonFields
    {
        /// <summary> The unique id of the application setting.</summary>
        public int ID { get; set; }
        /// <summary> The unique name of the application setting.</summary>
        public string? Name { get; set; }
        /// <summary> The integer value assigned to the setting (can represent flags, toggles, limits, etc.).</summary>
        public int value { get; set; }
        /// <summary> A brief description explaining the purpose or effect of the setting.</summary>
        public string Description { get; set; } = string.Empty;
    }
}
