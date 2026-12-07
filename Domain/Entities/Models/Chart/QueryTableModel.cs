using System.ComponentModel.DataAnnotations;

namespace Entities.Models.Chart
{
    public class QueryTableModel
    {
        /// <summary> The unique id of the QueryTable.</summary>
        public int Id { get; set; }

        /// <summary> The unique name of the QueryTable.</summary>
        [Required]
        public string? Name { get; set; }

        /// <summary> The unique Query of the QueryTable.</summary>
        [Required]
        public string? Query { get; set; }

        /// <summary> A brief description explaining the purpose or effect of the QueryTable.</summary>
        public string? Description { get; set; }

        /// <summary> The CreatedDate of the QueryTable.</summary>
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        /// <summary> The CreatedBy of the QueryTable.</summary>
        public int CreatedBy { get; set; }

        /// <summary> The ModifiedDate of the QueryTable.</summary>
        public DateTime? ModifiedDate { get; set; }

        /// <summary> The ModifiedBy of the QueryTable.</summary>
        public int? ModifiedBy { get; set; }
    }
}
