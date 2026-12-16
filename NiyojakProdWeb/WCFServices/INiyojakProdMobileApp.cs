using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace NiyojakProdWeb
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "INiyojakProdMobileApp" in both code and config file together.
    [ServiceContract]
    public interface INiyojakProdMobileApp
    {
        [OperationContract]
        [WebInvoke(UriTemplate = "FirstThing", ResponseFormat = WebMessageFormat.Json, Method = "GET")]
        String FirstThing();

        [WebInvoke(UriTemplate = "health", ResponseFormat = WebMessageFormat.Json, Method = "GET")]
        String health();

        [WebInvoke(UriTemplate = "ValidateAppUser", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        ValidateAppUserResponse ValidateAppUser(ValidateAppUserRequest reqObj);

        [WebInvoke(UriTemplate = "GetSwayamsevaksForAppGrid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevaksForAppGridResponse GetSwayamsevaksForAppGrid(GetSwayamsevaksForAppGridRequest reqObj);

        [WebInvoke(UriTemplate = "GetSwayamsevakDetailsForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevakDetailsForAppResponse GetSwayamsevakDetailsForApp(GetSwayamsevakDetailsForAppRequest reqObj);

        [WebInvoke(UriTemplate = "DeleteSwayamsevakDataForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteSwayamsevakDataForAppResponse DeleteSwayamsevakDataForApp(DeleteSwayamsevakDataForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SwayamsevakExportForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SwayamsevakExportForAppResponsepagination SwayamsevakExportForApp(SwayamsevakExportForAppRequest reqObj);

        #region Sankalp
        [WebInvoke(UriTemplate = "GetSankalpForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSankalpForAppResponse GetSankalpForApp(GetSankalpForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetKaaryaSthitiForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetKaaryaSthitiForAppResponse GetKaaryaSthitiForApp(GetKaaryaSthitiForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetSankalpAndKaaryaSthitiForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSankalpAndKaaryaSthitiForAppResponse GetSankalpAndKaaryaSthitiForApp(GetSankalpAndKaaryaSthitiForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveSankalpForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSankalpForAppResponse SaveSankalpForApp(SaveSankalpForAppRequest reqObj);
        #endregion

        #region Static / Master data
        [WebInvoke(UriTemplate = "GetSanghaPreritSansthaaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSanghaPreritSansthaaResponse GetSanghaPreritSansthaaForApp(GetSanghaPreritSansthaaRequest reqObj);

        [WebInvoke(UriTemplate = "GetEducationUniversitysForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetEducationUniversitysForAppResponse GetEducationUniversitysForApp(GetEducationUniversitysForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetEducationInstitutionsForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetEducationInstitutionsForAppResponse GetEducationInstitutionsForApp(GetEducationInstitutionsForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetEducationProgramsForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetEducationProgramsForAppResponse GetEducationProgramsForApp(GetEducationProgramsForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetEducationCoursesForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetEducationCoursesForAppResponse GetEducationCoursesForApp(GetEducationCoursesForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetDistrictsForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetDistrictsForAppResponse GetDistrictsForApp(GetDistrictsForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetGeoUnitMasterForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetGeoUnitMasterForAppResponse GetGeoUnitMasterForApp(GetGeoUnitMasterForAppRequest reqObj);
        #endregion

        #region Get Swayamsevak Pages in App
        [WebInvoke(UriTemplate = "GetSwayamsevakBasicInfoForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevakBasicInfoResponse GetSwayamsevakBasicInfoForApp(SwayamsevakRequest reqObj);

        [WebInvoke(UriTemplate = "GetSwayamsevakOtherInfoForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevakOtherInfoResponse GetSwayamsevakOtherInfoForApp(GetSwayamsevakOtherInfoRequest reqObj);

        [WebInvoke(UriTemplate = "GetSwayamsevakSanghaShikshanShaaririkVishayForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevakSanghaShikshanShaaririkVishayResponse GetSwayamsevakSanghaShikshanShaaririkVishayForApp(SwayamsevakRequest reqObj);

        //[WebInvoke(UriTemplate = "GetSwayamsevakSanghaShikshanForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        //GetSwayamsevakSanghaShikshanResponse GetSwayamsevakSanghaShikshanForApp(SwayamsevakRequest reqObj);

        [WebInvoke(UriTemplate = "GetSwayamsevakOccupationForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevakOccupationResponse GetSwayamsevakOccupationForApp(SwayamsevakRequest reqObj);

        [WebInvoke(UriTemplate = "GetSwayamsevakGhoshForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevakGhoshResponse GetSwayamsevakGhoshForApp(SwayamsevakRequest reqObj);

        [WebInvoke(UriTemplate = "GetSwayamsevakShaaririkGhoshForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevakShaaririkGhoshResponse GetSwayamsevakShaaririkGhoshForApp(SwayamsevakRequest reqObj);

        [WebInvoke(UriTemplate = "GetSwayamsevakDaayitvaPageData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevakDaayitvaPageDataResponse GetSwayamsevakDaayitvaPageData(GetSwayamsevakDaayitvaPageDataRequest reqObj);

        [WebInvoke(UriTemplate = "GetSwayamsevakDaayitvaDetailForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevakDaayitvaDetailForAppResponse GetSwayamsevakDaayitvaDetailForApp(GetSwayamsevakDaayitvaDetailForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetSwayamsevakDaayitvaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevakDaayitvaResponse GetSwayamsevakDaayitvaForApp(GetSwayamsevakDaayitvaRequest reqObj);

        [WebInvoke(UriTemplate = "GetSwayamsevakSoochisForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevakSoochisResponse GetSwayamsevakSoochisForApp(SwayamsevakRequest reqObj);
        #endregion

        #region Save Swayamsevak Pages in App
        [WebInvoke(UriTemplate = "SaveSwayamsevakBasicInfoForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse SaveSwayamsevakBasicInfoForApp(SaveSwayamsevakBasicInfoRequest reqObj);

        [WebInvoke(UriTemplate = "SaveSwayamsevakOtherInfoForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse SaveSwayamsevakOtherInfoForApp(SaveSwayamsevakOtherInfoRequest reqObj);

        [WebInvoke(UriTemplate = "SaveSwayamsevakSanghaShikshanShaaririkVishayForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse SaveSwayamsevakSanghaShikshanShaaririkVishayForApp(SaveSwayamsevakSanghaShikshanShaaririkVishayRequest reqObj);

        [WebInvoke(UriTemplate = "SaveSwayamsevakSanghaShikshanForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse SaveSwayamsevakSanghaShikshanForApp(SaveSwayamsevakSanghaShikshanRequest reqObj);

        [WebInvoke(UriTemplate = "SaveSwayamsevakOccupationForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse SaveSwayamsevakOccupationForApp(SaveSwayamsevakOccupationRequest reqObj);

        [WebInvoke(UriTemplate = "SaveSwayamsevakDaayitvaPageData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse SaveSwayamsevakDaayitvaPageData(SaveSwayamsevakDaayitvaPageDataRequest reqObj);

        [WebInvoke(UriTemplate = "SaveSwayamsevakDaayitvaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse SaveSwayamsevakDaayitvaForApp(SaveSwayamsevakDaayitvaRequest reqObj);

        [WebInvoke(UriTemplate = "DeleteSwayamsevakDaayitvaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse DeleteSwayamsevakDaayitvaForApp(DeleteSwayamsevakDaayitvaRequest reqObj);

        [WebInvoke(UriTemplate = "SaveSwayamsevakGhoshForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse SaveSwayamsevakGhoshForApp(SaveSwayamsevakGhoshRequest reqObj);

        [WebInvoke(UriTemplate = "SaveSwayamsevakShaaririkGhoshForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse SaveSwayamsevakShaaririkGhoshForApp(SaveSwayamsevakShaaririkGhoshRequest reqObj);
        #endregion

        [WebInvoke(UriTemplate = "SaveMyProfileAppData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveMyProfileAppDataResponse SaveMyProfileAppData(SaveMyProfileAppDataRequest reqObj);

        #region Join RSS
        [WebInvoke(UriTemplate = "GetJoinRSSGridByStatus", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetJoinRSSGridByStatusResponse GetJoinRSSGridByStatus(GetJoinRSSGridByStatusRequest reqObj);

        [WebInvoke(UriTemplate = "GetJoinRSSGridForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetJoinRSSGridForAppResponse GetJoinRSSGridForApp(GetJoinRSSGridForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetJoinRSSDataForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetJoinRSSDataForAppResponse GetJoinRSSDataForApp(GetJoinRSSDataForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveJoinRSSForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveJoinRSSForAppResponse SaveJoinRSSForApp(SaveJoinRSSForAppRequest reqObj);
        #endregion

        #region Sewa Vasti
        [WebInvoke(UriTemplate = "GetSewaVastiForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSewaVastiForAppResponse GetSewaVastiForApp(GetSewaVastiForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveSewaVastiForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSewaVastiForAppResponse SaveSewaVastiForApp(SaveSewaVastiForAppRequest reqObj);

        [WebInvoke(UriTemplate = "DeleteSewaVastiForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteSewaVastiForAppResponse DeleteSewaVastiForApp(DeleteSewaVastiForAppRequest reqObj);
        #endregion

        #region Shaakhaa Pages
        [WebInvoke(UriTemplate = "GetShaakhaasForAppGrid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetShaakhaasForAppGridResponse GetShaakhaasForAppGrid(GetShaakhaasForAppGridRequest reqObj);

        [WebInvoke(UriTemplate = "GetShaakhaaDetailsForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetShaakhaaDetailsForAppResponse GetShaakhaaDetailsForApp(GetShaakhaaDetailsForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetShaakhaaToliSadasyaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetShaakhaaToliSadasyaForAppResponse GetShaakhaaToliSadasyaForApp(GetShaakhaaToliSadasyaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetShaakhaaPatForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetShaakhaaPatForAppResponse GetShaakhaaPatForApp(GetShaakhaaPatForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveShaakhaaAppData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveShaakhaaAppDataResponse SaveShaakhaaAppData(SaveShaakhaaAppDataRequest reqObj);

        [WebInvoke(UriTemplate = "SaveShaakhaaCoordinatesForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveShaakhaaCoordinatesForAppResponse SaveShaakhaaCoordinatesForApp(SaveShaakhaaCoordinatesForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetShaakhaaVruttaListForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetShaakhaaVruttaListForAppResponse GetShaakhaaVruttaListForApp(GetShaakhaaVruttaListForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveShaakhaaVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveShaakhaaVruttaForAppResponse SaveShaakhaaVruttaForApp(SaveShaakhaaVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "DeleteShaakhaaVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteShaakhaaVruttaForAppResponse DeleteShaakhaaVruttaForApp(DeleteShaakhaaVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "DeleteShaakhaaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteShaakhaaForAppResponse DeleteShaakhaaForApp(DeleteShaakhaaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetShaakhaaSewaVastiLinksForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetShaakhaaSewaVastiLinksForAppResponse GetShaakhaaSewaVastiLinksForApp(GetShaakhaaSewaVastiLinksForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveShaakhaaSewaVastiLinkForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveShaakhaaSewaVastiLinkForAppResponse SaveShaakhaaSewaVastiLinkForApp(SaveShaakhaaSewaVastiLinkForAppRequest reqObj);
        #endregion

        #region Soochi Pages
        [WebInvoke(UriTemplate = "GetSoochisForAppGrid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSoochisForAppGridResponse GetSoochisForAppGrid(GetSoochisForAppGridRequest reqObj);

        [WebInvoke(UriTemplate = "GetSoochiDetailsForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSoochiDetailsForAppResponse GetSoochiDetailsForApp(GetSoochiDetailsForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetSoochiMembersForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSoochiMembersForAppResponse GetSoochiMembersForApp(GetSoochiMembersForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetSoochiSharingsForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSoochiSharingsForAppResponse GetSoochiSharingsForApp(GetSoochiSharingsForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveSoochiAppData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSoochiAppDataResponse SaveSoochiAppData(SaveSoochiAppDataRequest reqObj);

        [WebInvoke(UriTemplate = "DeleteSoochiMemberAppData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteSoochiMemberAppDataResponse DeleteSoochiMemberAppData(DeleteSoochiMemberAppDataRequest reqObj);

        [WebInvoke(UriTemplate = "GetSoochiSharingSwayamsevaksForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSoochiSharingSwayamsevaksForAppResponse GetSoochiSharingSwayamsevaksForApp(GetSoochiSharingSwayamsevaksForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetSoochiMemberSwayamsevaksForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSoochiMemberSwayamsevaksForAppResponse GetSoochiMemberSwayamsevaksForApp(GetSoochiMemberSwayamsevaksForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveSoochiSharingAppData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSoochiSharingAppDataResponse SaveSoochiSharingAppData(SaveSoochiSharingAppDataRequest reqObj);

        [WebInvoke(UriTemplate = "SaveSoochiMemberAppData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSoochiMemberAppDataResponse SaveSoochiMemberAppData(SaveSoochiMemberAppDataRequest reqObj);

        [WebInvoke(UriTemplate = "DeleteSoochiSharingAppData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteSoochiSharingAppDataResponse DeleteSoochiSharingAppData(DeleteSoochiSharingAppDataRequest reqObj);

        [WebInvoke(UriTemplate = "DeleteSoochiForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteSoochiForAppResponse DeleteSoochiForApp(DeleteSoochiForAppRequest reqObj);
        #endregion

        #region Event
        [WebInvoke(UriTemplate = "GetEventListForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetEventListForAppResponse GetEventListForApp(GetEventListForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveEventDataForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveEventDataForAppResponse SaveEventDataForApp(SaveEventDataForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetSwayamsevakCalendarForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevakCalendarForAppResponse GetSwayamsevakCalendarForApp(GetSwayamsevakCalendarForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetEventApekshitListForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetEventApekshitListForAppResponse GetEventApekshitListForApp(GetEventApekshitListForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveEventApekshitSwayamsevakForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveEventApekshitSwayamsevakForAppResponse SaveEventApekshitSwayamsevakForApp(SaveEventApekshitSwayamsevakForAppRequest reqObj);

        [WebInvoke(UriTemplate = "DeleteEventApekshitSwayamsevakForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteEventApekshitSwayamsevakForAppResponse DeleteEventApekshitSwayamsevakForApp(DeleteEventApekshitSwayamsevakForAppRequest reqObj);

        [WebInvoke(UriTemplate = "ChangeEventOwnerForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        ChangeEventOwnerForAppResponse ChangeEventOwnerForApp(ChangeEventOwnerForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetEventVruttaListForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        EventrvruttaResp GetEventVruttaListForApp(GetEventVruttaListForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveEventVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveEventVruttaForAppResponse SaveEventVruttaForApp(SaveEventVruttaRequest reqObj);

        [WebInvoke(UriTemplate = "DeleteEventVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteEventVruttaForAppResponse DeleteEventVruttaForApp(DeleteEventVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "DeleteEvent", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteEventVruttaForAppResponse DeleteEvent(DeleteEventForAppRequest reqObj);

        [WebInvoke(UriTemplate = "sendeventnotitoswayamsevak", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteEventVruttaForAppResponse sendeventnotitoswayamsevak(sendeventnotitoswayamsevakRequest reqObj);

        [WebInvoke(UriTemplate = "checkeventstatus", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        checkeventstatusResponse checkeventstatus(checkeventstatusRequest reqObj);

        [WebInvoke(UriTemplate = "deleteeventvruttamedia", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteEventVruttaForAppResponse deleteeventvruttamedia(DeleteEventfilesrAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveEventFiles", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveEventVruttaForAppResponse SaveEventFiles(SaveEventVruttaRequest reqObj);

        [WebInvoke(UriTemplate = "deleteeventmedia", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteEventVruttaForAppResponse deleteeventmedia(DeleteEventfilesrAppRequest reqObj);

        [WebInvoke(UriTemplate = "getupastitreport", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getupastitreportResponse getupastitreport(upastitreportRequest reqObj);

        #endregion

        #region Swayamsevak Transfer
        [WebInvoke(UriTemplate = "GetSwayamsevakTransferForAppGrid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevakTransferForAppGridResponse GetSwayamsevakTransferForAppGrid(GetSwayamsevakTransferForAppGridRequest reqObj);

        [WebInvoke(UriTemplate = "GetSwayamsevakTransferDetailsForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevakTransferDetailsForAppResponse GetSwayamsevakTransferDetailsForApp(GetSwayamsevakTransferDetailsForAppRequest reqObj);

        [WebInvoke(UriTemplate = "DeleteSwayamsevakTransferForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteSwayamsevakTransferForAppResponse DeleteSwayamsevakTransferForApp(DeleteSwayamsevakTransferForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveSwayamsevakTransferForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakTransferForAppResponse SaveSwayamsevakTransferForApp(SaveSwayamsevakTransferForAppRequest reqObj);

        #endregion

        #region Nidhi Sankalan Vrutta 
        [WebInvoke(UriTemplate = "GetNidhiSankalanParticipantVisheshVyaktiForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetNidhiSankalanParticipantVisheshVyaktiForAppResponse GetNidhiSankalanParticipantVisheshVyaktiForApp(GetNidhiSankalanParticipantVisheshVyaktiForAppRequest reqObj);
        #endregion

        #region Abhiyaan
        [WebInvoke(UriTemplate = "SaveAbhiyaanVruttaAppData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveAbhiyaanVruttaAppDataResponse SaveAbhiyaanVruttaAppData(SaveAbhiyaanVruttaAppDataRequest reqObj);

        [WebInvoke(UriTemplate = "GetAbhiyaanVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetAbhiyaanVruttaForAppResponse GetAbhiyaanVruttaForApp(GetAbhiyaanVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetAbhiyaanVruttaByGeoUnitForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetAbhiyaanVruttaByGeoUnitForAppResponse GetAbhiyaanVruttaByGeoUnitForApp(GetAbhiyaanVruttaByGeoUnitForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetVisheshVyaktisAppData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetVisheshVyaktisAppDataResponse GetVisheshVyaktisAppData(GetVisheshVyaktisAppDataRequest reqObj);

        [WebInvoke(UriTemplate = "GetVisheshVyaktiDetailsForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetVisheshVyaktiDetailsForAppResponse GetVisheshVyaktiDetailsForApp(GetVisheshVyaktiDetailsForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveVisheshVyaktiAppData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveVisheshVyaktiAppDataResponse SaveVisheshVyaktiAppData(SaveVisheshVyaktiAppDataRequest reqObj);

        [WebInvoke(UriTemplate = "GetAbhiyaanParticipantsForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetAbhiyaanParticipantsForAppResponse GetAbhiyaanParticipantsForApp(GetAbhiyaanParticipantsForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveAbhiyaanParticipantAppData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveAbhiyaanParticipantAppDataResponse SaveAbhiyaanParticipantAppData(SaveAbhiyaanParticipantAppDataRequest reqObj);

        [WebInvoke(UriTemplate = "GetAbhiyaanAttendanceGridForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetAbhiyaanAttendanceGridForAppResponse GetAbhiyaanAttendanceGridForApp(GetAbhiyaanAttendanceGridForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetAbhiyaanAttendanceForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetAbhiyaanAttendanceForAppResponse GetAbhiyaanAttendanceForApp(GetAbhiyaanAttendanceForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveAbhiyaanAttendanceAppData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveAbhiyaanAttendanceAppDataResponse SaveAbhiyaanAttendanceAppData(SaveAbhiyaanAttendanceAppDataRequest reqObj);

        [WebInvoke(UriTemplate = "GetAbhiyaanVruttaSummaryByGeoUnitForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetAbhiyaanVruttaSummaryByGeoUnitForAppResponse GetAbhiyaanVruttaSummaryByGeoUnitForApp(GetAbhiyaanVruttaSummaryByGeoUnitForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetAbhiyaanVruttaGraphByGeoUnitForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetAbhiyaanVruttaGraphByGeoUnitForAppResponse GetAbhiyaanVruttaGraphByGeoUnitForApp(GetAbhiyaanVruttaGraphByGeoUnitForAppRequest reqObj);
        #endregion


        [WebInvoke(UriTemplate = "IsVersionCompatibleForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        IsVersionCompatibleForAppResponse IsVersionCompatibleForApp(IsVersionCompatibleForAppRequest reqObj);

        [WebInvoke(UriTemplate = "ChangePasswordForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        ChangePasswordForAppResponse ChangePasswordForApp(ChangePasswordForAppRequest reqObj);

        [WebInvoke(UriTemplate = "ResetDataForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        ResetDataForAppResponse ResetDataForApp(ResetDataForAppRequest reqObj);

        [WebInvoke(UriTemplate = "RefreshHomeScreenForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        RefreshHomeScreenForAppResponse RefreshHomeScreenForApp(RefreshHomeScreenForAppRequest reqObj);

        [WebInvoke(UriTemplate = "RefreshShaakhaaVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        RefreshShaakhaaVruttaForAppResponse RefreshShaakhaaVruttaForApp(RefreshShaakhaaVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "ResetAppPassword", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        ResetAppPasswordResponse ResetAppPassword(ResetAppPasswordRequest reqObj);

        #region Annual Baithak
        [WebInvoke(UriTemplate = "GetAnnualBaithakShaakhaaVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetAnnualBaithakShaakhaaVruttaForAppResponse GetAnnualBaithakShaakhaaVruttaForApp(GetAnnualBaithakShaakhaaVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveAnnualBaithakShaakhaaVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveAnnualBaithakShaakhaaVruttaForAppResponse SaveAnnualBaithakShaakhaaVruttaForApp(SaveAnnualBaithakShaakhaaVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetAnnualBaithakShaakhaaViheenVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetAnnualBaithakShaakhaaViheenVruttaForAppResponse GetAnnualBaithakShaakhaaViheenVruttaForApp(GetAnnualBaithakShaakhaaViheenVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveAnnualBaithakShaakhaaViheenVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveAnnualBaithakShaakhaaViheenVruttaForAppResponse SaveAnnualBaithakShaakhaaViheenVruttaForApp(SaveAnnualBaithakShaakhaaViheenVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetAnnualBaithakMukhyaMaargVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetAnnualBaithakMukhyaMaargVruttaForAppResponse GetAnnualBaithakMukhyaMaargVruttaForApp(GetAnnualBaithakMukhyaMaargVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveAnnualBaithakMukhyaMaargVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveAnnualBaithakMukhyaMaargVruttaForAppResponse SaveAnnualBaithakMukhyaMaargVruttaForApp(SaveAnnualBaithakMukhyaMaargVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetAnnualBaithakGraamVikasVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetAnnualBaithakGraamVikasVruttaForAppResponse GetAnnualBaithakGraamVikasVruttaForApp(GetAnnualBaithakGraamVikasVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveAnnualBaithakGraamVikasVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveAnnualBaithakGraamVikasVruttaForAppResponse SaveAnnualBaithakGraamVikasVruttaForApp(SaveAnnualBaithakGraamVikasVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetAnnualBaithakNagarVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetAnnualBaithakNagarVruttaForAppResponse GetAnnualBaithakNagarVruttaForApp(GetAnnualBaithakNagarVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveAnnualBaithakNagarVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveAnnualBaithakNagarVruttaForAppResponse SaveAnnualBaithakNagarVruttaForApp(SaveAnnualBaithakNagarVruttaForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetAnnualBaithakEkatritVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetAnnualBaithakEkatritVruttaForAppResponse GetAnnualBaithakEkatritVruttaForApp(GetAnnualBaithakEkatritVruttaForAppRequest reqObj);
        #endregion

        [WebInvoke(UriTemplate = "GetHelpVideosForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetHelpVideosForAppResponse GetHelpVideosForApp(GetHelpVideosForAppRequest reqObj);

        #region 18/12/2023

        [WebInvoke(UriTemplate = "GetAbhiyan", ResponseFormat = WebMessageFormat.Json, Method = "GET")]
        getabhiyaan getabhiyaan();

        [WebInvoke(UriTemplate = "SaveAbhiyanSwayamsevak", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse SaveAbhiyanSwayamsevak(SaveAbhiyanSwayamsevak reqObj);

        [WebInvoke(UriTemplate = "GetAbhiyanSwayamsevak", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getAbhiyanSwayamsevak getAbhiyanSwayamsevak(GetAbhiyanSwayamsevakRequest objRequest);

        [WebInvoke(UriTemplate = "SaveUpdateAbhiyanGruhasampark", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse SaveUpdateAbhiyanGruhasampark(SaveUpdateAbhiyanGruhasamparkRequest reqObj);

        [WebInvoke(UriTemplate = "GetAbhiyanGruhasamparkResponse", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        AbhiyanGruhasamparkResponse GetAbhiyanGruhasamparkResponse(AbhiyanGruhasamparkRequest reqObj);

        [WebInvoke(UriTemplate = "GruhasamparkVisheshVyakti", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GruhasamparkVisheshVyaktiResponse GruhasamparkVisheshVyakti(GruhasamparkVisheshVyaktiRequest reqObj);

        [WebInvoke(UriTemplate = "sendmail", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan sendmail(mail reqObj);

        [WebInvoke(UriTemplate = "checklogoutdate", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        chkdate checklogoutdate(chkdates reqobj);

        [WebInvoke(UriTemplate = "changesavamsevakcanedit", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan changesavamsevakcanedit(canedit reqObj);

        [WebInvoke(UriTemplate = "DeleteJoinRSSForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteJoinRSSForAppResponse DeleteJoinRSSForApp(DeleteJoinRSSForAppRequest reqObj);

        [WebInvoke(UriTemplate = "getvarshikbhaithakvruttaforapp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getbaithakvarshikResponse getvarshikbhaithakvruttaforapp(getbhaithakvarshikvruttaRequest reqObj);

        [WebInvoke(UriTemplate = "deleteabhiyangruhasampark", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan deleteabhiyangruhasampark(deleteAbhiyanRequest reqObj);

        [WebInvoke(UriTemplate = "updatevayktivishesh", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan updatevayktivishesh(GruhasamparkVisheshVyaktiupdateRequest reqObj);

        [WebInvoke(UriTemplate = "tulnatmakEkatritVruttaForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        tulnatmakEkatritVruttaForAppResponse tulnatmakEkatritVruttaForApp(tulnatmakEkatritVruttaForAppRequest reqObj);


        [WebInvoke(UriTemplate = "deleteabhiyanswayamsevak", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan deleteabhiyanswayamsevak(deleteAbhiyanSwayamsevakIDRequest reqObj);

        [WebInvoke(UriTemplate = "sendotpforforgetpass", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        sendotpforforgetpassResponse sendotpforforgetpass(sendotpforforgetpassRequest reqObj);

        [WebInvoke(UriTemplate = "saveSwayamsevakpassword", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveMyProfileAppDataResponse saveSwayamsevakpassword(saveSwayamsevakpasswordRequest reqObj);

        [WebInvoke(UriTemplate = "GetAnnualBaithakShaakhaaVruttaForAppbyid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetAnnualBaithakShaakhaaVruttaForAppResponse GetAnnualBaithakShaakhaaVruttaForAppbyid(GetAnnualBaithakShaakhaaVruttaForAppbyidRequest reqObj);

        [WebInvoke(UriTemplate = "logoutappuser", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        chkdate logoutappuser(chklogout reqobj);

        [WebInvoke(UriTemplate = "getofflinenotificationlist", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        offlinenotificationlistForAppResponse getofflinenotificationlist(SwayamsevakRequest reqobj);

        [WebInvoke(UriTemplate = "changenotificationstatus", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        chkdate changenotificationstatus(chkdates reqobj);

        [WebInvoke(UriTemplate = "GetJoinRSSGridForAppById", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetJoinRSSGridForAppResponsebyid GetJoinRSSGridForAppById(GetJoinRSSDataForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetSankalitBaithakVruttaDeatilsNames", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSankalitBaithakVruttaDeatilsNamesResponse GetSankalitBaithakVruttaDeatilsNames(GetSankalitBaithakVruttaDeatilsNamesRequest reqObj);

        [WebInvoke(UriTemplate = "GetgeounitNamebyid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetgeounitNamebyidResponse GetgeounitNamebyid(GetgeounitNamebyidRequest reqObj);

        [WebInvoke(UriTemplate = "UpdategeounitNamebyid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteSwayamsevakDataForAppResponse UpdategeounitNamebyid(UpdategeounitNamebyidRequest reqObj);

        [WebInvoke(UriTemplate = "getvastiSarvekshan", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getVastisarvekshanResponse getvastiSarvekshan(getVastisarvekshanRequest reqObj);

        [WebInvoke(UriTemplate = "vastiSarvekshanstep1", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan vastiSarvekshanstep1(VastisarvekshanRequeststep1 reqObj);

        [WebInvoke(UriTemplate = "Vastisarvekshanmasterdata", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        VastisarvekshanmasterdataResponse Vastisarvekshanmasterdata(DeleteSwayamsevakDataForAppRequest reqObj);

        [WebInvoke(UriTemplate = "vastiSarvekshanstep2", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan vastiSarvekshanstep2(VastisarvekshanRequeststep2 reqObj);

        [WebInvoke(UriTemplate = "vastiSarvekshanstep3", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan vastiSarvekshanstep3(VastisarvekshanRequeststep3 reqObj);

        [WebInvoke(UriTemplate = "SendCustomNotification", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan SendCustomNotification(SendCustomNotificationRequest reqObj);

        [WebInvoke(UriTemplate = "VastisarvekshanReport", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        VastisarvekshanReportResponse VastisarvekshanReport(RefreshHomeScreenForAppRequest reqObj);

        [WebInvoke(UriTemplate = "NagarVastisarvekshanReport", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        NagarVastisarvekshanReportResponse NagarVastisarvekshanReport(GetSankalitBaithakVruttaDeatilsNamesRequest reqObj);

        [WebInvoke(UriTemplate = "NagarVastisarvekshanReportformandal", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        NagarVastisarvekshanReportformandalResponse NagarVastisarvekshanReportformandal(GetSankalitBaithakVruttaDeatilsNamesRequest reqObj);

        [WebInvoke(UriTemplate = "mandalVastisarvekshanReport", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        mandalVastisarvekshanReportResponse mandalVastisarvekshanReport(mandalVastisarvekshanReportRequest reqObj);

        [WebInvoke(UriTemplate = "getupnagarmandaldataagainstnagar", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        upnagarmandalresponse getupnagarmandaldataagainstnagar(getvijayadashamiutsavbyidRequest reqObj);

        [WebInvoke(UriTemplate = "updatevastimasndalparent", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteSwayamsevakDataForAppResponse updatevastimasndalparent(updatevastimasndalparentRequest reqObj);

        [WebInvoke(UriTemplate = "GetDataWhileAddUpdateUPLevel", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        etDataWhileAddUpdateUPLevelresponse GetDataWhileAddUpdateUPLevel(getvijayadashamiutsavbyidRequest reqObj);

        [WebInvoke(UriTemplate = "savesajjanskhatianyapravbhavilok", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        savesajjananya savesajjanskhatianyapravbhavilok(pravbhavilokreq reqObj);

        [WebInvoke(UriTemplate = "Getsajjanskhatianyapravbhavilok", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        Getsajjanskhatianyapravbhavilokresponse Getsajjanskhatianyapravbhavilok(mandalVastisarvekshanReportRequest reqObj);

        [WebInvoke(UriTemplate = "saveupdatevijayadashamiutsav", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan saveupdatevijayadashamiutsav(VijayadashamiUtsav reqObj);

        [WebInvoke(UriTemplate = "getvijayadashamiutsavbyid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        VijayadashamiUtsavResponse getvijayadashamiutsavbyid(getvijayadashamiutsavbyidRequest reqObj);

        [WebInvoke(UriTemplate = "vijayadashamiutsavreport", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        VijayadashamiUtsavReportResponse vijayadashamiutsavreport(mandalVastisarvekshanReportRequest reqObj);

        [WebInvoke(UriTemplate = "savevijayadashamiutsavfiles", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan savevijayadashamiutsavfiles(vijayadashamiutsavfilesRequest reqObj);


        [WebInvoke(UriTemplate = "Deletevijayadashamiutsavfiles", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteSwayamsevakDataForAppResponse Deletevijayadashamiutsavfiles(DeletevijayadashamiutsavfilesRequest reqObj);


        [WebInvoke(UriTemplate = "upkhandupnagarreport", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        upkhandupnagarreportResponse upkhandupnagarreport(upkhandupnagarreportRequest reqObj);

        [WebInvoke(UriTemplate = "GetSwayamsevaksForGruh", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetSwayamsevaksGruhResponse GetSwayamsevaksForGruh(GetSwayamsevaksForGruhMRequest reqObj);

        [WebInvoke(UriTemplate = "SaveAbhiyanSwayamsevakForGruh", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse SaveAbhiyanSwayamsevakForGruh(SaveAbhiyanSwayamsevakforGruh reqObj);


        [WebInvoke(UriTemplate = "GetDataforGruhAbhiyaan", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetDataforGruhAbhiyaanResponse GetDataforGruhAbhiyaan(GetDataforGruhAbhiyaanRequest reqObj);

        [WebInvoke(UriTemplate = "SaveDataforGruhAbhiyaan", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        addgruhvruttaResponse SaveDataforGruhAbhiyaan(SaveDataforGruhAbhiyaanRequest reqObj);

        [WebInvoke(UriTemplate = "vijayadashamiReport", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        vijayadashamiReportResponse vijayadashamiReport(GetSankalpForAppRequest reqObj);

        [WebInvoke(UriTemplate = "upkhandupnagarreportforexcel", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetGeoHierarchyDataResponse upkhandupnagarreportforexcel(upkhandupnagarreportRequest reqObj);

        [WebInvoke(UriTemplate = "GetDataWhileAddUpdateUPLevelForGruh", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        etDataWhileAddUpdateUPLevelresponse GetDataWhileAddUpdateUPLevelForGruh(getvijayadashamiutsavbyidRequest reqObj);

        [WebInvoke(UriTemplate = "checkexistsabhiyaankaryakarta", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        checkexistsabhiyaankaryakartaresponse checkexistsabhiyaankaryakarta(GetSwayamsevaksForGruhRequest reqObj);

        [WebInvoke(UriTemplate = "saveabhiyaanKaryakarta", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse saveabhiyaanKaryakarta(saveabhiyaanKaryakartaRequest reqObj);

        [WebInvoke(UriTemplate = "addtotoli", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        addtotoliResponse addtotoli(addtotoliRequest reqObj);

        [WebInvoke(UriTemplate = "getgeounitdataforabhiyaangruh", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getgeounitdataforabhiyaanResponse getgeounitdataforabhiyaangruh(DeleteSwayamsevakDataForAppRequest reqObj);

        [WebInvoke(UriTemplate = "searchSwayamsevakforpramukh", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        forpramukhResponse searchSwayamsevakforpramukh(GetSwayamsevaksForGruhRequest reqObj);



        [WebInvoke(UriTemplate = "addpramukhtogruh", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse addpramukhtogruh(addpramukhtogruhRequest reqObj);

        [WebInvoke(UriTemplate = "updatedataforgruhabhiyaanaspramukh", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse updatedataforgruhabhiyaanaspramukh(addpramukhtogruhvruttaRequest reqObj);

        [WebInvoke(UriTemplate = "gruhsamparkareport", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        gruhsamparkareportResponse gruhsamparkareport(gruhsamparkareportRequest reqObj);


        [WebInvoke(UriTemplate = "GetAllAbhiyaanVruttaData", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetDataforGruhAbhiyaanResponse GetAllAbhiyaanVruttaData(gruhsamparkareportRequest reqObj);

        [WebInvoke(UriTemplate = "addvisheshgruh", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        addvisheshgruhResponse addvisheshgruh(addaddvisheshgruhRequest reqObj);

        [WebInvoke(UriTemplate = "removeswayamsevaktoliingruhabhiyaan", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse removeswayamsevaktoliingruhabhiyaan(removeswayamsevaktoliingruhabhiyaanRequest reqObj);


        [WebInvoke(UriTemplate = "getdataforhindusanmelan", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getdataforhindusanmelanResponse getdataforhindusanmelan(getvijayadashamiutsavbyidRequest reqObj);

        [WebInvoke(UriTemplate = "deletehindusanmelanfiles", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteSwayamsevakDataForAppResponse deletehindusanmelanfiles(DeletevijayadashamiutsavfilesRequest reqObj);

        [WebInvoke(UriTemplate = "savehindusanmelanfiles", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan savehindusanmelanfiles(vijayadashamiutsavfilesRequest reqObj);

        [WebInvoke(UriTemplate = "savehindusanmelan", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse savehindusanmelan(savehindusanmelanRequest reqObj);

        [WebInvoke(UriTemplate = "searchvisheshfromannya", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        searchvisheshfromannyaResponse searchvisheshfromannya(searchvisheshfromannyaRequest reqObj);

        [WebInvoke(UriTemplate = "savevisheshfromannya", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse savevisheshfromannya(savevisheshfromannyaRequest reqObj);

        [WebInvoke(UriTemplate = "hindusanmelanreport", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        hindusanmelanreportResponse hindusanmelanreport(getvijayadashamiutsavbyidRequest reqObj);

        [WebInvoke(UriTemplate = "VastisarVekshanDataDump", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        VastisarVekshanResponse VastisarVekshanDataDump(vastisarvekshandatadumpRequest reqObj);

        [WebInvoke(UriTemplate = "getreleasenote", ResponseFormat = WebMessageFormat.Json, Method = "GET")]
        respgetreleasenote getreleasenote();


        [WebInvoke(UriTemplate = "getallsadbhavkendra", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getallsadbhavbaithakResponse getallsadbhavkendra(getallsadbhavbaithakRequest reqObj);

        [WebInvoke(UriTemplate = "chkkendraexists", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        chkbhaitakexistsResponse chkkendraexists(chkbhaitakexistsRequest reqObj);

        [WebInvoke(UriTemplate = "createupdatesadbhavkendra", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse createupdatesadbhavkendra(createupdatesadbhavbaithakRequest reqObj);

        [WebInvoke(UriTemplate = "getsadbhavkendrabyid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getsadbhavbaithakbyidResponse getsadbhavkendrabyid(removeswayamsevaktoliingruhabhiyaanRequest reqObj);

        [WebInvoke(UriTemplate = "createbaithak", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse createbaithak(createbaithakRequest reqObj);

        [WebInvoke(UriTemplate = "getsadbhavbaithakvrutta", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getsadbhavbaithakvruttaResponse getsadbhavbaithakvrutta(removeswayamsevaktoliingruhabhiyaanRequest reqObj);

        [WebInvoke(UriTemplate = "savesadbhavbaithakvrutta", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        savesadbhavbaithakvruttaResponse savesadbhavbaithakvrutta(sadbhavbaithakvruttaRequest reqObj);

        [WebInvoke(UriTemplate = "deletesadbhavbaithak", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse deletesadbhavbaithak(deletesadbhavbaithakRequest reqObj);


        [WebInvoke(UriTemplate = "sadbhavbaithakreport", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        sadbhavbaithakreportResponse sadbhavbaithakreport(getallsadbhavbaithakRequest mdl);

        [WebInvoke(UriTemplate = "getallsadbhavkendrabaithak", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        savesadbhavbaithakvruttaResponse getallsadbhavkendrabaithak(getallsadbhavbaithakRequest reqObj);

        #endregion


        #region
        [WebInvoke(UriTemplate = "getallpramukhjan", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getallsadbhavbaithakResponse getallpramukhjan(getallsadbhavbaithakRequest reqObj);

        [WebInvoke(UriTemplate = "chkpramukhjanexists", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        chkbhaitakexistsResponse chkpramukhjanexists(chkbhaitakexistsRequest reqObj);

        [WebInvoke(UriTemplate = "createupdatepramukhjankendra", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse createupdatepramukhjankendra(createupdatesadbhavbaithakRequest reqObj);

        [WebInvoke(UriTemplate = "getpramukhjankendrabyid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getsadbhavbaithakbyidResponse getpramukhjankendrabyid(removeswayamsevaktoliingruhabhiyaanRequest reqObj);

        [WebInvoke(UriTemplate = "createpramukhjanbaithak", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse createpramukhjanbaithak(createbaithakRequest reqObj);

        [WebInvoke(UriTemplate = "getpramukhjanvrutta", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getsadbhavbaithakvruttaResponse getpramukhjanvrutta(removeswayamsevaktoliingruhabhiyaanRequest reqObj);

        [WebInvoke(UriTemplate = "savepramukhjanvrutta", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        savesadbhavbaithakvruttaResponse savepramukhjanvrutta(sadbhavbaithakvruttaRequest reqObj);

        [WebInvoke(UriTemplate = "deletepramukhjan", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse deletepramukhjan(deletesadbhavbaithakRequest reqObj);


        [WebInvoke(UriTemplate = "pramukhjanreport", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        sadbhavbaithakreportResponse pramukhjanreport(getallsadbhavbaithakRequest mdl);

        [WebInvoke(UriTemplate = "getallpramukhjankendra", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        savesadbhavbaithakvruttaResponse getallpramukhjankendra(getallsadbhavbaithakRequest reqObj);
        #endregion

        [WebInvoke(UriTemplate = "getyuvasangammaster", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getyuvasangammasterResponse getyuvasangammaster(getallsadbhavbaithakRequest reqObj);

        [WebInvoke(UriTemplate = "createyuvasangammaster", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse createyuvasangammaster(createyuvasangammasterreq reqObj);

        [WebInvoke(UriTemplate = "updateyuvasangammasterdate", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse updateyuvasangammasterdate(createbaithakRequest reqObj);

        [WebInvoke(UriTemplate = "deleteyuvasangammaster", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse deleteyuvasangammaster(abc reqObj);

        [WebInvoke(UriTemplate = "getyuvasangamvrutta", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getyuvavruttaResponse getyuvasangamvrutta(chkbhaitakexistsRequest reqObj);

        [WebInvoke(UriTemplate = "saveyuvasangamvrutta", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan saveyuvasangamvrutta(yuvavruttasaveRequeststep reqObj);

        [WebInvoke(UriTemplate = "yuvasangamreport", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getyuvasangamreportResponse yuvasangamreport(getallsadbhavbaithakRequest mdl);




        #region Shaakhaa Vistar

        [WebInvoke(UriTemplate = "saveshakhaavistar", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan saveshakhaavistar(SaveShaakhaaAppDataRequest reqObj);

        [WebInvoke(UriTemplate = "GetvistarShaakhaasForAppGrid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetShaakhaasForAppGridResponse GetvistarShaakhaasForAppGrid(GetShaakhaasForAppGridRequest reqObj);

        [WebInvoke(UriTemplate = "GetVistarShaakhaaVruttaListForApp", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetvistarShaakhaaVruttaListForAppResponse GetVistarShaakhaaVruttaListForApp(GetvistarShaakhaaVruttaListForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SaveVistarShaakhaaVrutta", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan SaveVistarShaakhaaVrutta(SavevistarShaakhaaVruttaForAppRequest reqObj);


        [WebInvoke(UriTemplate = "GetVistarShaakhaaVruttaReport", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getspGetVistarShaakhaaVruttaReportaResponse GetVistarShaakhaaVruttaReport(getreq reqObj);

        [WebInvoke(UriTemplate = "getshakhaforvistarreport", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        vistarshakhageolistmain getshakhaforvistarreport(getreq reqObj);

        [WebInvoke(UriTemplate = "getskhaavistarbyid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        spgetskhaavistarbyidResp getskhaavistarbyid(GetShaakhaaDetailsForAppRequest reqObj);

        [WebInvoke(UriTemplate = "getgeounitdataforvistar", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getgeounitdataforabhiyaanResponse getgeounitdataforvistar(DeleteSwayamsevakDataForAppRequest reqObj);

        #endregion

        [WebInvoke(UriTemplate = "yestardayShaakhaaVrutta", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        yestardayShaakhaaVruttaResponse yestardayShaakhaaVrutta(RefreshHomeScreenForAppRequest reqObj);

        [WebInvoke(UriTemplate = "GetShaakhaaVruttabydate", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetShaakhaaVruttabydateResp GetShaakhaaVruttabydate(GetShaakhaaVruttaListFortAppRequest reqObj);



        #region ShaakhaaVruttaReport

        [WebInvoke(UriTemplate = "shakhaavruttareport_shakhaadaily", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        shakhaadailyResponse shakhaavruttareport_shakhaadaily(shakhaadailyRequest reqObj);

        [WebInvoke(UriTemplate = "shakhaavruttareport_shakhaaweekly", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        shakhaadailyResponse shakhaavruttareport_shakhaaweekly(shakhaadailyRequest reqObj);

        [WebInvoke(UriTemplate = "shakhaavruttareport_shakhaamonthly", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        shakhaamonthlyResponse shakhaavruttareport_shakhaamonthly(shakhaadailyRequest reqObj);

        [WebInvoke(UriTemplate = "shakhaavruttareport_shakhaamultimonthly", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        shakhaamultimonthlyResponse shakhaavruttareport_shakhaamultimonthly(shakhaadailyRequest reqObj);

        [WebInvoke(UriTemplate = "shakhaavruttareport_alldaily", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        alldailyResponse shakhaavruttareport_alldaily(shakhaadailyRequest reqObj);

        [WebInvoke(UriTemplate = "shakhaavruttareport_allweekly", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        allweeklyResponse shakhaavruttareport_allweekly(shakhaadailyRequest reqObj);

        [WebInvoke(UriTemplate = "shakhaavruttareport_allmonthly", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        allmonthlyResponse shakhaavruttareport_allmonthly(shakhaadailyRequest reqObj);

        [WebInvoke(UriTemplate = "shakhaavruttareport_allmultimonthly", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        allmultimonthlyResponse shakhaavruttareport_allmultimonthly(shakhaadailyRequest reqObj);

        [WebInvoke(UriTemplate = "shakhaavruttareport_karyakram", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        karyakramResponse shakhaavruttareport_karyakram(karyakramRequest reqObj);

        [WebInvoke(UriTemplate = "shakhaavruttareport_tulnatmak", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        tulnatmakResponse shakhaavruttareport_tulnatmak(shakhaadailyRequest reqObj);

        [WebInvoke(UriTemplate = "shakhaavruttareport_myshakhaa", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        MylvlResponse shakhaavruttareport_myshakhaa(mylvlRequest reqObj);
        #endregion

        #region Notification and SMS and delete shaakha
        [WebInvoke(UriTemplate = "sendnotificationforvrutta", ResponseFormat = WebMessageFormat.Json, Method = "GET")]
        DeleteSwayamsevakDataForAppResponse sendnotificationforvruttaShakhaa();

        [WebInvoke(UriTemplate = "sendnotificationforvruttaNagar", ResponseFormat = WebMessageFormat.Json, Method = "GET")]
        DeleteSwayamsevakDataForAppResponse sendnotificationforvruttaNagar();

        [WebInvoke(UriTemplate = "chksmscount", ResponseFormat = WebMessageFormat.Json, Method = "GET")]
        DeleteSwayamsevakDataForAppResponse chksmscount();

        [WebInvoke(UriTemplate = "deleteshaakha", ResponseFormat = WebMessageFormat.Json, Method = "GET")]
        DeleteSwayamsevakDataForAppResponse deleteshaakha();

        [WebInvoke(UriTemplate = "sendnotificationforevent", ResponseFormat = WebMessageFormat.Json, Method = "GET")]
        DeleteSwayamsevakDataForAppResponse sendnotificationforevent();
        #endregion

        [WebInvoke(UriTemplate = "RefreshHomeScreenForAppNames", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        RefreshHomeScreenForAppNamesResponse RefreshHomeScreenForAppNames(RefreshHomeScreenNamesForAppRequest reqObj);

        [WebInvoke(UriTemplate = "yestardayShaakhaaVruttanames", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        yestardayShaakhaaVruttanamesResponse yestardayShaakhaaVruttanames(RefreshHomeScreenNamesForAppRequest reqObj);

        [WebInvoke(UriTemplate = "SearchSwayamsevak", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SearchSwayamsevakResponse SearchSwayamsevak(SearchSwayamsevak reqObj);

        [WebInvoke(UriTemplate = "ExcelUploadsajjananya", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        ImportShaakhaaVruttaExcelResponse ExcelUploadsajjananya(ImportShaakhaaVruttaExcelRequest reqObj);



        [WebInvoke(UriTemplate = "ChangeEventStatusForSwayamsevak", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveSwayamsevakAppPagesResponse ChangeEventStatusForSwayamsevak(ChangeEventStatusForSwayamsevakRequest reqObj);

        [WebInvoke(UriTemplate = "GetEventStatusForAllSwayamsevak", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        GetEventStatusForAllSwayamsevakResponse GetEventStatusForAllSwayamsevak(GetEventStatusForAllSwayamsevakRequest reqObj);

        [WebInvoke(UriTemplate = "DublicateEvent", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteSwayamsevakDataForAppResponse DublicateEvent(DublicateEventRequest reqObj);

        #region shaakha pustika

        [WebInvoke(UriTemplate = "createupdateshaakhapustika", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteSwayamsevakDataForAppResponse createupdateshaakhapustika(createupdateshaakhapustikaRequest reqObj);

        [WebInvoke(UriTemplate = "getshaakhapustikalist", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getshaakhapustikaResponse getshaakhapustikalist(getshaakhapustikalistRequest reqObj);

        [WebInvoke(UriTemplate = "getshaakhapustikabyid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getshaakhapustikabyidlistResponse getshaakhapustikabyid(abc reqObj);

        #endregion


        #region Offlinedata

        [WebInvoke(UriTemplate = "offlineuserdatasync", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        offlineshaakhapustikaResponse offlineuserdatasync(offlineshaakhapustikaRequest reqObj);

        [WebInvoke(UriTemplate = "getofflineshaakhapustikathismonth", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getofflineshaakhapustikathismonthResponse getofflineshaakhapustikathismonth(offlineshaakhapustikaRequest reqObj);

        [WebInvoke(UriTemplate = "syncshaaandvistarvruttadata", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        syncshaaandvistarvruttadataResponse syncshaaandvistarvruttadata(syncshaaandvistarvruttadataRequest reqObj);

        #endregion

        #region downloadexcel
        [WebInvoke(UriTemplate = "sevavastiexceldownload", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        edownloadResponse sevavastiexceldownload(edownloadRequest reqObj);
        #endregion


        #region sajjanshaktiAnyaprabhavilokam

        [WebInvoke(UriTemplate = "getsajjanshaktiAnyaprabhavilokam", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getsajjanshaktiAnyaprabhavilokamResponse getsajjanshaktiAnyaprabhavilokam(edownloadRequest reqObj);

        [WebInvoke(UriTemplate = "deletesajjanshaktiAnyaprabhavilokam", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        SaveMyProfileAppDataResponse deletesajjanshaktiAnyaprabhavilokam(deletesajjanshaktiAnyaprabhavilokamRequest reqObj);

        [WebInvoke(UriTemplate = "updatesajjanshaktibyid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan updatesajjanshaktibyid(updatesajjan reqObj);

        [WebInvoke(UriTemplate = "updateAnyaprabhavilokambyid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        saveabhiyaan updateAnyaprabhavilokambyid(updateAnyaprabhavilokam reqObj);

        #endregion

        [WebInvoke(UriTemplate = "checkuserstatus", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        checkuserstatusresp checkuserstatus(checkuserstatusRequest reqObj);

        [WebInvoke(UriTemplate = "changeGeoForSajjanAnya", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        DeleteJoinRSSForAppResponse changeGeoForSajjanAnya(changeGeoForSajjanAnyaRequest reqObj);

        [WebInvoke(UriTemplate = "checkmobilenoexits", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        checkmobilenoexitsResponse checkmobilenoexits(checkmobilenoexitsRequest reqObj);

        [WebInvoke(UriTemplate = "swayamsevaknivissthancount", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        swayamsevaknivissthancountResponse swayamsevaknivissthancount(RefreshHomeScreenForAppRequest reqObj);

        [WebInvoke(UriTemplate = "swayamsevaknivissthannames", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        RefreshHomeScreenForAppNamesResponse swayamsevaknivissthannames(RefreshHomeScreenNamesForAppRequest reqObj);

        [WebInvoke(UriTemplate = "getsajjanshaktiAnyaprabhavilokambyid", ResponseFormat = WebMessageFormat.Json, Method = "POST")]
        getsajjanshaktiAnyaprabhavilokamResponsebyid getsajjanshaktiAnyaprabhavilokambyid(efdownloadRequest reqObj);
    }
}


