namespace DTOs.DynamicMenu
{
    public class MenuItemDTO
    {
        /// <summary> The unique id of the Menu.</summary>
        public int ID { get; set; }

        /// <summary> The unique Name of the Menu.</summary>
        public string? Name { get; set; }

        /// <summary> The ParentID of the Menu.</summary>
        public int? ParentID { get; set; }

        /// <summary> The FormPath of the Menu.</summary>
        public string? FormPath { get; set; }

        /// <summary> The MenuIcon of the Menu.</summary>
        public string? MenuIcon { get; set; }
        /// <summary> The IconPath of the Menu.</summary>

        public string? IconPath { get; set; }
        /// <summary> The IsCardView of the Menu.</summary>
        public bool? IsCardView { get; set; }

        /// <summary> The IsClientMenu of the Menu.</summary>
        public bool? IsClientMenu { get; set; } = false;

        /// <summary> The InOrder of the Menu.</summary>
        public int? InOrder { get; set; }

        /// <summary> The ImportProfilePath of the Menu.</summary>
        public string? ImportProfilePath { get; set; }

        /// <summary> The ImportProfile of the Menu.</summary>
        public bool? ImportProfile { get; set; }

        /// <summary> The TableId of the Menu.</summary>
        public int? TableId { get; set; }

        /// <summary> The MenuName of the Menu.</summary>
        public string? MenuName { get; set; }

        public List<MenuItemDTO> subMenus { get; set; } = [];
    }
}
