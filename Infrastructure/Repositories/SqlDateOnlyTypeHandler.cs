using System.Data;
using Dapper;

namespace Repositories
{
    public class SqlDateOnlyTypeHandler : SqlMapper.TypeHandler<DateOnly>
    {
        // Converts DateOnly to DateTime when writing to DB
        public override void SetValue(IDbDataParameter parameter, DateOnly value)
        {
            parameter.Value = value.ToDateTime(TimeOnly.MinValue); // midnight
            parameter.DbType = DbType.Date;
        }

        // Converts DateTime (from DB) back to DateOnly
        public override DateOnly Parse(object value)
        {
            return value switch
            {
                DateTime dateTime => DateOnly.FromDateTime(dateTime),
                _ => throw new DataException($"Cannot convert {value.GetType()} to DateOnly.")
            };
        }
    }
}
