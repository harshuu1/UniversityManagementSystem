using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Entities.Models.ThermalPrint;

namespace Interfaces
{
    public interface IRawSocketPrinterService
    {
        Task EnsurePrinterSchemaAsync();
        Task<List<ThermalPrinterConfigModel>> GetPrintersAsync();
        Task<ThermalPrinterConfigModel> SavePrinterAsync(ThermalPrinterConfigModel printer);
        Task<bool> DeletePrinterAsync(int id);
        string BuildZplPayload(ThermalPrintRequest request, ThermalPrinterConfigModel? printer = null);
        Task<int> SendRawZplAsync(string ipAddress, int port, string zplPayload, CancellationToken cancellationToken = default);
        Task<ThermalPrintResult> PreviewZplAsync(ThermalPrintRequest request);
        Task<ThermalPrintResult> PrintLabelsAsync(ThermalPrintRequest request, CancellationToken cancellationToken = default);
    }
}
