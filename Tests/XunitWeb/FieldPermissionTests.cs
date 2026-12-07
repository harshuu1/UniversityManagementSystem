using System.Collections.Generic;
using Xunit;

namespace XunitWeb
{
    public class FieldPermissionTests
    {
        private sealed class SampleWorkLog
        {
            public int ID { get; set; }
            public decimal Hours { get; set; }
            public decimal BillingCost { get; set; }
            public string? InternalNotes { get; set; }
        }

        [Fact]
        public void FieldAccessLevel_ConstantsAreConsistent()
        {
            Assert.Equal("Editable", Entities.Models.FieldPermission.FieldAccessLevel.Editable);
            Assert.Equal("ReadOnly", Entities.Models.FieldPermission.FieldAccessLevel.ReadOnly);
            Assert.Equal("Hidden", Entities.Models.FieldPermission.FieldAccessLevel.Hidden);
        }
    }
}
