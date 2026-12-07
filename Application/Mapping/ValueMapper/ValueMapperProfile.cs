using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using DTOs.ValueMapper;
using Entities.Models.ValueMapper;

namespace Mappings.ValueMapper
{
    public class ValueMapperProfile : Profile
    {
        public ValueMapperProfile() 
        { 
            CreateMap<ValueMapperDTO, ValueMapperModel>(); 
        }
     
    }
}
