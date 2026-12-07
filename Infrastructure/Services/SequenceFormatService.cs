using Dapper;
using Entities.Enums;
using static DapperDB.DapperDbContext;

namespace Services
{
    public class SequenceFormatService(DbContext context)
    {
        private readonly DbContext _context = context;
        public static readonly string AdminSchema = DatabaseSchema.Admin.ToString();

        public async Task<SequenceResult?> GenerateNextSequenceAsync(int sequenceFormatId, string tableName, string columnName)
        {
            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            try
            {
                var config = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    $@"SELECT FormatPrefix,
                              FormatSuffix,
                              PaddingCharacter,
                              PaddingCharacterLength,
                              AddYearPrefix,
                              StartValue,
                              SequentialCounter
                       FROM [{AdminSchema}].[SequenceFormat] WITH (ROWLOCK, UPDLOCK)
                       WHERE Id = @Id",
                    new { Id = sequenceFormatId },
                    transaction);

                if (config == null)
                {
                    transaction.Rollback();
                    return null;
                }

                int step = (int)config.SequentialCounter;
                int startValue = (int)config.StartValue;

                string? lastRawValue = await connection.ExecuteScalarAsync<string?>(
                    $@"SELECT TOP 1 [{columnName}]
                       FROM {tableName}
                       WHERE [{columnName}] IS NOT NULL
                       ORDER BY LEN([{columnName}]) DESC, [{columnName}] DESC",
                    null,
                    transaction);

                int nextValue;

                if (string.IsNullOrWhiteSpace(lastRawValue))
                {
                    nextValue = startValue;
                }
                else
                {
                    string prefix = config.FormatPrefix ?? "";
                    string suffix = config.FormatSuffix ?? "";
                    string paddingChar = config.PaddingCharacter ?? "";
                    string yearPart = (bool)config.AddYearPrefix
                                        ? $"{DateTime.Now.Year}"
                                        : "";

                    string cleaned = lastRawValue;

                    if (!string.IsNullOrEmpty(yearPart) && cleaned.StartsWith(yearPart))
                        cleaned = cleaned[yearPart.Length..];

                    if (!string.IsNullOrEmpty(prefix) && cleaned.StartsWith(prefix))
                        cleaned = cleaned[prefix.Length..];

                    if (!string.IsNullOrEmpty(suffix) && cleaned.EndsWith(suffix))
                        cleaned = cleaned[..^suffix.Length];

                    if (!string.IsNullOrEmpty(paddingChar))
                        cleaned = cleaned.TrimStart(paddingChar[0]);

                    int lastNumeric = int.TryParse(cleaned, out int parsed)
                        ? parsed
                        : startValue;

                    nextValue = lastNumeric + step;
                }

                string counterStr = nextValue.ToString();

                if (config.PaddingCharacterLength != null && (int)config.PaddingCharacterLength > 0)
                {
                    counterStr = counterStr.PadLeft((int)config.PaddingCharacterLength,((string)config.PaddingCharacter)[0]);
                }

                string year = (bool)config.AddYearPrefix
                                   ? $"{DateTime.Now.Year}"
                                   : "";

                string generated = $"{year}{config.FormatPrefix}{counterStr}{config.FormatSuffix}";

                transaction.Commit();

                return new SequenceResult
                {
                    GeneratedValue = generated,
                    Counter = nextValue
                };
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
    public class SequenceResult
    {
        public string GeneratedValue { get; set; } = string.Empty;
        public int Counter { get; set; }
    }
}