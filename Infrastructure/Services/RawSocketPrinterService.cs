using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Entities.Enums;
using Entities.Models.Auth;
using Entities.Models.ThermalPrint;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Services
{
    public class RawSocketPrinterService : IRawSocketPrinterService
    {
        private readonly DbContext _context;
        private readonly IUserInfo _userInfo;
        private static readonly ConcurrentDictionary<string, bool> _schemaInitialized = new(StringComparer.OrdinalIgnoreCase);

        public RawSocketPrinterService(DbContext context, IUserInfo userInfo)
        {
            _context = context;
            _userInfo = userInfo;
        }

        public async Task EnsurePrinterSchemaAsync()
        {
            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);
        }

        private static async Task EnsureSchemaInternalAsync(IDbConnection connection)
        {
            var key = connection.ConnectionString ?? string.Empty;
            if (_schemaInitialized.ContainsKey(key))
                return;

            string adminSchema = DatabaseSchema.admin.ToString();
            string sql = $@"
IF OBJECT_ID('[{adminSchema}].[ThermalPrinterConfig]', 'U') IS NULL
BEGIN
    CREATE TABLE [{adminSchema}].[ThermalPrinterConfig] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(120) NOT NULL,
        [IpAddress] NVARCHAR(64) NOT NULL,
        [Port] INT NOT NULL CONSTRAINT DF_ThermalPrinterConfig_Port DEFAULT 9100,
        [Dpi] INT NOT NULL CONSTRAINT DF_ThermalPrinterConfig_Dpi DEFAULT 203,
        [LabelWidthDots] INT NOT NULL CONSTRAINT DF_ThermalPrinterConfig_Width DEFAULT 406,
        [LabelHeightDots] INT NOT NULL CONSTRAINT DF_ThermalPrinterConfig_Height DEFAULT 203,
        [ZplTemplate] NVARCHAR(MAX) NULL,
        [IsDefault] BIT NOT NULL CONSTRAINT DF_ThermalPrinterConfig_IsDefault DEFAULT 0,
        [IsActive] BIT NOT NULL CONSTRAINT DF_ThermalPrinterConfig_IsActive DEFAULT 1,
        [PlantId] INT NULL,
        [CreatedDate] DATETIME2(3) NOT NULL DEFAULT SYSUTCDATETIME()
    );
END";

            await connection.ExecuteAsync(sql);
            _schemaInitialized.TryAdd(key, true);
        }

        public async Task<List<ThermalPrinterConfigModel>> GetPrintersAsync()
        {
            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);

            string adminSchema = DatabaseSchema.admin.ToString();
            var rows = await connection.QueryAsync<ThermalPrinterConfigModel>($@"
SELECT [Id], [Name], [IpAddress], [Port], [Dpi], [LabelWidthDots], [LabelHeightDots],
       [ZplTemplate], [IsDefault], [IsActive], [PlantId], [CreatedDate]
FROM [{adminSchema}].[ThermalPrinterConfig]
WHERE [IsActive] = 1
ORDER BY [IsDefault] DESC, [Name] ASC;");
            return rows.ToList();
        }

        public async Task<ThermalPrinterConfigModel> SavePrinterAsync(ThermalPrinterConfigModel printer)
        {
            if (printer == null) throw new ArgumentNullException(nameof(printer));
            if (string.IsNullOrWhiteSpace(printer.Name)) throw new ArgumentException("Printer name is required.");
            if (string.IsNullOrWhiteSpace(printer.IpAddress)) throw new ArgumentException("Printer IP address is required.");
            if (printer.Port <= 0 || printer.Port > 65535) printer.Port = 9100;
            if (printer.Dpi <= 0) printer.Dpi = 203;
            if (printer.LabelWidthDots <= 0) printer.LabelWidthDots = 406;
            if (printer.LabelHeightDots <= 0) printer.LabelHeightDots = 203;

            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);

            string adminSchema = DatabaseSchema.admin.ToString();
            if (printer.IsDefault)
            {
                await connection.ExecuteAsync($"UPDATE [{adminSchema}].[ThermalPrinterConfig] SET [IsDefault] = 0;");
            }

            if (printer.Id > 0)
            {
                await connection.ExecuteAsync($@"
UPDATE [{adminSchema}].[ThermalPrinterConfig]
SET [Name] = @Name,
    [IpAddress] = @IpAddress,
    [Port] = @Port,
    [Dpi] = @Dpi,
    [LabelWidthDots] = @LabelWidthDots,
    [LabelHeightDots] = @LabelHeightDots,
    [ZplTemplate] = @ZplTemplate,
    [IsDefault] = @IsDefault,
    [IsActive] = @IsActive,
    [PlantId] = @PlantId
WHERE [Id] = @Id;", new
                {
                    printer.Id,
                    Name = printer.Name.Trim(),
                    IpAddress = printer.IpAddress.Trim(),
                    printer.Port,
                    printer.Dpi,
                    printer.LabelWidthDots,
                    printer.LabelHeightDots,
                    printer.ZplTemplate,
                    printer.IsDefault,
                    printer.IsActive,
                    PlantId = printer.PlantId ?? _userInfo.PlantId
                });
                return printer;
            }

            int newId = await connection.ExecuteScalarAsync<int>($@"
INSERT INTO [{adminSchema}].[ThermalPrinterConfig]
    ([Name], [IpAddress], [Port], [Dpi], [LabelWidthDots], [LabelHeightDots], [ZplTemplate], [IsDefault], [IsActive], [PlantId])
OUTPUT INSERTED.[Id]
VALUES
    (@Name, @IpAddress, @Port, @Dpi, @LabelWidthDots, @LabelHeightDots, @ZplTemplate, @IsDefault, @IsActive, @PlantId);", new
            {
                Name = printer.Name.Trim(),
                IpAddress = printer.IpAddress.Trim(),
                printer.Port,
                printer.Dpi,
                printer.LabelWidthDots,
                printer.LabelHeightDots,
                printer.ZplTemplate,
                printer.IsDefault,
                IsActive = true,
                PlantId = printer.PlantId ?? _userInfo.PlantId
            });
            printer.Id = newId;
            return printer;
        }

        public async Task<bool> DeletePrinterAsync(int id)
        {
            if (id <= 0) return false;
            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);
            string adminSchema = DatabaseSchema.admin.ToString();
            int affected = await connection.ExecuteAsync($"UPDATE [{adminSchema}].[ThermalPrinterConfig] SET [IsActive] = 0 WHERE [Id] = @Id;", new { Id = id });
            return affected > 0;
        }

        public string BuildZplPayload(ThermalPrintRequest request, ThermalPrinterConfigModel? printer = null)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (!string.IsNullOrWhiteSpace(request.CustomZpl))
                return request.CustomZpl.Trim();

            var items = request.Items ?? new List<ZplLabelItem>();
            if (items.Count == 0)
                throw new InvalidOperationException("No label items provided for ZPL generation.");

            int width = printer?.LabelWidthDots > 0 ? printer.LabelWidthDots : 406;
            int height = printer?.LabelHeightDots > 0 ? printer.LabelHeightDots : 203;
            string? template = printer?.ZplTemplate;
            var sb = new StringBuilder();

            foreach (var item in items)
            {
                int copies = item.Copies > 0 ? item.Copies : (request.Copies > 0 ? request.Copies : 1);
                string barcode = SanitizeZpl(item.BarcodeValue);
                string title = SanitizeZpl(item.Title);
                string subtitle = SanitizeZpl(item.Subtitle);
                string extra = SanitizeZpl(item.ExtraLine);

                if (!string.IsNullOrWhiteSpace(template))
                {
                    string rendered = template
                        .Replace("{{Barcode}}", barcode, StringComparison.OrdinalIgnoreCase)
                        .Replace("{{Title}}", title, StringComparison.OrdinalIgnoreCase)
                        .Replace("{{Subtitle}}", subtitle, StringComparison.OrdinalIgnoreCase)
                        .Replace("{{ExtraLine}}", extra, StringComparison.OrdinalIgnoreCase)
                        .Replace("{{Copies}}", copies.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase);
                    sb.AppendLine(rendered.Trim());
                }
                else
                {
                    sb.AppendLine("^XA");
                    sb.AppendLine($"^PW{width}");
                    sb.AppendLine($"^LL{height}");
                    sb.AppendLine("^LH0,0");
                    if (!string.IsNullOrWhiteSpace(title))
                        sb.AppendLine($"^FO20,16^A0N,26,26^FB{Math.Max(100, width - 40)},1,0,L^FD{title}^FS");
                    if (!string.IsNullOrWhiteSpace(subtitle))
                        sb.AppendLine($"^FO20,46^A0N,20,20^FB{Math.Max(100, width - 40)},1,0,L^FD{subtitle}^FS");

                    int barcodeY = string.IsNullOrWhiteSpace(subtitle) ? 54 : 74;
                    sb.AppendLine($"^FO24,{barcodeY}^BY2,2.5,72^BCN,72,Y,N,N^FD{barcode}^FS");

                    if (!string.IsNullOrWhiteSpace(extra))
                        sb.AppendLine($"^FO20,{Math.Max(160, height - 28)}^A0N,18,18^FD{extra}^FS");

                    sb.AppendLine($"^PQ{copies},0,1,Y");
                    sb.AppendLine("^XZ");
                }
            }

            return sb.ToString().Trim();
        }

        public async Task<int> SendRawZplAsync(string ipAddress, int port, string zplPayload, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
                throw new ArgumentException("Printer IP address is required.", nameof(ipAddress));
            if (port <= 0 || port > 65535)
                port = 9100;
            if (string.IsNullOrWhiteSpace(zplPayload))
                throw new ArgumentException("ZPL payload cannot be empty.", nameof(zplPayload));

            byte[] bytes = Encoding.UTF8.GetBytes(zplPayload.EndsWith("\n", StringComparison.Ordinal) ? zplPayload : zplPayload + "\n");

            using var client = new TcpClient();
            using var connectCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            connectCts.CancelAfter(TimeSpan.FromSeconds(5));
            await client.ConnectAsync(ipAddress.Trim(), port, connectCts.Token);

            using var stream = client.GetStream();
            stream.WriteTimeout = 5000;
            await stream.WriteAsync(bytes, 0, bytes.Length, cancellationToken);
            await stream.FlushAsync(cancellationToken);
            return bytes.Length;
        }

        public async Task<ThermalPrintResult> PreviewZplAsync(ThermalPrintRequest request)
        {
            var (resolvedRequest, printer) = await ResolveRequestAndPrinterAsync(request);
            string zpl = BuildZplPayload(resolvedRequest, printer);
            return new ThermalPrintResult
            {
                Success = true,
                PrinterIp = printer?.IpAddress ?? resolvedRequest.PrinterIp ?? string.Empty,
                PrinterPort = resolvedRequest.PrinterPort ?? (printer?.Port > 0 ? printer.Port : 9100),
                LabelsPrinted = resolvedRequest.Items?.Sum(i => Math.Max(1, i.Copies > 0 ? i.Copies : resolvedRequest.Copies)) ?? 1,
                BytesSent = Encoding.UTF8.GetByteCount(zpl),
                GeneratedZpl = zpl,
                Message = "ZPL preview generated."
            };
        }

        public async Task<ThermalPrintResult> PrintLabelsAsync(ThermalPrintRequest request, CancellationToken cancellationToken = default)
        {
            var (resolvedRequest, printer) = await ResolveRequestAndPrinterAsync(request);
            string targetIp = !string.IsNullOrWhiteSpace(resolvedRequest.PrinterIp)
                ? resolvedRequest.PrinterIp.Trim()
                : (printer?.IpAddress ?? string.Empty);
            int targetPort = resolvedRequest.PrinterPort is > 0
                ? resolvedRequest.PrinterPort.Value
                : (printer?.Port > 0 ? printer.Port : 9100);

            if (string.IsNullOrWhiteSpace(targetIp))
                throw new InvalidOperationException("No thermal printer IP configured or provided.");

            string zpl = BuildZplPayload(resolvedRequest, printer);
            int bytesSent = await SendRawZplAsync(targetIp, targetPort, zpl, cancellationToken);
            int totalLabels = resolvedRequest.Items?.Sum(i => Math.Max(1, i.Copies > 0 ? i.Copies : resolvedRequest.Copies)) ?? 1;

            return new ThermalPrintResult
            {
                Success = true,
                PrinterIp = targetIp,
                PrinterPort = targetPort,
                LabelsPrinted = totalLabels,
                BytesSent = bytesSent,
                GeneratedZpl = zpl,
                Message = $"Sent {totalLabels} ZPL label(s) ({bytesSent} bytes) to {targetIp}:{targetPort}."
            };
        }

        private async Task<(ThermalPrintRequest Request, ThermalPrinterConfigModel? Printer)> ResolveRequestAndPrinterAsync(ThermalPrintRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            ThermalPrinterConfigModel? printer = null;
            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);

            string adminSchema = DatabaseSchema.admin.ToString();
            if (request.PrinterId.HasValue && request.PrinterId.Value > 0)
            {
                printer = await connection.QueryFirstOrDefaultAsync<ThermalPrinterConfigModel>($@"
SELECT TOP 1 [Id], [Name], [IpAddress], [Port], [Dpi], [LabelWidthDots], [LabelHeightDots],
       [ZplTemplate], [IsDefault], [IsActive], [PlantId], [CreatedDate]
FROM [{adminSchema}].[ThermalPrinterConfig]
WHERE [Id] = @Id AND [IsActive] = 1;", new { Id = request.PrinterId.Value });
            }
            else if (string.IsNullOrWhiteSpace(request.PrinterIp))
            {
                printer = await connection.QueryFirstOrDefaultAsync<ThermalPrinterConfigModel>($@"
SELECT TOP 1 [Id], [Name], [IpAddress], [Port], [Dpi], [LabelWidthDots], [LabelHeightDots],
       [ZplTemplate], [IsDefault], [IsActive], [PlantId], [CreatedDate]
FROM [{adminSchema}].[ThermalPrinterConfig]
WHERE [IsActive] = 1
ORDER BY [IsDefault] DESC, [Id] ASC;");
            }

            if ((request.Items == null || request.Items.Count == 0) &&
                !string.IsNullOrWhiteSpace(request.TableName) &&
                request.RecordIds != null && request.RecordIds.Count > 0)
            {
                var resolvedItems = await LoadLabelItemsFromTableAsync(connection, request.TableName.Trim(), request.RecordIds, request.Copies);
                request = new ThermalPrintRequest
                {
                    PrinterId = request.PrinterId,
                    PrinterIp = request.PrinterIp,
                    PrinterPort = request.PrinterPort,
                    TableName = request.TableName,
                    RecordIds = request.RecordIds,
                    Items = resolvedItems,
                    Copies = request.Copies,
                    CustomZpl = request.CustomZpl
                };
            }

            return (request, printer);
        }

        private static async Task<List<ZplLabelItem>> LoadLabelItemsFromTableAsync(IDbConnection connection, string tableName, List<string> recordIds, int copies)
        {
            var tableMeta = await connection.QueryFirstOrDefaultAsync<(string SchemaName, string TableName)>(@"
SELECT TOP 1 s.name AS SchemaName, t.name AS TableName
FROM sys.tables t
INNER JOIN sys.schemas s ON t.schema_id = s.schema_id
WHERE t.name = @TableName AND s.name IN ('app', 'dbo');", new { TableName = tableName });

            if (string.IsNullOrWhiteSpace(tableMeta.TableName))
                throw new InvalidOperationException($"Table '{tableName}' not found.");

            var rows = (await connection.QueryAsync(
                $"SELECT * FROM [{tableMeta.SchemaName}].[{tableMeta.TableName}] WHERE CAST([ID] AS NVARCHAR(64)) IN @Ids;",
                new { Ids = recordIds })).ToList();

            var items = new List<ZplLabelItem>();
            foreach (IDictionary<string, object> row in rows)
            {
                string idVal = GetFirstValue(row, "ID", "Id") ?? "";
                string barcodeVal = GetFirstValue(row, "Barcode", "Code", "OrderNumber", "BatchCode", "SKU", "DrugCode", "CatalogCode") ?? idVal;
                string titleVal = GetFirstValue(row, "Name", "DrugName", "Title", "TestName", "PatientName", "DisplayName") ?? $"{tableName} #{idVal}";
                string subtitleVal = GetFirstValue(row, "Strength", "DosageForm", "Category", "Status", "Priority", "Manufacturer") ?? $"ID: {idVal}";

                items.Add(new ZplLabelItem
                {
                    BarcodeValue = barcodeVal,
                    Title = titleVal,
                    Subtitle = subtitleVal,
                    Copies = copies > 0 ? copies : 1
                });
            }

            return items;
        }

        private static string? GetFirstValue(IDictionary<string, object> row, params string[] candidates)
        {
            foreach (var key in candidates)
            {
                var match = row.FirstOrDefault(kv => string.Equals(kv.Key, key, StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrEmpty(match.Key) && match.Value != null && match.Value != DBNull.Value)
                {
                    var s = Convert.ToString(match.Value, CultureInfo.InvariantCulture);
                    if (!string.IsNullOrWhiteSpace(s))
                        return s.Trim();
                }
            }
            return null;
        }

        private static string SanitizeZpl(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            return input.Replace("^", " ").Replace("~", " ").Replace("\r", " ").Replace("\n", " ").Trim();
        }
    }
}
