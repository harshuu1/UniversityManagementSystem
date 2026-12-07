namespace DTOs.DynamicMenu
{
    public class MenuDTO
    {
        /// <summary> The unique id of the MenuModel.</summary>
        public int Id { get; set; }

        /// <summary> The Text id of the MenuModel.</summary>
        public string? Text { get; set; } // Kendo PanelBar expects "text"

        /// <summary> The FormPath of the MenuModel.</summary>
        public string? FormPath { get; set; }

        /// <summary> Icon of the MenuModel.</summary>
        public string? Icon { get; set; }
        /// <summary> IconPath of the MenuModel.</summary>
        public string? IconPath { get; set; }

        /// <summary>ParentId of the MenuModel.</summary>
        public int? ParentId { get; set; }

        /// <summary> List of Items MenuModel.</summary>
        public List<MenuDTO> Items { get; set; } = [];
    }
}
