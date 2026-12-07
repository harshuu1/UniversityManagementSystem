using Application.AuditResolver;
using AutoMapper;
using DTOs.SequenceFormat;
using Entities.Models.SequenceFormat;

namespace Mappings.SequenceFormat
{
    public class SequenceFormatProfile : Profile
    {
        public SequenceFormatProfile()
        {
            #region POST & PUT Dto Mapping
          
            CreateMap<SequenceFormatDTO, SequenceFormatModel>()
             .AfterMap<AuditResolver<SequenceFormatDTO, SequenceFormatModel>>();
            CreateMap<SequenceFormatModel, SequenceFormatDTO>();
            #endregion
        }
    }
}
