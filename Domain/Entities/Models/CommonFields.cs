namespace Entities.Models
{
    public class CommonFields
    {
        public int? CREATEDBY { get; set; }
        public int? MODIFIEDBY { get; set; }
        public DateTime CREATEDDATE { get; set; } = DateTime.UtcNow;
        public DateTime MODIFIEDDATE { get; set; } = DateTime.UtcNow;
    }
}
