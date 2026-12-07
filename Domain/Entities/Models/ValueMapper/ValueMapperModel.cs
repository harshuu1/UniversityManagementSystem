namespace Entities.Models.ValueMapper
{
    public class ValueMapperModel
    {
        /// <summary> The list of selected IDs for value mapping.</summary>
        public List<int>? selectedIds { get; set; }

        /// <summary> The source table name used for value mapping.</summary>
        public string? sourceTableName { get; set; }
    }
}
