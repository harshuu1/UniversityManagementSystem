
namespace DTOs.FileIntegrations;

public class CreateHeaderDTO
{
    public int ID { get; set; }

    public int? DirectionType { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public bool? TaskEnabled { get; set; }
}