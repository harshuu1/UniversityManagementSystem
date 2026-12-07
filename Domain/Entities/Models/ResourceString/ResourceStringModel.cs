namespace Entities.Models.ResourceString
{
    public class ResourceStringModel : CommonFields
    {
        /// <summary> The unique id of ResourceString.</summary>
        public int ID { get; set; }

        /// <summary> The resource Type Id of ResourceString </summary>
        public int ResourceTypeId { get; set; }

        /// <summary> The unique name of ResourceString.</summary>
        public string? Resourcestring { get; set; }

        /// <summary> The unique name of Translation.</summary>
        public string? Translation { get; set; }

        /// <summary> The Resource Type name using resourcse type id.</summary>
        public string? ResourceTypeName { get; set; }


        /// <summary> The unique LanguageId of ResourceString.</summary>
        public int LanguageId { get; set; } // foreign key

        /// <summary>   LanguageName using ResourceString.</summary>
        public string? LanguageName { get; set; }


        //public List<Language> Languages { get; set; } = new();
    }
    public class Language
    {
        /// <summary> The unique id of Language.</summary>
        public int ID { get; set; }

        /// <summary> The unique name of the Language.</summary>
        public string? Name { get; set; } = string.Empty;
    }
}
