import React from 'react';
import type { RouteObject } from 'react-router-dom';

const University_UniversityFormDetails = React.lazy(() => import('../pages/generated/University/UniversityFormDetails'));
const University_UniversityFormList = React.lazy(() => import('../pages/generated/University/UniversityFormList'));
const Campus_CampusFormDetails = React.lazy(() => import('../pages/generated/Campus/CampusFormDetails'));
const Campus_CampusFormList = React.lazy(() => import('../pages/generated/Campus/CampusFormList'));
const College_CollegeFormDetails = React.lazy(() => import('../pages/generated/College/CollegeFormDetails'));
const College_CollegeFormList = React.lazy(() => import('../pages/generated/College/CollegeFormList'));
const Department_DepartmentFormDetails = React.lazy(() => import('../pages/generated/Department/DepartmentFormDetails'));
const Department_DepartmentFormList = React.lazy(() => import('../pages/generated/Department/DepartmentFormList'));
const Designation_DesignationFormDetails = React.lazy(() => import('../pages/generated/Designation/DesignationFormDetails'));
const Designation_DesignationFormList = React.lazy(() => import('../pages/generated/Designation/DesignationFormList'));
const AcademicSession_AcademicSessionFormDetails = React.lazy(() => import('../pages/generated/AcademicSession/AcademicSessionFormDetails'));
const AcademicSession_AcademicSessionFormList = React.lazy(() => import('../pages/generated/AcademicSession/AcademicSessionFormList'));
const AcademicProgram_AcademicProgramFormDetails = React.lazy(() => import('../pages/generated/AcademicProgram/AcademicProgramFormDetails'));
const AcademicProgram_AcademicProgramFormList = React.lazy(() => import('../pages/generated/AcademicProgram/AcademicProgramFormList'));
const AcademicSubject_AcademicSubjectFormDetails = React.lazy(() => import('../pages/generated/AcademicSubject/AcademicSubjectFormDetails'));
const AcademicSubject_AcademicSubjectFormList = React.lazy(() => import('../pages/generated/AcademicSubject/AcademicSubjectFormList'));
const GradeScaleConfig_GradeScaleConfigFormDetails = React.lazy(() => import('../pages/generated/GradeScaleConfig/GradeScaleConfigFormDetails'));
const GradeScaleConfig_GradeScaleConfigFormList = React.lazy(() => import('../pages/generated/GradeScaleConfig/GradeScaleConfigFormList'));
const RoomVenue_RoomVenueFormDetails = React.lazy(() => import('../pages/generated/RoomVenue/RoomVenueFormDetails'));
const RoomVenue_RoomVenueFormList = React.lazy(() => import('../pages/generated/RoomVenue/RoomVenueFormList'));
const FeeHead_FeeHeadFormDetails = React.lazy(() => import('../pages/generated/FeeHead/FeeHeadFormDetails'));
const FeeHead_FeeHeadFormList = React.lazy(() => import('../pages/generated/FeeHead/FeeHeadFormList'));
const ScholarshipScheme_ScholarshipSchemeFormDetails = React.lazy(() => import('../pages/generated/ScholarshipScheme/ScholarshipSchemeFormDetails'));
const ScholarshipScheme_ScholarshipSchemeFormList = React.lazy(() => import('../pages/generated/ScholarshipScheme/ScholarshipSchemeFormList'));
const AccreditationFramework_AccreditationFrameworkFormDetails = React.lazy(() => import('../pages/generated/AccreditationFramework/AccreditationFrameworkFormDetails'));
const AccreditationFramework_AccreditationFrameworkFormList = React.lazy(() => import('../pages/generated/AccreditationFramework/AccreditationFrameworkFormList'));
const RecruiterCompany_RecruiterCompanyFormDetails = React.lazy(() => import('../pages/generated/RecruiterCompany/RecruiterCompanyFormDetails'));
const RecruiterCompany_RecruiterCompanyFormList = React.lazy(() => import('../pages/generated/RecruiterCompany/RecruiterCompanyFormList'));
const SystemNotification_SystemNotificationFormDetails = React.lazy(() => import('../pages/generated/SystemNotification/SystemNotificationFormDetails'));
const SystemNotification_SystemNotificationFormList = React.lazy(() => import('../pages/generated/SystemNotification/SystemNotificationFormList'));
const AdmissionSession_AdmissionSessionFormDetails = React.lazy(() => import('../pages/generated/AdmissionSession/AdmissionSessionFormDetails'));
const AdmissionSession_AdmissionSessionFormList = React.lazy(() => import('../pages/generated/AdmissionSession/AdmissionSessionFormList'));
const AdmissionApplication_AdmissionApplicationFormDetails = React.lazy(() => import('../pages/generated/AdmissionApplication/AdmissionApplicationFormDetails'));
const AdmissionApplication_AdmissionApplicationFormList = React.lazy(() => import('../pages/generated/AdmissionApplication/AdmissionApplicationFormList'));
const StudentProfile_StudentProfileFormDetails = React.lazy(() => import('../pages/generated/StudentProfile/StudentProfileFormDetails'));
const StudentProfile_StudentProfileFormList = React.lazy(() => import('../pages/generated/StudentProfile/StudentProfileFormList'));
const StudentAcademicHistory_StudentAcademicHistoryFormDetails = React.lazy(() => import('../pages/generated/StudentAcademicHistory/StudentAcademicHistoryFormDetails'));
const StudentAcademicHistory_StudentAcademicHistoryFormList = React.lazy(() => import('../pages/generated/StudentAcademicHistory/StudentAcademicHistoryFormList'));
const StudentDocument_StudentDocumentFormDetails = React.lazy(() => import('../pages/generated/StudentDocument/StudentDocumentFormDetails'));
const StudentDocument_StudentDocumentFormList = React.lazy(() => import('../pages/generated/StudentDocument/StudentDocumentFormList'));
const Curriculum_CurriculumFormDetails = React.lazy(() => import('../pages/generated/Curriculum/CurriculumFormDetails'));
const Curriculum_CurriculumFormList = React.lazy(() => import('../pages/generated/Curriculum/CurriculumFormList'));
const CurriculumSubject_CurriculumSubjectFormDetails = React.lazy(() => import('../pages/generated/CurriculumSubject/CurriculumSubjectFormDetails'));
const CurriculumSubject_CurriculumSubjectFormList = React.lazy(() => import('../pages/generated/CurriculumSubject/CurriculumSubjectFormList'));
const FacultyMember_FacultyMemberFormDetails = React.lazy(() => import('../pages/generated/FacultyMember/FacultyMemberFormDetails'));
const FacultyMember_FacultyMemberFormList = React.lazy(() => import('../pages/generated/FacultyMember/FacultyMemberFormList'));
const ClassTimetable_ClassTimetableFormDetails = React.lazy(() => import('../pages/generated/ClassTimetable/ClassTimetableFormDetails'));
const ClassTimetable_ClassTimetableFormList = React.lazy(() => import('../pages/generated/ClassTimetable/ClassTimetableFormList'));
const AttendanceRecord_AttendanceRecordFormDetails = React.lazy(() => import('../pages/generated/AttendanceRecord/AttendanceRecordFormDetails'));
const AttendanceRecord_AttendanceRecordFormList = React.lazy(() => import('../pages/generated/AttendanceRecord/AttendanceRecordFormList'));
const ExamSession_ExamSessionFormDetails = React.lazy(() => import('../pages/generated/ExamSession/ExamSessionFormDetails'));
const ExamSession_ExamSessionFormList = React.lazy(() => import('../pages/generated/ExamSession/ExamSessionFormList'));
const ExamRegistration_ExamRegistrationFormDetails = React.lazy(() => import('../pages/generated/ExamRegistration/ExamRegistrationFormDetails'));
const ExamRegistration_ExamRegistrationFormList = React.lazy(() => import('../pages/generated/ExamRegistration/ExamRegistrationFormList'));
const ExamMarksEntry_ExamMarksEntryFormDetails = React.lazy(() => import('../pages/generated/ExamMarksEntry/ExamMarksEntryFormDetails'));
const ExamMarksEntry_ExamMarksEntryFormList = React.lazy(() => import('../pages/generated/ExamMarksEntry/ExamMarksEntryFormList'));
const ExamResultRecord_ExamResultRecordFormDetails = React.lazy(() => import('../pages/generated/ExamResultRecord/ExamResultRecordFormDetails'));
const ExamResultRecord_ExamResultRecordFormList = React.lazy(() => import('../pages/generated/ExamResultRecord/ExamResultRecordFormList'));
const TranscriptCertificate_TranscriptCertificateFormDetails = React.lazy(() => import('../pages/generated/TranscriptCertificate/TranscriptCertificateFormDetails'));
const TranscriptCertificate_TranscriptCertificateFormList = React.lazy(() => import('../pages/generated/TranscriptCertificate/TranscriptCertificateFormList'));
const FeeStructure_FeeStructureFormDetails = React.lazy(() => import('../pages/generated/FeeStructure/FeeStructureFormDetails'));
const FeeStructure_FeeStructureFormList = React.lazy(() => import('../pages/generated/FeeStructure/FeeStructureFormList'));
const FeeInvoice_FeeInvoiceFormDetails = React.lazy(() => import('../pages/generated/FeeInvoice/FeeInvoiceFormDetails'));
const FeeInvoice_FeeInvoiceFormList = React.lazy(() => import('../pages/generated/FeeInvoice/FeeInvoiceFormList'));
const FeeInvoiceLine_FeeInvoiceLineFormDetails = React.lazy(() => import('../pages/generated/FeeInvoiceLine/FeeInvoiceLineFormDetails'));
const FeeInvoiceLine_FeeInvoiceLineFormList = React.lazy(() => import('../pages/generated/FeeInvoiceLine/FeeInvoiceLineFormList'));
const PaymentCollection_PaymentCollectionFormDetails = React.lazy(() => import('../pages/generated/PaymentCollection/PaymentCollectionFormDetails'));
const PaymentCollection_PaymentCollectionFormList = React.lazy(() => import('../pages/generated/PaymentCollection/PaymentCollectionFormList'));
const ScholarshipAward_ScholarshipAwardFormDetails = React.lazy(() => import('../pages/generated/ScholarshipAward/ScholarshipAwardFormDetails'));
const ScholarshipAward_ScholarshipAwardFormList = React.lazy(() => import('../pages/generated/ScholarshipAward/ScholarshipAwardFormList'));
const LibraryBook_LibraryBookFormDetails = React.lazy(() => import('../pages/generated/LibraryBook/LibraryBookFormDetails'));
const LibraryBook_LibraryBookFormList = React.lazy(() => import('../pages/generated/LibraryBook/LibraryBookFormList'));
const LibraryBookCopy_LibraryBookCopyFormDetails = React.lazy(() => import('../pages/generated/LibraryBookCopy/LibraryBookCopyFormDetails'));
const LibraryBookCopy_LibraryBookCopyFormList = React.lazy(() => import('../pages/generated/LibraryBookCopy/LibraryBookCopyFormList'));
const LibraryCirculation_LibraryCirculationFormDetails = React.lazy(() => import('../pages/generated/LibraryCirculation/LibraryCirculationFormDetails'));
const LibraryCirculation_LibraryCirculationFormList = React.lazy(() => import('../pages/generated/LibraryCirculation/LibraryCirculationFormList'));
const HostelBuilding_HostelBuildingFormDetails = React.lazy(() => import('../pages/generated/HostelBuilding/HostelBuildingFormDetails'));
const HostelBuilding_HostelBuildingFormList = React.lazy(() => import('../pages/generated/HostelBuilding/HostelBuildingFormList'));
const HostelRoomAllocation_HostelRoomAllocationFormDetails = React.lazy(() => import('../pages/generated/HostelRoomAllocation/HostelRoomAllocationFormDetails'));
const HostelRoomAllocation_HostelRoomAllocationFormList = React.lazy(() => import('../pages/generated/HostelRoomAllocation/HostelRoomAllocationFormList'));
const TransportRoute_TransportRouteFormDetails = React.lazy(() => import('../pages/generated/TransportRoute/TransportRouteFormDetails'));
const TransportRoute_TransportRouteFormList = React.lazy(() => import('../pages/generated/TransportRoute/TransportRouteFormList'));
const TransportPass_TransportPassFormDetails = React.lazy(() => import('../pages/generated/TransportPass/TransportPassFormDetails'));
const TransportPass_TransportPassFormList = React.lazy(() => import('../pages/generated/TransportPass/TransportPassFormList'));
const PlacementDrive_PlacementDriveFormDetails = React.lazy(() => import('../pages/generated/PlacementDrive/PlacementDriveFormDetails'));
const PlacementDrive_PlacementDriveFormList = React.lazy(() => import('../pages/generated/PlacementDrive/PlacementDriveFormList'));
const PlacementOffer_PlacementOfferFormDetails = React.lazy(() => import('../pages/generated/PlacementOffer/PlacementOfferFormDetails'));
const PlacementOffer_PlacementOfferFormList = React.lazy(() => import('../pages/generated/PlacementOffer/PlacementOfferFormList'));
const IqacCriterion_IqacCriterionFormDetails = React.lazy(() => import('../pages/generated/IqacCriterion/IqacCriterionFormDetails'));
const IqacCriterion_IqacCriterionFormList = React.lazy(() => import('../pages/generated/IqacCriterion/IqacCriterionFormList'));
const IqacEvidence_IqacEvidenceFormDetails = React.lazy(() => import('../pages/generated/IqacEvidence/IqacEvidenceFormDetails'));
const IqacEvidence_IqacEvidenceFormList = React.lazy(() => import('../pages/generated/IqacEvidence/IqacEvidenceFormList'));
const ResearchProject_ResearchProjectFormDetails = React.lazy(() => import('../pages/generated/ResearchProject/ResearchProjectFormDetails'));
const ResearchProject_ResearchProjectFormList = React.lazy(() => import('../pages/generated/ResearchProject/ResearchProjectFormList'));
const ResearchPublication_ResearchPublicationFormDetails = React.lazy(() => import('../pages/generated/ResearchPublication/ResearchPublicationFormDetails'));
const ResearchPublication_ResearchPublicationFormList = React.lazy(() => import('../pages/generated/ResearchPublication/ResearchPublicationFormList'));
const LmsCourseContent_LmsCourseContentFormDetails = React.lazy(() => import('../pages/generated/LmsCourseContent/LmsCourseContentFormDetails'));
const LmsCourseContent_LmsCourseContentFormList = React.lazy(() => import('../pages/generated/LmsCourseContent/LmsCourseContentFormList'));
const LmsAssignmentSubmission_LmsAssignmentSubmissionFormDetails = React.lazy(() => import('../pages/generated/LmsAssignmentSubmission/LmsAssignmentSubmissionFormDetails'));
const LmsAssignmentSubmission_LmsAssignmentSubmissionFormList = React.lazy(() => import('../pages/generated/LmsAssignmentSubmission/LmsAssignmentSubmissionFormList'));
const UniversityEvent_UniversityEventFormDetails = React.lazy(() => import('../pages/generated/UniversityEvent/UniversityEventFormDetails'));
const UniversityEvent_UniversityEventFormList = React.lazy(() => import('../pages/generated/UniversityEvent/UniversityEventFormList'));
const EmployeePayroll_EmployeePayrollFormDetails = React.lazy(() => import('../pages/generated/EmployeePayroll/EmployeePayrollFormDetails'));
const EmployeePayroll_EmployeePayrollFormList = React.lazy(() => import('../pages/generated/EmployeePayroll/EmployeePayrollFormList'));
const GrievanceTicket_GrievanceTicketFormDetails = React.lazy(() => import('../pages/generated/GrievanceTicket/GrievanceTicketFormDetails'));
const GrievanceTicket_GrievanceTicketFormList = React.lazy(() => import('../pages/generated/GrievanceTicket/GrievanceTicketFormList'));
const DisciplinaryCase_DisciplinaryCaseFormDetails = React.lazy(() => import('../pages/generated/DisciplinaryCase/DisciplinaryCaseFormDetails'));
const DisciplinaryCase_DisciplinaryCaseFormList = React.lazy(() => import('../pages/generated/DisciplinaryCase/DisciplinaryCaseFormList'));
const AlumniProfile_AlumniProfileFormDetails = React.lazy(() => import('../pages/generated/AlumniProfile/AlumniProfileFormDetails'));
const AlumniProfile_AlumniProfileFormList = React.lazy(() => import('../pages/generated/AlumniProfile/AlumniProfileFormList'));
const AcademicCouncilMeeting_AcademicCouncilMeetingFormDetails = React.lazy(() => import('../pages/generated/AcademicCouncilMeeting/AcademicCouncilMeetingFormDetails'));
const AcademicCouncilMeeting_AcademicCouncilMeetingFormList = React.lazy(() => import('../pages/generated/AcademicCouncilMeeting/AcademicCouncilMeetingFormList'));
const AdmissionApplication_AdmissionApplicationFormDocumentList = React.lazy(() => import('../pages/generated/AdmissionApplication/AdmissionApplicationFormDocumentList'));
const AdmissionApplication_AdmissionApplicationFormDocumentDetails = React.lazy(() => import('../pages/generated/AdmissionApplication/AdmissionApplicationFormDocumentDetails'));
const StudentProfile_StudentProfileFormDocumentList = React.lazy(() => import('../pages/generated/StudentProfile/StudentProfileFormDocumentList'));
const StudentProfile_StudentProfileFormDocumentDetails = React.lazy(() => import('../pages/generated/StudentProfile/StudentProfileFormDocumentDetails'));
const IqacEvidence_IqacEvidenceFormDocumentList = React.lazy(() => import('../pages/generated/IqacEvidence/IqacEvidenceFormDocumentList'));
const IqacEvidence_IqacEvidenceFormDocumentDetails = React.lazy(() => import('../pages/generated/IqacEvidence/IqacEvidenceFormDocumentDetails'));
const ResearchProject_ResearchProjectFormDocumentList = React.lazy(() => import('../pages/generated/ResearchProject/ResearchProjectFormDocumentList'));
const ResearchProject_ResearchProjectFormDocumentDetails = React.lazy(() => import('../pages/generated/ResearchProject/ResearchProjectFormDocumentDetails'));

export const generatedRoutes: RouteObject[] = [
  { path: '/University/UniversityFormDetails', element: <University_UniversityFormDetails /> },
  { path: '/University/UniversityFormDetails/:id', element: <University_UniversityFormDetails /> },
  { path: '/University/UniversityFormList', element: <University_UniversityFormList /> },
  { path: '/Campus/CampusFormDetails', element: <Campus_CampusFormDetails /> },
  { path: '/Campus/CampusFormDetails/:id', element: <Campus_CampusFormDetails /> },
  { path: '/Campus/CampusFormList', element: <Campus_CampusFormList /> },
  { path: '/College/CollegeFormDetails', element: <College_CollegeFormDetails /> },
  { path: '/College/CollegeFormDetails/:id', element: <College_CollegeFormDetails /> },
  { path: '/College/CollegeFormList', element: <College_CollegeFormList /> },
  { path: '/Department/DepartmentFormDetails', element: <Department_DepartmentFormDetails /> },
  { path: '/Department/DepartmentFormDetails/:id', element: <Department_DepartmentFormDetails /> },
  { path: '/Department/DepartmentFormList', element: <Department_DepartmentFormList /> },
  { path: '/Designation/DesignationFormDetails', element: <Designation_DesignationFormDetails /> },
  { path: '/Designation/DesignationFormDetails/:id', element: <Designation_DesignationFormDetails /> },
  { path: '/Designation/DesignationFormList', element: <Designation_DesignationFormList /> },
  { path: '/AcademicSession/AcademicSessionFormDetails', element: <AcademicSession_AcademicSessionFormDetails /> },
  { path: '/AcademicSession/AcademicSessionFormDetails/:id', element: <AcademicSession_AcademicSessionFormDetails /> },
  { path: '/AcademicSession/AcademicSessionFormList', element: <AcademicSession_AcademicSessionFormList /> },
  { path: '/AcademicProgram/AcademicProgramFormDetails', element: <AcademicProgram_AcademicProgramFormDetails /> },
  { path: '/AcademicProgram/AcademicProgramFormDetails/:id', element: <AcademicProgram_AcademicProgramFormDetails /> },
  { path: '/AcademicProgram/AcademicProgramFormList', element: <AcademicProgram_AcademicProgramFormList /> },
  { path: '/AcademicSubject/AcademicSubjectFormDetails', element: <AcademicSubject_AcademicSubjectFormDetails /> },
  { path: '/AcademicSubject/AcademicSubjectFormDetails/:id', element: <AcademicSubject_AcademicSubjectFormDetails /> },
  { path: '/AcademicSubject/AcademicSubjectFormList', element: <AcademicSubject_AcademicSubjectFormList /> },
  { path: '/GradeScaleConfig/GradeScaleConfigFormDetails', element: <GradeScaleConfig_GradeScaleConfigFormDetails /> },
  { path: '/GradeScaleConfig/GradeScaleConfigFormDetails/:id', element: <GradeScaleConfig_GradeScaleConfigFormDetails /> },
  { path: '/GradeScaleConfig/GradeScaleConfigFormList', element: <GradeScaleConfig_GradeScaleConfigFormList /> },
  { path: '/RoomVenue/RoomVenueFormDetails', element: <RoomVenue_RoomVenueFormDetails /> },
  { path: '/RoomVenue/RoomVenueFormDetails/:id', element: <RoomVenue_RoomVenueFormDetails /> },
  { path: '/RoomVenue/RoomVenueFormList', element: <RoomVenue_RoomVenueFormList /> },
  { path: '/FeeHead/FeeHeadFormDetails', element: <FeeHead_FeeHeadFormDetails /> },
  { path: '/FeeHead/FeeHeadFormDetails/:id', element: <FeeHead_FeeHeadFormDetails /> },
  { path: '/FeeHead/FeeHeadFormList', element: <FeeHead_FeeHeadFormList /> },
  { path: '/ScholarshipScheme/ScholarshipSchemeFormDetails', element: <ScholarshipScheme_ScholarshipSchemeFormDetails /> },
  { path: '/ScholarshipScheme/ScholarshipSchemeFormDetails/:id', element: <ScholarshipScheme_ScholarshipSchemeFormDetails /> },
  { path: '/ScholarshipScheme/ScholarshipSchemeFormList', element: <ScholarshipScheme_ScholarshipSchemeFormList /> },
  { path: '/AccreditationFramework/AccreditationFrameworkFormDetails', element: <AccreditationFramework_AccreditationFrameworkFormDetails /> },
  { path: '/AccreditationFramework/AccreditationFrameworkFormDetails/:id', element: <AccreditationFramework_AccreditationFrameworkFormDetails /> },
  { path: '/AccreditationFramework/AccreditationFrameworkFormList', element: <AccreditationFramework_AccreditationFrameworkFormList /> },
  { path: '/RecruiterCompany/RecruiterCompanyFormDetails', element: <RecruiterCompany_RecruiterCompanyFormDetails /> },
  { path: '/RecruiterCompany/RecruiterCompanyFormDetails/:id', element: <RecruiterCompany_RecruiterCompanyFormDetails /> },
  { path: '/RecruiterCompany/RecruiterCompanyFormList', element: <RecruiterCompany_RecruiterCompanyFormList /> },
  { path: '/SystemNotification/SystemNotificationFormDetails', element: <SystemNotification_SystemNotificationFormDetails /> },
  { path: '/SystemNotification/SystemNotificationFormDetails/:id', element: <SystemNotification_SystemNotificationFormDetails /> },
  { path: '/SystemNotification/SystemNotificationFormList', element: <SystemNotification_SystemNotificationFormList /> },
  { path: '/AdmissionSession/AdmissionSessionFormDetails', element: <AdmissionSession_AdmissionSessionFormDetails /> },
  { path: '/AdmissionSession/AdmissionSessionFormDetails/:id', element: <AdmissionSession_AdmissionSessionFormDetails /> },
  { path: '/AdmissionSession/AdmissionSessionFormList', element: <AdmissionSession_AdmissionSessionFormList /> },
  { path: '/AdmissionApplication/AdmissionApplicationFormDetails', element: <AdmissionApplication_AdmissionApplicationFormDetails /> },
  { path: '/AdmissionApplication/AdmissionApplicationFormDetails/:id', element: <AdmissionApplication_AdmissionApplicationFormDetails /> },
  { path: '/AdmissionApplication/AdmissionApplicationFormList', element: <AdmissionApplication_AdmissionApplicationFormList /> },
  { path: '/StudentProfile/StudentProfileFormDetails', element: <StudentProfile_StudentProfileFormDetails /> },
  { path: '/StudentProfile/StudentProfileFormDetails/:id', element: <StudentProfile_StudentProfileFormDetails /> },
  { path: '/StudentProfile/StudentProfileFormList', element: <StudentProfile_StudentProfileFormList /> },
  { path: '/StudentAcademicHistory/StudentAcademicHistoryFormDetails', element: <StudentAcademicHistory_StudentAcademicHistoryFormDetails /> },
  { path: '/StudentAcademicHistory/StudentAcademicHistoryFormDetails/:id', element: <StudentAcademicHistory_StudentAcademicHistoryFormDetails /> },
  { path: '/StudentAcademicHistory/StudentAcademicHistoryFormList', element: <StudentAcademicHistory_StudentAcademicHistoryFormList /> },
  { path: '/StudentDocument/StudentDocumentFormDetails', element: <StudentDocument_StudentDocumentFormDetails /> },
  { path: '/StudentDocument/StudentDocumentFormDetails/:id', element: <StudentDocument_StudentDocumentFormDetails /> },
  { path: '/StudentDocument/StudentDocumentFormList', element: <StudentDocument_StudentDocumentFormList /> },
  { path: '/Curriculum/CurriculumFormDetails', element: <Curriculum_CurriculumFormDetails /> },
  { path: '/Curriculum/CurriculumFormDetails/:id', element: <Curriculum_CurriculumFormDetails /> },
  { path: '/Curriculum/CurriculumFormList', element: <Curriculum_CurriculumFormList /> },
  { path: '/CurriculumSubject/CurriculumSubjectFormDetails', element: <CurriculumSubject_CurriculumSubjectFormDetails /> },
  { path: '/CurriculumSubject/CurriculumSubjectFormDetails/:id', element: <CurriculumSubject_CurriculumSubjectFormDetails /> },
  { path: '/CurriculumSubject/CurriculumSubjectFormList', element: <CurriculumSubject_CurriculumSubjectFormList /> },
  { path: '/FacultyMember/FacultyMemberFormDetails', element: <FacultyMember_FacultyMemberFormDetails /> },
  { path: '/FacultyMember/FacultyMemberFormDetails/:id', element: <FacultyMember_FacultyMemberFormDetails /> },
  { path: '/FacultyMember/FacultyMemberFormList', element: <FacultyMember_FacultyMemberFormList /> },
  { path: '/ClassTimetable/ClassTimetableFormDetails', element: <ClassTimetable_ClassTimetableFormDetails /> },
  { path: '/ClassTimetable/ClassTimetableFormDetails/:id', element: <ClassTimetable_ClassTimetableFormDetails /> },
  { path: '/ClassTimetable/ClassTimetableFormList', element: <ClassTimetable_ClassTimetableFormList /> },
  { path: '/AttendanceRecord/AttendanceRecordFormDetails', element: <AttendanceRecord_AttendanceRecordFormDetails /> },
  { path: '/AttendanceRecord/AttendanceRecordFormDetails/:id', element: <AttendanceRecord_AttendanceRecordFormDetails /> },
  { path: '/AttendanceRecord/AttendanceRecordFormList', element: <AttendanceRecord_AttendanceRecordFormList /> },
  { path: '/ExamSession/ExamSessionFormDetails', element: <ExamSession_ExamSessionFormDetails /> },
  { path: '/ExamSession/ExamSessionFormDetails/:id', element: <ExamSession_ExamSessionFormDetails /> },
  { path: '/ExamSession/ExamSessionFormList', element: <ExamSession_ExamSessionFormList /> },
  { path: '/ExamRegistration/ExamRegistrationFormDetails', element: <ExamRegistration_ExamRegistrationFormDetails /> },
  { path: '/ExamRegistration/ExamRegistrationFormDetails/:id', element: <ExamRegistration_ExamRegistrationFormDetails /> },
  { path: '/ExamRegistration/ExamRegistrationFormList', element: <ExamRegistration_ExamRegistrationFormList /> },
  { path: '/ExamMarksEntry/ExamMarksEntryFormDetails', element: <ExamMarksEntry_ExamMarksEntryFormDetails /> },
  { path: '/ExamMarksEntry/ExamMarksEntryFormDetails/:id', element: <ExamMarksEntry_ExamMarksEntryFormDetails /> },
  { path: '/ExamMarksEntry/ExamMarksEntryFormList', element: <ExamMarksEntry_ExamMarksEntryFormList /> },
  { path: '/ExamResultRecord/ExamResultRecordFormDetails', element: <ExamResultRecord_ExamResultRecordFormDetails /> },
  { path: '/ExamResultRecord/ExamResultRecordFormDetails/:id', element: <ExamResultRecord_ExamResultRecordFormDetails /> },
  { path: '/ExamResultRecord/ExamResultRecordFormList', element: <ExamResultRecord_ExamResultRecordFormList /> },
  { path: '/TranscriptCertificate/TranscriptCertificateFormDetails', element: <TranscriptCertificate_TranscriptCertificateFormDetails /> },
  { path: '/TranscriptCertificate/TranscriptCertificateFormDetails/:id', element: <TranscriptCertificate_TranscriptCertificateFormDetails /> },
  { path: '/TranscriptCertificate/TranscriptCertificateFormList', element: <TranscriptCertificate_TranscriptCertificateFormList /> },
  { path: '/FeeStructure/FeeStructureFormDetails', element: <FeeStructure_FeeStructureFormDetails /> },
  { path: '/FeeStructure/FeeStructureFormDetails/:id', element: <FeeStructure_FeeStructureFormDetails /> },
  { path: '/FeeStructure/FeeStructureFormList', element: <FeeStructure_FeeStructureFormList /> },
  { path: '/FeeInvoice/FeeInvoiceFormDetails', element: <FeeInvoice_FeeInvoiceFormDetails /> },
  { path: '/FeeInvoice/FeeInvoiceFormDetails/:id', element: <FeeInvoice_FeeInvoiceFormDetails /> },
  { path: '/FeeInvoice/FeeInvoiceFormList', element: <FeeInvoice_FeeInvoiceFormList /> },
  { path: '/FeeInvoiceLine/FeeInvoiceLineFormDetails', element: <FeeInvoiceLine_FeeInvoiceLineFormDetails /> },
  { path: '/FeeInvoiceLine/FeeInvoiceLineFormDetails/:id', element: <FeeInvoiceLine_FeeInvoiceLineFormDetails /> },
  { path: '/FeeInvoiceLine/FeeInvoiceLineFormList', element: <FeeInvoiceLine_FeeInvoiceLineFormList /> },
  { path: '/PaymentCollection/PaymentCollectionFormDetails', element: <PaymentCollection_PaymentCollectionFormDetails /> },
  { path: '/PaymentCollection/PaymentCollectionFormDetails/:id', element: <PaymentCollection_PaymentCollectionFormDetails /> },
  { path: '/PaymentCollection/PaymentCollectionFormList', element: <PaymentCollection_PaymentCollectionFormList /> },
  { path: '/ScholarshipAward/ScholarshipAwardFormDetails', element: <ScholarshipAward_ScholarshipAwardFormDetails /> },
  { path: '/ScholarshipAward/ScholarshipAwardFormDetails/:id', element: <ScholarshipAward_ScholarshipAwardFormDetails /> },
  { path: '/ScholarshipAward/ScholarshipAwardFormList', element: <ScholarshipAward_ScholarshipAwardFormList /> },
  { path: '/LibraryBook/LibraryBookFormDetails', element: <LibraryBook_LibraryBookFormDetails /> },
  { path: '/LibraryBook/LibraryBookFormDetails/:id', element: <LibraryBook_LibraryBookFormDetails /> },
  { path: '/LibraryBook/LibraryBookFormList', element: <LibraryBook_LibraryBookFormList /> },
  { path: '/LibraryBookCopy/LibraryBookCopyFormDetails', element: <LibraryBookCopy_LibraryBookCopyFormDetails /> },
  { path: '/LibraryBookCopy/LibraryBookCopyFormDetails/:id', element: <LibraryBookCopy_LibraryBookCopyFormDetails /> },
  { path: '/LibraryBookCopy/LibraryBookCopyFormList', element: <LibraryBookCopy_LibraryBookCopyFormList /> },
  { path: '/LibraryCirculation/LibraryCirculationFormDetails', element: <LibraryCirculation_LibraryCirculationFormDetails /> },
  { path: '/LibraryCirculation/LibraryCirculationFormDetails/:id', element: <LibraryCirculation_LibraryCirculationFormDetails /> },
  { path: '/LibraryCirculation/LibraryCirculationFormList', element: <LibraryCirculation_LibraryCirculationFormList /> },
  { path: '/HostelBuilding/HostelBuildingFormDetails', element: <HostelBuilding_HostelBuildingFormDetails /> },
  { path: '/HostelBuilding/HostelBuildingFormDetails/:id', element: <HostelBuilding_HostelBuildingFormDetails /> },
  { path: '/HostelBuilding/HostelBuildingFormList', element: <HostelBuilding_HostelBuildingFormList /> },
  { path: '/HostelRoomAllocation/HostelRoomAllocationFormDetails', element: <HostelRoomAllocation_HostelRoomAllocationFormDetails /> },
  { path: '/HostelRoomAllocation/HostelRoomAllocationFormDetails/:id', element: <HostelRoomAllocation_HostelRoomAllocationFormDetails /> },
  { path: '/HostelRoomAllocation/HostelRoomAllocationFormList', element: <HostelRoomAllocation_HostelRoomAllocationFormList /> },
  { path: '/TransportRoute/TransportRouteFormDetails', element: <TransportRoute_TransportRouteFormDetails /> },
  { path: '/TransportRoute/TransportRouteFormDetails/:id', element: <TransportRoute_TransportRouteFormDetails /> },
  { path: '/TransportRoute/TransportRouteFormList', element: <TransportRoute_TransportRouteFormList /> },
  { path: '/TransportPass/TransportPassFormDetails', element: <TransportPass_TransportPassFormDetails /> },
  { path: '/TransportPass/TransportPassFormDetails/:id', element: <TransportPass_TransportPassFormDetails /> },
  { path: '/TransportPass/TransportPassFormList', element: <TransportPass_TransportPassFormList /> },
  { path: '/PlacementDrive/PlacementDriveFormDetails', element: <PlacementDrive_PlacementDriveFormDetails /> },
  { path: '/PlacementDrive/PlacementDriveFormDetails/:id', element: <PlacementDrive_PlacementDriveFormDetails /> },
  { path: '/PlacementDrive/PlacementDriveFormList', element: <PlacementDrive_PlacementDriveFormList /> },
  { path: '/PlacementOffer/PlacementOfferFormDetails', element: <PlacementOffer_PlacementOfferFormDetails /> },
  { path: '/PlacementOffer/PlacementOfferFormDetails/:id', element: <PlacementOffer_PlacementOfferFormDetails /> },
  { path: '/PlacementOffer/PlacementOfferFormList', element: <PlacementOffer_PlacementOfferFormList /> },
  { path: '/IqacCriterion/IqacCriterionFormDetails', element: <IqacCriterion_IqacCriterionFormDetails /> },
  { path: '/IqacCriterion/IqacCriterionFormDetails/:id', element: <IqacCriterion_IqacCriterionFormDetails /> },
  { path: '/IqacCriterion/IqacCriterionFormList', element: <IqacCriterion_IqacCriterionFormList /> },
  { path: '/IqacEvidence/IqacEvidenceFormDetails', element: <IqacEvidence_IqacEvidenceFormDetails /> },
  { path: '/IqacEvidence/IqacEvidenceFormDetails/:id', element: <IqacEvidence_IqacEvidenceFormDetails /> },
  { path: '/IqacEvidence/IqacEvidenceFormList', element: <IqacEvidence_IqacEvidenceFormList /> },
  { path: '/ResearchProject/ResearchProjectFormDetails', element: <ResearchProject_ResearchProjectFormDetails /> },
  { path: '/ResearchProject/ResearchProjectFormDetails/:id', element: <ResearchProject_ResearchProjectFormDetails /> },
  { path: '/ResearchProject/ResearchProjectFormList', element: <ResearchProject_ResearchProjectFormList /> },
  { path: '/ResearchPublication/ResearchPublicationFormDetails', element: <ResearchPublication_ResearchPublicationFormDetails /> },
  { path: '/ResearchPublication/ResearchPublicationFormDetails/:id', element: <ResearchPublication_ResearchPublicationFormDetails /> },
  { path: '/ResearchPublication/ResearchPublicationFormList', element: <ResearchPublication_ResearchPublicationFormList /> },
  { path: '/LmsCourseContent/LmsCourseContentFormDetails', element: <LmsCourseContent_LmsCourseContentFormDetails /> },
  { path: '/LmsCourseContent/LmsCourseContentFormDetails/:id', element: <LmsCourseContent_LmsCourseContentFormDetails /> },
  { path: '/LmsCourseContent/LmsCourseContentFormList', element: <LmsCourseContent_LmsCourseContentFormList /> },
  { path: '/LmsAssignmentSubmission/LmsAssignmentSubmissionFormDetails', element: <LmsAssignmentSubmission_LmsAssignmentSubmissionFormDetails /> },
  { path: '/LmsAssignmentSubmission/LmsAssignmentSubmissionFormDetails/:id', element: <LmsAssignmentSubmission_LmsAssignmentSubmissionFormDetails /> },
  { path: '/LmsAssignmentSubmission/LmsAssignmentSubmissionFormList', element: <LmsAssignmentSubmission_LmsAssignmentSubmissionFormList /> },
  { path: '/UniversityEvent/UniversityEventFormDetails', element: <UniversityEvent_UniversityEventFormDetails /> },
  { path: '/UniversityEvent/UniversityEventFormDetails/:id', element: <UniversityEvent_UniversityEventFormDetails /> },
  { path: '/UniversityEvent/UniversityEventFormList', element: <UniversityEvent_UniversityEventFormList /> },
  { path: '/EmployeePayroll/EmployeePayrollFormDetails', element: <EmployeePayroll_EmployeePayrollFormDetails /> },
  { path: '/EmployeePayroll/EmployeePayrollFormDetails/:id', element: <EmployeePayroll_EmployeePayrollFormDetails /> },
  { path: '/EmployeePayroll/EmployeePayrollFormList', element: <EmployeePayroll_EmployeePayrollFormList /> },
  { path: '/GrievanceTicket/GrievanceTicketFormDetails', element: <GrievanceTicket_GrievanceTicketFormDetails /> },
  { path: '/GrievanceTicket/GrievanceTicketFormDetails/:id', element: <GrievanceTicket_GrievanceTicketFormDetails /> },
  { path: '/GrievanceTicket/GrievanceTicketFormList', element: <GrievanceTicket_GrievanceTicketFormList /> },
  { path: '/DisciplinaryCase/DisciplinaryCaseFormDetails', element: <DisciplinaryCase_DisciplinaryCaseFormDetails /> },
  { path: '/DisciplinaryCase/DisciplinaryCaseFormDetails/:id', element: <DisciplinaryCase_DisciplinaryCaseFormDetails /> },
  { path: '/DisciplinaryCase/DisciplinaryCaseFormList', element: <DisciplinaryCase_DisciplinaryCaseFormList /> },
  { path: '/AlumniProfile/AlumniProfileFormDetails', element: <AlumniProfile_AlumniProfileFormDetails /> },
  { path: '/AlumniProfile/AlumniProfileFormDetails/:id', element: <AlumniProfile_AlumniProfileFormDetails /> },
  { path: '/AlumniProfile/AlumniProfileFormList', element: <AlumniProfile_AlumniProfileFormList /> },
  { path: '/AcademicCouncilMeeting/AcademicCouncilMeetingFormDetails', element: <AcademicCouncilMeeting_AcademicCouncilMeetingFormDetails /> },
  { path: '/AcademicCouncilMeeting/AcademicCouncilMeetingFormDetails/:id', element: <AcademicCouncilMeeting_AcademicCouncilMeetingFormDetails /> },
  { path: '/AcademicCouncilMeeting/AcademicCouncilMeetingFormList', element: <AcademicCouncilMeeting_AcademicCouncilMeetingFormList /> },
  { path: '/AdmissionApplication/AdmissionApplicationFormDocumentList', element: <AdmissionApplication_AdmissionApplicationFormDocumentList /> },
  { path: '/AdmissionApplication/AdmissionApplicationFormDocumentDetails', element: <AdmissionApplication_AdmissionApplicationFormDocumentDetails /> },
  { path: '/AdmissionApplication/AdmissionApplicationFormDocumentDetails/:id', element: <AdmissionApplication_AdmissionApplicationFormDocumentDetails /> },
  { path: '/StudentProfile/StudentProfileFormDocumentList', element: <StudentProfile_StudentProfileFormDocumentList /> },
  { path: '/StudentProfile/StudentProfileFormDocumentDetails', element: <StudentProfile_StudentProfileFormDocumentDetails /> },
  { path: '/StudentProfile/StudentProfileFormDocumentDetails/:id', element: <StudentProfile_StudentProfileFormDocumentDetails /> },
  { path: '/IqacEvidence/IqacEvidenceFormDocumentList', element: <IqacEvidence_IqacEvidenceFormDocumentList /> },
  { path: '/IqacEvidence/IqacEvidenceFormDocumentDetails', element: <IqacEvidence_IqacEvidenceFormDocumentDetails /> },
  { path: '/IqacEvidence/IqacEvidenceFormDocumentDetails/:id', element: <IqacEvidence_IqacEvidenceFormDocumentDetails /> },
  { path: '/ResearchProject/ResearchProjectFormDocumentList', element: <ResearchProject_ResearchProjectFormDocumentList /> },
  { path: '/ResearchProject/ResearchProjectFormDocumentDetails', element: <ResearchProject_ResearchProjectFormDocumentDetails /> },
  { path: '/ResearchProject/ResearchProjectFormDocumentDetails/:id', element: <ResearchProject_ResearchProjectFormDocumentDetails /> },
];
