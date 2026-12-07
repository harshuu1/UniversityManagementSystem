using Entities.Helpers;
using Xunit;

namespace XunitWeb
{
    public class FormulaEvaluatorTests
    {
        private class SampleLineItem
        {
            public int Qty { get; set; }
            public decimal Rate { get; set; }
            public decimal? Disc { get; set; }
            public decimal LineTotal { get; set; }
            public decimal? TaxAmount { get; set; }
        }

        [Fact]
        public void EvaluateDecimal_ComputesInvoiceLineFormula_WithRounding()
        {
            var item = new SampleLineItem { Qty = 3, Rate = 150.50m, Disc = 10m };
            decimal total = FormulaEvaluator.EvaluateDecimal("Qty * Rate * (1 - Disc/100)", item, 2);
            Assert.Equal(406.35m, total);
        }

        [Fact]
        public void EvaluateDecimal_HandlesNullAndDivideByZeroSafely()
        {
            var item = new SampleLineItem { Qty = 5, Rate = 100m, Disc = null };
            decimal total = FormulaEvaluator.EvaluateDecimal("Qty * Rate / Disc", item, 2);
            Assert.Equal(0m, total);
        }

        [Fact]
        public void ApplyToModel_SupportsBuiltInFunctionsAndChaining()
        {
            var item = new SampleLineItem { Qty = 2, Rate = 99.99m, Disc = 5m };
            FormulaEvaluator.ApplyToModel(item, nameof(SampleLineItem.LineTotal), "ROUND(Qty * Rate * (1 - Disc / 100), 2)", 2);
            FormulaEvaluator.ApplyToModel(item, nameof(SampleLineItem.TaxAmount), "MAX(LineTotal * 0.18, 0)", 2);

            Assert.Equal(189.98m, item.LineTotal);
            Assert.Equal(34.20m, item.TaxAmount);
        }
    }
}
