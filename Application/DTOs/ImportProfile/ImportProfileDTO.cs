using Entities.Models.ImportProfile;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace DTOs.ImportProfile
{
    public class ImportProfileDTO
    {
        public int Id { get; set; }

        public int TableId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        //public int ProfileType { get; set; } // 1 for Insert, 0 for Update
        [JsonProperty(Order = 100)]
        public string? Name { get; set; }

        public List<ImportProfileFieldModel> ProfileFields { get; set; } = new List<ImportProfileFieldModel>();
    }
}
