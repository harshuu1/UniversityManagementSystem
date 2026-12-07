namespace DTOs.RestPullIntegration
{
    public class RestResponseFieldDto
    {
        public string? JsonKey { get; set; }
        public string? JsonValue { get; set; }
    }

    public class RestResponseFieldsResponseDto
    {
        public IEnumerable<RestResponseFieldDto>? LeafKeys { get; set; }
        public IEnumerable<RestResponseFieldDto>? HeaderKeys { get; set; }

    }
}
