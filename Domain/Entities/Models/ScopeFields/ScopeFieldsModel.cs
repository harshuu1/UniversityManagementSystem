namespace Entities.Models.ScopeFields
{
    public class ScopeFieldsModel : CommonFields

    {
        public int ID { get; set; }
        public List<string> Columns { get; set; } = new();
        public List<Dictionary<string, object>> Data { get; set; } = new();

    }
}