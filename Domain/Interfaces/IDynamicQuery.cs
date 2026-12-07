namespace Interfaces
{
    public interface IDynamicQuery
    {
        public Task<int> ExecuteQueryCountAsync(string query);
    }
}
