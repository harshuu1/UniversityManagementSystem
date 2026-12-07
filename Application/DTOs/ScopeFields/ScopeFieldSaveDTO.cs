namespace DTOs.ScopeFields
{
    public class ScopeFieldSaveDTO
    {
        public int TableId { get; set; }

        public int UserId { get; set; }

        public List<int> Values { get; set; } = new();


    }
}
