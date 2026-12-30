using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace NiyojakProdWeb
{
    public class ResponseObjects
    {
    }
    public class LogInData
    {
        public PraantMasterBALwcf PraantData { get; set; }
        public List<StaticMasterBALwcf> StaticMasterList { get; set; }
        public List<StateMasterBALwcf> StateMasterList { get; set; }
        public List<LevelMasterBALwcf> LevelMasterList { get; set; }
        public List<GatividhiMasterBALwcf> GatividhiMasterList { get; set; }
        public List<AayaamMasterBALwcf> AayaamMasterList { get; set; }
        public List<DaayitvaMasterBALwcf> DaayitvaMasterList { get; set; }
        public List<GeoUnitMasterBALwcf> GeoUnitList { get; set; }
        public UserDetailBALwcf UserData { get; set; }
        public List<AbhiyanSwayamsevakBALwcf> AbhiyanSwayamsevakData { get; set; }
        public List<offlineconfig> offlineconfiglist { get; set; }

        public ddl ddldata { get; set; }

        public List<getshaakhapustikalistResponse> list { get; set; }
        public List<OfflineShaakhaaMasterBALwcf> vistarlist { get; set; }
        public List<OfflineShaakhaaMasterBALwcf> shaakhalist { get; set; }
        public List<ShaakhaaVrutta> vistarvruttalist { get; set; }
        public List<ShaakhaaVrutta> shaakhavruttalist { get; set; }
        public List<staticdetail> Data { get; set; }
        public List<mediaList> mediaList { get; set; }
        //public List<AbhiyaanParticipantBALwcf> AbhiyaanParticipantList { get; set; }
        //public List<AbhiyaanParticipantCountBALwcf> AbhiyaanParticipantCountList { get; set; }
        //public List<AbhiyaanAttendanceBALwcf> AbhiyaanAttendanceList { get; set; }
    }

    public class ddl
    {
        public int LevelID { get; set; }
        public int ismandal { get; set; }
        public int isvasti { get; set; }
        public int GeoUnitID { get; set; } = 0;
        public int? ParentMahaanagarID { get; set; }
        public int? ParentVibhaagID { get; set; }
        public int? ParentBhaagID { get; set; }
        public int? ParentNagarID { get; set; }
        public int? ParentUpaNagarID { get; set; }
        public int? ParentMandalID { get; set; }
        public int? ParentGraamID { get; set; }
        public int? ParentVastiID { get; set; }
        public int? shaakhaid { get; set; }
    }

    public class ValidateAppUserResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Boolean? IsValidUser { get; set; }
        public LogInData LogInData { get; set; }

    }

    public class GetSwayamsevaksForAppGridResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<SwayamsevakForAppGridBALwcf> SwayamsevakList { get; set; }

    }

    public class DeleteSwayamsevakDataForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }

    public class SwayamsevakExportForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public String noofpage { get; set; }
        public List<SwayamsevakFullDetailBALwcf> SwayamsevakList { get; set; }

    }

    public class SwayamsevakExportForAppResponsepagination
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public String noofpage { get; set; }
        public List<SwayamsevakFullDetailBALwcfforexcel> SwayamsevakList { get; set; }

    }

    public class SaveSwayamsevakAppDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32 OutputSwayamsevakID { get; set; }

    }

    public class SaveMyProfileAppDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }

    #region Sankalp
    public class GetSankalpForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public SankalpMasterBALwcf SankalpInfo { get; set; }
    }

    public class GetKaaryaSthitiForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public KaaryaSthitiBALwcf KaaryaSthitiInfo { get; set; }
    }

    public class GetSankalpAndKaaryaSthitiForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public SankalpMasterBALwcf SankalpInfo { get; set; }
        public KaaryaSthitiBALwcf KaaryaSthitiInfo { get; set; }
    }

    public class SaveSankalpForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32 OutputSankalpID { get; set; }
    }
    #endregion

    #region Get Swayamsevak Pages
    public class GetSwayamsevakBasicInfoResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public SwayamsevakBasicInfoBALwcf SwayamsevakBasicInfo { get; set; }
    }

    public class GetSwayamsevakOtherInfoResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public SwayamsevakOtherInfoBALwcf SwayamsevakOtherInfo { get; set; }
    }

    public class SwayamsevakSanghaShikshanShaaririkVishay
    {
        public SwayamsevakSanghaShikshanBALwcf SwayamsevakSanghaShikshan { get; set; }
        public List<SwayamsevakShaaririkVishayBALwcf> ListShaaririkVishay { get; set; }
    }
    public class GetSwayamsevakSanghaShikshanShaaririkVishayResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public SwayamsevakSanghaShikshanShaaririkVishay SanghaShikshanShaaririk { get; set; }
    }

    //public class GetSwayamsevakSanghaShikshanResponse
    //{
    //    public String Status { get; set; }
    //    public String Message { get; set; }
    //    public SwayamsevakSanghaShikshanBALwcf SwayamsevakSanghaShikshan { get; set; }
    //}

    public class GetSwayamsevakOccupationResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public SwayamsevakOccupationBALwcf SwayamsevakOccupation { get; set; }
    }

    public class GetSwayamsevakGhoshResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<SwayamsevakGhoshVishayBALwcf> ListSwayamsevakGhosh { get; set; }
    }

    public class GetSwayamsevakShaaririkGhoshResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public SwayamsevakShaaririkGhoshBALwcf SwayamsevakShaaririkGhosh { get; set; }
    }

    public class GetSwayamsevakDaayitvaResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<SwayamsevakDaayitvaBALwcf> SwayamsevakDaayitvaList { get; set; }
    }

    public class GetSwayamsevakDaayitvaPageDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public SwayamsevakDaayitvaPageData PageData { get; set; }
    }

    public class GetSwayamsevakDaayitvaDetailForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public SwayamsevakDaayitvaBALwcf SwayamsevakDaayitva { get; set; }
        public SwayamsevakOtherDaayitvaBALwcf SwayamsevakOtherDaayitva { get; set; }
    }

    public class SwayamsevakSoochis
    {
        public List<SoochiMemberBALwcf> TaggedSoochi { get; set; }
        public List<SoochiSharingBALwcf> SharedSoochi { get; set; }
    }

    public class GetSwayamsevakSoochisResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public SwayamsevakSoochis SwayamsevakSoochis { get; set; }
    }
    #endregion

    #region Static / Master data
    public class GetSanghaPreritSansthaaResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<SanghaPreritSansthaaBALwcf> SanghaPreritSansthaaList { get; set; }
    }

    public class GetEducationUniversitysForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<EducationUniversityBALwcf> EducationUniversityList { get; set; }
    }

    public class GetEducationInstitutionsForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<EducationInstitutionBALwcf> EducationInstitutionList { get; set; }
    }

    public class GetEducationProgramsForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<EducationProgramBALwcf> EducationProgramList { get; set; }
    }

    public class GetEducationCoursesForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<EducationCourseBALwcf> EducationCourseList { get; set; }
    }

    public class GetDistrictsForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<DistrictMasterBALwcf> DistrictList { get; set; }
    }

    public class GetGeoUnitMasterForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<GeoUnitMasterBALwcf> GeoUnitMasterList { get; set; }
    }
    #endregion

    public class SaveSwayamsevakAppPagesResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32 OutputSwayamsevakID { get; set; }
    }

    #region Join RSS
    public class JoinRSSByStatus
    {
        public Int32? StatusID { get; set; }
        public String StatusCode { get; set; }
        public Int32? MaleCountByStatus { get; set; }
        public Int32? FemaleCountByStatus { get; set; }
    }

    public class JoinRSSByStatustypewise
    {
        public Int32? StatusID { get; set; }
        public String StatusCode { get; set; }
        public String naav { get; set; }
        public Int32? MaleCountByStatus { get; set; }
        public Int32? FemaleCountByStatus { get; set; }
    }

    public class GetJoinRSSGridByStatusResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<JoinRSSByStatus> ListJoinRSSByStatus { get; set; }
    }

    public class GetJoinRSSGridForAppTrans
    {
        public List<JoinRSSBALwcf> ListJoinRSS { get; set; }
        public List<JoinRSSByStatus> ListJoinRSSByStatus { get; set; }
        public List<JoinRSSByStatustypewise> ListJoinRSSByStatustypewise { get; set; }
    }

    public class GetJoinRSSGridForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<JoinRSSBALwcf> ListJoinRSS { get; set; }
        public List<JoinRSSByStatus> ListJoinRSSByStatus { get; set; }
        public List<JoinRSSByStatustypewise> ListJoinRSSByStatustypewise { get; set; }
    }



    public class GetJoinRSSDataForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public JoinRSSBALwcf JoinRSSData { get; set; }
    }

    public class SaveJoinRSSForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32? OutputJoinRSSID { get; set; }
    }
    public class DeleteJoinRSSForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }
    #endregion

    public class GetSwayamsevakDetailsForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public SwayamsevakFullDetailBALwcf FullDetail { get; set; }

    }

    #region Sewa Vasti
    public class GetSewaVastiForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<SewaVastiMasterBALwcf> SewaVastiList { get; set; }
    }

    public class SaveSewaVastiForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32? SewaVastiID { get; set; }
    }

    public class DeleteSewaVastiForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }
    #endregion

    #region Shaakhaa Pages
    public class GetShaakhaasForAppGridResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<ShaakhaaMasterBALwcf> ShaakhaaList { get; set; }
    }

    public class GetShaakhaaDetailsForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public ShaakhaaMasterBALwcf ShaakhaaItem { get; set; }
    }

    public class GetShaakhaaToliSadasyaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<ShaakhaaToliSadasya> ListToliSadasya { get; set; }
    }

    public class GetShaakhaaPatForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<SwayamsevakBasicInfoBALwcf> ShaakhaaPat { get; set; }
    }

    public class SaveShaakhaaAppDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32 OutputShaakhaaID { get; set; }
    }

    public class SaveShaakhaaCoordinatesForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }

    public class GetShaakhaaVruttaListForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<ShaakhaaVruttaBALwcf> ShaakhaaVruttaList { get; set; }
    }

    public class SaveShaakhaaVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32 OutputShaakhaaVruttaID { get; set; }
    }

    public class DeleteShaakhaaVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }

    public class DeleteShaakhaaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }

    public class GetShaakhaaSewaVastiLinksForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<ShaakhaaSewaVastiLinkBALwcf> ShaakhaaSewaVastiLinkList { get; set; }
    }

    public class SaveShaakhaaSewaVastiLinkForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32 OutputShaakhaaID { get; set; }
    }
    #endregion

    #region Soochi Pages
    public class GetSoochisForAppGridResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<SoochiMasterBALwcf> SoochiList { get; set; }
    }

    public class GetSoochiDetailsForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public SoochiMasterBALwcf SoochiItem { get; set; }

    }

    public class GetSoochiMembersForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<SoochiMemberBALwcf> MembersList { get; set; }
    }

    public class GetSoochiSharingsForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<SoochiSharingBALwcf> SharingsList { get; set; }
    }

    public class SaveSoochiAppDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32 OutputSoochiID { get; set; }

    }

    public class GetSoochiSharingSwayamsevaksForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<SwayamsevakForAppGridBALwcf> SwayamsevakList { get; set; }

    }

    public class GetSoochiMemberSwayamsevaksForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<SwayamsevakForAppGridBALwcf> SwayamsevakList { get; set; }

    }

    public class SaveSoochiSharingAppDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32 OutputSoochiSharingID { get; set; }

    }

    public class SaveSoochiMemberAppDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32 OutputSoochiMemberID { get; set; }
    }

    public class DeleteSoochiSharingAppDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

    }

    public class DeleteSoochiMemberAppDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }

    public class DeleteSoochiForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }
    #endregion

    #region Events
    public class GetEventListForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<EventMasterBALwcf> ListEventMaster { get; set; }
        public List<datafiles> EventFiles { get; set; }
    }

    public class datafiles
    {
        public String filepath { get; set; }
        public Int32 Eventid { get; set; }
        public Int32 Pkid { get; set; }
    }

    public class SaveEventDataForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32 OutputEventID { get; set; }
    }

    public class GetSwayamsevakCalendarForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<SwayamsevakCalendarBALwcf> ListSwayamsevakCalendar { get; set; }

    }

    public class GetEventApekshitListForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<EventApekshitSwayamsevakBALwcf> ListEventApekshitSwayamsevak { get; set; }
    }

    public class SaveEventApekshitSwayamsevakForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32 OutputEventID { get; set; }
        public Int32 Statuscode { get; set; }
    }

    public class DeleteEventApekshitSwayamsevakForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }

    public class ChangeEventOwnerForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }

    public class GetEventVruttaListForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<EventVruttaBALwcf> ListEventVrutta { get; set; }
    }

    public class SaveEventVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }

    public class DeleteEventVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }

    public class checkeventstatusResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public int isfuture { get; set; }
    }

    public class getupastitreportResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public upasitcount upasitcount { get; set; }
        public List<upasitcountDetail> dlevel { get; set; }
        public List<upasitcountDetail> slevel { get; set; }
    }


    public class upasitcountDetail
    {
        public String Label { get; set; }
        public int totalUpasthitCnt { get; set; }
        public int totalPresentCnt { get; set; }
        public int totalHalfpresentCnt { get; set; }
        public int totalAbsentCnt { get; set; }
        public int totalNewJoinedCnt { get; set; }
        public int totalApekshitCnt { get; set; }
        public int totalPercent { get; set; }

    }

    #endregion

    #region Abhiyaan
    public class SaveAbhiyaanVruttaAppDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<AbhiyaanVruttaBALwcf> AbhiyaanVruttaList { get; set; }
    }

    public class GetAbhiyaanVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<AbhiyaanVruttaBALwcf> AbhiyaanVruttaList { get; set; }

    }

    public class GetAbhiyaanVruttaByGeoUnitForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public AbhiyaanVruttaBALwcf AbhiyaanVruttaSummary { get; set; }
        public List<AbhiyaanVruttaBALwcf> AbhiyaanVruttaList { get; set; }
        public Int32 MenCount { get; set; }
        public Int32 WomenCount { get; set; }
        public Int32 AttendanceMen { get; set; }
        public Int32 AttendanceWomen { get; set; }
    }

    public class GetAbhiyaanVruttaSummaryByGeoUnitForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<AbhiyaanVruttaSummaryByGeoUnit> VruttaList { get; set; }
        public List<AbhiyaanVruttaDetailByGeoUnit> DetailVruttaList { get; set; }
    }

    public class GetVisheshVyaktisAppDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<VisheshVyaktiMasterBALwcf> VisheshVyaktiList { get; set; }
    }

    public class GetVisheshVyaktiDetailsForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public VisheshVyaktiMasterBALwcf VisheshVyaktiObject { get; set; }
    }

    public class SaveVisheshVyaktiAppDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32 OutputVisheshVyaktiID { get; set; }
    }

    public class GetAbhiyaanParticipantsForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<AbhiyaanParticipantBALwcf> AbhiyaanParticipantList { get; set; }
    }

    public class SaveAbhiyaanParticipantAppDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32 OutputAbhiyaanParticipantID { get; set; }
    }

    public class GetAbhiyaanAttendanceGridForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<AbhiyaanAttendanceGridBALwcf> AbhiyaanAttendanceGridList { get; set; }
    }

    public class GetAbhiyaanAttendanceForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<AbhiyaanAttendanceBALwcf> AbhiyaanAttendanceList { get; set; }
    }

    public class SaveAbhiyaanAttendanceAppDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<AbhiyaanAttendanceBALwcf> AbhiyaanAttendanceList { get; set; }
    }

    public class GetAbhiyaanVruttaGraphByGeoUnitForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<AbhiyaanVruttaGraphByGeoUnit> VruttaGraphList { get; set; }
    }
    #endregion

    #region Swayamsevak Transfer
    public class GetSwayamsevakTransferForAppGridResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<SwayamsevakTransferBALwcf> SwayamsevakTransferList { get; set; }

    }

    public class GetSwayamsevakTransferDetailsForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public SwayamsevakTransferBALwcf SwayamsevakTransferItem { get; set; }
    }
    public class DeleteSwayamsevakTransferForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }

    public class SaveSwayamsevakTransferForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32? OutputSwayamsevakTransferID { get; set; }
    }

    #endregion

    #region Nidhi Sankalan Vrutta
    public class NidhiSankalanParticipantVisheshVyakti
    {
        public String GeoUnitName { get; set; }
        public String PersonName { get; set; }
        public String MobileNumber { get; set; }
        public Int32? GenderID { get; set; }
        public String GenderCode { get; set; }
        public Int32? CategoryID { get; set; }
        public String CategoryCode { get; set; }
        public String Remark { get; set; }
        public String CreatedByName { get; set; }
    }

    public class GetNidhiSankalanParticipantVisheshVyaktiForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<NidhiSankalanParticipantVisheshVyakti> ListParticipantVisheshVyakti { get; set; }
    }
    #endregion

    public class IsVersionCompatibleForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Boolean IsVersionCompatible { get; set; }
        public Boolean IsDataSyncRequired { get; set; }
    }

    public class ChangePasswordForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }

    public class ResetDataForApp
    {
        public List<GeoUnitMasterBALwcf> GeoUnitList { get; set; }
        public List<StaticMasterBALwcf> StaticMasterList { get; set; }
    }

    public class ResetDataForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public ResetDataForApp ResetData { get; set; }
    }

    public class ShaakhaaVruttaDataForApp
    {
        public List<ShaakhaaVruttaDetail> ListShaakhaaVruttaDetail { get; set; }
        public List<ShaakhaaVruttaSummary> ListShaakhaaVruttaSummary { get; set; }
    }

    public class ShaakhaaVruttaDetail
    {
        public Int32? ShaakhaaID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? FrequencyID { get; set; }
        public String FrequencyCode { get; set; }
        public Int32? ConductingDaysCount { get; set; }
    }

    public class ShaakhaaVruttaSummary
    {
        public Int32? ShaakhaaEQ0 { get; set; }
        public Int32? Shaakhaa1To24 { get; set; }
        public Int32? ShaakhaaGTE25 { get; set; }
        public Int32? ShaakhaaEQ30 { get; set; }
        public Int32? SaaptaahikEQ0 { get; set; }
        public Int32? Saaptaahik1To3 { get; set; }
        public Int32? SaaptaahikGTE4 { get; set; }
        public Int32? MaasikEQ0 { get; set; }
        public Int32? MaasikEQ1 { get; set; }
    }

    public class BhaugolikVistaar
    {
        public Int32? TotalNagarCount { get; set; }
        public Int32? TotalNagarCountGraamin { get; set; }
        public Int32? TotalNagarCountShahari { get; set; }
        public Int32? TotalShaharCount { get; set; }
        public Int32? TotalMandalCount { get; set; }
        public Int32? TotalGraamCount { get; set; }
        public Int32? TotalVastiCount { get; set; }
        public Int32? TotalShaakhaaCount { get; set; }

        public Int32? ShaakhaaYuktaNagarCount { get; set; }
        public Int32? SaaptaahikYuktaNagarCount { get; set; }
        public Int32? MandaliYuktaNagarCount { get; set; }
        public Int32? GatividhiYuktaNagarCount { get; set; }
        public Int32? ShaakhaaYuktaNagarCountGraamin { get; set; }
        public Int32? SaaptaahikYuktaNagarCountGraamin { get; set; }
        public Int32? MandaliYuktaNagarCountGraamin { get; set; }
        public Int32? GatividhiYuktaNagarCountGraamin { get; set; }

        public Int32? ShaakhaaYuktaNagarCountShahari { get; set; }
        public Int32? SaaptaahikYuktaNagarCountShahari { get; set; }
        public Int32? MandaliYuktaNagarCountShahari { get; set; }
        public Int32? GatividhiYuktaNagarCountShahari { get; set; }

        public Int32? ShaakhaaYuktaShaharCount { get; set; }
        public Int32? SaaptaahikYuktaShaharCount { get; set; }
        public Int32? MandaliYuktaShaharCount { get; set; }
        public Int32? GatividhiYuktaShaharCount { get; set; }

        public Int32? ShaakhaaYuktaMandalCount { get; set; }
        public Int32? SaaptaahikYuktaMandalCount { get; set; }
        public Int32? MandaliYuktaMandalCount { get; set; }
        public Int32? GatividhiYuktaMandalCount { get; set; }

        public Int32? ShaakhaaYuktaGraamCount { get; set; }
        public Int32? SaaptaahikYuktaGraamCount { get; set; }
        public Int32? MandaliYuktaGraamCount { get; set; }
        public Int32? GatividhiYuktaGraamCount { get; set; }

        public Int32? ShaakhaaYuktaVastiCount { get; set; }
        public Int32? SaaptaahikYuktaVastiCount { get; set; }
        public Int32? MandaliYuktaVastiCount { get; set; }
        public Int32? GatividhiYuktaVastiCount { get; set; }


        public Int32? TotalUpNagarCount { get; set; }
        public Int32? ShaakhaaYuktaUpNagarCount { get; set; }
        public Int32? SaaptaahikYuktaUpNagarCount { get; set; }
        public Int32? MandaliYuktaUpNagarCount { get; set; }
        public Int32? GatividhiYuktaUpNagarCount { get; set; }
    }
    public class HomeScreenDataForApp
    {
        public Int32? ShishuCount { get; set; }
        public Int32? Notificationcount { get; set; }
        public Int32? BaalCount { get; set; }
        public Int32? TarunVidyaarthiCount { get; set; }
        public Int32? TarunVyavasaayeeCount { get; set; }
        public Int32? ProudhaVyavasaayeeCount { get; set; }
        public Int32? UnknownAgeCount { get; set; }
        public Int32? PratidnyitCount { get; set; }
        public Int32? TrutiyaVarshaShikshitCount { get; set; }
        public Int32? DwitiyaVarshaShikshitCount { get; set; }
        public Int32? PrathamVarshaShikshitCount { get; set; }
        public Int32? PraathamikShikshitCount { get; set; }
        public Int32? PrarambhikShikshitCount { get; set; }
        public Int32? NoShikshanCount { get; set; }
        public Int32? ShaakhaaKaaryakartaaCount { get; set; }
        public Int32? DailyShaakhaaKaaryakartaaCount { get; set; }
        public Int32? SaaptaahikMilanKaaryakartaaCount { get; set; }
        public Int32? MaasikMilanKaaryakartaaCount { get; set; }
        public Int32? VastiKaaryakartaaCount { get; set; }
        public Int32? GraamKaaryakartaaCount { get; set; }
        public Int32? MandalKaaryakartaaCount { get; set; }
        public Int32? NagarKaaryakartaaCount { get; set; }
        public Int32? ShaharKaaryakartaaCount { get; set; }
        public Int32? BhaagKaaryakartaaCount { get; set; }
        public Int32? VibhaagKaaryakartaaCount { get; set; }
        public Int32? MahaanagarKaaryakartaaCount { get; set; }
        public Int32? PraantKaaryakartaaCount { get; set; }
        public Int32? KshetraKaaryakartaaCount { get; set; }
        public Int32? AkhilBhaaratiyaKaaryakartaaCount { get; set; }
        public Int32? PravaaseeKaaryakartaaCount { get; set; }
        public Int32? TotalKaaryakartaaCount { get; set; }
        public Int32? GatividhiKaaryakartaaCount { get; set; }
        public Int32? AayaamKaaryakartaaCount { get; set; }
        public Int32? SanghaPreritSansthaaKaaryakartaaCount { get; set; }
        public Int32? SocialOrganizationKaaryakartaaCount { get; set; }
        public Int32? TotalStudentCount { get; set; }
        public Int32? TotalVyavasaayeeCount { get; set; }
        public Int32? TotalSwayamsevakCount { get; set; }
        public List<KaaryakartaaCountByGatividhi> ListKaaryakartaaCountByGatividhi { get; set; }
        public List<KaaryakartaaCountByAayaam> ListKaaryakartaaCountByAayaam { get; set; }
        public List<SwayamsevakCountByStudentCategory> ListSwayamsevakCountByStudentCategory { get; set; }
        public List<SwayamsevakCountByVyavasaayeeCategory> ListSwayamsevakCountByVyavasaayeeCategory { get; set; }
        public List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation> ListSanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation { get; set; }
        public List<SocialOrganizationKaaryakartaaCountByAreaOfOperation> ListSocialOrganizationKaaryakartaaCountByAreaOfOperation { get; set; }
        public List<ShaakhaaCountByVayogat> ListShaakhaaCountByVayogat { get; set; }
        public List<ShaakhaaVruttaDetail> ListShaakhaaVruttaDetail { get; set; }
        public ShaakhaaVruttaSummary ShaakhaaVruttaSummaryData { get; set; }
        public BhaugolikVistaar BhaugolikVistaarData { get; set; }
        public List<YesterdayVrutta> ListYesterdayVrutta { get; set; }
        public List<ShaakhaaCountByVayogat> ListYesterdayPraantShaakhaaCountByVayogat { get; set; }
        public List<SankalpitShaakhaaBySankalpAadhaar> ListSankalpByAadhaar { get; set; }
        public Int32? MaasikMilanCount { get; set; }
        public Int32? SanghaMandaliCount { get; set; }
        public List<AppVersionBALwcf> AppVersion { get; set; }
        public List<YesterdayVruttaSummary> ListYesterdayVruttaSummary { get; set; }
        public List<getcount> BloodGroup { get; set; }
        public List<getcount> MotherTongue { get; set; }
        public List<getcount> AreaOfInterest { get; set; }
        public List<getcount> AreaOfExpertise { get; set; }
        public List<getcount> sangaayu { get; set; }
        public List<getcount> goshwad { get; set; }
        public List<offlineconfig> offlineconfiglist { get; set; }
        public Ganavesh GanaveshData { get; set; }
        public Vehicle VehicleData { get; set; }
    }

    public class getcount
    {
        public String CodeForDisplay { get; set; }
        public int cnt { get; set; }
    }

    public class offlineconfig
    {
        public int SyncVersion { get; set; }
        public String tablename { get; set; }
        public String apiname { get; set; }
    }

    public class Ganavesh
    {
        public int IsGanaveshComplete { get; set; }
        public int HasCap { get; set; }
        public int HasShirt { get; set; }
        public int HasPant { get; set; }
        public int HasBelt { get; set; }
        public int HasShoes { get; set; }
        public int HasSocks { get; set; }
        public int IsYearNotFilled { get; set; }
        public int HasDanda { get; set; }
    }

    public class Vehicle
    {
        public int Has2WVehicle { get; set; }
        public int Has3WVehicle { get; set; }
        public int Has4WVehicle { get; set; }
        public int HasVehicleDriver { get; set; }
    }

    public class YesterdayVruttaSummary
    {
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? VayogatID { get; set; }
        public String VayogatCode { get; set; }
        public Int32? ShaakhaaCount { get; set; }
        public Int32? SaaptaahikCount { get; set; }
        public Int32? MilanMandaliCount { get; set; }
    }

    public class YesterdayVrutta
    {
        public Int32? GeoUnitID { get; set; }
        public Int32? ShaakhaaID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? VayogatID { get; set; }
        public String VayogatCode { get; set; }
        public Int32? FrequencyID { get; set; }
        public String FrequencyCode { get; set; }
        public Int32? ShishuCount { get; set; }
        public Int32? BaalVidyaarthiCount { get; set; }
        public Int32? TarunVidyaarthiCount { get; set; }
        public Int32? TarunVyavasaayeeCount { get; set; }
        public Int32? ProudhaVyavasaayeeCount { get; set; }
        public Int32? AbhyaagatCount { get; set; }
    }

    public class SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation
    {
        public Int32? AreaOfOperationID { get; set; }
        public String AreaOfOperation { get; set; }
        public Int32? KaaryakartaaCount { get; set; }
    }

    public class SocialOrganizationKaaryakartaaCountByAreaOfOperation
    {
        public Int32? MainAreaOfOperationID { get; set; }
        public String AreaOfOperation { get; set; }
        public Int32? KaaryakartaaCount { get; set; }
    }

    public class SwayamsevakCountByStudentCategory
    {
        public Int32? StudentCategoryID { get; set; }
        public String StudentCategoryName { get; set; }
        public Int32? CountByStudentCategory { get; set; }
    }

    public class SwayamsevakCountByVyavasaayeeCategory
    {
        public Int32? VyavasaayeeCategoryID { get; set; }
        public String VyavasaayeeCategoryName { get; set; }
        public Int32? CountByVyavasaayeeCategory { get; set; }
    }

    public class KaaryakartaaCountByGatividhi
    {
        public Int32? GatividhiID { get; set; }
        public String GatividhiName { get; set; }
        public Int32? KaaryakartaaCount { get; set; }
    }

    public class KaaryakartaaCountByAayaam
    {
        public Int32? AayaamID { get; set; }
        public String AayaamName { get; set; }
        public Int32? KaaryakartaaCount { get; set; }
    }

    public class SankalpitShaakhaaBySankalpAadhaar
    {
        public Int32? VayogatID { get; set; }
        public String VayogatCode { get; set; }
        public String SankalpAadhaar { get; set; }
        public Int32? SankalpitShaakhaaCount { get; set; }
        public Int32? SankalpitSaaptaahikCount { get; set; }
        public Int32? SankalpitMasikMilankCount { get; set; }
        public Int32? SankalpitSanghaMandalikCount { get; set; }
    }

    public class ShaakhaaCountByVayogat
    {
        public Int32? VayogatID { get; set; }
        public String VayogatCode { get; set; }
        public Int32? ShaakhaaCount { get; set; }
        public Int32? SankalpitShaakhaaCount { get; set; }
        public Int32? SaaptaahikCount { get; set; }
        public Int32? SankalpitSaaptaahikCount { get; set; }
        public Int32? MaasikMilanCount { get; set; }
        public Int32? SanghaMandaliCount { get; set; }
        public Int32? SankalpitMaasikMilanCount { get; set; }
        public Int32? SankalpitSanghaMandaliCount { get; set; }
    }

    public class RefreshHomeScreenForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public HomeScreenDataForApp HomeScreenData { get; set; }

    }

    public class RefreshShaakhaaVruttaForAppResponse
    {
        public String Status { get; set; }

        public String Message { get; set; }
        public ShaakhaaVruttaDataForApp ShaakhaaVruttaData { get; set; }

    }

    public class ResetAppPasswordResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }
    public class GetAnnualBaithakShaakhaaVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<AnnualBaithakShaakhaaVruttaBALwcf> ListShaakhaaVrutta { get; set; }
    }

    public class GetAnnualBaithakNagarVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public AnnualBaithakNagarVruttaBALwcf NagarVrutta { get; set; }
    }


    public class GetAnnualBaithakEkatritVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public AnnualBaithakEkatritVruttaBALwcf EkatritVrutta { get; set; }
    }


    public class GetAnnualBaithakGraamVikasVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<AnnualBaithakGraamVikasVruttaBALwcf> ListGraamVikasVrutta { get; set; }
    }
    public class GetAnnualBaithakMukhyaMaargVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<AnnualBaithakMukhyaMaargVruttaBALwcf> ListMukhyaMaargVrutta { get; set; }
    }






    public class getabhiyaan
    {

        public String Status { get; set; }
        public String Message { get; set; }
        public List<AbhiyaanMaster> AbhiyaanList { get; set; }
    }

    public class AbhiyaanMaster
    {
        public Int32 AbhiyaanID { get; set; }
        public Int32? PraantID { get; set; }
        public String AbhiyaanName { get; set; }
        public DateTime? StartDate { get; set; }
        public String StartDateStr { get; set; }
        public DateTime? EndDate { get; set; }
        public String EndDateStr { get; set; }
        public String Remark { get; set; }
    }

    public class getAbhiyanSwayamsevak
    {

        public String Status { get; set; }
        public String Message { get; set; }
        public List<AbhiyanSwayamsevak> AbhiyanSwayamsevakList { get; set; }
    }

    public class SaveAnnualBaithakShaakhaaVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32? AnnualBaithakShaakhaaVruttaID { get; set; }
    }

    public class GetAnnualBaithakShaakhaaViheenVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<AnnualBaithakShaakhaaViheenVruttaBALwcf> ListShaakhaaViheenVrutta { get; set; }
    }

    public class SaveAnnualBaithakShaakhaaViheenVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32? AnnualBaithakShaakhaaViheenVruttaID { get; set; }
    }

    public class SaveAnnualBaithakMukhyaMaargVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32? AnnualBaithakMukhyaMaargVruttaID { get; set; }
    }

    public class SaveAnnualBaithakGraamVikasVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32? AnnualBaithakGraamVikasVruttaID { get; set; }
    }


    public class SaveAnnualBaithakNagarVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32? AnnualBaithakNagarVruttaID { get; set; }
    }

    public class GetHelpVideosForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<HelpVideoBALwcf> HelpVideoList { get; set; }
    }




    public class AbhiyanSwayamsevak
    {

        public Int32 AbhiyanSwayamsevakID { get; set; }
        public Int32 AbhiyanID { get; set; }
        public Int32 SwayamsevakID { get; set; }
        public string ParticipantName { get; set; }
        public string ParticipantNumber { get; set; }
        public string SansthaType { get; set; }
        public string SansthaName { get; set; }
        public Int32 LevelID { get; set; }
        public Int32 AbhiyaDaayitvaID { get; set; }
        public Int32 bhaag_id { get; set; }
        public Int32 nagar_id { get; set; }
        public Int32 vasti_id { get; set; }
        public String Email { get; set; }
        public String SansthaPadh { get; set; }
        public String DaayityaName { get; set; }
        public String AppPassword { get; set; }
        public String GeoUnitID { get; set; }
        public Int32 IsActive { get; set; }
        public Int32 PraantID { get; set; }
        public Int32 PreferredLanguageID { get; set; }
        public Int32 mandal_id { get; set; }
        public Int32 gram_id { get; set; }

        public Int32 VibhaagId { get; set; }
        public Int32 MahanagarId { get; set; }


        public Int32 ParentPraantID { get; set; }
        public Int32 ParentMahaanagarID { get; set; }
        public Int32 ParentVibhaagID { get; set; }
        public Int32 ParentBhaagID { get; set; }
        public Int32 ParentNagarID { get; set; }
        public Int32 ParentShaharID { get; set; }
        public Int32 ParentMandalID { get; set; }
        public Int32 ParentGraamID { get; set; }
        public Int32 ParentVastiID { get; set; }
    }


    public class saveabhiyaan
    {
        public String Status { get; set; }
        public String Message { get; set; }
    }

    public class savesajjananya
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public String dublicateanyanumber { get; set; }
        public String dublicatesajjannumber { get; set; }
    }

    public class getbaithakvarshikResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public List<getbaithakvarshiklist> getbaithakvarshiklist { get; set; }
    }

    public class getbaithakvarshiklist
    {
        public String vayogat { get; set; }
        public String prakar { get; set; }
        public String naav { get; set; }
        public Int32 full { get; set; }
        public Int32 half { get; set; }
        public Int32 notstarted { get; set; }
    }


    public class AbhiyanGruhasamparkResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public AbhiyanGruhasamparkList AbhiyanGruhasamparkData { get; set; }
    }


    public class GruhasamparkVisheshVyaktiResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public List<GruhasamparkVisheshVyaktiList> GruhasamparkVisheshVyaktiData { get; set; }
    }


    public class GruhasamparkVisheshVyaktiList
    {
        public Int32 GruhasamparkVisheshID { get; set; }
        public Int32 GruhasamparkID { get; set; }
        public String VisheshVyaktiName { get; set; }
        public String MobileNumber { get; set; }
        public String Email { get; set; }
        public String SansthaType { get; set; }
        public String SansthaName { get; set; }
        public String VisheshNote { get; set; }
        public String AnyaVishesh { get; set; }
        public String SansthaPadh { get; set; }

        public Int32 ParentPraantID { get; set; }
        public Int32 ParentMahaanagarID { get; set; }
        public Int32 ParentVibhaagID { get; set; }
        public Int32 ParentBhaagID { get; set; }
        public Int32 ParentNagarID { get; set; }
        public Int32 ParentShaharID { get; set; }
        public Int32 ParentMandalID { get; set; }
        public Int32 ParentGraamID { get; set; }
        public Int32 ParentVastiID { get; set; }
    }

    public class AbhiyanGruhasamparkList
    {
        public int PKalchaCount { get; set; }
        public int PAajCount { get; set; }
        public int PEkunCount { get; set; }

        public int SMyKalchaCount { get; set; }
        public int SMyaajchaCount { get; set; }
        public int STotalCount { get; set; }

        public int AnyaKalchaCount { get; set; }
        public int AnayaEkunCount { get; set; }


        public int EkunNagar { get; set; }
        public int AbhiyanNagarCount { get; set; }


        public int EkunTaluka { get; set; }
        public int AbhiyanTalukaCount { get; set; }


        public int EkunVasti { get; set; }
        public int AbhiyanVastiCount { get; set; }

        public int EkunMandal { get; set; }
        public int AbhiyanMandalCount { get; set; }

        public int EkunGram { get; set; }
        public int AbhiyanGramCount { get; set; }


        public int Dharmik { get; set; }

        public int Samajik { get; set; }

        public int Shaishanik { get; set; }

        public int Sewa { get; set; }


        public int Sanskrutik { get; set; }

        public int Anya { get; set; }


        public int AnukulDharmik { get; set; }

        public int PratikulSamajik { get; set; }

        public int TShaishanik { get; set; }

        public int JSewa { get; set; }

        public int JSSanskrutik { get; set; }

        public List<GetAbhiyanGruhasamparkkalchaaajchacount> abhiyaancount { get; set; }

    }


    public class chkdate
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public String ForceLogout { get; set; }
        public int isForceLogout { get; set; }
    }

    public class chkdates
    {
        public Int32? swayamsevakid { get; set; }
    }

    public class chklogout
    {
        public Int32? swayamsevakid { get; set; }
        public String deviceToken { get; set; }
    }

    public class tulnatmakEkatritVruttaForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32? baithak1a { get; set; }
        public Int32? baithak1b { get; set; }
        public Int32? baithak2a { get; set; }
        public Int32? baithak2b { get; set; }
        public Int32? baithak3a { get; set; }
        public Int32? baithak3b { get; set; }
    }

    public class GetAbhiyanGruhasamparkkalchaaajchacount
    {
        public String naav { get; set; }
        public Int32? kalchacount { get; set; }
        public Int32? aajchacount { get; set; }
        public Int32? total { get; set; }

        public Int32? isKalchaChotaBaithak { get; set; }
        public Int32? isaajchaChotaBaithak { get; set; }
        public Int32? isTotalChotaBaithak { get; set; }
        public Int32? kalchaChotaBaithakcount { get; set; }
        public Int32? aajchaChotaBaithakcount { get; set; }
        public Int32? kalchaChotaBaithakcountMale { get; set; }
        public Int32? aajchaChotaBaithakcountMale { get; set; }
        public Int32? kalchaChotaBaithakcountFemale { get; set; }
        public Int32? aajchaChotaBaithakcountFemale { get; set; }
        public Int32? totalChotaBaithak { get; set; }
        public Int32? totalChotaBaithakMale { get; set; }
        public Int32? totalChotaBaithakFemale { get; set; }

    }

    public class sendotpforforgetpassResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public String mnumber { get; set; }
        public String Otp { get; set; }
        public String SwayamsevakID { get; set; }
    }

    public class offlinenotificationlist
    {
        public Int32? pkid { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public String refid { get; set; }
        public Int32? msgid { get; set; }
        public Int32? isseen { get; set; }
        public String msgtitle { get; set; }
        public String msgtext { get; set; }
        public String activity { get; set; }
        public String CreatedDate { get; set; }

    }

    public class offlinenotificationlistForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public int Notificationcount { get; set; }
        public List<offlinenotificationlist> list { get; set; }
    }

    public class GetJoinRSSGridForAppResponsebyid
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<JoinRSSBALwcf> ListJoinRSS { get; set; }

    }

    public class GetSankalitBaithakVruttaDeatilsNamesResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<spGetSankalitBaithakVruttaDeatilsNamescount> listname { get; set; }
    }

    public class spGetSankalitBaithakVruttaDeatilsNamescount
    {
        public String nagar { get; set; }
        public String bhaag { get; set; }
        public String vibhag { get; set; }
        public String qtype { get; set; }
        public String title { get; set; }
        public String mahanagar { get; set; }
        public String vasti { get; set; }
        public String gram { get; set; }
        public String mandal { get; set; }
        public String shakhaa { get; set; }

    }

    public class GetgeounitNamebyidResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public String GeoUnitNameMarathi { get; set; }
        public String GeoUnitNameHindi { get; set; }
    }

    public class getVastisarvekshanResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public Data Vastisarvekshan { get; set; }

    }
    public class vastiimg
    {
        public String dname { get; set; }
        public String vname { get; set; }
    }


    public class Data
    {

        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public string Lokasankhya { get; set; }
        public int? beforeShakhaSaptahikIsOnNowOff { get; set; }
        public string VasticyacatuSima { get; set; }
        public string googlemap { get; set; }
        public string Vastitasajaraanyakaryakaram { get; set; }
        public string balopaasanakendr { get; set; }
        public int? agnishamandal { get; set; }
        public int? Policethane { get; set; }
        public string Vastitilasamajikaque { get; set; }
        public string anyadhaarmik { get; set; }
        public string vastiShakhaPramukhName { get; set; }
        public string vastiShakhaSamiti { get; set; }
        public string sarpanchaName { get; set; }
        public string sarpanchDoorbhash { get; set; }
        public string step1pendingpoints { get; set; }
        public string step2pendingpoints { get; set; }
        public string step3pendingpoints { get; set; }
        public int? cuserid { get; set; }
        public int? anyaVividhKshetracheKame { get; set; }
        public int? isGavatilMumbaikar { get; set; }
        public bool stepOneComplete { get; set; }
        public bool stepTwoComplete { get; set; }
        public int isdurjanskhatti { get; set; }
        public int step1completepercentage { get; set; }
        public int step2completepercentage { get; set; }
        public int step3completepercentage { get; set; }
        public int maleCount { get; set; }
        public int femaleCount { get; set; }

        public List<VastisarKuthalyavarsi> VastisarKuthalyavarsi { get; set; }
        public List<VastisarJaagaranshreneesthiti> VastisarJaagaranshreneesthiti { get; set; }
        public List<VastisarGatividhikaryasthiti> VastisarGatividhikaryasthiti { get; set; }
        public List<VastisarVasahatprakara> VastisarVasahatprakara { get; set; }
        public List<VastisarVividhaprakara> VastisarVividhaprakara { get; set; }
        public List<VastisarKonatyaprantache> VastisarKonatyaprantache { get; set; }
        public List<VastisarReligion> VastisarReligion { get; set; }
        public List<Vastisarupaasana> Vastisarupaasana { get; set; }
        public List<Vastisarsajjanshakti> Vastisarsajjanshakti { get; set; }
        public List<VastisarAnyaprabhavilokam> VastisarAnyaprabhavilokam { get; set; }
        public List<VastisarVastitamahatvacesana> VastisarVastitamahatvacesana { get; set; }
        public List<VastisarVastitasajaraSamajikkaryakram> VastisarVastitasajaraSamajikkaryakram { get; set; }
        public List<VastisarVastitilabalopasanakendra> VastisarVastitilabalopasanakendra { get; set; }
        public List<VastisarMothevyavasayikakendra> VastisarMothevyavasayikakendra { get; set; }
        public List<VastisarNirmanadhinamothe> VastisarNirmanadhinamothe { get; set; }
        public List<VastisarMotherugnalaya> VastisarMotherugnalaya { get; set; }
        public List<Vastisarschooltapasila> Vastisarschooltapasila { get; set; }
        public List<Vastisarmaidan> Vastisarmaidan { get; set; }
        public List<VastisarJahirakaryakramasambandhi> VastisarJahirakaryakramasambandhi { get; set; }
        public List<VastisarVastitilasamajika> VastisarVastitilasamajika { get; set; }
        public List<Vastisardhaarmiknetrtav> Vastisardhaarmiknetrtav { get; set; }
        public List<Vastisardurjanshakti> Vastisardurjanshakti { get; set; }
        public List<VastisarHinduvirayadi> VastisarHinduvirayadi { get; set; }

        public List<VastisarvadiGharLoksankhya> VastisarvadiGharLoksankhya { get; set; }
        public List<VastisarSewaPrakalpa> VastisarSewaPrakalpa { get; set; }
        public List<VastisarvividhKshetaCheKam> VastisarvividhKshetaCheKam { get; set; }
        public List<VastisarvividhSampradhaySatsangKendra> VastisarvividhSampradhaySatsangKendra { get; set; }
        public List<VastisargavatilMumbaikar> VastisargavatilMumbaikar { get; set; }
        public List<AbhiyaanKaryakarta> abhiyaanKaryakartaList { get; set; }
    }

    public class VastisarvekshanmasterdataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<Vastisarvekshanmasterdata> masterdata { get; set; }

    }

    public class Vastisarvekshanmasterdata
    {
        public int? id { get; set; }
        public string typename { get; set; }
        public string value { get; set; }
        public int? parentid { get; set; }
        public int? isother { get; set; }
    }



    public class VastisarvekshanReportResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public VastisarvekshanReport Vastisarvekshan { get; set; }


    }


    public class VastisarvekshanReport
    {
        public Int32? ShishuCount { get; set; }
        public Int32? BaalCount { get; set; }
        public Int32? TarunVidyaarthiCount { get; set; }
        public Int32? TarunVyavasaayeeCount { get; set; }
        public Int32? ProudhaVyavasaayeeCount { get; set; }
        public Int32? UnknownAgeCount { get; set; }
        public Int32? PratidnyitCount { get; set; }
        public Int32? TrutiyaVarshaShikshitCount { get; set; }
        public Int32? DwitiyaVarshaShikshitCount { get; set; }
        public Int32? PrathamVarshaShikshitCount { get; set; }
        public Int32? PraathamikShikshitCount { get; set; }
        public Int32? PrarambhikShikshitCount { get; set; }
        public Int32? NoShikshanCount { get; set; }
        public Int32? DailyShaakhaaKaaryakartaaCount { get; set; }
        public Int32? SaaptaahikMilanKaaryakartaaCount { get; set; }
        public Int32? MaasikMilanKaaryakartaaCount { get; set; }
        public Int32? VastiKaaryakartaaCount { get; set; }
        public Int32? GraamKaaryakartaaCount { get; set; }
        public Int32? MandalKaaryakartaaCount { get; set; }
        public Int32? NagarKaaryakartaaCount { get; set; }
        public Int32? ShaharKaaryakartaaCount { get; set; }
        public Int32? BhaagKaaryakartaaCount { get; set; }
        public Int32? VibhaagKaaryakartaaCount { get; set; }
        public Int32? MahaanagarKaaryakartaaCount { get; set; }
        public Int32? PraantKaaryakartaaCount { get; set; }
        public Int32? KshetraKaaryakartaaCount { get; set; }
        public Int32? AkhilBhaaratiyaKaaryakartaaCount { get; set; }
        public Int32? PravaaseeKaaryakartaaCount { get; set; }
        public Int32? TotalKaaryakartaaCount { get; set; }
        public Int32? TotalSwayamsevakCount { get; set; }
        public Int32? vastiSewaVastiCount { get; set; }
        public Int32? vastiSamitiSadhyasyaCount { get; set; }
        public String vastiPramukhName { get; set; }
        public String sarpanchaName { get; set; }
        public String sarpanchDoorbhash { get; set; }
        public String vastichiLoksankhyaCount { get; set; }
        public String vastiBhougolikSima { get; set; }
        public String vastichaNakasha { get; set; }
        public Int32? vastiFireBrigade { get; set; }
        public Int32? vastiPoliceStation { get; set; }
        public Int32? GatividhiKaaryakartaaCount { get; set; }
        public Int32? AayaamKaaryakartaaCount { get; set; }
        public Int32? SanghaPreritSansthaaKaaryakartaaCount { get; set; }
        public Int32? SocialOrganizationKaaryakartaaCount { get; set; }


        public List<ShaakhaaCountByVayogatforvastisarvekshan> sanghaKaryaStithiData { get; set; }

        public List<VastisarVasahatprakara> vastiVasahatPrakar { get; set; }
        public List<VastisarVividhaprakara> vastiVividhBhashaBolnare { get; set; }
        public List<VastisarKonatyaprantache> vastiKontyaPraantache { get; set; }
        public List<VastisarReligion> vastiKontyaReligion { get; set; }
        public List<Vastisarupaasana> vastiUpasanaSthalInfo { get; set; }
        public List<Vastisarsajjanshakti> vastiSajjanShaktiData { get; set; }
        public List<VastisarAnyaprabhavilokam> vastiAnyaPrabhaviLok { get; set; }
        public List<VastisarVastitamahatvacesana> vastitSajareHonareSan { get; set; }
        public List<VastisarVastitasajaraSamajikkaryakram> vastiSamajikKaryakram { get; set; }
        public List<VastisarGatividhikaryasthiti> vastiGatividhiUpkram { get; set; }
        public List<VastisarJaagaranshreneesthiti> vastiJagranshreniInfo { get; set; }
        public List<VastisarVastitilabalopasanakendra> vastiBalopasanaCenterInfo { get; set; }
        public List<VastisarMothevyavasayikakendra> vastiMotheVyasayikCenterInfo { get; set; }
        public List<VastisarNirmanadhinamothe> vastiMotheHospitalInfo { get; set; }


        public List<Vastisarschooltapasila> vastiShaikshanikSansthaData { get; set; }
        public List<Vastisarmaidan> vastiMaidanListData { get; set; }
        public List<VastisarJahirakaryakramasambandhi> vastiKaryakramcheThikanData { get; set; }
        public List<VastisarVastitilasamajika> vastiSamajikGarajaData { get; set; }
        public List<Vastisardhaarmiknetrtav> vastiDharmiknetData { get; set; }
        public List<Vastisardurjanshakti> vastiDurjanShaktiData { get; set; }
        public List<VastisarHinduvirayadi> vastiHinduVeerListData { get; set; }

        public List<KaaryakartaaCountByGatividhi> ListKaaryakartaaCountByGatividhi { get; set; }
        public List<KaaryakartaaCountByAayaam> ListKaaryakartaaCountByAayaam { get; set; }
        public List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation> ListSanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation { get; set; }
        public List<SocialOrganizationKaaryakartaaCountByAreaOfOperation> ListSocialOrganizationKaaryakartaaCountByAreaOfOperation { get; set; }
        public List<SwayamsevakCountByStudentCategory> ListSwayamsevakCountByStudentCategory { get; set; }
        public List<SwayamsevakCountByVyavasaayeeCategory> ListSwayamsevakCountByVyavasaayeeCategory { get; set; }

        public List<VastisarvadiGharLoksankhya> VastisarvadiGharLoksankhya { get; set; }
        public List<VastisarSewaPrakalpa> VastisarSewaPrakalpa { get; set; }
        public List<VastisarvividhKshetaCheKam> VastisarvividhKshetaCheKam { get; set; }
        public List<VastisarvividhSampradhaySatsangKendra> VastisarvividhSampradhaySatsangKendra { get; set; }
        public List<VastisargavatilMumbaikar> VastisargavatilMumbaikar { get; set; }


    }

    public class ShaakhaaCountByVayogatforvastisarvekshan
    {
        public Int32? VayogatID { get; set; }
        public String VayogatCode { get; set; }
        public Int32? ShaakhaaCount { get; set; }
        public Int32? SankalpitShaakhaaCount { get; set; }
        public Int32? SaaptaahikCount { get; set; }
        public Int32? SankalpitSaaptaahikCount { get; set; }
        public Int32? MaasikMilanCount { get; set; }
        public Int32? SankalpitMaasikMilanCount { get; set; }
        public String PurviShaakhaa { get; set; }
        public String PurviSaptahik { get; set; }
    }

    public class NagarVastisarvekshanReportResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<NagarVastisarvekshanReportwithname> NagarVastisarvekshanReportwithname { get; set; }
        public vastiloksankhya vastiloksankhya { get; set; }
        public List<valueCount> bhaasacount { get; set; }
        public List<valueCount> vasahatprakar { get; set; }
        public List<valueCount> prantshiti { get; set; }

        public List<valueCount> mahatvacesana { get; set; }
        public List<valueCount> samajikkaryakram { get; set; }
        public List<valueCount> balopasanakendra { get; set; }
        public List<valueCount> Mothevyavasayikakendra { get; set; }
        public List<valueCount> Motherugnalaya { get; set; }
        public List<valueCount> schooltapasilaforschool { get; set; }
        public List<valueCount> schooltapasilaformedium { get; set; }
        public List<valueCount> schooltapasilaforclg { get; set; }
        public List<valueCount> Jahirakaryakramasambandhi { get; set; }
        public List<valueCount> dhaarmiknetrtav { get; set; }
        public List<valueCount> Vastitilasamajika { get; set; }
        public List<valueCount> durjanshakti { get; set; }
        public List<valueCount> Hinduvirayadi { get; set; }
        public List<valueCount> maidan { get; set; }
        public List<valueCount> religion { get; set; }
        public List<valueCount> purviShakhaHoti { get; set; }
        public List<valueCount> purviSptahikMilanHote { get; set; }

        public List<upasanaSthal> upasanaSthal { get; set; }//
        public List<sajjanShakkati> sajjanshakkati { get; set; }//
        public List<sajjanShakkati> anyaprabhavilok { get; set; }//


        public List<ShaakhaaCountByVayogatforvastisarvekshan> sanghaKaryaStithiData { get; set; }


        public List<KaaryakartaaCountByGatividhi> ListKaaryakartaaCountByGatividhi { get; set; }
        public List<KaaryakartaaCountByAayaam> ListKaaryakartaaCountByAayaam { get; set; }
        public List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation> ListSanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation { get; set; }
        public List<SocialOrganizationKaaryakartaaCountByAreaOfOperation> ListSocialOrganizationKaaryakartaaCountByAreaOfOperation { get; set; }
        public List<SwayamsevakCountByStudentCategory> ListSwayamsevakCountByStudentCategory { get; set; }
        public List<SwayamsevakCountByVyavasaayeeCategory> ListSwayamsevakCountByVyavasaayeeCategory { get; set; }

        public List<shreney> Gatividhi { get; set; }
        public List<shreney> jagran { get; set; }
        public List<shreney> vasahatsamparkashiti { get; set; }

        public NagarVastisarvekshanReportwithname NagarVastisarvekshanReportwithselectedlevel { get; set; }
    }

    public class NagarVastisarvekshanReportwithname
    {
        public String name { get; set; }
        public Int32? geounitid { get; set; }
        public Int32? nagarcount { get; set; }
        public Int32? vasticount { get; set; }
        public Int32? nagar_step1_complete_count { get; set; }
        public Int32? vasti_step1_complete_count { get; set; }
        public Int32? nagar_step2_complete_count { get; set; }
        public Int32 vasti_step2_complete_count { get; set; }
        public Int32 nagar_step3_complete_count { get; set; }
        public Int32 vasti_step3_complete_count { get; set; }
        public Int32 nagar_step_started_count { get; set; }
        public Int32 vasti_step_started_count { get; set; }
        public Int32 nagar_all_steps_complete_count { get; set; }
        public Int32 vasti_all_steps_complete_count { get; set; }
        public Int32 nagar_steps_notstarted_count { get; set; }
        public Int32 vasti_steps_notstarted_count { get; set; }
        public Int32 nagar_step_total { get; set; }
        public Int32 vasti_step_total { get; set; }

        public String vasti_step1_complete_names { get; set; }
        public String vasti_step2_complete_names { get; set; }
        public String vasti_step3_complete_names { get; set; }
        public String vasti_step_started_names { get; set; }
        public String vasti_all_steps_complete_names { get; set; }
        public String vasti_steps_notstarted_names { get; set; }


        public Int32 mandalcount { get; set; }
        public Int32 mandal_step1_complete_count { get; set; }
        public Int32 mandal_step3_complete_count { get; set; }
        public Int32 mandal_step_started_count { get; set; }
        public Int32 mandal_all_steps_complete_count { get; set; }
        public Int32 mandal_steps_notstarted_count { get; set; }
        public Int32 mandalStepsNotstartedCount { get; set; }
        public Int32 mandalStepStartedCount { get; set; }
        public Int32 mandalAllStepsCompleteCount { get; set; }


    }

    public class vastiloksankhya
    {
        public Int32? LessThan8000 { get; set; }
        public Int32? Between8000And12000 { get; set; }
        public Int32? MoreThan12000 { get; set; }
        public Int32? agnishamandal { get; set; }
        public Int32? Policethane { get; set; }
        public Int32? vastiSamitiAheCount { get; set; }
        public Int32? vastiPramukhCount { get; set; }
        public Int32? purviShakhaHotiCount { get; set; }
        public Int32? purviSptahikMilanHoteCount { get; set; }


        public Int32? ShishuCount { get; set; }
        public Int32? BaalCount { get; set; }
        public Int32? TarunVidyaarthiCount { get; set; }
        public Int32? TarunVyavasaayeeCount { get; set; }
        public Int32? ProudhaVyavasaayeeCount { get; set; }
        public Int32? UnknownAgeCount { get; set; }
        public Int32? PratidnyitCount { get; set; }
        public Int32? TrutiyaVarshaShikshitCount { get; set; }
        public Int32? DwitiyaVarshaShikshitCount { get; set; }
        public Int32? PrathamVarshaShikshitCount { get; set; }
        public Int32? PraathamikShikshitCount { get; set; }
        public Int32? PrarambhikShikshitCount { get; set; }
        public Int32? NoShikshanCount { get; set; }
        public Int32? DailyShaakhaaKaaryakartaaCount { get; set; }
        public Int32? SaaptaahikMilanKaaryakartaaCount { get; set; }
        public Int32? MaasikMilanKaaryakartaaCount { get; set; }
        public Int32? VastiKaaryakartaaCount { get; set; }
        public Int32? GraamKaaryakartaaCount { get; set; }
        public Int32? MandalKaaryakartaaCount { get; set; }
        public Int32? NagarKaaryakartaaCount { get; set; }
        public Int32? ShaharKaaryakartaaCount { get; set; }
        public Int32? BhaagKaaryakartaaCount { get; set; }
        public Int32? VibhaagKaaryakartaaCount { get; set; }
        public Int32? MahaanagarKaaryakartaaCount { get; set; }
        public Int32? PraantKaaryakartaaCount { get; set; }
        public Int32? KshetraKaaryakartaaCount { get; set; }
        public Int32? AkhilBhaaratiyaKaaryakartaaCount { get; set; }
        public Int32? PravaaseeKaaryakartaaCount { get; set; }
        public Int32? TotalKaaryakartaaCount { get; set; }
        public Int32? TotalSwayamsevakCount { get; set; }
        public Int32? vastiSewaVastiCount { get; set; }
        public Int32? vastiSamitiSadhyasyaCount { get; set; }
        public String vastiPramukhName { get; set; }
        public String sarpanchaName { get; set; }
        public String sarpanchDoorbhash { get; set; }
        public String vastichiLoksankhyaCount { get; set; }
        public String vastiBhougolikSima { get; set; }
        public String vastichaNakasha { get; set; }
        public Int32? vastiFireBrigade { get; set; }
        public Int32? vastiPoliceStation { get; set; }
        public Int32? GatividhiKaaryakartaaCount { get; set; }
        public Int32? AayaamKaaryakartaaCount { get; set; }
        public Int32? SanghaPreritSansthaaKaaryakartaaCount { get; set; }
        public Int32? SocialOrganizationKaaryakartaaCount { get; set; }

    }

    public class valueCount
    {
        public Int32? Count { get; set; }
        public Int32? sankhya { get; set; }
        public Int32? nivasasathiupalabdha { get; set; }
        public String value { get; set; }
    }

    public class valueCountformandal
    {
        public Int32? GramCount { get; set; }
        public Int32? MandalCount { get; set; }
        public Int32? sankhya { get; set; }
        public Int32? karyasankhya { get; set; }
        public String value { get; set; }
    }

    public class shreney
    {
        public Int32? vastiCount { get; set; }
        public String maintype { get; set; }
        public String subtype { get; set; }
    }

    public class upasanaSthal
    {
        public Int32? vasticnt { get; set; }
        public Int32? tot { get; set; }
        public String upaasanasthal { get; set; }
        public String prakar { get; set; }
    }


    public class sajjanShakkati
    {
        public Int32? vasticnt { get; set; }
        public String sajjanshakkati { get; set; }
        public String samparkashiti { get; set; }
        public String prabhavishetra { get; set; }
    }


    public class NagarVastisarvekshanReportformandalResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<NagarVastisarvekshanReportwithname> talukamandalsarvekshanReportwithname { get; set; }
        public NagarVastisarvekshanReportwithname talukamandalsarvekshanReportwithselectedlevel { get; set; }
        public loksankhyaformandal loksankhyaformandal { get; set; }
        public valueCountformandal talukamandalHinduvirayadi { get; set; }
        public valueCountformandal talukamandalMumbaikar { get; set; }
        public valueCountformandal talukamandalvividhKshetaCheKam { get; set; }
        public List<valueCountformandal> talukamandalmahatvacesana { get; set; }
        public List<valueCountformandal> talukamandalSamajikkaryakram { get; set; }
        public List<valueCountformandal> talukamandalupaasana { get; set; }
        public List<valueCountformandal> talukamandalReligion { get; set; }
        public List<sajjanShakkati> talukamandalsajjanshakkati { get; set; }
        public List<mainsubtypemodel> talukamandaldurjanshakkati { get; set; }
        public List<mainsubtypemodel> talukamandalSewaPrakalpa { get; set; }
        public List<valueCountformandal> talukamandalvividhSampradhaySatsangKendra { get; set; }
        public List<KaaryakartaaCountByGatividhi> talukamandalListKaaryakartaaCountByGatividhi { get; set; }
        public List<KaaryakartaaCountByAayaam> talukamandalListKaaryakartaaCountByAayaam { get; set; }
        public List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation> talukamandalListSanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation { get; set; }
        public List<SocialOrganizationKaaryakartaaCountByAreaOfOperation> talukamandalListSocialOrganizationKaaryakartaaCountByAreaOfOperation { get; set; }
        public List<SwayamsevakCountByStudentCategory> talukamandalListSwayamsevakCountByStudentCategory { get; set; }
        public List<SwayamsevakCountByVyavasaayeeCategory> talukamandalListSwayamsevakCountByVyavasaayeeCategory { get; set; }
        public List<sajjanShakkati> anyaprabhavidata { get; set; }

    }

    public class mainsubtypemodel
    {
        public Int32? sankhya { get; set; }
        public Int32? GramCount { get; set; }
        public String maintype { get; set; }
        public String subtype { get; set; }
    }

    public class loksankhyaformandal
    {
        public Int32? TotalKaaryakartaaCount { get; set; }
        public Int32? PratidnyitCount { get; set; }
        public Int32? mandalCount { get; set; }
        public Int32? gramCount { get; set; }

        public Int32? ShishuCount { get; set; }
        public Int32? BaalCount { get; set; }
        public Int32? TarunVidyaarthiCount { get; set; }
        public Int32? TarunVyavasaayeeCount { get; set; }
        public Int32? ProudhaVyavasaayeeCount { get; set; }
        public Int32? UnknownAgeCount { get; set; }

        public Int32? PrarambhikShikshitCount { get; set; }
        public Int32? PraathamikShikshitCount { get; set; }
        public Int32? PrathamVarshaShikshitCount { get; set; }
        public Int32? DwitiyaVarshaShikshitCount { get; set; }
        public Int32? TrutiyaVarshaShikshitCount { get; set; }
        public Int32? NoShikshanCount { get; set; }

        public Int32? DailyShaakhaaKaaryakartaaCount { get; set; }
        public Int32? SaaptaahikMilanKaaryakartaaCount { get; set; }
        public Int32? MaasikMilanKaaryakartaaCount { get; set; }
        public Int32? totalSwayamsevakCount { get; set; }

        public Int32? VastiKaaryakartaaCount { get; set; }
        public Int32? GraamKaaryakartaaCount { get; set; }
        public Int32? MandalKaaryakartaaCount { get; set; }
        public Int32? NagarKaaryakartaaCount { get; set; }
        public Int32? ShaharKaaryakartaaCount { get; set; }
        public Int32? BhaagKaaryakartaaCount { get; set; }
        public Int32? VibhaagKaaryakartaaCount { get; set; }
        public Int32? MahaanagarKaaryakartaaCount { get; set; }
        public Int32? PraantKaaryakartaaCount { get; set; }
        public Int32? KshetraKaaryakartaaCount { get; set; }
        public Int32? AkhilBhaaratiyaKaaryakartaaCount { get; set; }
        public Int32? PravaaseeKaaryakartaaCount { get; set; }

        public Int32? GatividhiKaaryakartaaCount { get; set; }
        public Int32? AayaamKaaryakartaaCount { get; set; }
        public Int32? SanghaPreritSansthaaKaaryakartaaCount { get; set; }
        public Int32? SocialOrganizationKaaryakartaaCount { get; set; }
    }

    public class valueCountforgram
    {
        public Int32? gramCount { get; set; }
        public Int32? sankhya { get; set; }
        public String value { get; set; }
        public String subvalue { get; set; }
    }

    public class mandalVastisarvekshanReportResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public mandalVastisarvekshanReportwithname mandalVastisarvekshanReportwithname { get; set; }
        public mandalresponse mandaldata { get; set; }
        public List<valueCountforgram> Hinduvirayadi { get; set; }
        public List<valueCountforgram> mahatvacesana { get; set; }
        public List<valueCountforgram> samajikkaryakram { get; set; }
        //   public List<upasanaSthal> upasanaSthal { get; set; }//
        public List<sajjanShakkati> sajjanshakkati { get; set; }//
        public List<sajjanShakkati> anyaprabhavilok { get; set; }//
        public List<valueCountforgram> durjanshakti { get; set; }
        public List<valueCountforgram> upaasana { get; set; }
        public List<valueCountforgram> sewaPrakalpa { get; set; }
        public List<valueCountforgram> vividhKshetaCheKam { get; set; }
        public List<valueCountforgram> vividhSampradhaySatsang { get; set; }
        public loksankhyaformandal loksankhyaformandal { get; set; }
        public List<valueCountforgram> Religion { get; set; }



        public List<KaaryakartaaCountByGatividhi> KaaryakartaaCountByGatividhi { get; set; }
        public List<KaaryakartaaCountByAayaam> KaaryakartaaCountByAayaam { get; set; }
        public List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation> SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation { get; set; }
        public List<SocialOrganizationKaaryakartaaCountByAreaOfOperation> SocialOrganizationKaaryakartaaCountByAreaOfOperation { get; set; }
        public List<SwayamsevakCountByStudentCategory> SwayamsevakCountByStudentCategory { get; set; }
        public List<SwayamsevakCountByVyavasaayeeCategory> SwayamsevakCountByVyavasaayeeCategory { get; set; }
    }

    public class mandalresponse
    {
        public String mandalname { get; set; }
        public String nagarname { get; set; }
        public String bhagname { get; set; }
        public String vibhagname { get; set; }
        public Int32? greaterthen4000 { get; set; }
        public Int32? Between2000And4000 { get; set; }
        public Int32? Between1000And2000 { get; set; }
        public Int32? Between5000And10000 { get; set; }
        public Int32? Between3000And5000 { get; set; }
        public Int32? Between1000And3000 { get; set; }
        public Int32? LessThan1000 { get; set; }
        public Int32? maleCountgreaterthen4000 { get; set; }
        public Int32? maleCountBetween2000And4000 { get; set; }
        public Int32? maleCountBetween1000And2000 { get; set; }
        public Int32? maleCountBetween5000And10000 { get; set; }
        public Int32? maleCountBetween3000And5000 { get; set; }
        public Int32? maleCountBetween1000And3000 { get; set; }
        public Int32? maleCountLessThan1000 { get; set; }
        public Int32? mumbaikarCount { get; set; }
    }


    public class mandalVastisarvekshanReportwithname
    {
        public String name { get; set; }
        public Int32? geounitid { get; set; }
        public Int32? mandalcount { get; set; }
        public Int32? gramcount { get; set; }
        public Int32? mandal_step1_complete_count { get; set; }
        public Int32? gram_step1_complete_count { get; set; }
        public Int32? mandal_step2_complete_count { get; set; }
        public Int32 gram_step2_complete_count { get; set; }
        public Int32 mandal_step3_complete_count { get; set; }
        public Int32 gram_step3_complete_count { get; set; }
        public Int32 mandal_step_started_count { get; set; }
        public Int32 gram_step_started_count { get; set; }
        public Int32 mandal_all_steps_complete_count { get; set; }
        public Int32 gram_all_steps_complete_count { get; set; }
        public Int32 mandal_steps_notstarted_count { get; set; }
        public Int32 gram_steps_notstarted_count { get; set; }
        public Int32 mandal_step_total { get; set; }
        public Int32 gram_step_total { get; set; }

        public String gram_step1_complete_names { get; set; }
        public String gram_step2_complete_names { get; set; }
        public String gram_step3_complete_names { get; set; }
        public String gram_step_started_names { get; set; }
        public String gram_all_steps_complete_names { get; set; }
        public String gram_steps_notstarted_names { get; set; }

    }


    public class getupnagarmandalresponse
    {
        public Int32? GeoUnitID { get; set; }
        public Int32? ispresentinsurvey { get; set; }
        public Int32? IsSankalpit { get; set; }
        public String GeoUnitName { get; set; }
        public String GeoUnitNameMarathi { get; set; }
        public String GeoUnitNameHindi { get; set; }
        public String Preferedname { get; set; }
        public String FrequencyName { get; set; }
        public String Vayogatname { get; set; }
        public Int32 linkedUpaNagarID { get; set; }
    }

    public class VastiResponse
    {
        public int PkId { get; set; }
        public int NagarID { get; set; }
        public int VastiId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Doorabhaash { get; set; }
        public int ShreneeId { get; set; }
        public int UpshreneeId { get; set; }
        public int UpshreneeId2 { get; set; }
        public int VisheshId { get; set; }
        public int PrabhaavkshetrId { get; set; }
        public string AnyaVishesMahiti { get; set; }
        public int SamparkSthitiId { get; set; }
        public int isfemale { get; set; }
        public string SamparkAsutraNav { get; set; }
        public bool IsActive { get; set; }
        public string OtherUpshrenee { get; set; }
        public string OtherUpshrenee2 { get; set; }
        public string OtherVishesh { get; set; }
        public string SamparkaSutraDoorbhash { get; set; }

        public int? isMukhyadefault { get; set; }
        public int? isVisheshdefault { get; set; }
        // Joined values (names from lookup tables)
        public string VastiName { get; set; }
        public string ShreneeName { get; set; }
        public string UpshreneeName { get; set; }
        public string Upshrenee2Name { get; set; }
        public string VisheshName { get; set; }
        public string PrabhaavKshetreName { get; set; }
        public string SamparkSthit { get; set; }

        public string selectedDropdownValueName { get; set; }
        public string selectedDropdownValueName1 { get; set; }
        public string selectedDropdownValueName2 { get; set; }
        public string selectedDropdownValueName3 { get; set; }
        public string selectedDropdownValueName4 { get; set; }
        public string selectedDropdownValueName5 { get; set; }
    }


    public class upnagarmandalresponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public List<getupnagarmandalresponse> upnagarmandallist { get; set; }
        public List<getupnagarmandalresponse> vastimandallist { get; set; }
    }
    //
    public class etDataWhileAddUpdateUPLevelresponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<getupnagarmandalresponse> upnagarmandallist { get; set; }
        public List<getupnagarmandalresponse> vastimandallist { get; set; }
        public List<getupnagarmandalresponse> shakhaalist { get; set; }
        public List<Vastisarsajjanshakti> Vastisarsajjanshakti { get; set; }
        public List<VastiResponse> Vastisanyaprabhavi { get; set; }
        public List<abhiyaanmodel> swayamsevaklistforgruh { get; set; }
    }
    //
    public class Getsajjanskhatianyapravbhavilokresponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<Vastisarsajjanshakti> Vastisarsajjanshakti { get; set; }
        public List<VastiResponse> Vastisanyaprabhavi { get; set; }
    }


    public class VijayadashamiUtsavResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public VijayadashamiUtsavDto VijayadashamiUtsav { get; set; }
        public List<filedata> Adddata { get; set; }
        public List<filedata> eventdata { get; set; }
        public List<filedata> urldata { get; set; }

        public List<Vastisarsajjanshakti> mukhya_atithi_Vastisarsajjanshakti { get; set; }
        public List<VastiResponse> mukhya_atithi_VastisarAnyaprabhavilokam { get; set; }

        public List<Vastisarsajjanshakti> visitit_atithi_Vastisarsajjanshakti { get; set; }
        public List<VastiResponse> visitit_atithi_VastisarAnyaprabhavilokam { get; set; }
        public geodata geodatalist { get; set; }
    }


    public class VijayadashamiUtsavDto
    {
        public int pkid { get; set; }
        public string GeoUnitID { get; set; }
        public int is_nagar { get; set; }

        public int shanchalan_zaleka { get; set; }
        public int shanchalan_sadan_zaleka { get; set; }
        public int shanchalan_ghosvandan_zaleka { get; set; }

        public int karyakram_nirdharit_vedhvar_zaleka { get; set; }
        public int vyakti_geet_khantasta_khoteka { get; set; }
        public int karaykram_hisob_24_tasa_purna_zaleka { get; set; }

        public int mukhya_atithi_id { get; set; }
        public int mukhya_atithi_is_sajjan_shakti { get; set; }

        public string visitit_atithi_sajjan_shaktiids { get; set; }
        public string visitit_atithi_anyaprabha_vi_lokamids { get; set; }

        public string bhougolik_pratinidhatva_ids { get; set; }
        public int bhougolik_ekunvasti { get; set; }
        public int bhougolik_pratinidhatva_count { get; set; }
        public int bhougolik_sahasari { get; set; }

        public string shakha_pratinidhatva_ids { get; set; }
        public int shakha_pratinidhatva_ekun { get; set; }
        public int shakha_pratinidhatva_count { get; set; }
        public int shakha_pratinidhatva_sahasari { get; set; }

        public string milan_pratinidhatva_ids { get; set; }
        public int milan_pratinidhatva_ekun { get; set; }
        public int milan_pratinidhatva_count { get; set; }
        public int milan_pratinidhatva_sahasari { get; set; }

        public string manasik_sangh_mandali_pratinidhatva_ids { get; set; }
        public int manasik_sangh_mandali_pratinidhatva_ekun { get; set; }
        public int manasik_sangh_mandali_pratinidhatva_count { get; set; }
        public int manasik_sangh_mandali_pratinidhatva_sahasari { get; set; }

        public int ekun_count { get; set; }
        public int ekun_selected { get; set; }
        public int ekun_percentage { get; set; }

        public int anya_upastiti_matrushakti { get; set; }
        public int anya_upastiti_male { get; set; }

        public int? baal_pat { get; set; }
        public int? baal_gan { get; set; }
        public int? baal_anya { get; set; }

        public int? Mahavidya_pat { get; set; }
        public int? Mahavidya_gan { get; set; }
        public int? Mahavidya_anya { get; set; }

        public int? TarunVyav_pat { get; set; }
        public int? TarunVyav_gan { get; set; }
        public int? TarunVyav_anya { get; set; }

        public int? ProudhVyav_pat { get; set; }
        public int? ProudhVyav_gan { get; set; }
        public int? ProudhVyav_anya { get; set; }

        public string karyakramVaktaTask { get; set; }
        public string karyakramVaktaName { get; set; }

        public string utsavPhotoDesc { get; set; }
        public string utsavAddPhotoDesc { get; set; }

    }

    public class filedata
    {
        public int? pkid { get; set; }
        public String type { get; set; }
        public String value { get; set; }
        public String description { get; set; }
    }




    public class VijayadashamiUtsavReportResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public VijayadashamiReport VijayadashamiReport { get; set; }
        public List<VijayadashaminagarReport> Vijayadashaminagarlist { get; set; }

    }

    public class VijayadashamiReport
    {
        public int ekunpat { get; set; }
        public int ekungan { get; set; }
        public int ekunsanchalan { get; set; }
        public int ekunupastiti { get; set; }

        public int vartamansaakhapratinidhatva { get; set; }
        public int vartamansapthahikpratinidhatva { get; set; }
        public int vartamansanghmandalipratinidhatva { get; set; }

        public int vasticountpratinidhatva { get; set; }
        public int mandalcountpratinidhatva { get; set; }
        public int gramcountpratinidhatva { get; set; }

        public int mukhyaatithimale { get; set; }
        public int mukhyaatithifemale { get; set; }

        public int sadbavkaryafemale { get; set; }
        public int sadbavkaryamale { get; set; }

        public int sajjanskhatiuppasstitifemale { get; set; }
        public int sajjanskhatiuppasstitimale { get; set; }

        public int pramukhjhanuppasstitifemale { get; set; }
        public int pramukhjhanuppasstitimale { get; set; }

        public int anyanuppasstitifemale { get; set; }
        public int anyauppasstitimale { get; set; }


        public int ekunfemale { get; set; }
        public int ekunmale { get; set; }
        public int ekumalenfemale { get; set; }
        public int ekunganvash { get; set; }
        public int ekunanya { get; set; }
        public int ekunupastitisummary { get; set; }

        public otherData otherinfo { get; set; }
    }

    public class VijayadashaminagarReport
    {
        public int karykakramcount { get; set; }
        public int shanchalancount { get; set; }
        public int karyakramnirdharitvedhvarcount { get; set; }
        public int vyaktigeetkhantastakcount { get; set; }
        public int shanchalanghosvandancount { get; set; }
        public int skaraykramhisob24tasapurnacount { get; set; }
        public int shanchalansadandacount { get; set; }
        public string shanchalansadandacount_names { get; set; }
        public string levelname { get; set; }

        public string karykakramcount_names { get; set; }
        public string shanchalancount_names { get; set; }
        public string karyakramnirdharitvedhvarcount_names { get; set; }
        public string vyaktigeetkhantastakcount_names { get; set; }
        public string shanchalanghosvandancount_names { get; set; }
        public string skaraykramhisob24tasapurnacount_names { get; set; }
    }


    public class upkhandupnagarreportResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public List<Dataaaa> dataList { get; set; }
    }

    public class Dataaaa
    {
        public int GeoUnitID { get; set; }
        public string GoUnitName { get; set; }
        public int NagarCount { get; set; }
        public int UpKhandCount { get; set; }
        public int mapUpKhandCount { get; set; }
        public int mapUpNagarCount { get; set; }
        public int UpNagarCount { get; set; }
        public int gramCount { get; set; }
        public int vastiCount { get; set; }
    }


    public class upkhandupnagarreportforreportResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public List<datanames> dataname { get; set; }
    }

    public class datanames
    {
        public string GoUnitName { get; set; }
        public string NagarNames { get; set; }
        public string UpKhandNames { get; set; }
        public string UpNagarNames { get; set; }
        public string VastiNames { get; set; }
        public string GramNames { get; set; }
        public string MapUpNagarNames { get; set; }
        public string MapUpKhandNames { get; set; }
    }


    public class vijayadashamiReportResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<NagarReportData> data { get; set; }
        public List<NagarReportDataforsheet2> data2 { get; set; }
        public List<NagarReportDataforsheet3> data3 { get; set; }
    }

    public class NagarReportDataforsheet3
    {
        public string datafillname { get; set; } //added
        public string vibhagname { get; set; }
        public string bhagname { get; set; }
        public string nagarname { get; set; }
        public string bhougolik_pratinidhatva_names { get; set; }
        public string shakha_pratinidhatva_names { get; set; }
        public string milan_pratinidhatva_names { get; set; }
        public string manasik_sangh_mandali_pratinidhatva_names { get; set; }
        public string stharname { get; set; }
    }

    public class NagarReportDataforsheet2
    {
        public int GeoUnitID { get; set; }
        public string GeoUnitName { get; set; }

        public string stharname { get; set; } //added
        public string bhagname { get; set; } //added
        public string vibhagname { get; set; } //added
        public string datafillname { get; set; } //added

        public ReportCategoryforbhougolik bhougolik { get; set; }
        public ReportCategoryforshakhaa shakhaapthahikmilanprathi { get; set; }
        public ReportCategoryforanya anyadetail { get; set; }


    }

    public class ReportCategoryforbhougolik
    {
        public int totvastigram { get; set; }
        public int pratinidhatvavastigram { get; set; }
        public int DistinctParentMandalCount { get; set; } //added

        //public int totshaakhaa { get; set; }
        //public int pratinidhatvashaakhaa { get; set; }
        //public int totmilan { get; set; }
        //public int pratinidhatvamilan { get; set; }
        //public int totmanasik { get; set; }
        //public int pratinidhatvamanasik { get; set; }

    }

    public class ReportCategoryforshakhaa
    {
        //public int totvastigram { get; set; }
        //public int pratinidhatvavastigram { get; set; }
        //public int DistinctParentMandalCount { get; set; } //added

        public int totshaakhaa { get; set; }
        public int pratinidhatvashaakhaa { get; set; }
        public int totmilan { get; set; }
        public int pratinidhatvamilan { get; set; }
        public int totmanasik { get; set; }
        public int pratinidhatvamanasik { get; set; }

    }

    public class ReportCategoryforanya
    {
        public int anya_upastiti_matrushakti { get; set; }
        public int anya_upastiti_male { get; set; }
        public int totalanya_upastiti { get; set; }
        public int totalgan { get; set; }
        public int totalanya { get; set; }
        public int ekunupastiti { get; set; }
    }


    public class NagarReportData
    {
        public int nagarId { get; set; }
        public string nagarName { get; set; }
        public string stharname { get; set; } //added
        public string bhagname { get; set; } //added
        public string vibhagname { get; set; } //added
        public string datafillname { get; set; } //added

        public ReportCategory baal { get; set; }
        public ReportCategory mahavidya { get; set; }
        public ReportCategory tarunVyav { get; set; }
        public ReportCategory proudhVyav { get; set; }
        public Totals totals { get; set; }
    }

    public class ReportCategory
    {
        public int pat { get; set; }
        public int gan { get; set; }
        public int anya { get; set; }
        public int ekun { get; set; }
    }

    public class Totals
    {
        public int ekunPat { get; set; }
        public int ekunGan { get; set; }
        public int ekunAnya { get; set; }
        public int ekunEkun { get; set; }
    }

    public class GetSwayamsevaksGruhResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public int ispresentinassewak { get; set; }
        public List<AbhiyanSwayamsevakModel> SwayamsevakList { get; set; }

    }

    public class AbhiyanSwayamsevakModel
    {
        public int AbhiyanSwayamsevakID { get; set; }
        public int IsPresentInAsSewak { get; set; }
        public string ParticipantName { get; set; }
        public string ParticipantNumber { get; set; }
    }

    public class GetDataforGruhAbhiyaanResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public GetDataforGruhAbhiyaan Abhiyaandata { get; set; }
        public List<abhiyaanmodel> SwayamsevakList { get; set; }
        public List<abhiyaanmodel> AbhiyaanList { get; set; }
        public List<abhiyaanmodel> AbhiyanGruhToliList { get; set; }
        public List<abhiyaanmodel> pramukh { get; set; }
        public List<PreviousDayModel> PreviousDay { get; set; }
        public List<PreviousDayModel> PreviousDayOther { get; set; }
    }


    public class PreviousDayModel
    {
        public string AbhiyaanDate { get; set; }
        public string GeoUnitName { get; set; }
        public int samparkitghar { get; set; }
        public int vitaritkarpatra { get; set; }
        public int pustakvikrisankhya { get; set; }
        public int samparkhetusahbhagisankhya { get; set; }
        public int samparkhetutolisankhya { get; set; }

        public string ParticipantName { get; set; }
        public string visitit_atithi_sajjan_shaktiids { get; set; }
        public string visitit_atithi_anyaprabha_vi_lokamids { get; set; }
        public int ParentMahaanagarID { get; set; }
        public int ParentVibhaagID { get; set; }
        public int ParentBhaagID { get; set; }
        public int ParentNagarID { get; set; }
        public int ParentMandalID { get; set; }
        public int LevelID { get; set; }
        public int CreatedUserID { get; set; }
        public int TotalAtithiCount { get; set; }
        public int GeoUnitID { get; set; }
    }



    public class GetDataforGruhAbhiyaan
    {
        public string AbhiyaanDate { get; set; }
        public int samparkitghar { get; set; }
        public int vitaritkarpatra { get; set; }
        public int pustakvikrisankhya { get; set; }
        public int ishide { get; set; }
        public int samparkhetusahbhagisankhya { get; set; }
        public int samparkhetutolisankhya { get; set; }

        public string visitit_atithi_sajjan_shaktiids { get; set; }
        public string visitit_atithi_anyaprabha_vi_lokamids { get; set; }
        public string swayamsevakIds { get; set; }
    }

    public class abhiyaanmodel
    {
        public int SwayamsevakID { get; set; }
        public int isdefault { get; set; }
        public String mobileno { get; set; }
        public String FullName { get; set; }
        public String daayitva { get; set; }
    }

    public class checkexistsabhiyaankaryakartaresponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public int alreadyexists { get; set; }
    }

    public class addtotoliResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<abhiyaanmodel> SwayamsevakList { get; set; }
        public List<abhiyaanmodel> AbhiyaanList { get; set; }
        public List<abhiyaanmodel> AbhiyanGruhToliList { get; set; }
    }

    public class getgeounitdataforabhiyaanResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<GeoUnitMasterBALwcf> GeoUnitListforAbhiyaan { get; set; }

    }
    public class forpramukhResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<abhiyaanmodel> SwayamsevakList2 { get; set; }
    }

    public class tablemodel
    {
        public int samparkitghar { get; set; }
        public int vitaritkarpatra { get; set; }
        public int pustakvikrisankhya { get; set; }
        public int attcount { get; set; }
        public int TotalAtithiCount { get; set; }
        public int samparkhetusahbhagisankhya { get; set; }
        public int samparkhetutolisankhya { get; set; }
        public int Levelid { get; set; }
        public int? ekunsamparkhetukaryakarta { get; set; }
        public int? femalecount { get; set; }
        public int? malecount { get; set; }
        public int? ekunswayamsevak { get; set; }
        public int? ekuntotal { get; set; }
        public string LevelName { get; set; }
        public string AbhiyaanDate { get; set; }
    }

    public class table3model
    {
        public int vasticount { get; set; }
        public int gramcount { get; set; }
        public int nagarcount { get; set; }
        public int mandalcount { get; set; }
        public int StartedNagarCount { get; set; }
        public int StartedMandalCount { get; set; }
        public int Startedcount { get; set; }
        public string Vastiname { get; set; }
        public string gramname { get; set; }
        public string TypeName { get; set; }
    }

    public class table4model
    {
        public int order { get; set; }
        public int totalcount { get; set; }
        public int startedcount { get; set; }
        public string type { get; set; }
        public string namelist { get; set; }
    }

    public class table5model
    {
        public int cnt { get; set; }
        public string typename { get; set; }
        public string shreneename { get; set; }
    }


    public class gruhsamparkareportResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public int ekununiquekaryakarta { get; set; }
        public int ekununiqueswayamsevak { get; set; }
        public List<tablemodel> table1List { get; set; }
        public List<tablemodel> table2List { get; set; }
        public List<table3model> table3List { get; set; }
        public List<table4model> table4List { get; set; }
        public List<table5model> table5List { get; set; }
    }

    public class addgruhvruttaResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<AbhiyanSwayamsevakBALwcf> AbhiyanSwayamsevakData { get; set; }
    }

    public class addvisheshgruhResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public String Names { get; set; }
        public String sajjan_shaktiids { get; set; }
        public String anyaprabha_vi_lokamids { get; set; }
    }


    public class getdataforhindusanmelanResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public String sanmelandesc { get; set; }
        public String advDesc { get; set; }
        public String imgDesc { get; set; }
        public int geounitid { get; set; }
        public int selectedgramcount { get; set; }
        public int malecount { get; set; }
        public int femalecount { get; set; }

        public List<Vastisarsajjanshakti> Vastisarsajjanshakti { get; set; }
        public List<VastiResponse> Vastisanyaprabhavi { get; set; }
        public List<hindusammalen> hindusammalen { get; set; }
        public List<geounitdata> gramlist { get; set; }
        public List<filedata> urldata { get; set; }
        public List<filedata> imgdata { get; set; }
        public List<filedata> advimgdata { get; set; }
        public geodata geodata { get; set; }
    }

    public class geodata
    {
        public string GeoUnitID { get; set; }
        public int ParentMahaanagarID { get; set; }
        public int ParentVibhaagID { get; set; }
        public int ParentBhaagID { get; set; }
        public int ParentUpnagarID { get; set; }
        public int ParentNagarID { get; set; }
        public int LevelID { get; set; }
    }
    public class hindusammalen
    {
        public String name { get; set; }
        public String desgination { get; set; }
        public int geounitid { get; set; }
        public int pkid { get; set; }
        public int isactive { get; set; }
    }

    public class geounitdata
    {
        public int GeoUnitID { get; set; }
        public int isdefault { get; set; }
        public String GeoUnitName { get; set; }
    }
    public class searchvisheshfromannyaResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public List<Vastisarsajjanshakti> Vastisarsajjanshakti { get; set; }
        public List<VastiResponse> Vastisanyaprabhavi { get; set; }

    }

    public class hindusanmelanreportResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public List<Data1> table1 { get; set; }
        public otherData otherinfo { get; set; }
        public bhougolikpratiData bhougolikprati { get; set; }
        public samajdata samaj { get; set; }
    }

    public class Data1
    {
        public String LevelMarathi { get; set; }
        public int sanmelancount { get; set; }
        public String sanmelancountnames { get; set; }
        public int totalcount { get; set; }
        public String totalcountnames { get; set; }
        public int grammprati { get; set; }
        public String grammpratinames { get; set; }
        public int totalmale { get; set; }
        public String totalmalenames { get; set; }
        public int totalfemale { get; set; }
        public String totalfemalenames { get; set; }
        public int specialpersontotalcount { get; set; }
        public String specialpersontotalcountnames { get; set; }
        public int ekunfinalcount { get; set; }
        public String ekunfinalcountnames { get; set; }
    }

    public class otherData
    {
        public int urlCount { get; set; }
        public String urlCountnames { get; set; }
        public int imgCount { get; set; }
        public String imgCountnames { get; set; }
        public int advCount { get; set; }
        public String advCountnames { get; set; }
    }

    public class bhougolikpratiData
    {
        public int totalmandalCount { get; set; }
        public int totalmandalStartedcount { get; set; }
        public int totalgramCount { get; set; }
        public int pratigramcount { get; set; }
        public int totalvasti { get; set; }
        public int vastiStartedcount { get; set; }

    }

    public class samajdata
    {
        public int mukhyaatithifemale { get; set; }
        public int mukhyaatithimale { get; set; }
        public int sadbavkaryafemale { get; set; }
        public int sadbavkaryamale { get; set; }
        public int sajjanskhatiuppasstitifemale { get; set; }
        public int sajjanskhatiuppasstitimale { get; set; }
        public int pramukhjhanuppasstitifemale { get; set; }
        public int pramukhjhanuppasstitimale { get; set; }
        public int ekuntotalmale { get; set; }
        public int ekuntotalfemale { get; set; }
        public int malecount { get; set; }
        public int femalecount { get; set; }
    }



    public class VastisarVekshanResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<VasahatModel> VasahatList { get; set; }
        public List<SajjanModel> SajjanList { get; set; }
        public List<AnyaModel> AnyaList { get; set; }
        public List<MahatvaCesanaModel> MahatvaCesanaList { get; set; }
        public List<SamajikKaryakramModel> SamajikKaryakramList { get; set; }
        public List<MotheVyavasayiModel> MotheVyavasayiList { get; set; }
        public List<MotherUgnalayaModel> MotherUgnalayaList { get; set; }
        public List<SchoolModel> SchoolList { get; set; }
        public List<MaidanModel> MaidanList { get; set; }
        public List<KaryakramModel> KaryakramList { get; set; }
        public List<DharmikModel> DharmikList { get; set; }
        public List<DurjanModel> DurjanList { get; set; }
        public List<HinduVirayadiModel> HinduVirayadiList { get; set; }
    }

    public class VasahatModel
    {
        public string VibhagName { get; set; }
        public string BhaagJilhaName { get; set; }
        public string NagarTalukaName { get; set; }
        public string MandalName { get; set; }
        public string VastigramName { get; set; }
        public string Prakar { get; set; }
        public string BhavanacheNav { get; set; }
        public string SamparkSthiti { get; set; }
        public string SamparkSootr { get; set; }
        public string Doorabhaash { get; set; }
    }
    public class SajjanModel
    {
        public string VibhagName { get; set; }
        public string BhaagJilhaName { get; set; }
        public string NagarTalukaName { get; set; }
        public string MandalName { get; set; }
        public string VastigramName { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Doorabhaash { get; set; }
        public string Shrenee { get; set; }
        public string SamparkSthiti { get; set; }
        public string Prabhaavkshetr { get; set; }
        public string Gender { get; set; }
        public string Samparkasutranava { get; set; }
        public string samparkasutraMobileNumber { get; set; }
        public string sanstheCheNaav { get; set; }
        public string sansthechaKuthalaPadavar { get; set; }
    }

    public class AnyaModel
    {
        public string VibhagName { get; set; }
        public string BhaagJilhaName { get; set; }
        public string NagarTalukaName { get; set; }
        public string MandalName { get; set; }
        public string VastigramName { get; set; }

        public string Name { get; set; }
        public string Address { get; set; }
        public string Doorabhaash { get; set; }

        public string Shrenee { get; set; }
        public string Upshrenee { get; set; }
        public string Upshrenee2 { get; set; }
        public string Vishesh { get; set; }
        public string Prabhaavkshetr { get; set; }

        public string AnyavisesaMahiti { get; set; }
        public string SamparkSthiti { get; set; }
        public string SamparkSutraNav { get; set; }

        public string OtherUpshrenee { get; set; }
        public string OtherUpshrenee2 { get; set; }
        public string OtherVishesh { get; set; }
        public string SamparkaSutraDoorbhash { get; set; }

        public string Gender { get; set; }
    }
    public class MahatvaCesanaModel
    {
        public string VibhagName { get; set; }
        public string BhaagJilhaName { get; set; }
        public string NagarTalukaName { get; set; }
        public string MandalName { get; set; }
        public string VastigramName { get; set; }

        public string Saan { get; set; }
        public string AyojakaSansthaChiNaav { get; set; }
        public string AyojakanchiNaav { get; set; }
        public string AyojakSamparkSootr { get; set; }
        public string OtherSajareSan { get; set; }
    }
    public class SamajikKaryakramModel
    {
        public string VibhagName { get; set; }
        public string BhaagJilhaName { get; set; }
        public string NagarTalukaName { get; set; }
        public string MandalName { get; set; }
        public string VastigramName { get; set; }

        public string Saan { get; set; }
        public string AyojakaSansthaChiNaav { get; set; }
        public string AyojakanchiNaav { get; set; }
        public string AyojakSamparkSootr { get; set; }
        public string OtherKaryakram { get; set; }
    }
    public class MotheVyavasayiModel
    {
        public string VibhagName { get; set; }
        public string BhaagJilhaName { get; set; }
        public string NagarTalukaName { get; set; }
        public string MandalName { get; set; }
        public string VastigramName { get; set; }

        public string Kendra { get; set; }
        public string Name { get; set; }
    }
    public class MotherUgnalayaModel
    {
        public string VibhagName { get; set; }
        public string BhaagJilhaName { get; set; }
        public string NagarTalukaName { get; set; }
        public string MandalName { get; set; }
        public string VastigramName { get; set; }

        public string Prakalpa { get; set; }
        public string Name { get; set; }
    }
    public class SchoolModel
    {
        public string VibhagName { get; set; }
        public string BhaagJilhaName { get; set; }
        public string NagarTalukaName { get; set; }
        public string MandalName { get; set; }
        public string VastigramName { get; set; }

        public string ShaikshanikSansthaan { get; set; }
        public string Prakaar { get; set; }
        public string Maadhyam { get; set; }
        public string ChaalakPrakaar { get; set; }

        public string Name { get; set; }
        public string Milkat { get; set; }
    }
    public class MaidanModel
    {
        public string VibhagName { get; set; }
        public string BhaagJilhaName { get; set; }
        public string NagarTalukaName { get; set; }
        public string MandalName { get; set; }
        public string VastigramName { get; set; }

        public string Name { get; set; }
    }
    public class KaryakramModel
    {
        public string VibhagName { get; set; }
        public string BhaagJilhaName { get; set; }
        public string NagarTalukaName { get; set; }
        public string MandalName { get; set; }
        public string VastigramName { get; set; }

        public string Prakaar { get; set; }
        public string Name { get; set; }
        public string Shamta { get; set; }
        public string NivasaSathiUpalabdha { get; set; }
        public string NivaasKshamata { get; set; }
    }
    public class DharmikModel
    {
        public string VibhagName { get; set; }
        public string BhaagJilhaName { get; set; }
        public string NagarTalukaName { get; set; }
        public string MandalName { get; set; }
        public string VastigramName { get; set; }

        public string DhaarmikNetritva { get; set; }
        public string Name { get; set; }
    }
    public class DurjanModel
    {
        public string VibhagName { get; set; }
        public string BhaagJilhaName { get; set; }
        public string NagarTalukaName { get; set; }
        public string MandalName { get; set; }
        public string VastigramName { get; set; }

        public string Name { get; set; }
        public string Prakar { get; set; }
        public string Shiksha { get; set; }
        public string Gunha { get; set; }
    }
    public class HinduVirayadiModel
    {
        public string VibhagName { get; set; }
        public string BhaagJilhaName { get; set; }
        public string NagarTalukaName { get; set; }
        public string MandalName { get; set; }
        public string VastigramName { get; set; }

        public string Name { get; set; }
    }

    public class respgetreleasenote
    {

        public String Status { get; set; }
        public String Message { get; set; }
        public releasenote notes { get; set; }
    }

    public class releasenote
    {
        public String englishtext { get; set; }
        public String marathitext { get; set; }
        public String hinditext { get; set; }
        public String releasedate { get; set; }
    }

    public class getsadbhavbaithakbyidResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public List<data1> Masterdata { get; set; }
        public List<data2> nagardata { get; set; }
        public List<data3> bhaitakdata { get; set; }

    }

    public class data1
    {
        public int pkid { get; set; }
        public int shatapdistharlevelid { get; set; }
        public String stharname { get; set; }
        public int geounitid { get; set; }
        public String kendraname { get; set; }

        public String geoname { get; set; }
        public String name { get; set; }
        public int ParentMahaanagarID { get; set; }
        public int ParentVibhaagID { get; set; }
        public int ParentBhaagID { get; set; }
        public int ParentNagarID { get; set; }
        public int ParentGraamID { get; set; }
        public int ParentMandalID { get; set; }
        public int ParentVastiID { get; set; }
        public int geolevelid { get; set; }
        public int ParentUpaNagarID { get; set; }

    }

    public class data2
    {
        public int GeoUnitID { get; set; }
        public int chkstatus { get; set; }
        public String geoname { get; set; }
    }

    public class data3
    {
        public String programdate { get; set; }
        public String stharname { get; set; }
        public String kendraname { get; set; }
        public int male { get; set; }
        public int pkid { get; set; }
        public int female { get; set; }
        public int totmalefemale { get; set; }
        public int peoplecount { get; set; }
    }



    public class chkbhaitakexistsResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<data2> nagardata { get; set; }

    }

    public class getallsadbhavbaithakResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public List<data1> Masterdata { get; set; }

    }


    public class getsadbhavbaithakvruttaResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public String programdate { get; set; }
        public int peoplecount { get; set; }
        public String name { get; set; }
        public String geoname { get; set; }
        public String stharname { get; set; }
        public int pkid { get; set; }
        public int shatapdistharlevelid { get; set; }
        public int geounitid { get; set; }

        public List<Vastisarsajjanshakti> Vastisarsajjanshakti { get; set; }
        public List<VastiResponse> Vastisanyaprabhavi { get; set; }
    }


    public class sadbhavbaithakreportResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public List<mainrep> data { get; set; }
    }

    public class mainrep
    {
        public string levelname { get; set; }
        public string baithakname { get; set; }
        public string startedname { get; set; }
        public string remainingname { get; set; }
        public int? baithakcount { get; set; }
        public int? namecount { get; set; }
        public int? totalmalecount { get; set; }
        public int? presentmale { get; set; }
        public int? totalfemalecount { get; set; }
        public int? presentfemale { get; set; }
        public int? totalcount { get; set; }
        public int? totalpresentcount { get; set; }
        public int? startedcnt { get; set; }
        public int? remainingcnt { get; set; }

    }

    public class GetGeoHierarchyDataResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<GeoHierarchy> GeoHierarchyData { get; set; }

    }

    [DataContract] // Required for WCF serialization
    public class GeoHierarchy
    {
        [DataMember]
        public int NagarID { get; set; }

        [DataMember]
        public string NagarName { get; set; }

        // This will NOT be serialized in WCF JSON response
        [IgnoreDataMember]
        public List<string> VastiNames { get; set; } = new List<string>();

        [DataMember]
        public List<UpnagarModel> Upnagars { get; set; } = new List<UpnagarModel>();

        [DataMember]
        public List<UpkhandModel> Upkhands { get; set; } = new List<UpkhandModel>();

        [DataMember]
        public List<MandalModel> Mandals { get; set; } = new List<MandalModel>();
    }

    [DataContract]
    public class UpnagarModel
    {
        [DataMember]
        public string UpnagarName { get; set; }

        [DataMember]
        public List<string> MappedVastis { get; set; } = new List<string>();
    }

    [DataContract]
    public class UpkhandModel
    {
        [DataMember]
        public string UpkhandName { get; set; }

        [DataMember]
        public List<MandalModel> MappedMandals { get; set; } = new List<MandalModel>();
    }

    [DataContract]
    public class MandalModel
    {
        [DataMember]
        public string MandalName { get; set; }

        [DataMember]
        public List<string> GraamNames { get; set; } = new List<string>();
    }

    public class savesadbhavbaithakvruttaResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public List<data3> bhaitakdata { get; set; }

    }


    public class getyuvasangammasterResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public List<data9> Dataa { get; set; }

    }

    public class data9
    {
        public int pkid { get; set; }
        public String yuvadate { get; set; }
        public int shatapdistharlevelid { get; set; }
        public int geounitid { get; set; }
        public String trailids { get; set; }
        public String name { get; set; }
        public int isstarted { get; set; }
        public String TrailNames { get; set; }
    }


    public class getyuvasangamreportResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public List<yuvareport> yuvrpt { get; set; }

    }

    public class yuvareport
    {
        public string levelname { get; set; }
        public int ekunyuva { get; set; }
        public int pendingyuva { get; set; }
        public int completeyuva { get; set; }

        public int yuvaexpectmaha { get; set; }
        public int yuvapresentmaha { get; set; }
        public int yuvaexpecttarun { get; set; }
        public int yuvapresenttarun { get; set; }
        public int yuvaexpectmandal { get; set; }
        public int yuvapresentmandal { get; set; }
        public int yuvaexpectpradhyapak { get; set; }
        public int yuvapresentpradhyapak { get; set; }

        public int mahaexpectmaha { get; set; }
        public int mahapresentmaha { get; set; }
        public int mahaexpectvasti { get; set; }
        public int mahapresentvasti { get; set; }

        public int ekunexcept { get; set; }
        public int ekunpresent { get; set; }

        public int yuvasangampresentmahashaakha { get; set; }
        public int yuvasangampresentmahashaakhasankalpit { get; set; }
        public int yuvasangampresentvartmantarun { get; set; }
        public int yuvasangampresentvartmantarunsankalpit { get; set; }

        public int yuvasangamexceptmahashaakha { get; set; }
        public int yuvasangamexceptmahashaakhasankalpit { get; set; }
        public int yuvasangamexceptvartmantarun { get; set; }
        public int yuvasangamexceptvartmantarunsankalpit { get; set; }


        public int yuvasangampresentshaakha { get; set; }
        public int yuvasangampresentsankalpitshaakha { get; set; }
        public int yuvasangamexceptshaakha { get; set; }
        public int yuvasangamexceptvartmansankalpit { get; set; }
        public int totalyuvasangampresentshaakha { get; set; }
        public int totalyuvasangamexceptshaakha { get; set; }


        public string ekunyuvaname { get; set; }
        public string pendingyuvaname { get; set; }
        public string completeyuvaname { get; set; }
    }

    public class getyuvavruttaResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public getyuvavruttadataResponse vruttadata { get; set; }
    }

    public class getyuvavruttadataResponse
    {

        public int fkmasterid { get; set; }
        public int yuvaexpectmaha { get; set; }
        public int yuvapresentmaha { get; set; }
        public int yuvaexpecttarun { get; set; }
        public int yuvapresenttarun { get; set; }
        public int yuvaexpectmandal { get; set; }
        public int yuvapresentmandal { get; set; }
        public int yuvaexpectpradhyapak { get; set; }
        public int yuvapresentpradhyapak { get; set; }
        public int mahaexpectmaha { get; set; }
        public int mahapresentmaha { get; set; }
        public int mahaexpectvasti { get; set; }
        public int mahapresentvasti { get; set; }
        public string yuvadesc { get; set; }

        public List<shakkhaalist> presentmahalist { get; set; }
        public List<shakkhaalist> sankalpitmahalist { get; set; }
        public List<shakkhaalist> presenttarunlist { get; set; }
        public List<shakkhaalist> sankalpittarunlist { get; set; }
        public List<yuvaspeaker> yuvaaspeaker { get; set; }
    }

    public class shakkhaalist
    {
        public int GeoUnitID { get; set; }
        public int iselected { get; set; }
        public string freqname { get; set; }
        public string Shaakhaaname { get; set; }
    }


    public class tempdata
    {
        public int? pkid { get; set; }
        public String type { get; set; }
        public String value { get; set; }
        public String description { get; set; }
        public List<tempdata> childtempdata { get; set; }

    }

    public class GetvistarShaakhaaVruttaListForAppResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public vistarShaakhaaVrutta Vrutta { get; set; }
    }

    public class vistarShaakhaaVrutta
    {
        public Int32? ShaakhaaVruttaID { get; set; }
        public Int32? pkid { get; set; }

        public Int32? PraantID { get; set; }

        public Int32? ShaakhaaID { get; set; }

        public string ShaakhaaName { get; set; }

        public string VruttaDate { get; set; }

        public string VruttaDateStr { get; set; }

        public Int32? ShishuCount { get; set; }

        public Int32? NewShishuCount { get; set; }

        public Int32? BaalVidyaarthiCount { get; set; }

        public Int32? NewBaalVidyaarthiCount { get; set; }

        public Int32? TarunVidyaarthiCount { get; set; }

        public Int32? NewTarunVidyaarthiCount { get; set; }

        public Int32? TarunVyavasaayeeCount { get; set; }

        public Int32? NewTarunVyavasaayeeCount { get; set; }

        public Int32? ProudhaVyavasaayeeCount { get; set; }

        public Int32? NewProudhaVyavasaayeeCount { get; set; }

        public Int32? matruskatiCount { get; set; }

        public Int32? newmatruskatiCount { get; set; }

        public Int32? totalCount { get; set; }

        public Int32? newtotalCount { get; set; }

        public Int32? AbhyaagatCount { get; set; }

        public bool? IsOptionalShaaririk { get; set; }

        public bool? IsOptionalOther { get; set; }

        public string Remark { get; set; }

        public bool? IsDoneDeepBreathing { get; set; }

        public bool? IsDoneDandaPrahaar { get; set; }

        public bool? IsDoneSooryaNamaskaar { get; set; }

        public bool? IsDoneSanchalanAbhyaas { get; set; }

        public bool? IsDoneSaanghikGeet { get; set; }

        public bool? IsDoneAmrutaVachan { get; set; }

        public bool? IsDoneSubhaashit { get; set; }

        public Int32? BoudhikDaysId { get; set; }

        public string SewaDaysId { get; set; }

        public bool? IsDoneUrdhvapad { get; set; }

        public bool? IsDoneBoodhKatha { get; set; }

        public bool? IsDoneBoudhikDays { get; set; }

        public bool? IsDoneSewaDays { get; set; }

        public string AnyaBoudhikDays { get; set; }

        public Int32? PravasiKaryakartaCount { get; set; }

        public Int32? AnyaPravasiKaryakartaCount { get; set; }
    }

    public class getspGetVistarShaakhaaVruttaReportaResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public GetVistarShaakhaaVruttaReport vruttadata { get; set; }
    }

    public class GetVistarShaakhaaVruttaReport
    {
        public Int32? TodayTotalCnt { get; set; }
        public Int32? TodayNewTotalCnt { get; set; }
        public Int32? YesterdayTotalCnt { get; set; }
        public Int32? YesterdayNewTotalCnt { get; set; }
        public Int32? ThisWeekTotalCnt { get; set; }
        public Int32? ThisWeekNewTotalCnt { get; set; }
        public Int32? LastWeekTotalCnt { get; set; }
        public Int32? LastWeekNewTotalCnt { get; set; }

        public Int32? Mid { get; set; }

        public Int32? TodayShakhaa { get; set; }
        public Int32? YesterdayShakhaa { get; set; }
        public Int32? ThisWeekShakhaa { get; set; }
        public Int32? PreviousWeekShakhaa { get; set; }
        public Int32? Totalshakhaa { get; set; }

    }

    public class vistarshakhageolistmain
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public List<vistarshakhageolist> geodata { get; set; }
    }


    public class vistarshakhageolist
    {
        public Int32? DisplaySequence { get; set; }
        public Int32? ParentKshetraID { get; set; }
        public Int32? ParentPraantID { get; set; }
        public Int32? ParentMahaanagarID { get; set; }
        public Int32? ParentVibhaagID { get; set; }
        public Int32? ParentBhaagID { get; set; }
        public Int32? ParentNagarID { get; set; }
        public Int32? ParentShaharID { get; set; }
        public Int32? ParentMandalID { get; set; }
        public Int32? ParentGraamID { get; set; }
        public Int32? ParentVastiID { get; set; }
        public Int32? HasGraaminKshetra { get; set; }
        public Int32? ParentUpaNagarID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? LevelID { get; set; }
        public string name { get; set; }
        public string fullName { get; set; }
        public string levelName { get; set; }
        public string geoUnitName { get; set; }
        public Int32? isnew { get; set; }
    }

    public class ShaakhaaVistarAadhaarModel
    {
        public int SwayamsevakID { get; set; }
        public int IsAnya { get; set; }
        public string FullName { get; set; }
        public string MobileNumber { get; set; }
        public string DaayitvaName { get; set; }
        public int? LevelID { get; set; }
        public string LevelName { get; set; }
    }

    public class spgetskhaavistarbyidResp
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public SaveShaakhaaAppDataRequest obj { get; set; }
    }

    public class yestardayShaakhaaVruttaResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public String usertype { get; set; }
        public String PrevMonthName { get; set; }
        public String PrevofPrevMonthName { get; set; }
        public String ThisYearName { get; set; }
        public String PrevYearName { get; set; }
        public String laststarttoendname { get; set; }
        public String thisstartoendname { get; set; }
        public String ThisMonthName { get; set; }
        public shakhadata shaakhadata { get; set; }
        public anyadata otherdata { get; set; }

    }

    public class shakhadata
    {
        public sdata daily { get; set; }
        public sdata weekly { get; set; }
        public sdata monthly { get; set; }
        public sdata tmonthly { get; set; }
    }

    public class sdata
    {
        public Int32 TodayCount { get; set; }
        public Int32 YesterdayCount { get; set; }
        public Int32 TodayNewCount { get; set; }
        public Int32 YesterdayNewCount { get; set; }

    }

    public class anyadata
    {
        public shaakhaobj shaobj { get; set; }
        public sapthahikaobj weekobj { get; set; }
        public maanobj monthobj { get; set; }
        public yearrobj yearobj { get; set; }
    }

    public class shaakhaobj
    {
        public Int32 ShaakhaaCount { get; set; }
        public Int32 TodayShaakhaaCount { get; set; }
        public Int32 YesterdayShaakhaaCount { get; set; }
        public Int32 EreyesterdayShaakhaaCount { get; set; }

    }

    public class sapthahikaobj
    {
        public Int32 ShaakhaaCount { get; set; }
        public Int32 ThisWeekShaakhaaCount { get; set; }
        public Int32 LastWeekShaakhaaCount { get; set; }

        public Int32 ShaapthahikCount { get; set; }
        public Int32 ThisWeekShaapthahikCount { get; set; }
        public Int32 LastWeekShaapthahikCount { get; set; }

        public Int32 LastofLastWeekShaakhaaCount { get; set; } //added 
        public Int32 LastofLastWeekShaapthahikCount { get; set; } //added 
        public string ThisWeekRange { get; set; } //added 
        public string LastWeekRange { get; set; } //added 
        public string LastOfLastWeekRange { get; set; } //added 

    }

    public class maanobj
    {
        public Int32 ShaakhaaCount { get; set; }
        public Int32 ThisMonthShaakhaaCount { get; set; }
        public Int32 LastMonthShaakhaaCount { get; set; }

        public Int32 ShaapthahikCount { get; set; }
        public Int32 ThisMonthShaapthahikCount { get; set; }
        public Int32 LastMonthShaapthahikCount { get; set; }

        public Int32 MandaliCount { get; set; }
        public Int32 ThisMonthMandaliCount { get; set; }
        public Int32 LastMonthMandaliCount { get; set; }

        public Int32 MasikCount { get; set; }
        public Int32 ThisMonthMasikCount { get; set; }
        public Int32 LastMonthMasikCount { get; set; }
        public Int32 prevMonthCount { get; set; }
        public Int32 PrevofprevMonthCount { get; set; }

        public Int32 prevmonthshakha { get; set; }
        public Int32 prevmonthmilan { get; set; }
        public Int32 prevmonthsanga { get; set; }
        public Int32 prevmonthmaansik { get; set; }
        public Int32 prevofprevmonthshakha { get; set; }
        public Int32 prevofprevmonthmilan { get; set; }
        public Int32 prevofprevmonthsanga { get; set; }
        public Int32 prevofprevmonthmaansik { get; set; }

        public Int32 prevofprevmonthshakhaplusone { get; set; }
        public Int32 prevofprevmonthmilanplusone { get; set; }
        public Int32 prevmonthshakhaplusone { get; set; }
        public Int32 prevmonthmilanplusone { get; set; }


        public Int32 LastOfLastMonthShaakhaaCount { get; set; } //added
        public Int32 LastOfLastMonthShaapthahikCount { get; set; } //added
        public Int32 LastOfLastMonthmandaliCount { get; set; } //added
        public Int32 LastOfLastMonthmasikCount { get; set; } //added

    }

    public class yearrobj
    {
        public Int32 ShaakhaaCount { get; set; }
        public Int32 ThisYearShaakhaaCount { get; set; }
        public Int32 LastYearShaakhaaCount { get; set; }

        public Int32 ShaapthahikCount { get; set; }
        public Int32 ThisYearShaapthahikCount { get; set; }
        public Int32 LastYearShaapthahikCount { get; set; }

        public Int32 MandaliCount { get; set; }
        public Int32 ThisYearMandaliCount { get; set; }
        public Int32 LastYearMandaliCount { get; set; }

        public Int32 MasikCount { get; set; }
        public Int32 ThisYearMasikCount { get; set; }
        public Int32 LastYearMasikCount { get; set; }
        public Int32 ThisYearCount { get; set; }
        public Int32 PrevYearCount { get; set; }

        public Int32 prevyearshakha { get; set; }
        public Int32 prevyearmilan { get; set; }
        public Int32 prevyearsanga { get; set; }
        public Int32 prevyearmaansik { get; set; }
        public Int32 prevofprevyearshakha { get; set; }
        public Int32 prevofprevyearmilan { get; set; }
        public Int32 prevofprevyearsanga { get; set; }
        public Int32 prevofprevyearmaansik { get; set; }

        public Int32 prevyearshakhaplusone { get; set; }
        public Int32 prevyearmilanplusone { get; set; }
        public Int32 prevofprevyearshakhaplusone { get; set; }
        public Int32 prevofprevyearmilanplusone { get; set; }
    }

    public class GetShaakhaaVruttabydateResp
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public ShaakhaaVruttaBALwcf ShaakhaaVruttaList { get; set; }
        public List<staticdetail> Data { get; set; }
    }

    public class staticdetail
    {
        public Int32 GroupId { get; set; }
        public Int32 StaticID { get; set; }
        public String name { get; set; }
    }

    public class ShakhaRankResponse
    {
        public int geounitid { get; set; }
        public string geounitname { get; set; }
        public int Score { get; set; }
        public int RankNo { get; set; }

    }

    public class shakhaadailyResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public int totalpresent { get; set; }
        public int totalnewpresent { get; set; }
        public List<Activitydata> Data { get; set; }
        public ShakhaRankResponse shaakhaaresponse { get; set; }
    }

    public class Activitydata
    {
        public string Activity { get; set; }
        public string Percentage { get; set; }
        public string ParentActivity { get; set; }
        public int Value { get; set; }
    }


    public class shakhaamonthlyResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public int totalpresent { get; set; }
        public int totalnewpresent { get; set; }
        public List<Activitydatamonthly> MData { get; set; }
        public ShakhaRankResponse shaakhaaresponse { get; set; }
    }

    public class Activitydatamonthly
    {
        public string Activity { get; set; }
        public string ParentActivity { get; set; }
        public int Week1 { get; set; }
        public string Week1Percent { get; set; }
        public string Week1Range { get; set; }
        public int Week2 { get; set; }
        public string Week2Percent { get; set; }
        public string Week2Range { get; set; }
        public int Week3 { get; set; }
        public string Week3Percent { get; set; }
        public string Week3Range { get; set; }
        public int Week4 { get; set; }
        public string Week4Percent { get; set; }
        public string Week4Range { get; set; }
        public int Total28Days { get; set; }
        public string Percentage28Days { get; set; }
    }

    public class alldailyResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public int shaakhaacount { get; set; } //added
        public int milancount { get; set; } //added
        public int mansikcount { get; set; } //added
        public int sangacount { get; set; } //added
        public int PravasiKaryakartaCount { get; set; } //added
        public int ShaakhaPravasiCount { get; set; } //added
        public List<presentList> pData { get; set; }
        public List<Activitydata> aData { get; set; }
        public List<yestardayshaakhaadetaildata> sdetail { get; set; }
    }

    public class yestardayshaakhaadetaildata
    {
        public string sname { get; set; }
        public int value { get; set; }
        public int kittedin { get; set; }
    }

    public class presentList
    {
        public int totalpresent { get; set; }
        public int totalnewpresent { get; set; }
        public String vagogatname { get; set; }
    }

    public class allweeklyResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public int shaakhaacount { get; set; } //added
        public int milancount { get; set; } //added
        public int mansikcount { get; set; } //added
        public int sangacount { get; set; } //added
        public int PravasiKaryakartaCount { get; set; } //added
        public int ShaakhaPravasiCount { get; set; } //added
        public int kittedin { get; set; } //added
        public List<presentList> pData { get; set; }
        public List<allweekly> aData { get; set; }

        public List<totalcountshakha> shaakhatotalcount { get; set; }
        public List<totalcountshakha> shaakhanewcount { get; set; }
        public List<totalcountshakha> sapthahiktotalcount { get; set; }
        public List<totalcountshakha> sapthahiknewcount { get; set; }
        public List<yestardayshaakhaadetaildata> sdetail { get; set; }
    }

    public class allweekly
    {
        public string Activity { get; set; }
        public string ParentActivity { get; set; }
        public int TimesDone { get; set; }
        public int ShaakhaCount { get; set; }
    }

    public class totalcountshakha
    {
        public int GeoUnitID { get; set; }
        public string shaakhaname { get; set; }
        public string vagogatname { get; set; }
        public string trailname { get; set; }
        public int totalpresent { get; set; }
    }
    public class totalmewcountshakha
    {
        public int GeoUnitID { get; set; }
        public string shaakhaname { get; set; }
        public string vagogatname { get; set; }
        public string trailname { get; set; }
        public int totalpresent { get; set; }
    }
    public class totalcountsapthahik
    {
        public int GeoUnitID { get; set; }
        public string shaakhaname { get; set; }
        public string vagogatname { get; set; }
        public string trailname { get; set; }
        public int totalpresent { get; set; }
    }
    public class totalmewcountsapthahik
    {
        public int GeoUnitID { get; set; }
        public string shaakhaname { get; set; }
        public string vagogatname { get; set; }
        public string trailname { get; set; }
        public int totalpresent { get; set; }
    }


    public class allmonthlyResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public int shaakhaacount { get; set; } //added
        public int milancount { get; set; } //added
        public int mansikcount { get; set; } //added
        public int sangacount { get; set; } //added

        public int PravasiKaryakartaCount { get; set; } //added
        public int ShaakhaPravasiCount { get; set; } //added
        public int kittedin { get; set; } //added
        public List<yestardayshaakhaadetaildata> sdetail { get; set; }

        public List<presentList> pData { get; set; }
        public List<allmonth> aData { get; set; }
        public List<totalcountshakha> shaakhatotalcount { get; set; }
        public List<totalcountshakha> shaakhanewcount { get; set; }
        public List<totalcountshakha> sapthahiktotalcount { get; set; }
        public List<totalcountshakha> sapthahiknewcount { get; set; }
    }

    public class allmonth
    {
        public string Activity { get; set; }
        public string weekcolumn { get; set; }
        public string WeekRange { get; set; }
        public int ShaakhaCount { get; set; }
    }

    public class shakhaamultimonthlyResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }

        public int totalpresent { get; set; }
        public int totalnewpresent { get; set; }

        public List<ActivityMonthlyData> Data { get; set; }
        public ShakhaRankResponse shaakhaaresponse { get; set; }

    }

    public class ActivityMonthlyData
    {
        public string Activity { get; set; }
        public string ParentActivity { get; set; }

        public List<MonthData> Months { get; set; }

    }

    public class MonthData
    {
        public int MonthNo { get; set; }
        public int Value { get; set; }
        public decimal Percentage { get; set; }
        public string Range { get; set; }
    }

    public class allmultimonthlyResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public int shaakhaacount { get; set; } //added
        public int milancount { get; set; } //added
        public int mansikcount { get; set; } //added
        public int sangacount { get; set; } //added
        public List<presentList> pData { get; set; }
        public List<ActivityMonthlyData> aData { get; set; }
        public List<totalcountshakha> shaakhatotalcount { get; set; }
        public List<totalcountshakha> shaakhanewcount { get; set; }
        public List<totalcountshakha> sapthahiktotalcount { get; set; }
        public List<totalcountshakha> sapthahiknewcount { get; set; }

        public int PravasiKaryakartaCount { get; set; } //added
        public int ShaakhaPravasiCount { get; set; } //added
        public int kittedin { get; set; } //added
        public List<yestardayshaakhaadetaildata> sdetail { get; set; }

    }


    public class karyakramResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public List<totalcountshakha> mdata { get; set; }

    }

    public class tulnatmakResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public String TotalGrowth { get; set; }
        public String NewGrowth { get; set; }
        public int shaakhaacount { get; set; } //added
        public int milancount { get; set; } //added
        public int mansikcount { get; set; } //added
        public int sangacount { get; set; } //added
        public List<vgraph> vData { get; set; }
        public List<hgraph> hData { get; set; }
        public List<fgraph> shaakhaData { get; set; }
        public List<fgraph> saptahikData { get; set; }
        public List<fgraph> manshikData { get; set; }
        public List<fgraph> sangaData { get; set; }
    }

    public class vgraph
    {
        public int Year { get; set; }
        public String Code { get; set; }
        public int TotalPresent { get; set; }
    }

    public class hgraph
    {
        public String Year { get; set; }
        public String Activity { get; set; }
        public int SCount { get; set; }
        public int Month { get; set; }
    }

    public class fgraph
    {
        public String freqname { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int FrequencyID { get; set; }
        public int ShakhaCount1plus { get; set; }
        public int ShakhaCount15plus { get; set; }
        public int saphathikCount1plus { get; set; }
        public int saphathikCount3plus { get; set; }
        public int manshikCount1plus { get; set; }
        public int sangaCount1plus { get; set; }
    }





    public class RefreshHomeScreenForAppNamesResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public List<detaildata> data { get; set; }
    }

    public class detaildata
    {
        public string Value { get; set; }
        public string Type { get; set; }
        public int id { get; set; }//added

        public string name { get; set; }
        public string mobile { get; set; }
        public string DaayitvaName { get; set; }
        public string Daayitvalevel { get; set; }
        public string sthar { get; set; }

    }

    public class MylvlResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public myperformance myperformancedata { get; set; }
        public List<mynearby> myData { get; set; }
        public List<mylvlgraph> GData { get; set; }
    }

    public class mynearby
    {
        public String GeoUnitName { get; set; }
        public int Presentcnt { get; set; }
        public int RankNo { get; set; }
        public int ismyshaakha { get; set; }
    }

    public class myperformance
    {
        public String Movement { get; set; }
        public int RankStayedDays { get; set; }
        public int CurrentRank { get; set; }
        public int PreviousRank { get; set; }
        public int RankMovement { get; set; }
        public int totalshaakha { get; set; }
    }



    public class mylvlgraph
    {
        public String PeriodType { get; set; }
        public String DateRange { get; set; }
        public int PeriodNo { get; set; }
        public int RankNo { get; set; }
        public int PresentCnt { get; set; }
    }

    public class yestardayShaakhaaVruttanamesResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public List<yestardaydetaildata> data { get; set; }
    }

    public class yestardaydetaildata
    {
        public string Value { get; set; }
        public int id { get; set; }
        public int isnew { get; set; }
        public string vdate { get; set; }
        public string Type { get; set; }
    }

    public class SearchSwayamsevakResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public List<SearchSwayamsevakdata> data { get; set; }
    }

    public class SearchSwayamsevakdata
    {
        public int swayamSevakID { get; set; }
        public int levelID { get; set; }
        public int isanya { get; set; }
        public string fullName { get; set; }
        public string mobileNumber { get; set; }
        public string daayitvaName { get; set; }
        public string levelName { get; set; }
        public string daayitvaGeoUnitName { get; set; }
    }




    public class MasterDataItem
    {
        public int id { get; set; }
        public string data { get; set; }
    }

    public class SajjanShaktiMasterData
    {
        public List<MasterDataItem> ShreniList { get; set; }          // सज्जन शक्ति श्रेणी
        public List<MasterDataItem> SamparkSthitiList { get; set; }   // सज्जन शक्ति संपर्क स्थिति
        public List<MasterDataItem> VisheshList { get; set; }         // सज्जन शक्ति विशेष
        public List<MasterDataItem> PrabhavKshetraList { get; set; }  // सज्जन शक्ति प्रभाव क्षेत्र
    }

    public class AnyaPrabhaviMasterData
    {
        public List<MasterDataItem> ShreniList { get; set; }          // श्रेणी
        public List<MasterDataItem> UpshreniList { get; set; }        // उपश्रेणी (see NOTE in ExcelHelper about shreni->upshreni mapping)
        public List<MasterDataItem> VisheshList { get; set; }         // अन्यप्रभावीलोकंविशेष
        public List<MasterDataItem> PrabhavKshetraList { get; set; }  // अन्यप्रभावीलोकंप्रभावक्षेत्र
        public List<MasterDataItem> SamparkSthitiList { get; set; }   // अन्यप्रभावीलोकंसंपर्कस्थिति
    }


    public class ShaakhaaVruttaExcelRow
    {
        public int ExcelRowNumber { get; set; }   // actual row number in the sheet, used later for error reporting

        // ---- Common columns (both formats) ----
        public string Naav { get; set; }                    // नाव
        public string Patta { get; set; }                   // पत्ता
        public string Doorbhash { get; set; }                // दूरभाष
        public string Ling { get; set; }                     // लिंग
        public int IsFemale { get; set; }                     // लिंग

        // ---- AnyaPrabhavi specific ----
        public string Shreni { get; set; }                   // श्रेणी  (sajjan: direct column | anya: left part of "श्रेणी / उपश्रेणी")
        public int Shreniid { get; set; }                   // श्रेणी  (sajjan: direct column | anya: left part of "श्रेणी / उपश्रेणी") ddl value id 
        public string Upshreni { get; set; }                 // उपश्रेणी (anya only)
        public int Upshreniid { get; set; }                 // उपश्रेणी (anya only) ddl value id 
        public string AnyaVishesh { get; set; }               // विशेष (anya)
        public int AnyaVisheshid { get; set; }               // विशेष (anya) ddl value id 
        public string AnyaPrabhavKshetra { get; set; }        // प्रभाव क्षेत्र (anya)
        public int AnyaPrabhavKshetraid { get; set; }        // प्रभाव क्षेत्र (anya) ddl value id 
        public string AnyaVisheshMahiti { get; set; }         // अन्य विशेष माहिती (anya only)
        public string AnyaSamparkSthiti { get; set; }         // संपर्क स्थिति (anya)
        public int AnyaSamparkSthitiid { get; set; }         // संपर्क स्थिति ddl value id 

        // ---- SajjanShakti specific ----
        public string SansthaNaav { get; set; }                // संस्थेचे नाव (sajjan)
        public string SansthaPadavi { get; set; }               // संस्थेत कुठल्या पदावर (sajjan)
        public string SajjanSamparkSthiti { get; set; }         // संपर्क स्थिति (sajjan)
        public int SajjanSamparkSthitiid { get; set; }         // संपर्क स्थिति (sajjan) ddl value id 
        public string SajjanVishesh { get; set; }               // विशेष (sajjan)
        public int SajjanVisheshid { get; set; }               // विशेष (sajjan) ddl value id 
        public string SajjanPrabhavKshetra { get; set; }        // प्रभाव क्षेत्र (sajjan)
        public int SajjanPrabhavKshetraid { get; set; }        // प्रभाव क्षेत्र (sajjan) ddl value id 

        // ---- Common trailing columns ----
        public string SamparkSutraNaav { get; set; }            // संपर्क सूत्र नाव
        public string SamparkSutraDoorbhash { get; set; }       // संपर्क सूत्रांचे दूरभाष

        // ---- Bookkeeping filled in the NEXT step (validation) ----
        public string RowStatus { get; set; }                   // Valid / Invalid / Duplicate
        public List<string> ErrorMessages { get; set; } = new List<string>();
    }

    public class ImportShaakhaaVruttaExcelResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public List<ShaakhaaVruttaExcelRow> Valid { get; set; }
        public List<ShaakhaaVruttaExcelRow> Invalid { get; set; }
        public List<ShaakhaaVruttaExcelRow> Duplicate { get; set; }
    }




    public class GetEventStatusForAllSwayamsevakResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public int totalExpected { get; set; }
        public int totalisnewCnt { get; set; }
        public int totalCnt { get; set; }
        public int totalPresentCnt { get; set; }
        public int totalHalfpresentCnt { get; set; }
        public int totalAbsentCnt { get; set; }
        public int noResponseCnt { get; set; }
        public int isUpasthit { get; set; }
        public List<data> noResponse { get; set; }
        public List<data> Absent { get; set; }
        public List<data> Present { get; set; }
        public List<data> Halfpresent { get; set; }
        public List<data> notinterested { get; set; }
        public List<data> isnew { get; set; }
    }

    public class data
    {
        public int SwayamsevakID { get; set; }
        public int isnew { get; set; }
        public int? ExpectedIsPresent { get; set; }
        public String FullName { get; set; }
        public String MobileNumber { get; set; }
        public String dname { get; set; }
        public String reason { get; set; }
        public String sthar { get; set; }

        public String Daayitvaname { get; set; }
        public String levelname { get; set; }
        public String Mahaanagar { get; set; }
        public String Vibhaag { get; set; }
        public String Bhaag { get; set; }
        public String Nagar { get; set; }
        public String UpaNagar { get; set; }
        public String Mandal { get; set; }
        public String Graam { get; set; }
        public String Vasti { get; set; }
       

    }


    #region shaakha pustika 

    public class getshaakhapustikaResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public List<getshaakhapustikalistResponse> list { get; set; }
    }

    public class getshaakhapustikalistResponse
    {
        public int pkid { get; set; }
        public int yearno { get; set; }
        public int monthno { get; set; }
        public int canupdate { get; set; }
        public int orderby { get; set; }
        public String karyakramname { get; set; }
        public String vayogatname { get; set; }
        public String subjecttext { get; set; }
        public String filepath { get; set; }
        public String anyapath { get; set; }

        public int karyakramid { get; set; } = 0;
        public String urllink { get; set; } = "";
        public String vayogatid { get; set; } = string.Empty;
        public String mdate { get; set; } = "";
    }

    public class getshaakhapustikabyidlistResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public getshaakhapustikabyidlist data { get; set; }
    }


    public class getshaakhapustikabyidlist
    {
        public int pkid { get; set; }
        public int karyakramid { get; set; }
        public int yearno { get; set; }
        public int monthno { get; set; }
        public String subjecttext { get; set; }
        public String anyapath { get; set; }
        public String filepath { get; set; }
        public String urllink { get; set; }
        public String vayogatid { get; set; }
    }

    #endregion

    #region Offlinedata 
    public class offlineshaakhapustikaResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public string deleteGeoUnitID { get; set; }
        public string deletedvruttapkID { get; set; }
        public List<getshaakhapustikalistResponse> list { get; set; }
        public List<OfflineShaakhaaMasterBALwcf> vistarlist { get; set; }
        public List<OfflineShaakhaaMasterBALwcf> shaakhalist { get; set; }
        public List<ShaakhaaVrutta> vistarvruttalist { get; set; }
        public List<ShaakhaaVrutta> shaakhavruttalist { get; set; }
        public List<staticdetail> Data { get; set; }
        public List<mediaList> mediaList { get; set; }
        public List<GeoUnitMasterBALwcf> GeoUnitList { get; set; }
    }




    public class OfflineShaakhaaMasterBALwcf
    {
        public Int32? pkid { get; set; }
        public Int32? isnew { get; set; }
        public Int32? IsAnya { get; set; }
        public String trail { get; set; }

        public Int32 ShaakhaaID { get; set; }
        public Int32 mapShaakhaaID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? FrequencyID { get; set; }
        public String FrequencyCode { get; set; }
        public Int32? VayogatID { get; set; }
        public String VayogatCode { get; set; }
        public Boolean? IsSankalpit { get; set; }
        public Int32? ParentVastiID { get; set; }
        public Int32? ParentGraamID { get; set; }
        public Int32? ParentMandalID { get; set; }
        public Int32? ParentNagarID { get; set; }
        public Int32? ParentUpaNagarID { get; set; }
        public Int32? ParentBhaagID { get; set; }
        public String DayNamesOfWeek { get; set; }
        public String ModifiedDate { get; set; }


        public String DaysOfWeek { get; set; }
        public String DayOfMonth { get; set; }
        public String Location { get; set; }
        public String StartTimeStr { get; set; }
        public String EndTimeStr { get; set; }

    }




    public class ShaakhaaVrutta
    {
        public Int32 pkid { get; set; }
        public Int32? ShaakhaaID { get; set; }
        public String VruttaDate { get; set; }
        public Int32? ShishuCount { get; set; }
        public Int32? NewShishuCount { get; set; }
        public Int32? BaalVidyaarthiCount { get; set; }
        public Int32? NewBaalVidyaarthiCount { get; set; }
        public Int32? TarunVidyaarthiCount { get; set; }
        public Int32? NewTarunVidyaarthiCount { get; set; }
        public Int32? TarunVyavasaayeeCount { get; set; }
        public Int32? NewTarunVyavasaayeeCount { get; set; }
        public Int32? ProudhaVyavasaayeeCount { get; set; }
        public Int32? NewProudhaVyavasaayeeCount { get; set; }
        public Int32? matruskatiCount { get; set; }
        public Int32? newmatruskatiCount { get; set; }
        public Int32? totalCount { get; set; }
        public Int32? newtotalCount { get; set; }  //not in second list
        public Int32? AbhyaagatCount { get; set; } //not in second list
        public Boolean? IsOptionalShaaririk { get; set; }
        public Boolean? IsOptionalOther { get; set; }
        public String Remark { get; set; }
        public Boolean? IsDoneDeepBreathing { get; set; }
        public Boolean? IsDoneDandaPrahaar { get; set; }
        public Boolean? IsDoneSooryaNamaskaar { get; set; }
        public Boolean? IsDoneSanchalanAbhyaas { get; set; }
        public Boolean? IsDoneSaanghikGeet { get; set; }
        public Boolean? IsDoneAmrutaVachan { get; set; }
        public Boolean? IsDoneSubhaashit { get; set; }
        public Int32? BoudhikDaysId { get; set; }
        public String SewaDaysId { get; set; }
        public Boolean? IsDoneUrdhvapad { get; set; }
        public Boolean? IsDoneBoodhKatha { get; set; }
        public Boolean? IsDoneBoudhikDays { get; set; }
        public Boolean? IsDoneSewaDays { get; set; }
        public String AnyaBoudhikDays { get; set; }
        public Int32? PravasiKaryakartaCount { get; set; }
        public Int32? AnyaPravasiKaryakartaCount { get; set; }
    }

    public class mediaList
    {
        public Int32 pkid { get; set; }
        public String filepath { get; set; }
        public String tablename { get; set; }
    }


    public class getofflineshaakhapustikathismonthResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public List<getshaakhapustikalistResponse> list { get; set; }
        public List<mediaList> mediaList { get; set; }
    }

    public class syncshaaandvistarvruttadataResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public string shaakhavistarvruttaList { get; set; }
        public string shaakhavruttaList { get; set; }
    }

    #endregion

    public class edownloadResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public List<edata> elist { get; set; }
    }

    public class edata
    {
        public string mahanagar { get; set; }
        public string vibhag { get; set; }
        public string bhag { get; set; }
        public string nagar { get; set; }
        public string upnagar { get; set; }
        public string vasti { get; set; }
        public string mandal { get; set; }
        public string gram { get; set; }
        public string createdname { get; set; }
        public string SewaVastiName { get; set; }
        public string Population { get; set; }
        public string Remark { get; set; }
        public string garaj { get; set; }
    }

    public class getsajjanshaktiAnyaprabhavilokamResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public List<newVastisarsajjanshakti> sajjanlist { get; set; }
        public List<newVastisarAnyaprabhavilokam> annyalist { get; set; }
    }

    public class getsajjanshaktiAnyaprabhavilokamResponsebyid
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public newVastisarsajjanshakti sajjan { get; set; }
        public newVastisarAnyaprabhavilokam annya { get; set; }
    }


    public class newVastisarsajjanshakti
    {
        public int pkid { get; set; }
        public int vastiid { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string doorabhaash { get; set; }
        public int? shreneeid { get; set; }
        public int? samparksthitiid { get; set; }
        public int? prabhaavkshetrid { get; set; }
        public string Samparkasutranava { get; set; }
        public int? isactive { get; set; }
        public string sanstheCheNaav { get; set; }
        public string sansthechaKuthalaPadavar { get; set; }
        public int? visheshId { get; set; }
        public string samparkasutraMobileNumber { get; set; }
        public int isfemale { get; set; }

        public string selectedName { get; set; }
        public string selectedName1 { get; set; }
        public string selectedName2 { get; set; }
        public string selectedName3 { get; set; }

        public string vastigram { get; set; }
        public string mandal { get; set; }
        public string upnagar { get; set; }
        public string nagar { get; set; }
        public string bhaag { get; set; }
        public string vibhag { get; set; }
        public string mahanagar { get; set; }
    }


    public class newVastisarAnyaprabhavilokam
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string doorabhaash { get; set; }
        public int? shreneeid { get; set; }
        public int? upshreneeid { get; set; }
        public int? upshreneeid2 { get; set; }
        public int? visheshid { get; set; }
        public int? prabhaavkshetrid { get; set; }
        public string Anyavisesamahiti { get; set; }
        public int? samparksthitiid { get; set; }
        public string Samparkasutranav { get; set; }
        public int? isfemale { get; set; }

        public string otherupshrenee { get; set; }
        public string otherupshrenee2 { get; set; }
        public string othervishesh { get; set; }
        public string samparkaSutraDoorbhash { get; set; }

        public string selectedName { get; set; }
        public string selectedName1 { get; set; }
        public string selectedName2 { get; set; }
        public string selectedName3 { get; set; }
        public string selectedName4 { get; set; }
        public string selectedName5 { get; set; }
        public int? isactive { get; set; }

        public string vastigram { get; set; }
        public string mandal { get; set; }
        public string upnagar { get; set; }
        public string nagar { get; set; }
        public string bhaag { get; set; }
        public string vibhag { get; set; }
        public string mahanagar { get; set; }
    }

    public class checkuserstatusresp
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public int IsFirstLogin { get; set; }
        public int hasDaayitva { get; set; }
        public int userid { get; set; }
    }

    public class EventrvruttaResp
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public eventdetail eventdetail { get; set; }
        public vruttadetail vruttadetail { get; set; }
        public apekshitcount apekshitcount { get; set; }
        public upasitcount upasitcount { get; set; }

        public List<data> apekshitnoResponse { get; set; }
        public List<data> apekshitAbsent { get; set; }
        public List<data> apekshitPresent { get; set; }
        public List<data> apekshitHalfpresent { get; set; }
        public List<data> apekshitnotintrested { get; set; }

        public List<data> upasitnoResponse { get; set; }
        public List<data> upasitAbsent { get; set; }
        public List<data> upasitPresent { get; set; }
        public List<data> upasitHalfpresent { get; set; }
        public List<data> upasitnotintrested { get; set; }
        public List<data> upasitNew { get; set; }
        public List<data> totalUpasthitname { get; set; }
        public List<data> upasitExpected { get; set; }

    }

    public class eventdetail
    {
        public int EventID { get; set; }
        public int PraantID { get; set; }
        public String EventName { get; set; }
        public int OwnerSwayamsevakID { get; set; }
        public String OwnerSwayamsevakName { get; set; }
        public String OwnerSwayamsevakMobileNumber { get; set; }
        public String EventType { get; set; }
        public String Trail { get; set; }
        public String FromDate { get; set; }
        public String ToDate { get; set; }
        public String FromTimeStr { get; set; }
        public String ToTimeStr { get; set; }
        public String Venue { get; set; }
        public String PreparationDetail { get; set; }
        public String Description { get; set; }
        public String eventdate { get; set; }

    }

    public class vruttadetail
    {
        public String mahiti { get; set; }
        public List<fpath> filepath { get; set; }
    }

    public class fpath
    {
        public int pkid { get; set; }
        public String filepath { get; set; }
    }

    public class apekshitcount
    {
        public int totalExpected { get; set; }
        public int totalPresentCnt { get; set; }
        public int totalHalfpresentCnt { get; set; }
        public int totalAbsentCnt { get; set; }
        public int noResponseCnt { get; set; }
        public int isUpasthit { get; set; }
        public int totalnotintrestedCnt { get; set; }

    }

    public class upasitcount
    {
        public int totalExpected { get; set; }
        public int totalPresentCnt { get; set; }
        public int totalHalfpresentCnt { get; set; }
        public int totalAbsentCnt { get; set; }
        public int noResponseCnt { get; set; }
        public int isUpasthit { get; set; }
        public int totalnotintrestedCnt { get; set; }
        public int totalNewJoinedCnt { get; set; }
        public int totalUpasthitCnt { get; set; }
    }

    public class checkmobilenoexitsResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }
        public int issajjan { get; set; }
        public int isanya { get; set; }
        public int isswayamsevak { get; set; }
        public int isdublicate { get; set; }
        public Int32 isoutside { get; set; }

        public newVastisarsajjanshakti sajjan { get; set; }
        public newVastisarAnyaprabhavilokam annya { get; set; }
        public SwayamsevakBasicInfoBALwcf SwayamsevakBasicInfo { get; set; }
    }

    public class swayamsevaknivissthancountResponse
    {
        public String Status { get; set; }
        public String Message { get; set; }

        public int profile { get; set; }
        public int sarveyavg { get; set; }
        public int totalSwayamsevaks { get; set; }
        public int NoDaayitva { get; set; }
        public int HasDaayitva { get; set; }
        public int sangatan { get; set; }
        public int jagran { get; set; }
        public int GatividhiandAayaam { get; set; }
        public int restall { get; set; }
        public int totaljoinrss { get; set; }
        public int SwayamsevakCnt { get; set; }
        public int RecordCreated { get; set; }
        public int Restall { get; set; }
        public int total { get; set; }
        public int sanstha { get; set; }
        public int vaytkigat { get; set; }
        public int anya { get; set; }
        public int noshreeni { get; set; }

    }

}

