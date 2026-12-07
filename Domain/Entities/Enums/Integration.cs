using System.ComponentModel.DataAnnotations;

namespace Entities.Enums
{

    public enum IntegrationDirection
    {
        [Display(Name = "InBound")]
        Inbound = 1,

        [Display(Name = "Outbound")]
        Outbound = 2
    }
    public enum MappingType
    {
        EntityDropdowns = 1,
        PredefineDropdowns = 2
    }
    public enum FileExtention
    {
        xlsx = 1,
        csv = 2,
        xml = 3
    }

    public enum IntegrationName
    {
        XMLIntegration = 1
    }

    public enum Mode
    {
        entity= 1,
        query= 2
    }
}
