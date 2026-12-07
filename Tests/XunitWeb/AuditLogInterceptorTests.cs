using System;
using System.Collections.Generic;
using System.Linq;
using Services;
using Xunit;

namespace XunitWeb
{
    public class AuditLogInterceptorTests
    {
        private class SampleWeighment
        {
            public int Id { get; set; }
            public int? FormId { get; set; }
            public string? BatchCode { get; set; }
            public decimal TareWeight { get; set; }
            public decimal GrossWeight { get; set; }
            public int? CREATEDBY { get; set; }
            public DateTime? CREATEDDATE { get; set; }
            public string? ChangeReason { get; set; }
            public List<string>? Child_Item { get; set; }
        }

        [Fact]
        public void ComputeFieldDeltas_CapturesOnlyChangedAuditableFields()
        {
            var oldRow = new SampleWeighment
            {
                Id = 42,
                FormId = 10,
                BatchCode = "B-100",
                TareWeight = 1200.00m,
                GrossWeight = 2500.00m,
                CREATEDBY = 1,
                CREATEDDATE = new DateTime(2026, 1, 1),
                Child_Item = new List<string> { "A" }
            };

            var newRow = new SampleWeighment
            {
                Id = 42,
                FormId = 10,
                BatchCode = "B-100",
                TareWeight = 1150m,
                GrossWeight = 2500m, // same value, different decimal scale
                CREATEDBY = 2,
                CREATEDDATE = new DateTime(2026, 1, 2),
                ChangeReason = "Scale recalibration",
                Child_Item = new List<string> { "B" }
            };

            var deltas = AuditLogInterceptor.ComputeFieldDeltas(oldRow, newRow);

            Assert.Single(deltas);
            Assert.Equal("TareWeight", deltas[0].FieldName);
            Assert.Equal("1200", deltas[0].OldValue);
            Assert.Equal("1150", deltas[0].NewValue);
        }

        [Fact]
        public void ComputeFieldDeltas_InsertAndDelete_EmitNonNullFields()
        {
            var row = new SampleWeighment
            {
                BatchCode = "B-200",
                TareWeight = 500.50m,
                GrossWeight = 0m
            };

            var insertDeltas = AuditLogInterceptor.ComputeFieldDeltas(null, row);
            Assert.Equal(3, insertDeltas.Count);
            Assert.Contains(insertDeltas, d => d.FieldName == "BatchCode" && d.OldValue == null && d.NewValue == "B-200");
            Assert.Contains(insertDeltas, d => d.FieldName == "TareWeight" && d.OldValue == null && d.NewValue == "500.5");

            var deleteDeltas = AuditLogInterceptor.ComputeFieldDeltas(row, null);
            Assert.Equal(3, deleteDeltas.Count);
            Assert.Contains(deleteDeltas, d => d.FieldName == "BatchCode" && d.OldValue == "B-200" && d.NewValue == null);
        }

        [Fact]
        public void ComputeRecordHash_IsDeterministicAndTamperEvident()
        {
            var ts = new DateTime(2026, 12, 1, 12, 30, 45, 123, DateTimeKind.Utc);
            var h1 = AuditLogInterceptor.ComputeRecordHash("Weighment", "42", "UPDATE", "TareWeight", "1200", "1150", "Recalibration", 7, ts);
            var h2 = AuditLogInterceptor.ComputeRecordHash("Weighment", "42", "UPDATE", "TareWeight", "1200", "1150", "Recalibration", 7, ts);
            var hTampered = AuditLogInterceptor.ComputeRecordHash("Weighment", "42", "UPDATE", "TareWeight", "1200", "1151", "Recalibration", 7, ts);

            Assert.Equal(64, h1.Length);
            Assert.Equal(h1, h2);
            Assert.NotEqual(h1, hTampered);
        }
    }
}
