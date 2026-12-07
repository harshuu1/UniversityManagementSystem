using Microsoft.AspNetCore.Http;

namespace DTOs.ImportProfile
{
    public class ImporterDTO
    {

        public int Id { get; set; }


        public int ProfileId { get; set; }

        public int StatusId { get; set; }
        public string? FileName { get; set; }
        public IFormFile? FormFile { get; set; }
        public byte[]? FileContent { get; set; }



    }
}
