using Application.AuditResolver;
using AutoMapper;
using Entities.Models.PlacementDrive;

namespace Mappings.PlacementDrive
{
    public class PlacementDriveProfile : Profile
    {
        public PlacementDriveProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.PlacementDrive.CardView.PlacementDriveCardViewProfileDTO, PlacementDriveModel>()
                .AfterMap<AuditResolver<DTOs.PlacementDrive.CardView.PlacementDriveCardViewProfileDTO, PlacementDriveModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<PlacementDriveModel, DTOs.PlacementDrive.List.PlacementDriveListProfileDTO>();

            #endregion
        }
    }
}
