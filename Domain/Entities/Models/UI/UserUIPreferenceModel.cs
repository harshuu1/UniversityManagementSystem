namespace Entities.Models.UI
{
    public class UserUIPreferenceModel
    {
        public int UserId { get; set; }
        public string ThemeName { get; set; } = "default";
        public int ThemeClarity { get; set; } = 80;
        public string ThemePreset { get; set; } = "balanced";
        public string ThemeFont { get; set; } = "inter";
        public string FontSize { get; set; } = "14px";
        public string BorderRadius { get; set; } = "16px";
        public string? TextPrimary { get; set; }
        public string? TextSecondary { get; set; }
        public string? SidebarText { get; set; }
        public string? AccentColor { get; set; }
        public string AuraTheme { get; set; } = "ocean";
        public bool HasCustomOverrides { get; set; } = false;
        public DateTime UpdatedDate { get; set; }
    }
}
