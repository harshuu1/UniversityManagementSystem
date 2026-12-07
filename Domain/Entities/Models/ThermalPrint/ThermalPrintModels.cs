using System;
using System.Collections.Generic;

namespace Entities.Models.ThermalPrint
{
    public class ThermalPrinterConfigModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public int Port { get; set; } = 9100;
        public int Dpi { get; set; } = 203;
        public int LabelWidthDots { get; set; } = 406;
        public int LabelHeightDots { get; set; } = 203;
        public string? ZplTemplate { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; } = true;
        public int? PlantId { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class ZplLabelItem
    {
        public string BarcodeValue { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? Subtitle { get; set; }
        public string? ExtraLine { get; set; }
        public int Copies { get; set; } = 1;
    }

    public class ThermalPrintRequest
    {
        public int? PrinterId { get; set; }
        public string? PrinterIp { get; set; }
        public int? PrinterPort { get; set; }
        public string? TableName { get; set; }
        public List<string>? RecordIds { get; set; }
        public List<ZplLabelItem>? Items { get; set; }
        public int Copies { get; set; } = 1;
        public string? CustomZpl { get; set; }
    }

    public class ThermalPrintResult
    {
        public bool Success { get; set; }
        public string PrinterIp { get; set; } = string.Empty;
        public int PrinterPort { get; set; }
        public int LabelsPrinted { get; set; }
        public int BytesSent { get; set; }
        public string GeneratedZpl { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
