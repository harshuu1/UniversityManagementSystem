using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Entities.Models.Auth;
using Entities.Models.ThermalPrint;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Services;
using Xunit;
using static DapperDB.DapperDbContext;

namespace XunitWeb
{
    public class RawSocketPrinterServiceTests
    {
        private static RawSocketPrinterService CreateService()
        {
            var cfg = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:connection"] = "Server=(localdb)\\MSSQLLocalDB;Database=DynamicDemo;Trusted_Connection=True;"
                })
                .Build();
            return new RawSocketPrinterService(new DbContext(cfg), new UserInfo(new HttpContextAccessor()) { UserId = 1, Email = "test@local" });
        }

        [Fact]
        public void BuildZplPayload_GeneratesValidCode128Zpl_AndSanitizesSpecialChars()
        {
            var svc = CreateService();
            var req = new ThermalPrintRequest
            {
                Copies = 2,
                Items = new List<ZplLabelItem>
                {
                    new ZplLabelItem
                    {
                        BarcodeValue = "MED-2026-001",
                        Title = "Amoxicillin^500mg",
                        Subtitle = "Batch~B99",
                        Copies = 3
                    }
                }
            };

            string zpl = svc.BuildZplPayload(req);

            Assert.StartsWith("^XA", zpl);
            Assert.Contains("^BCN,72,Y,N,N^FDMED-2026-001^FS", zpl);
            Assert.Contains("^FDAmoxicillin 500mg^FS", zpl);
            Assert.Contains("^FDBatch B99^FS", zpl);
            Assert.Contains("^PQ3,0,1,Y", zpl);
            Assert.EndsWith("^XZ", zpl);
        }

        [Fact]
        public void BuildZplPayload_SupportsCustomZplTemplate()
        {
            var svc = CreateService();
            var printer = new ThermalPrinterConfigModel
            {
                Name = "Zebra ZT411",
                IpAddress = "127.0.0.1",
                Port = 9100,
                ZplTemplate = "^XA^FO30,30^FD{{Title}}^FS^FO30,70^BCN,60,Y,N,N^FD{{Barcode}}^FS^PQ{{Copies}}^XZ"
            };
            var req = new ThermalPrintRequest
            {
                Items = new List<ZplLabelItem>
                {
                    new ZplLabelItem { BarcodeValue = "LOT-88", Title = "Paracetamol", Copies = 4 }
                }
            };

            string zpl = svc.BuildZplPayload(req, printer);
            Assert.Equal("^XA^FO30,30^FDParacetamol^FS^FO30,70^BCN,60,Y,N,N^FDLOT-88^FS^PQ4^XZ", zpl);
        }

        [Fact]
        public async Task SendRawZplAsync_SendsExactBytesOverTcpSocket()
        {
            var svc = CreateService();
            using var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            int port = ((IPEndPoint)listener.LocalEndpoint).Port;

            string expectedZpl = "^XA^FO20,20^BCN,72,Y,N,N^FDTEST-9100^FS^XZ";

            var acceptTask = Task.Run(async () =>
            {
                using var client = await listener.AcceptTcpClientAsync();
                using var stream = client.GetStream();
                var buffer = new byte[4096];
                int read = await stream.ReadAsync(buffer, 0, buffer.Length);
                return Encoding.UTF8.GetString(buffer, 0, read);
            });

            int sent = await svc.SendRawZplAsync("127.0.0.1", port, expectedZpl);
            string received = await acceptTask;

            Assert.True(sent > 0);
            Assert.Equal(expectedZpl + "\n", received);
        }
    }
}
