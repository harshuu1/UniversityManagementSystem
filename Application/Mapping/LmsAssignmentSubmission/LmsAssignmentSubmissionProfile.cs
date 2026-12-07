using Application.AuditResolver;
using AutoMapper;
using Entities.Models.LmsAssignmentSubmission;

namespace Mappings.LmsAssignmentSubmission
{
    public class LmsAssignmentSubmissionProfile : Profile
    {
        public LmsAssignmentSubmissionProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.LmsAssignmentSubmission.CardView.LmsAssignmentSubmissionCardViewProfileDTO, LmsAssignmentSubmissionModel>()
                .AfterMap<AuditResolver<DTOs.LmsAssignmentSubmission.CardView.LmsAssignmentSubmissionCardViewProfileDTO, LmsAssignmentSubmissionModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<LmsAssignmentSubmissionModel, DTOs.LmsAssignmentSubmission.List.LmsAssignmentSubmissionListProfileDTO>();

            #endregion
        }
    }
}
