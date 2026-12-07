namespace Entities.Models.ResourceString
{
    public class ResourceTypeModel : CommonFields
    {
        /// <summary> The unique id of the ResourceType.</summary>
        public int ID { get; set; }

        /// <summary> The unique Name ResourceType.</summary>
        public string? ResourceTypeName { get; set; }

        /// <summary> A brief description explaining the purpose or effect of the ResourceType.</summary>
        public string? Description { get; set; }
    }
}
