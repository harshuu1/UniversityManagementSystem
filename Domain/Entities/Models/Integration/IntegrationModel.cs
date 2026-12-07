namespace Entities.Models.Integration
{
    public class IntegrationModel : CommonFields
    {
        public int ID { get; set; }

        public long? PopulationCount { get; set; }      // BigInt
        public bool? IsActive { get; set; }             // Bit
        public DateTime? CreatedOn { get; set; }        // DateTime
        public decimal? AccountBalance { get; set; }    // Decimal
        public double? Temperature { get; set; }        // Float
        public string? Name { get; set; }               // VarChar
        public string? Description { get; set; }        // NVarChar
        public int? Age { get; set; }                   // Int
        public decimal? Salary { get; set; }            // Money
        public short? Rank { get; set; }                // SmallInt
        public DateTime? BirthDate { get; set; }        // Date
        public byte? StatusCode { get; set; }           // TinyInt

        public bool? Switch { get; set; }
        public int? RangeSlider { get; set; }
        public int? Rating { get; set; }
        public string? ColorPicker { get; set; }
        public string? RichTextEditor { get; set; }
        public TimeSpan? TimeDuration { get; set; }
        public int? Slider { get; set; }
        public byte[]? Image { get; set; }
        public byte[]? Signature { get; set; }
        public string? Barcode { get; set; }
        public List<ChaildOneIntegartionField>? ChaildOneIntegartionField { get; set; }
        public List<ChaildTwoIntegartionField>? ChaildTwoIntegartionField { get; set; }
    }
    public class ChaildOneIntegartionField : CommonFields
    {
        public int ID { get; set; }
        public int IntegrationFieldID { get; set; }
        public long? PopulationCount { get; set; }      // BigInt
        public bool? IsActive { get; set; }             // Bit
        public DateTime? CreatedOn { get; set; }        // DateTime
        public decimal? AccountBalance { get; set; }    // Decimal
        public double? Temperature { get; set; }        // Float
        public string? Name { get; set; }               // VarChar
        public string? Description { get; set; }        // NVarChar
        public int? Age { get; set; }                   // Int
        public decimal? Salary { get; set; }            // Money
        public short? Rank { get; set; }                // SmallInt
        public DateTime? BirthDate { get; set; }        // Date
        public byte? StatusCode { get; set; }           // TinyInt

        public bool? Switch { get; set; }
        public int? RangeSlider { get; set; }
        public int? Rating { get; set; }
        public string? ColorPicker { get; set; }
        public string? RichTextEditor { get; set; }
        public TimeSpan? TimeDuration { get; set; }
        public int? Slider { get; set; }
        public byte[]? Image { get; set; }
        public byte[]? Signature { get; set; }
        public string? Barcode { get; set; }
    }

    public class ChaildTwoIntegartionField : CommonFields
    {
        public int ID { get; set; }
        public int IntegrationFieldID { get; set; }
        public long? PopulationCount { get; set; }      // BigInt
        public bool? IsActive { get; set; }             // Bit
        public DateTime? CreatedOn { get; set; }        // DateTime
        public decimal? AccountBalance { get; set; }    // Decimal
        public double? Temperature { get; set; }        // Float
        public string? Name { get; set; }               // VarChar
        public string? Description { get; set; }        // NVarChar
        public int? Age { get; set; }                   // Int
        public decimal? Salary { get; set; }            // Money
        public short? Rank { get; set; }                // SmallInt
        public DateTime? BirthDate { get; set; }        // Date
        public byte? StatusCode { get; set; }           // TinyInt

        public bool? Switch { get; set; }
        public int? RangeSlider { get; set; }
        public int? Rating { get; set; }
        public string? ColorPicker { get; set; }
        public string? RichTextEditor { get; set; }
        public TimeSpan? TimeDuration { get; set; }
        public int? Slider { get; set; }
        public byte[]? Image { get; set; }
        public byte[]? Signature { get; set; }
        public string? Barcode { get; set; }
    }
}
