using Entities.Models.Table;

namespace Interfaces
{
    public interface ITable
    {
        public Task<List<TableModel>> GetTables();
        public Task<IEnumerable<TableModel>> GetAll();
        public Task<List<string>> GetAllFieldsList(string tableName);
    }
}
