namespace Entities.Models.ReportCategory
{
    public class ReportCategoryModel : CommonFields
    {
        /// <summary>
        /// Unique identifier for the category.
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// Name of the category.
        /// </summary>
        public string? Name { get; set; }
        /// <summary>
        /// A description of the category.
        /// </summary>
        public string? Description { get; set; }
        /// <summary>
        /// The ID of the parent category, if one exists. 
        /// Null indicates a top-level category.
        /// </summary>
        public int? ParentId { get; set; }

        /// <summary>
        /// The name of the parent category, if one exists. 
        /// Null for top-level categories.
        /// </summary>
       public string? ParentName { get; set; }// Nullable, as the top-level categories will have ParentId as NULL

    }
}
