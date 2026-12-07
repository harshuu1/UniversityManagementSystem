namespace DTOs.ResourceString
{
    public class ResourceStringGridDto
    {
        /// <summary> The unique id of ResourceString.</summary>
        public int ID { get; set; }

        /// <summary> The unique LanguageId of ResourceString.</summary>
        public int LanguageId { get; set; } // foreign key

        /// <summary> The resource Type Id of ResourceString </summary>    
        public int ResourceTypeId { get; set; }

        /// <summary> The unique name of ResourceString.</summary>
        public required string Resourcestring { get; set; }

        public string? resourceTypeName { get; set; }

        /// <summary> The unique name of Translation.</summary>
        public string? Translation { get; set; }
    }
}
