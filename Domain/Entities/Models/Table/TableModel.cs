namespace Entities.Models.Table
{
    public class TableModel
    {
        /// <summary> The unique ID of the table.</summary>
        public int ID { get; set; }

        /// <summary> The name of the table.</summary>
        public string? Name { get; set; }

        /// <summary> The ProjectId associated with the table.</summary>
        public int ProjectId { get; set; }

        /// <summary> The ClientId associated with the table.</summary>
        public int ClientId { get; set; }

        /// <summary> The user who created the table.</summary>
        public string? CreatedBy { get; set; }

        /// <summary> The date when the table was created.</summary>
        public DateTime CreatedDate { get; set; }

        /// <summary> The user who last modified the table.</summary>
        public string? ModifiedBy { get; set; }

        /// <summary> The date when the table was last modified.</summary>
        public DateTime? ModifiedDate { get; set; }

        /// <summary> Indicates whether the table has a hierarchical structure.</summary>
        public bool IsHierarchical { get; set; }

        /// <summary> The ParentId of the table for hierarchical relationships.</summary>
        public int? ParentId { get; set; }
    }
}
