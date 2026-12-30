using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NiyojakProdWeb
{
    public class RequestObjects
    {
    }

    public class ValidateAppUserRequest
    {
        #region Properties
        public String MobileNumber { get; set; }
        public String Password { get; set; }
        public String LastSyncTimeStamp { get; set; }
        public String token { get; set; }
        public Int32 otplogin { get; set; }
        #endregion
    }

    public class GetSwayamsevaksForAppGridNewRequest
    {
        public Int32 AppUserID { get; set; }
        public String SearchCriteria { get; set; }
        public Int32? GeoUnitID { get; set; }
    }


    public class GetSwayamsevaksForAppGridRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? GatividhiForID { get; set; }
        public String SearchCriteria { get; set; } = null;
        public Int32? BloodGroupID { get; set; }
        public Int32? MotherTongueID { get; set; }
        public Int32? ShaakhaaExperienceYearID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Boolean? IsPratidnyit { get; set; }
        public Int32? PratidnyaYear { get; set; }
        public Boolean? IsGanaveshComplete { get; set; }
        public Boolean? NoCap { get; set; }
        public Boolean? NoShirt { get; set; }
        public Boolean? NoPant { get; set; }
        public Boolean? NoBelt { get; set; }
        public Boolean? NoShoes { get; set; }
        public Boolean? NoSocks { get; set; }
        public Boolean? NoDanda { get; set; }
        public String VehicleType { get; set; } = null;
        public Boolean? HasDriver { get; set; }
        public String SanghaShikshanCode { get; set; } = null;
        public Int32? SanghaShikshanYearFrom { get; set; }
        public Int32? SanghaShikshanYearTo { get; set; }
        public Boolean? HasBeenOTCShikshak { get; set; }
        public String MukhyaShaaririkVishayCodes { get; set; } = null;
        public String AnyaShaaririkVishayCodes { get; set; } = null;
        public String PrathamVaadyaCodes { get; set; } = null;
        public String DwitiyaVaadyaCodes { get; set; } = null;
        public String TrutiyaVaadyaCodes { get; set; } = null;
        public String AnyaVaadyaCodes { get; set; } = null;
        public Boolean? IsUnderstandLipiPrathamVaadya { get; set; }
        public Boolean? IsUnderstandLipiDwitiyaVaadya { get; set; }
        public Boolean? IsUnderstandLipiTrutiyaVaadya { get; set; }
        public Boolean? IsUnderstandLipiAnyaVaadya { get; set; }
        public Int32? RachanaaCountPrathamVaadya { get; set; }
        public Int32? RachanaaCountDwitiyaVaadya { get; set; }
        public Int32? RachanaaCountTrutiyaVaadya { get; set; }
        public Int32? RachanaaCountAnyaVaadya { get; set; }
        public Int32? OccupationCategoryID { get; set; }
        public Int32? EducationUniversityID { get; set; }
        public String EducationUniversityName { get; set; } = null;
        public Int32? EducationInstitutionID { get; set; }
        public String EducationInstitutionName { get; set; } = null;
        public Int32? EducationProgramID { get; set; }
        public String EducationProgramName { get; set; } = null;
        public Int32? EducationCourseID { get; set; }
        public String EducationCourseName { get; set; } = null;
        public Int32? EducationStandardID { get; set; }
        public String EducationStandardName { get; set; } = null;
        public String GovernmentDepartment { get; set; } = null;
        public String Designation { get; set; } = null;
        public String OfficeLocation { get; set; } = null;
        public String WeeklyOffDayIDs { get; set; } = null;
        public String OrganizationName { get; set; } = null;
        public String IndustryVertical { get; set; } = null;
        public String OrganizationAtRetirement { get; set; } = null;
        public String DesignationAtRetirement { get; set; } = null;
        public String DepartmentAtRetirement { get; set; } = null;
        public Int32? DaayitvaForID { get; set; }
        public Int32? DaayitvaID { get; set; }
        public Int32? DaayitvaLevelID { get; set; }
        public Int32? DaayitvaGeoUnitID { get; set; }
        public Boolean? IsNoDaayitva { get; set; }
        public Boolean? IsPravaasi { get; set; }
        public Int32? SanghaPreritSansthaaID { get; set; }

        public String SocialOrganizationName { get; set; } = null;
        public String SortOrder { get; set; } = null;
        /// <summary>
        /// /added
        /// </summary>
        /// 
        public bool? HasBeenVistaarak { get; set; }
        public bool? HasBeenPrachaarak { get; set; }

        public bool? HasShaakhaaSanchaalanExperience { get; set; }
        public bool? HasBaalShaakhaaExperience { get; set; }
        public bool? HasTarunVidyaarthiShaakhaaExperience { get; set; }
        public bool? HasTarunVyavasaayeeShaakhaaExperience { get; set; }
        public bool? HasProudhaVyavasaayeeShaakhaaExperience { get; set; }

        public bool? HasFacebook { get; set; }
        public bool? HasInstagram { get; set; }
        public bool? HasTwitter { get; set; }
        public string FacebookUsage { get; set; } = null;
        public string InstagramUsage { get; set; } = null;
        public string TwitterUsage { get; set; } = null;
        public string AreaOfInterestIDs { get; set; } = null;
        public string AreaOfExpertiseIDs { get; set; } = null;


        public bool? shishu { get; set; }
        public bool? baal { get; set; }
        public bool? vidhyarthi { get; set; }
        public bool? vyavsai { get; set; }
        public bool? proudhvyavsai { get; set; }
        public bool? notavaiable { get; set; }
        public Int32? AayamForID { get; set; }

    }

    public class DeleteSwayamsevakDataForAppRequest
    {
        public Int32 SwayamsevakID { get; set; }
        public Int32? isswayamsevak { get; set; }
    }

    public class SwayamsevakExportForAppRequest
    {
        public Int32 AppUserID { get; set; }
        public String SearchCriteria { get; set; }
        public Int32? BloodGroupID { get; set; }
        public Int32? MotherTongueID { get; set; }
        public Int32? ShaakhaaExperienceYearID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Boolean? IsPratidnyit { get; set; }
        public Int32? PratidnyaYear { get; set; }
        public Boolean? IsGanaveshComplete { get; set; }
        public Boolean? NoCap { get; set; }
        public Boolean? NoShirt { get; set; }
        public Boolean? NoPant { get; set; }
        public Boolean? NoBelt { get; set; }
        public Boolean? NoShoes { get; set; }
        public Boolean? NoSocks { get; set; }
        public Boolean? NoDanda { get; set; }
        public String VehicleType { get; set; }
        public Boolean? HasDriver { get; set; }
        public String SanghaShikshanCode { get; set; }
        public Int32? SanghaShikshanYearFrom { get; set; }
        public Int32? SanghaShikshanYearTo { get; set; }
        public Boolean? HasBeenOTCShikshak { get; set; }
        public String MukhyaShaaririkVishayCodes { get; set; }
        public String AnyaShaaririkVishayCodes { get; set; }
        public String PrathamVaadyaCodes { get; set; }
        public String DwitiyaVaadyaCodes { get; set; }
        public String TrutiyaVaadyaCodes { get; set; }
        public String AnyaVaadyaCodes { get; set; }
        public Boolean? IsUnderstandLipiPrathamVaadya { get; set; }
        public Boolean? IsUnderstandLipiDwitiyaVaadya { get; set; }
        public Boolean? IsUnderstandLipiTrutiyaVaadya { get; set; }
        public Boolean? IsUnderstandLipiAnyaVaadya { get; set; }
        public Int32? RachanaaCountPrathamVaadya { get; set; }
        public Int32? RachanaaCountDwitiyaVaadya { get; set; }
        public Int32? RachanaaCountTrutiyaVaadya { get; set; }
        public Int32? RachanaaCountAnyaVaadya { get; set; }
        public Int32? OccupationCategoryID { get; set; }

        public Int32? EducationUniversityID { get; set; }
        public String EducationUniversityName { get; set; }
        public Int32? EducationInstitutionID { get; set; }
        public String EducationInstitutionName { get; set; }
        public Int32? EducationProgramID { get; set; }
        public String EducationProgramName { get; set; }
        public Int32? EducationCourseID { get; set; }
        public String EducationCourseName { get; set; }
        public Int32? EducationStandardID { get; set; }
        public String EducationStandardName { get; set; }

        public String GovernmentDepartment { get; set; }
        public String Designation { get; set; }
        public String OfficeLocation { get; set; }
        public String WeeklyOffDayIDs { get; set; }
        public String OrganizationName { get; set; }
        public String IndustryVertical { get; set; }
        public String OrganizationAtRetirement { get; set; }
        public String DesignationAtRetirement { get; set; }
        public String DepartmentAtRetirement { get; set; }
        public Int32? DaayitvaForID { get; set; }
        public Int32? DaayitvaID { get; set; }
        public Int32? GatividhiForID { get; set; }
        public Int32? DaayitvaLevelID { get; set; }
        public Int32? DaayitvaGeoUnitID { get; set; }
        public Boolean? IsNoDaayitva { get; set; }
        public Boolean? IsPravaasi { get; set; }
        public Int32? SanghaPreritSansthaaID { get; set; }
        public String SocialOrganizationName { get; set; }
        public String SortOrder { get; set; }
        public Int32? pageno { get; set; }

        public bool? HasBeenVistaarak { get; set; }
        public bool? HasBeenPrachaarak { get; set; }

        public bool? HasShaakhaaSanchaalanExperience { get; set; }
        public bool? HasBaalShaakhaaExperience { get; set; }
        public bool? HasTarunVidyaarthiShaakhaaExperience { get; set; }
        public bool? HasTarunVyavasaayeeShaakhaaExperience { get; set; }
        public bool? HasProudhaVyavasaayeeShaakhaaExperience { get; set; }

        public bool? HasFacebook { get; set; }
        public bool? HasInstagram { get; set; }
        public bool? HasTwitter { get; set; }
        public string FacebookUsage { get; set; } = null;
        public string InstagramUsage { get; set; } = null;
        public string TwitterUsage { get; set; } = null;
        public string AreaOfInterestIDs { get; set; } = null;
        public string AreaOfExpertiseIDs { get; set; } = null;


        public bool? shishu { get; set; }
        public bool? baal { get; set; }
        public bool? vidhyarthi { get; set; }
        public bool? vyavsai { get; set; }
        public bool? proudhvyavsai { get; set; }
        public bool? notavaiable { get; set; }
    }

    public class GetSwayamsevakDetailsForAppRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32 SwayamsevakID { get; set; }
    }

    public class GetSwayamsevakOtherInfoRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32 SwayamsevakID { get; set; }
    }

    public class GetSwayamsevakDaayitvaRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32 SwayamsevakID { get; set; }
    }

    public class SwayamsevakRequest
    {
        public Int32 SwayamsevakID { get; set; }
    }

    public class GetSwayamsevakDaayitvaPageDataRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32 SwayamsevakID { get; set; }
    }

    public class GetSwayamsevakDaayitvaDetailForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public Int32? DaayitvaForID { get; set; }
        public String DaayitvaForCode { get; set; }
        public Int32? SwayamsevakDaayitvaID { get; set; }
        public Int32? SwayamsevakOtherDaayitvaID { get; set; }
    }

    #region Sankalp
    public class GetSankalpAndKaaryaSthitiForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? SankalpYear { get; set; }
        public Int32? KaaryaSthitiMonth { get; set; }
    }

    public class GetSankalpForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? SankalpYear { get; set; }
    }

    public class GetKaaryaSthitiForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? KaaryaSthitiYear { get; set; }
        public Int32? KaaryaSthitiMonth { get; set; }
    }

    public class SaveSankalpForAppRequest
    {
        public SankalpMasterBALwcf SankalpInfo { get; set; }
        public Int32 ModifiedBy { get; set; }
    }
    #endregion

    #region Static / Master data
    public class GetSanghaPreritSansthaaRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? SanghaPreritSansthaaID { get; set; }
        public String SanghaPreritSansthaaName { get; set; }
    }

    public class GetEducationUniversitysForAppRequest
    {
        public Int32 PraantID { get; set; }
        public Int32? EducationUniversityID { get; set; }
        public String UniversityName { get; set; }
        public Boolean? IsForDistanceLearning { get; set; }
    }

    public class GetEducationInstitutionsForAppRequest
    {
        public Int32 PraantID { get; set; }
        public Int32? EducationUniversityID { get; set; }
        public Int32? EducationInstitutionID { get; set; }
        public String InstitutionName { get; set; }
    }

    public class GetEducationProgramsForAppRequest
    {
        public Int32 PraantID { get; set; }
        public Int32? EducationUniversityID { get; set; }
        public Int32? EducationProgramID { get; set; }
        public String ProgramName { get; set; }
    }

    public class GetEducationCoursesForAppRequest
    {
        public Int32 PraantID { get; set; }
        public Int32? EducationUniversityID { get; set; }
        public Int32? EducationCourseID { get; set; }
        public String CourseName { get; set; }
    }

    public class GetDistrictsForAppRequest
    {
        public Int32 PraantID { get; set; }
        public Int32 AppUserID { get; set; }
        public Int32? StateID { get; set; }
        public Int32? DistrictID { get; set; }
    }

    public class GetGeoUnitMasterForAppRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? PraantID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? LevelID { get; set; }
        public Int32? ParentMahaanagarID { get; set; }
        public Int32? ParentVibhaagID { get; set; }
        public Int32? ParentBhaagID { get; set; }
        public Int32? ParentShaharID { get; set; }
        public Int32? ParentNagarID { get; set; }
        public Int32? ParentMandalID { get; set; }
        public Int32? ParentGraamID { get; set; }
        public Int32? ParentVastiID { get; set; }
    }
    #endregion

    #region Save Swayamsevak pages in App
    public class SaveSwayamsevakBasicInfoRequest
    {
        public SwayamsevakBasicInfoBALwcf BasicInfo { get; set; }
        public Int32 ModifiedBy { get; set; }
    }

    public class SaveSwayamsevakOtherInfoRequest
    {
        public SwayamsevakOtherInfoBALwcf OtherInfo { get; set; }
        public Int32 ModifiedBy { get; set; }
    }

    public class SaveSwayamsevakSanghaShikshanShaaririkVishayRequest
    {
        public SwayamsevakSanghaShikshanBALwcf SanghaShikshan { get; set; }
        public List<SwayamsevakShaaririkVishayBALwcf> ListShaaririkVishay { get; set; }
        public Int32 ModifiedBy { get; set; }
    }
    public class SaveSwayamsevakSanghaShikshanRequest
    {
        public SwayamsevakSanghaShikshanBALwcf SanghaShikshan { get; set; }
        public Int32 ModifiedBy { get; set; }
    }

    public class SaveSwayamsevakOccupationRequest
    {
        public SwayamsevakOccupationBALwcf Occupation { get; set; }
        public Int32 ModifiedBy { get; set; }
    }

    public class SaveSwayamsevakDaayitvaPageDataRequest
    {
        public SwayamsevakDaayitvaPageData PageData { get; set; }
        public Int32 ModifiedBy { get; set; }
    }

    public class SaveSwayamsevakDaayitvaRequest
    {
        public Int32 SwayamsevakID { get; set; }
        public Int32? DaayitvaForID { get; set; }
        public Int32? LevelID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? DaayitvaID { get; set; }
        public Int32? StartYear { get; set; }
        public Int32? EndYear { get; set; }
        public Int32? GatividhiID { get; set; }
        public Int32? AayaamID { get; set; }
        public Int32? SanghaPreritSansthaaID { get; set; }
        public String SocialOrganizationName { get; set; }
        public String OtherDesignation { get; set; }
        public String OtherRemark { get; set; }
        public Boolean? IsCurrent { get; set; }
        public String AreaOfOperationIDs { get; set; }
        public Int32? MainAreaOfOperationID { get; set; }
        public Int32 ModifiedBy { get; set; }
        public Int32? Daayitvashreeni { get; set; }
        public Int32? DaayitvaVayogat { get; set; }
        public String anyamahiti { get; set; }

    }

    public class DeleteSwayamsevakDaayitvaRequest
    {
        public Int32? SwayamsevakDaayitvaID { get; set; }
        public Int32? SwayamsevakOtherDaayitvaID { get; set; }
    }

    public class SaveSwayamsevakGhoshRequest
    {
        public List<SwayamsevakGhoshVishayBALwcf> ListGhoshVishay { get; set; }
        public Int32 ModifiedBy { get; set; }

    }

    public class SaveSwayamsevakShaaririkGhoshRequest
    {
        public SwayamsevakShaaririkGhoshBALwcf ShaaririkGhosh { get; set; }
        public Int32 ModifiedBy { get; set; }
    }
    #endregion

    public class SaveMyProfileAppDataRequest
    {
        public Int32 SwayamsevakID { get; set; }
        public String FieldName { get; set; }
        public String FieldValue { get; set; }
    }

    #region Join RSS
    public class GetJoinRSSGridByStatusRequest
    {
        public Int32 AppUserID { get; set; }
    }

    public class GetJoinRSSGridForAppRequest
    {
        public Int32 AppUserID { get; set; }
        public String SearchCriteria { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? StatusID { get; set; }
        public Int32? isgender { get; set; }
        public Int32? fromage { get; set; }
        public Int32? toage { get; set; }
        public String JoiningDateFrom { get; set; }  // dd-MM-yyyy format
        public String JoiningDateTo { get; set; }    // dd-MM-yyyy format
        public String type { get; set; }    // dd-MM-yyyy format
    }

    public class GetJoinRSSDataForAppRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32 JoinRSSID { get; set; }
    }

    public class SaveJoinRSSForAppRequest
    {
        public JoinRSSBALwcf JoinRSSData { get; set; }
        public Int32 ModifiedBy { get; set; }
    }
    public class DeleteJoinRSSForAppRequest
    {
        public Int32 JoinRSSID { get; set; }
    }

    public class getbhaithakvarshikvruttaRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public Int32? locid { get; set; }
        public String type { get; set; }
    }

    public class deleteAbhiyanRequest
    {
        public Int32? abhiyangruhasamparkid { get; set; }
    }

    public class deleteAbhiyanSwayamsevakIDRequest
    {
        public Int32? AbhiyanSwayamsevakID { get; set; }
    }
    #endregion

    #region Sewa Vasti
    public class GetSewaVastiForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? BhaagID { get; set; }
        public Int32? ShaharID { get; set; }
        public Int32? NagarID { get; set; }
        public Int32? MahanagarID { get; set; }
        public Int32? SewaVastiID { get; set; }

        public Int32? VibhaagID { get; set; }
        public Int32? MandalID { get; set; }
        public Int32? GraamID { get; set; }
        public Int32? VastiID { get; set; }
    }

    public class SaveSewaVastiForAppRequest
    {
        public Int32 SewaVastiID { get; set; }
        public Int32 PraantID { get; set; }
        public Int32? BhaagID { get; set; }
        public Int32? ShaharID { get; set; }
        public Int32? NagarID { get; set; }
        public String SewaVastiName { get; set; }
        public String Population { get; set; }
        public String NecessarySewaTypeIDs { get; set; }
        public String Remark { get; set; }
        public String type { get; set; }
        public Int32? ModifiedBy { get; set; }
        public Int32? geounitid { get; set; }
    }

    public class DeleteSewaVastiForAppRequest
    {
        public Int32 SewaVastiID { get; set; }
    }
    #endregion

    #region Shaakhaa
    public class GetShaakhaasForAppGridRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? FrequencyID { get; set; }
        public Int32? VayogatID { get; set; }
        public String ShaakhaaName { get; set; }
    }

    public class GetShaakhaaDetailsForAppRequest
    {
        public Int32 ShaakhaaID { get; set; }
        public Int32 AppUserID { get; set; }
    }

    public class SaveShaakhaaAppDataRequest
    {
        public Int32 PraantID { get; set; }
        public Int32 ParentBhaagID { get; set; }
        public Int32? ParentShaharID { get; set; }
        public Int32? PkId { get; set; }
        public Int32 ParentNagarID { get; set; }
        public Int32? ParentMandalID { get; set; }
        public Int32? ParentGraamID { get; set; }
        public Int32? ParentVastiID { get; set; }
        public Int32 ShaakhaaID { get; set; }
        public String ShaakhaaName { get; set; }
        public String ShaakhaaNameDevNaagari { get; set; }
        public Int32 FrequencyID { get; set; }
        public String DaysOfWeek { get; set; }
        public String DayOfMonth { get; set; }
        public Int32 VayogatID { get; set; }
        public String Location { get; set; }
        public String StartTimeStr { get; set; }
        public String EndTimeStr { get; set; }
        public String SankalpSwayamsevakname { get; set; }
        public String SankalpAadhaarShaakhaaName { get; set; }
        public String Remark { get; set; }
        public Boolean? IsSankalpit { get; set; }
        public String SankalpAadhaar { get; set; }
        public Int32? SankalpAadhaarSwayamsevakID { get; set; }
        public Int32? SankalpAadhaarShaakhaaID { get; set; }
        public Int32? SankalpCompletionMonth { get; set; }
        public Int32? SankalpCompletionYear { get; set; }
        public Boolean? HasToli { get; set; }
        public Boolean? HasPaalak { get; set; }
        public String OtherOptionalVishay { get; set; }
        public Int32? OptionalShaaririkVishayID { get; set; }
        public Int32 ModifiedBy { get; set; }

        public List<VistarAadhar> aadhardata { get; set; }
        public List<ShaakhaaVistarAadhaarModel> shaakhaaVistarAadharList { get; set; }


        //public String aadhar1 { get; set; } = string.Empty;
        //public String aadhar2 { get; set; } = string.Empty;
        //public String aadhar3 { get; set; } = string.Empty;
        //public String aadhar4 { get; set; } = string.Empty;
        //public String aadhar5 { get; set; } = string.Empty;
        //public String adhaarList { get; set; } = string.Empty;


        //public String Sankalp1Aadhaar { get; set; }
        //public Int32? Sankalp1AadhaarSwayamsevakID { get; set; }
        //public Int32? Sankalp1AadhaarShaakhaaID { get; set; }


        //public String Sankalp2Aadhaar { get; set; }
        //public Int32? Sankalp2AadhaarSwayamsevakID { get; set; }
        //public Int32? Sankalp2AadhaarShaakhaaID { get; set; }


        //public String Sankalp3Aadhaar { get; set; }
        //public Int32? Sankalp3AadhaarSwayamsevakID { get; set; }
        //public Int32? Sankalp3AadhaarShaakhaaID { get; set; }

        //public Int32? Sankalp1CompletionMonth { get; set; }
        //public Int32? Sankalp1CompletionYear { get; set; }

        //public Int32? Sankalp2CompletionMonth { get; set; }
        //public Int32? Sankalp2CompletionYear { get; set; }

        //public Int32? Sankalp3CompletionMonth { get; set; }
        //public Int32? Sankalp3CompletionYear { get; set; }
    }

    public class VistarAadhar
    {
        public int SwayamsevakID { get; set; }
        public int IsAnya { get; set; }
    }

    public class SaveShaakhaaCoordinatesForAppRequest
    {
        public Int32? PraantID { get; set; }
        public Int32? ShaakhaaID { get; set; }
        public Double? ShaakhaaLatitude { get; set; }
        public Double? ShaakhaaLongitude { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    public class GetShaakhaaToliSadasyaForAppRequest
    {
        public Int32 ShaakhaaID { get; set; }
        public Int32? AppUserID { get; set; }
    }

    public class GetShaakhaaPatForAppRequest
    {
        public Int32 ShaakhaaID { get; set; }
        public Int32? AppUserID { get; set; }
    }

    public class GetShaakhaaVruttaListForAppRequest
    {
        public Int32? ShaakhaaID { get; set; }
        public Int32? ShaakhaaVruttaID { get; set; }
    }

    public class GetShaakhaaVruttaListFortAppRequest
    {
        public Int32? ShaakhaaID { get; set; }
        public string Vruttadate { get; set; }
        public Int32? AppUserID { get; set; }
    }

    public class SaveShaakhaaVruttaForAppRequest
    {
        public Int32? ShaakhaaVruttaID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? ShaakhaaID { get; set; }
        public String VruttaDateStr { get; set; }  // dd/MM/yyyy
        public Int32? ShishuCount { get; set; }
        public Int32? BaalVidyaarthiCount { get; set; }
        public Int32? TarunVidyaarthiCount { get; set; }
        public Int32? TarunVyavasaayeeCount { get; set; }
        public Int32? ProudhaVyavasaayeeCount { get; set; }
        public Int32? AbhyaagatCount { get; set; }
        public Boolean? IsDoneDeepBreathing { get; set; }
        public Boolean? IsDoneDandaPrahaar { get; set; }
        public Boolean? IsDoneSooryaNamaskaar { get; set; }
        public Boolean? IsDoneSanchalanAbhyaas { get; set; }
        public Boolean? IsDoneSaanghikGeet { get; set; }
        public Boolean? IsDoneAmrutaVachan { get; set; }
        public Boolean? IsDoneSubhaashit { get; set; }
        public Boolean? IsOptionalShaaririk { get; set; }
        public Boolean? IsOptionalOther { get; set; }
        public String Remark { get; set; }
        public Int32? ModifiedBy { get; set; }

        public Int32? NewShishuCount { get; set; }
        public Int32? NewBaalVidyaarthiCount { get; set; }
        public Int32? NewTarunVidyaarthiCount { get; set; }
        public Int32? NewTarunVyavasaayeeCount { get; set; }
        public Int32? NewProudhaVyavasaayeeCount { get; set; }
        public Int32? PravasiKaryakartaCount { get; set; }
        public Int32? AnyaPravasiKaryakartaCount { get; set; }
        public Int32? matruskatiCount { get; set; }
        public Int32? newmatruskatiCount { get; set; }
        public Int32? BoudhikDaysId { get; set; }
        public String AnyaBoudhikDays { get; set; }
        public string SewaDaysId { get; set; }
        public Boolean? IsDoneUrdhvapad { get; set; }
        public Boolean? IsDoneBoodhKatha { get; set; }
        public Boolean? IsDoneBoudhikDays { get; set; }
        public Boolean? IsDoneSewaDays { get; set; }
    }

    public class DeleteShaakhaaVruttaForAppRequest
    {
        public Int32? ShaakhaaVruttaID { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    public class DeleteShaakhaaForAppRequest
    {
        public Int32 ShaakhaaID { get; set; }
        public Int32 ModifiedBy { get; set; }
    }

    public class GetShaakhaaSewaVastiLinksForAppRequest
    {
        public Int32 ShaakhaaID { get; set; }
    }

    public class SaveShaakhaaSewaVastiLinkForAppRequest
    {
        public List<ShaakhaaSewaVastiLinkBALwcf> ShaakhaaSewaVastiLinkList { get; set; }
        public Int32? ModifiedBy { get; set; }
    }
    #endregion

    #region Soochi
    public class GetSoochisForAppGridRequest
    {
        public Int32 AppUserID { get; set; }
        public String SearchCriteria { get; set; }
        public Boolean? IncludeOwned { get; set; }
        public Boolean? IncludeShared { get; set; }
    }

    public class GetSoochiDetailsForAppRequest
    {
        public Int32 SoochiID { get; set; }
        public Int32 AppUserID { get; set; }
    }

    public class GetSoochiMembersForAppRequest
    {
        public Int32 SoochiID { get; set; }
        public Int32 AppUserID { get; set; }
    }

    public class GetSoochiSharingsForAppRequest
    {
        public Int32 SoochiID { get; set; }
    }

    public class SaveSoochiAppDataRequest
    {
        public Int32 SoochiID { get; set; }
        public Int32 PraantID { get; set; }
        public Int32 OwnerSwayamsevakID { get; set; }
        public String SoochiName { get; set; }
        public String Remark { get; set; }
        public Int32 StatusID { get; set; }
        public Int32 ModifiedBy { get; set; }
        public Int32 ispublish { get; set; }
    }

    public class GetSoochiSharingSwayamsevaksForAppRequest
    {
        public Int32 AppUserID { get; set; }
        public String SearchPattern { get; set; }
    }

    public class GetSoochiMemberSwayamsevaksForAppRequest
    {
        public Int32 AppUserID { get; set; }
        public String SearchPattern { get; set; }
    }

    public class SaveSoochiSharingAppDataRequest
    {
        public Int32 SoochiSharingID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? SoochiID { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public Boolean? CanEdit { get; set; }
        public Int32? SourceSoochiID { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    public class SaveSoochiMemberAppDataRequest
    {
        public Int32 SoochiMemberID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? SoochiID { get; set; }
        public string SwayamsevakID { get; set; }
        public Int32? SourceSoochiID { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    public class DeleteSoochiSharingAppDataRequest
    {
        public Int32 SoochiID { get; set; }
        public Int32 SoochiSharingID { get; set; }
        public Int32 ModifiedBy { get; set; }
    }

    public class DeleteSoochiMemberAppDataRequest
    {
        public Int32 SoochiID { get; set; }
        public Int32 SoochiMemberID { get; set; }
        public Int32 ModifiedBy { get; set; }
    }

    public class DeleteSoochiForAppRequest
    {
        public Int32 SoochiID { get; set; }
        public Int32 ModifiedBy { get; set; }
    }
    #endregion

    #region Events
    public class GetEventListForAppRequest
    {
        public Int32? EventID { get; set; }
        public Int32? isfuture { get; set; }
        public Int32? AppUserID { get; set; }
        public Int32? isanya { get; set; } 
        public Int32? eventtype { get; set; } 
        public Int32? geounitid { get; set; }
        public String EventName { get; set; }
        public String FromDateStr { get; set; }     // Should be in DD-MM-YYYY
        public String ToDateStr { get; set; }       // Should be in DD-MM-YYYY
    }

    public class SaveEventDataForAppRequest
    {
        public Int32? EventID { get; set; }
        public Int32? PraantID { get; set; }
        public String EventName { get; set; }
        public Int32? OwnerSwayamsevakID { get; set; }
        public Int32? EventTypeID { get; set; }
        public String GeoUnitID { get; set; }

        public String FromDateStr { get; set; }     // dd-MM-yyyy
        public String ToDateStr { get; set; }     // dd-MM-yyyy
        public String EventDateStr { get; set; }     // dd-MM-yyyy
        public String FromTimeStr { get; set; }
        public String ToTimeStr { get; set; }
        public String Venue { get; set; }
        public String PreparationDetail { get; set; }
        public String Description { get; set; }
        public String lat { get; set; }
        public String lng { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    public class GetSwayamsevakCalendarForAppRequest
    {
        public Int32? SwayamsevakCalendarID { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public Int32? CalendarMonth { get; set; }
        public Int32? CalendarYear { get; set; }
    }

    public class GetEventApekshitListForAppRequest
    {
        public Int32? EventID { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public Int32? appuserId { get; set; }
        public String ApekshitOrSharing { get; set; }
    }

    public class SaveEventApekshitSwayamsevakForAppRequest
    {
        public Int32? PraantID { get; set; }
        public Int32? EventID { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public Int32? SoochiID { get; set; }
        public String ApekshitOrSharing { get; set; }
        public Int32? ModifiedBy { get; set; }
        public Int32? IsUpasthit { get; set; }
    }
    public class sendeventnotitoswayamsevakRequest
    {
        public Int32 modifiedBy { get; set; }
        public String swayamsevakids { get; set; }
        public String text { get; set; }
        public Int32 eventID { get; set; } 
    }

        public class checkeventstatusRequest
        {
            public Int32? EventID { get; set; }
            public Int32? SwayamsevakID { get; set; }
        }


    public class DeleteEventApekshitSwayamsevakForAppRequest
    {
        public Int32? EventID { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public String ApekshitOrSharing { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    public class ChangeEventOwnerForAppRequest
    {
        public Int32? EventID { get; set; }
        public Int32? NewOwnerSwayamsevakID { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    public class GetEventVruttaListForAppRequest
    {
        public Int32? EventID { get; set; }
        public Int32? AppUserID { get; set; }
    }

    public class SaveEventVruttaForAppRequest
    {
        public List<EventVruttaBALwcf> ListEventVrutta { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    public class SaveEventVruttaRequest
    {        
        public Int32 EventID { get; set; }
        public Int32? ModifiedBy { get; set; }
        public String mahiti { get; set; }
        public String base64 { get; set; }
        public String filepath { get; set; }
    }


    public class DeleteEventfilesrAppRequest
    {
        public Int32? EventID { get; set; }
        public Int32? MediaPkId { get; set; }
    }

    public class upastitreportRequest
    {
        public Int32? EventID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? AppUserID { get; set; }
    }

    public class DeleteEventVruttaForAppRequest
    {
        public Int32? EventVruttaID { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    public class DeleteEventForAppRequest
    {
        public Int32? EventID { get; set; }
        public Int32? ModifiedBy { get; set; }
    }



    public class ChangeEventStatusForSwayamsevakRequest
    {
        public Int32? EventID { get; set; }
        public Int32? AppUserID { get; set; }
        public Int32? Status { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public String Remark { get; set; }
    }

    public class GetEventStatusForAllSwayamsevakRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? EventID { get; set; }
    }


    public class DublicateEventRequest
    {
        public Int32? EventID { get; set; }
        public Int32? ModifiedBy { get; set; }
        public String FromDateStr { get; set; }
        public String ToDateStr { get; set; }
        public String FromTimeStr { get; set; }
        public String ToTimeStr { get; set; }
    }


    #endregion

    #region Abhiyaan
    public class SaveAbhiyaanVruttaAppDataRequest
    {
        public List<AbhiyaanVruttaBALwcf> AbhiyaanVruttaList { get; set; }
    }

    public class GetAbhiyaanVruttaForAppRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32 AbhiyaanID { get; set; }
        public String VruttaDateFrom { get; set; }
        public String VruttaDateTo { get; set; }
        public Int32 LastAbhiyaanVruttaID { get; set; }
    }

    public class GetAbhiyaanVruttaByGeoUnitForAppRequest
    {
        public Int32 GeoUnitID { get; set; }
        public Int32 AbhiyaanID { get; set; }
        public String VruttaDateFrom { get; set; }  // Expected in dd-MM-yyyy format
        public String VruttaDateTo { get; set; }  // Expected in dd-MM-yyyy format
    }

    public class GetAbhiyaanVruttaSummaryByGeoUnitForAppRequest
    {
        public Int32 GeoUnitID { get; set; }
        public Int32 AbhiyaanID { get; set; }
    }

    public class GetVisheshVyaktisAppDataRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? BhaagID { get; set; }
        public Int32? ShaharID { get; set; }
        public Int32? NagarID { get; set; }
        public Int32? MandalID { get; set; }
        public Int32? GraamID { get; set; }
        public Int32? VastiID { get; set; }
        public Int32? CategoryID { get; set; }
        public String SearchCriteria { get; set; }
    }

    public class GetVisheshVyaktiDetailsForAppRequest
    {
        public Int32 VisheshVyaktiID { get; set; }
    }

    public class SaveVisheshVyaktiAppDataRequest
    {
        public List<VisheshVyaktiMasterBALwcf> VisheshVyaktiList { get; set; }
        public Int32 AppUserID { get; set; }
    }

    public class GetAbhiyaanParticipantsForAppRequest
    {
        public Int32? GeoUnitID { get; set; }
        public String SearchCriteria { get; set; }
        public Int32? AbhiyaanParticipantID { get; set; }
    }

    public class SaveAbhiyaanParticipantAppDataRequest
    {
        public Int32 AbhiyaanParticipantID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? AbhiyaanID { get; set; }
        public String ParticipantName { get; set; }
        public String MobileNumber { get; set; }
        public Int32? GenderID { get; set; }
        public Int32? AppUserID { get; set; }
    }

    public class GetAbhiyaanAttendanceGridForAppRequest
    {
        public Int32 GeoUnitID { get; set; }
    }

    public class GetAbhiyaanAttendanceForAppRequest
    {
        public Int32 GeoUnitID { get; set; }
        public String WorkDateStr { get; set; }
    }

    public class SaveAbhiyaanAttendanceAppDataRequest
    {
        public List<AbhiyaanAttendanceBALwcf> AbhiyaanAttendanceList { get; set; }
        public Int32? AppUserID { get; set; }
    }

    public class GetAbhiyaanVruttaGraphByGeoUnitForAppRequest
    {
        public Int32 GeoUnitID { get; set; }
        public Int32 AbhiyaanID { get; set; }
    }

    #endregion

    #region Swayamsevak Transfer
    public class GetSwayamsevakTransferForAppGridRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? SourceBhaagID { get; set; }
        public Int32? DestinationBhaagID { get; set; }
        public String SearchString { get; set; }
        public String FromDateStr { get; set; }
        public String ToDateStr { get; set; }
    }

    public class GetSwayamsevakTransferDetailsForAppRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? SwayamsevakTransferID { get; set; }
        public Int32? SwayamsevakID { get; set; }
    }

    public class DeleteSwayamsevakTransferForAppRequest
    {
        public Int32 SwayamsevakTransferID { get; set; }
    }

    public class SaveSwayamsevakTransferForAppRequest
    {
        public Int32? SwayamsevakTransferID { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public Int32? SourceBhaagID { get; set; }
        public Int32? SourceLinkedGeoUnitID { get; set; }
        public Int32? DestinationBhaagID { get; set; }
        public Int32? DestinationLinkedGeoUnitID { get; set; }
        public Int32? StatusID { get; set; }
        public String Remark { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    #endregion

    #region Nidhi Sankalan Vrutta
    public class GetNidhiSankalanParticipantVisheshVyaktiForAppRequest
    {
        public Int32? GeoUnitID { get; set; }
        public String ParticipantOrVisheshVyakti { get; set; }
        public String SearchString { get; set; }
    }
    #endregion

    public class IsVersionCompatibleForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? devicetype { get; set; }
        public String ClientAppVersionNumber { get; set; }
        public Int32? buildnumber { get; set; }
        //public String ClientAppBuildNumber { get; set; }
    }

    public class ChangePasswordForAppRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32 PraantID { get; set; }
        public String OldPassword { get; set; }
        public String NewPassword { get; set; }
    }

    public class ResetDataForAppRequest
    {
        public Int32 AppUserID { get; set; }
    }

    public class RefreshHomeScreenForAppRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? TargetGeoUnitID { get; set; }
    }

    public class RefreshShaakhaaVruttaForAppRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? TargetGeoUnitID { get; set; }
    }
    public class ResetAppPasswordRequest
    {
        public Int32 SwayamsevakID { get; set; }
    }

    public class GetAnnualBaithakShaakhaaVruttaForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? ShaharID { get; set; }
        public Int32? NagarID { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? LocId { get; set; }
        public string type { get; set; }
    }

    public class GetAnnualBaithakShaakhaaVruttaForAppbyidRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? AnnualBaithakShaakhaaVruttaID { get; set; }
    }

    public class SaveAnnualBaithakShaakhaaVruttaForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? AnnualBaithakShaakhaaVruttaID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public Int32? ConductingDayCount { get; set; }
        public Int32? BaalAverage { get; set; }
        public Int32? TarunVidyaarthiAverage { get; set; }
        public Int32? TarunVyavasaayeeAverage { get; set; }
        public Int32? ProudhaVyavasaayeeAverage { get; set; }
        public Int32? VaarshikotsavMonth { get; set; }
        public Boolean? IsSewaVastiDefined { get; set; }
        public Int32? SewaVastiSamparkCount { get; set; }
        public Boolean? IsSewaKaaryakartaaDefined { get; set; }
        public Int32? SewaUpakramCount { get; set; }
        public Int32? AnyaUpakramCount { get; set; }
        public Int32? PraathamikCount { get; set; }
        public Int32? PraathamikSakriyaCount { get; set; }
        public Int32? PrathamGeneralCount { get; set; }
        public Int32? PrathamGeneralSakriyaCount { get; set; }
        public Int32? PrathamSpecialCount { get; set; }
        public Int32? PrathamSpecialSakriyaCount { get; set; }
        public Int32? DwitiyaGeneralCount { get; set; }
        public Int32? DwitiyaGeneralSakriyaCount { get; set; }
        public Int32? DwitiyaSpecialCount { get; set; }
        public Int32? DwitiyaSpecialSakriyaCount { get; set; }
        public Int32? TrutiyaGeneralCount { get; set; }
        public Int32? TrutiyaGeneralSakriyaCount { get; set; }
        public Int32? TrutiyaSpecialCount { get; set; }
        public Int32? TrutiyaSpecialSakriyaCount { get; set; }
        public Boolean? IsShaakhaaToli { get; set; }
        public Boolean? IsShaakhaaPaalak { get; set; }
        public Int32? ModifiedBy { get; set; }
        public Boolean? IsActive { get; set; }
        public Boolean? IsSadhyaSuruAahe { get; set; }


        public Int32? ShishuAverage { get; set; }
        public Int32? SewaDivasKitiVela { get; set; }
        public Int32? ShaakhaaToliBaithakCount { get; set; }


        public Int32? PatSankhyaa { get; set; }
        public Int32? SanghaDaayitvawaanSwCount { get; set; }

        public Int32? PreritSansthaaSangathanDaayitvawaanSwCount { get; set; }
        public Int32? GatividhiDaayitvawaanSwCount { get; set; }

        public Int32? AayaamDaayitvawaanSwCount { get; set; }
        public Int32? SociallyActiveSwCount { get; set; }


        public Boolean? IsVaarshikNiyojanDone { get; set; }
        public Int32? VaartaapatraCount { get; set; }


    }

    public class GetAnnualBaithakShaakhaaViheenVruttaForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? ShaharID { get; set; }
        public Int32? NagarID { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public Int32? GeoUnitID { get; set; }
    }

    public class SaveAnnualBaithakShaakhaaViheenVruttaForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? AnnualBaithakShaakhaaViheenVruttaID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public Boolean? IsShaakhaaInPast { get; set; }
        public Boolean? IsSaaptaahikInPast { get; set; }
        public Boolean? IsMandaliInPast { get; set; }
        public Int32? PraathamikCount { get; set; }
        public Int32? PraathamikSakriyaCount { get; set; }
        public Int32? PrathamGeneralCount { get; set; }
        public Int32? PrathamGeneralSakriyaCount { get; set; }
        public Int32? PrathamSpecialCount { get; set; }
        public Int32? PrathamSpecialSakriyaCount { get; set; }
        public Int32? DwitiyaGeneralCount { get; set; }
        public Int32? DwitiyaGeneralSakriyaCount { get; set; }
        public Int32? DwitiyaSpecialCount { get; set; }
        public Int32? DwitiyaSpecialSakriyaCount { get; set; }
        public Int32? TrutiyaGeneralCount { get; set; }
        public Int32? TrutiyaGeneralSakriyaCount { get; set; }
        public Int32? TrutiyaSpecialCount { get; set; }
        public Int32? TrutiyaSpecialSakriyaCount { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    public class GetAnnualBaithakMukhyaMaargVruttaForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? ShaharID { get; set; }
        public Int32? NagarID { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public Int32? GeoUnitID { get; set; }
    }

    public class SaveAnnualBaithakMukhyaMaargVruttaForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? AnnualBaithakMukhyaMaargVruttaID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public Int32? ShaakhaaCount { get; set; }
        public Int32? SaaptaahikCount { get; set; }
        public Int32? MaasikCount { get; set; }
        public String GraamPramukhName { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    public class GetAnnualBaithakGraamVikasVruttaForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? ShaharID { get; set; }
        public Int32? NagarID { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public Int32? GeoUnitID { get; set; }
    }

    public class SaveAnnualBaithakGraamVikasVruttaForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? AnnualBaithakGraamVikasVruttaID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public Boolean? IsUdayGraam { get; set; }
        public Boolean? IsPrabhaatGraam { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    public class GetAnnualBaithakNagarVruttaForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? NagarID { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
    }

    public class SaveAnnualBaithakNagarVruttaForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? AnnualBaithakNagarVruttaID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public Int32? SewaVastiCount { get; set; }
        public Int32? ShaakhaaYuktaSewaVastiCount { get; set; }
        public Int32? SewaKaaryaYuktaSewaVastiCount { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    public class GetAnnualBaithakEkatritVruttaForAppRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }

        public Int32? GeoUnitID { get; set; }

    }

    public class GetHelpVideosForAppRequest
    {
        public Int32? AppUserID { get; set; }
    }



    public class GetAbhiyanSwayamsevakRequest
    {
        public Int32 Abhiyaanid { get; set; }
        public Int32 Userid { get; set; }
        public Int32 geounitid { get; set; }
        public Int32 levelid { get; set; }
        public String Daayitva { get; set; }
        public String MobileNo { get; set; }

        public Int32 Mahanagar { get; set; }
        public Int32 Vibhag { get; set; }
        public Int32 BhaagID { get; set; }
        public Int32 NagarID { get; set; }

        public Int32 MandalID { get; set; }
        public Int32 VastiID { get; set; }
        public Int32 GramID { get; set; }


    }


    public class SaveAbhiyanSwayamsevak
    {

        public String AbhiyanSwayamsevakID { get; set; }
        public String AbhiyaanID { get; set; }
        public String SwayamsevakID { get; set; }
        public String MobileNo { get; set; }
        public String full_name { get; set; }
        public String samajik_sanstha { get; set; }
        public String sanstha_name { get; set; }
        public String bhaag_id { get; set; }
        public String nagar_id { get; set; }
        public String vasti_id { get; set; }
        public String LevelID { get; set; }
        public String AbhiyanDaayitvaID { get; set; }
        public String Email { get; set; }
        public String SansthaPadh { get; set; }
        public String DaayitvaName { get; set; }
        public String LevelName { get; set; }
        public String mandal_id { get; set; }
        public String gram_id { get; set; }

        public String Mahangarid { get; set; }
        public String Vibhagid { get; set; }

    }


    public class SaveUpdateAbhiyanGruhasamparkRequest
    {
        public int AbhiyanGruhasamparkID { get; set; }
        public int AbhiyanID { get; set; }
        public string AbhiyanDate { get; set; }
        public string GruhasamparkCount { get; set; }
        public string SmallBaithak { get; set; }
        public string SmallBaithakCount { get; set; }
        public string SmallBaithakMenCount { get; set; }
        public string SmallBaithakWomenCount { get; set; }
        public int vasti_id { get; set; }
        public int CreatedByID { get; set; }

        public int gram_id { get; set; }
        public List<GruhasamparkVisheshVyakti> VisheshVyakti { get; set; }

    }




    public class AbhiyanGruhasamparkRequest
    {
        public int CreatedByID { get; set; }
        public int AbhiyaanID { get; set; }
        public int BhaagID { get; set; }
        public int NagarID { get; set; }
        public int MandalID { get; set; }
        public int VastiID { get; set; }
        public int GramID { get; set; }
        public int Mahanagar { get; set; }
        public int Vibhag { get; set; }
        public string type { get; set; }
    }



    public class GruhasamparkVisheshVyaktiRequest
    {

        public int AbhiyaanID { get; set; }

        public string SanstyaType { get; set; }
        public string Vishesh { get; set; }
        public int Mahanagar { get; set; }

        public int Vibhag { get; set; }

        public int BhaagID { get; set; }

        public int NagarID { get; set; }
        public int MandalID { get; set; }
        public int VastiID { get; set; }
        public int GramID { get; set; }


    }


    public class GruhasamparkVisheshVyakti
    {
        //public int GruhasamparkVisheshID { get; set; }
        //public int GruhasamparkID { get; set; }
        public string VisheshVyaktiName { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public string SansthaType { get; set; }
        public string SansthaName { get; set; }
        public string VisheshNote { get; set; }
        public string AnyaVishesh { get; set; }
        public string SansthaPadh { get; set; }
    }

    public class GruhasamparkVisheshVyaktiupdateRequest
    {
        public int GruhasamparkVisheshID { get; set; }
        public int GruhasamparkID { get; set; }
        public string VisheshVyaktiName { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public string SansthaType { get; set; }
        public string SansthaName { get; set; }
        public string VisheshNote { get; set; }
        public string AnyaVishesh { get; set; }
        public string SansthaPadh { get; set; }
    }

    public class mail
    {
        public string userid { get; set; }
        public string msg { get; set; }
        public string file { get; set; }
        public string ext { get; set; }
        public string name { get; set; } = string.Empty; //added
        public string mobile { get; set; } = string.Empty; //added
        public string daayitva { get; set; } = string.Empty; //added

    }

    public class canedit
    {
        public string userid { get; set; }
        public Int32 can_edit { get; set; }

    }

    public class tulnatmakEkatritVruttaForAppRequest
    {
        public int iAppUserID { get; set; }
        public int iGeoUnitID { get; set; }
        public int iBaithakTypeID1 { get; set; }
        public int iBaithakTypeID2 { get; set; }
        public int iBaithakTypeID3 { get; set; }
        public string tulnakmakbindu { get; set; }
        public string bhougolikkaryastitisub { get; set; }
        public string mahanyekumanbassub { get; set; }
        public string talukasub { get; set; }
        public string stansub { get; set; }
        public string sewavruttasub { get; set; }
        public string purnasub { get; set; }
        public string karyastitisub { get; set; }
        public string toliyuktasub { get; set; }
        public string baithakkarnaryasub { get; set; }
        public string vayogat { get; set; }
        public string saptahikmilan { get; set; }
        public string varshikotsavkarnarya { get; set; }
        public string palakyukta { get; set; }
    }

    public class sendotpforforgetpassRequest
    {
        public String MobileNumber { get; set; }
        public int? fromforget { get; set; }
    }

    public class saveSwayamsevakpasswordRequest
    {
        public int SwayamsevakID { get; set; }
        public String newpassword { get; set; }
    }

    public class GetSankalitBaithakVruttaDeatilsNamesRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }

        public Int32? GeoUnitID { get; set; }
        public String type { get; set; }

    }

    public class GetgeounitNamebyidRequest
    {
        public Int32? GeoUnitID { get; set; }
    }


    public class UpdategeounitNamebyidRequest
    {
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public String GeoUnitNameMarathi { get; set; }
        public String GeoUnitNameHindi { get; set; }
        public Int32? ParentMahaanagarID { get; set; }
        public Int32? ParentVibhaagID { get; set; }
        public Int32? ParentBhaagID { get; set; }
        public Int32? ParentNagarID { get; set; }
        public Int32? ParentMandalID { get; set; }
        public Int32? ParentGraamID { get; set; }
        public Int32? ParentVastiID { get; set; }
    }


    public class VastisarvekshanRequeststep1
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public string Lokasankhya { get; set; }
        public int? beforeShakhaSaptahikIsOnNowOff { get; set; }
        public string VasticyacatuSima { get; set; }
        public string googlemap { get; set; }
        public string Vastitasajaraanyakaryakaram { get; set; }
        public int? isactive { get; set; }
        public int? cuserid { get; set; }
        public string vastiShakhaPramukhName { get; set; }
        public int? vastiShakhaSamiti { get; set; }
        public int? stepOneComplete { get; set; }
        public int? isImage { get; set; }
        public int? isvasti { get; set; }
        public int? anyaVividhKshetracheKame { get; set; }
        public int? isGavatilMumbaikar { get; set; }
        public string maleCount { get; set; }
        public string femaleCount { get; set; }

        public string sarpanchaName { get; set; }
        public string sarpanchDoorbhash { get; set; }

        public List<VastisarKuthalyavarsi> VastisarKuthalyavarsi { get; set; } = new List<VastisarKuthalyavarsi>();
        public List<VastisarJaagaranshreneesthiti> VastisarJaagaranshreneesthiti { get; set; } = new List<VastisarJaagaranshreneesthiti>();
        public List<VastisarGatividhikaryasthiti> VastisarGatividhikaryasthiti { get; set; } = new List<VastisarGatividhikaryasthiti>();
        public List<VastisarVasahatprakara> VastisarVasahatprakara { get; set; } = new List<VastisarVasahatprakara>();
        public List<VastisarVividhaprakara> VastisarVividhaprakara { get; set; } = new List<VastisarVividhaprakara>();
        public List<VastisarKonatyaprantache> VastisarKonatyaprantache { get; set; } = new List<VastisarKonatyaprantache>();
        public List<VastisarReligion> VastisarReligion { get; set; } = new List<VastisarReligion>();
        public List<Vastisarupaasana> Vastisarupaasana { get; set; } = new List<Vastisarupaasana>();
        public List<Vastisarsajjanshakti> Vastisarsajjanshakti { get; set; } = new List<Vastisarsajjanshakti>();
        public List<VastisarAnyaprabhavilokam> VastisarAnyaprabhavilokam { get; set; } = new List<VastisarAnyaprabhavilokam>();
        public List<VastisarVastitamahatvacesana> VastisarVastitamahatvacesana { get; set; } = new List<VastisarVastitamahatvacesana>();
        public List<VastisarVastitasajaraSamajikkaryakram> VastisarVastitasajaraSamajikkaryakram { get; set; } = new List<VastisarVastitasajaraSamajikkaryakram>();


        public List<AbhiyaanKaryakarta> abhiyaanKaryakartaList { get; set; } = new List<AbhiyaanKaryakarta>();

        public List<VastisarvadiGharLoksankhya> VastisarvadiGharLoksankhya { get; set; } = new List<VastisarvadiGharLoksankhya>();
        public List<VastisarSewaPrakalpa> VastisarSewaPrakalpa { get; set; } = new List<VastisarSewaPrakalpa>();
        public List<VastisarvividhKshetaCheKam> VastisarvividhKshetaCheKam { get; set; } = new List<VastisarvividhKshetaCheKam>();
        public List<VastisarvividhSampradhaySatsangKendra> VastisarvividhSampradhaySatsangKendra { get; set; } = new List<VastisarvividhSampradhaySatsangKendra>();
        public List<VastisargavatilMumbaikar> VastisargavatilMumbaikar { get; set; } = new List<VastisargavatilMumbaikar>();

        //public List<VastisarKuthalyavarsi> VastisarKuthalyavarsi { get; set; }
        //public List<VastisarJaagaranshreneesthiti> VastisarJaagaranshreneesthiti { get; set; }
        //public List<VastisarGatividhikaryasthiti> VastisarGatividhikaryasthiti { get; set; }
        //public List<VastisarVasahatprakara> VastisarVasahatprakara { get; set; }
        //public List<VastisarVividhaprakara> VastisarVividhaprakara { get; set; }
        //public List<VastisarKonatyaprantache> VastisarKonatyaprantache { get; set; }
        //public List<VastisarReligion> VastisarReligion { get; set; }
        //public List<Vastisarupaasana> Vastisarupaasana { get; set; }
        //public List<Vastisarsajjanshakti> Vastisarsajjanshakti { get; set; }
        //public List<VastisarAnyaprabhavilokam> VastisarAnyaprabhavilokam { get; set; }
        //public List<VastisarVastitamahatvacesana> VastisarVastitamahatvacesana { get; set; }
        //public List<VastisarVastitasajaraSamajikkaryakram> VastisarVastitasajaraSamajikkaryakram { get; set; }

    }

    public class VastisarvekshanRequeststep2
    {
        public int? vastiid { get; set; }
        public string balopaasanakendr { get; set; }
        public int? agnishamandal { get; set; }
        public int? Policethane { get; set; }
        public int? cuserid { get; set; }
        public int? stepTwoComplete { get; set; }
        //public List<VastisarVastitilabalopasanakendra> VastisarVastitilabalopasanakendra { get; set; }
        //public List<VastisarMothevyavasayikakendra> VastisarMothevyavasayikakendra { get; set; }
        //public List<VastisarNirmanadhinamothe> VastisarNirmanadhinamothe { get; set; }
        //public List<VastisarMotherugnalaya> VastisarMotherugnalaya { get; set; }
        //public List<Vastisarschooltapasila> Vastisarschooltapasila { get; set; }
        //public List<Vastisarmaidan> Vastisarmaidan { get; set; }
        //public List<VastisarJahirakaryakramasambandhi> VastisarJahirakaryakramasambandhi { get; set; }

        public List<VastisarVastitilabalopasanakendra> VastisarVastitilabalopasanakendra { get; set; } = new List<VastisarVastitilabalopasanakendra>();
        public List<VastisarMothevyavasayikakendra> VastisarMothevyavasayikakendra { get; set; } = new List<VastisarMothevyavasayikakendra>();
        public List<VastisarNirmanadhinamothe> VastisarNirmanadhinamothe { get; set; } = new List<VastisarNirmanadhinamothe>();
        public List<VastisarMotherugnalaya> VastisarMotherugnalaya { get; set; } = new List<VastisarMotherugnalaya>();
        public List<Vastisarschooltapasila> Vastisarschooltapasila { get; set; } = new List<Vastisarschooltapasila>();
        public List<Vastisarmaidan> Vastisarmaidan { get; set; } = new List<Vastisarmaidan>();
        public List<VastisarJahirakaryakramasambandhi> VastisarJahirakaryakramasambandhi { get; set; } = new List<VastisarJahirakaryakramasambandhi>();

    }

    public class VastisarvekshanRequeststep3
    {
        public int? vastiid { get; set; }
        public int? cuserid { get; set; }
        public int? isdurjanskhatti { get; set; }
        public string Vastitilasamajikaque { get; set; }
        public string anyadhaarmik { get; set; }
        //public List<VastisarVastitilasamajika> VastisarVastitilasamajika { get; set; }
        //public List<Vastisardhaarmiknetrtav> Vastisardhaarmiknetrtav { get; set; }
        //public List<Vastisardurjanshakti> Vastisardurjanshakti { get; set; }
        //public List<VastisarHinduvirayadi> VastisarHinduvirayadi { get; set; }

        public List<VastisarVastitilasamajika> VastisarVastitilasamajika { get; set; } = new List<VastisarVastitilasamajika>();
        public List<Vastisardhaarmiknetrtav> Vastisardhaarmiknetrtav { get; set; } = new List<Vastisardhaarmiknetrtav>();
        public List<Vastisardurjanshakti> Vastisardurjanshakti { get; set; } = new List<Vastisardurjanshakti>();
        public List<VastisarHinduvirayadi> VastisarHinduvirayadi { get; set; } = new List<VastisarHinduvirayadi>();
    }


    public class SendCustomNotificationRequest
    {
        public int? AppUserID { get; set; }
        public int? GeoUnitID { get; set; }
        public int? sendToBelowLevel { get; set; }
        public string CustomMessage { get; set; }
        public string type { get; set; }
        public string DayitvaIDs { get; set; }
        public string SanghapreritSansthaIds { get; set; }
    }


    #region vastisarvekshan


    public class Vastisarvekshan
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public string Lokasankhya { get; set; }
        public int? beforeShakhaSaptahikIsOnNowOff { get; set; }
        public int? VasticyacatuSima { get; set; }
        public string googlemap { get; set; }
        public string Vastitasajaraanyakaryakaram { get; set; }
        public string balopaasanakendr { get; set; }
        public int? agnishamandal { get; set; }
        public int? Policethane { get; set; }
        public string Vastitilasamajikaque { get; set; }
        public string anyadhaarmik { get; set; }
        public int? cuserid { get; set; }
    }

    //step1

    public class VastisarKuthalyavarsi
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? id { get; set; }
        public int? isshaakhaa { get; set; }
        public string Shaakhaa { get; set; }
        public string Saptahik { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string Prakar { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarJaagaranshreneesthiti
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? shreneeid { get; set; }
        public string niyamitacalanareupakrama { get; set; }
        public int? Varanvaritaid { get; set; }
        public string otherVaranvarita { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string selectedDropdownValueName1 { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarGatividhikaryasthiti
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? gatividhiid { get; set; }
        public string niyamitacalanareupakrama { get; set; }
        public int? Varanvaritaid { get; set; }
        public string otherVaranvarita { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string selectedDropdownValueName1 { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarVasahatprakara
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? prakarid { get; set; }
        public string bhavanachenav { get; set; }
        public int? samparksthitiid { get; set; }
        public string samparksootr { get; set; }
        public string doorabhaash { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string selectedDropdownValueName1 { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarVividhaprakara
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? bhaashaid { get; set; }
        public string otherbhaasha { get; set; }
        public string Andaje { get; set; }
        public string selectedDropdownValueName { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarKonatyaprantache
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? praantid { get; set; }
        public string Andaje { get; set; }
        public string selectedDropdownValueName { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarReligion
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? Konatyarilijanaceid { get; set; }
        public string Andaje { get; set; }
        public string selectedDropdownValueName { get; set; }
        public int? isactive { get; set; }
    }

    public class Vastisarupaasana
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? upaasanasthalaid { get; set; }
        public string otherupaasanasthala { get; set; }
        public int? prakarid { get; set; }
        public string sankhya { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string selectedDropdownValueName1 { get; set; }
        public int? isactive { get; set; }
    }

    public class Vastisarsajjanshakti
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string doorabhaash { get; set; }
        public int? shreneeid { get; set; }
        public int? samparksthitiid { get; set; }
        public int? prabhaavkshetrid { get; set; }
        public int? NagarID { get; set; }
        public int? isMukhyadefault { get; set; }
        public int? isVisheshdefault { get; set; }
        public string Samparkasutranava { get; set; }

        public string sanstheCheNaav { get; set; }
        public string sansthechaKuthalaPadavar { get; set; }
        public int? isactive { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string selectedDropdownValueName1 { get; set; }
        public string selectedDropdownValueName2 { get; set; }
        public int? visheshId { get; set; }
        public int? isfemale { get; set; }
        public string samparkasutraMobileNumber { get; set; }

        public string shreneedhiName { get; set; }
        public string samparksthitiName { get; set; }
        public string prabhaavkshetrName { get; set; }
        public string visheshname { get; set; }
        public string vastiname { get; set; }
    }


    public class VastisarAnyaprabhavilokam
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string doorabhaash { get; set; }
        public int? shreneeid { get; set; }
        public int? upshreneeid { get; set; }
        public int? NagarID { get; set; }
        public int? upshreneeid2 { get; set; }
        public int? visheshid { get; set; }
        public int? prabhaavkshetrid { get; set; }
        public string Anyavisesamahiti { get; set; }
        public int? samparksthitiid { get; set; }
        public string Samparkasutranav { get; set; }
        public string otherupshrenee { get; set; }
        public string otherupshrenee2 { get; set; }
        public string othervishesh { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string selectedDropdownValueName1 { get; set; }
        public string selectedDropdownValueName2 { get; set; }
        public string selectedDropdownValueName3 { get; set; }
        public string selectedDropdownValueName4 { get; set; }
        public string selectedDropdownValueName5 { get; set; }
        public int? isactive { get; set; }
        public string samparkaSutraDoorbhash { get; set; }
        public int? isfemale { get; set; }
    }

    public class VastisarVastitamahatvacesana
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? id { get; set; }
        public string ayojakasansthacinave { get; set; }
        public string ayojakancinave { get; set; }
        public string aayojaksamparksootr { get; set; }
        public string otherSajareSan { get; set; }
        public string selectedDropdownValueName { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarVastitasajaraSamajikkaryakram
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? id { get; set; }
        public string ayojakasansthacinave { get; set; }
        public string ayojakancinave { get; set; }
        public string aayojaksamparksootr { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string otherKaryakram { get; set; }
        public int? isactive { get; set; }
    }
    //
    public class VastisarVastitilabalopasanakendra
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? shreneeid { get; set; }
        public string name { get; set; }
        public string konasathi { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string otherBalopasanaShreniName { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarMothevyavasayikakendra
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? id { get; set; }
        public string name { get; set; }
        public string selectedDropdownValueName { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarNirmanadhinamothe
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? id { get; set; }
        public string name { get; set; }
        public string selectedDropdownValueName { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarMotherugnalaya
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? id { get; set; }
        public string name { get; set; }
        public string selectedDropdownValueName { get; set; }
        public int? isactive { get; set; }
    }

    public class Vastisarschooltapasila
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? shaikshaniksansthaan { get; set; }
        public int? prakaarid { get; set; }
        public int? maadhyam { get; set; }
        public int? chaalakprakaar { get; set; }
        public string name { get; set; }
        public int? milkat { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string selectedDropdownValueName1 { get; set; }
        public string selectedDropdownValueName2 { get; set; }
        public string selectedDropdownValueName3 { get; set; }
        public string selectedDropdownValueName4 { get; set; }
        public int? isactive { get; set; }
    }
    //
    public class Vastisarmaidan
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? id { get; set; }
        public string name { get; set; }
        public string selectedDropdownValueName { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarJahirakaryakramasambandhi
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? prakaarid { get; set; }
        public string name { get; set; }
        public string shamta { get; set; }
        public int? prakaarid2 { get; set; }
        public int? nivasasathiupalabdha { get; set; }
        public string nivaaskshamata { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string selectedDropdownValueName1 { get; set; }
        public string selectedDropdownValueName2 { get; set; }
        public int? isactive { get; set; }
    }
    //
    public class VastisarVastitilasamajika
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? id { get; set; }
        public string name { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string otherNetrutwa { get; set; }
        public int? isactive { get; set; }
    }

    public class Vastisardhaarmiknetrtav
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? id { get; set; }
        public string name { get; set; }
        public string selectedDropdownValueName { get; set; }
        public int? isactive { get; set; }
    }

    public class Vastisardurjanshakti
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? prakar { get; set; }
        public int? shiksha { get; set; }
        public int? Gunha { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string selectedDropdownValueName1 { get; set; }
        public string selectedDropdownValueName2 { get; set; }
        public string name { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarHinduvirayadi
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? id { get; set; }
        public string name { get; set; }
        public string selectedDropdownValueName { get; set; }
        public int? isactive { get; set; }
    }

    public class getVastisarvekshanRequest
    {
        public int? vastiid { get; set; }
        public int? isVasti { get; set; }
        public Int32 AppUserID { get; set; }
    }


    ///
    public class VastisarvadiGharLoksankhya
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public string vadiCheNav { get; set; }
        public string andajeGhar { get; set; }
        public string andajeLoksankhya { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarSewaPrakalpa
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? sewaPrakalpaPrakaarId { get; set; }
        public int? sewaprakalpaChalvanariSansthaId { get; set; }
        public string otherSewaPrakalpaPrakaar { get; set; }
        public string otherSewaPrakalpaChalavinareShanstha { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string selectedDropdownValueName1 { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarvividhKshetaCheKam
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public string kaam { get; set; }
        public string chalavnariSansthaSanghatamn { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisarvividhSampradhaySatsangKendra
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public int? aadhyatmikKendraId { get; set; }
        public string isOtherAdhyatmitKendra { get; set; }
        public string gaavPramukhName { get; set; }
        public string samparkSootra { get; set; }
        public string selectedDropdownValueName { get; set; }
        public int? isactive { get; set; }
    }

    public class VastisargavatilMumbaikar
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public string sthaan { get; set; }
        public string pramukhachrNaav { get; set; }
        public string doorbhash { get; set; }
        public int? isactive { get; set; }
    }

    public class mandalVastisarvekshanReportRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? isupnagarmandal { get; set; }
        public Int32? isnagar { get; set; }

    }

    public class updatevastimasndalparentRequest
    {
        public Int32? AppUserID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? Upnagarid { get; set; }
        public String vastiids { get; set; }
        public String GeoUnitName { get; set; }
        public String GeoUnitNameMarathi { get; set; }
        public String GeoUnitNameHindi { get; set; }
    }

    public class pravbhavilokreq
    {
        public List<Vastisarsajjanshakti> Vastisarsajjanshakti { get; set; } = new List<Vastisarsajjanshakti>();
        public List<VastisarAnyaprabhavilokam> VastisarAnyaprabhavilokam { get; set; } = new List<VastisarAnyaprabhavilokam>();
        public Int32? isnagar { get; set; }
    }


    public class VijayadashamiUtsav
    {
        public int? pkid { get; set; }
        public string GeoUnitID { get; set; }

        public string deletedata { get; set; }

        public int? is_nagar { get; set; }
        public int? shanchalan_zaleka { get; set; }
        public int? shanchalan_sadan_zaleka { get; set; }
        public int? shanchalan_ghosvandan_zaleka { get; set; }
        public int? karyakram_nirdharit_vedhvar_zaleka { get; set; }
        public int? vyakti_geet_khantasta_khoteka { get; set; }
        public int? karaykram_hisob_24_tasa_purna_zaleka { get; set; }

        public int? mukhya_atithi_id { get; set; }
        public int? mukhya_atithi_is_sajjan_shakti { get; set; }

        public string visitit_atithi_sajjan_shaktiids { get; set; }
        public string visitit_atithi_anyaprabha_vi_lokamids { get; set; }

        public string bhougolik_pratinidhatva_ids { get; set; }
        public int? bhougolik_pratinidhatva_count { get; set; }

        public string shakha_pratinidhatva_ids { get; set; }
        public int? shakha_pratinidhatva_count { get; set; }

        public string milan_pratinidhatva_ids { get; set; }
        public int? milan_pratinidhatva_count { get; set; }

        public string manasik_sangh_mandali_pratinidhatva_ids { get; set; }
        public string karyakramVaktaTask { get; set; }
        public string karyakramVaktaName { get; set; }
        public string utsavPhotoDesc { get; set; }
        public string utsavAddPhotoDesc { get; set; }
        public int? manasik_sangh_mandali_pratinidhatva_count { get; set; }

        public int? anya_upastiti_matrushakti { get; set; }
        public int? anya_upastiti_male { get; set; }

        public Int32? AppUserID { get; set; }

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
        public List<filedata> urls { get; set; }

    }



    public class getvijayadashamiutsavbyidRequest
    {
        public Int32? AppUserID { get; set; }
        public string GeoUnitID { get; set; }
        public Int32? isupnagarmandal { get; set; }
        public Int32? isnagar { get; set; }
        public Int32? pkid { get; set; }

    }

    public class vijayadashamiutsavfilesRequest
    {
        public String GeoUnitID { get; set; }
        public String filebase { get; set; }
        public String type { get; set; }
        public String Desc { get; set; }
        public String newfilebase { get; set; } = string.Empty;
        public int? pkid { get; set; } = 0;
        public int? isimg { get; set; } = 0;

    }
    public class DeletevijayadashamiutsavfilesRequest
    {
        public String filepath { get; set; }
        public String GeoUnitID { get; set; }
    }

    public class upkhandupnagarreportRequest
    {
        public int iAppUserID { get; set; }
        public int iGeoUnitID { get; set; }
        public String type { get; set; }
    }

    #endregion
    public class GetSwayamsevaksForGruhRequest
    {
        public Int32 AppUserID { get; set; }
        public String SearchCriteria { get; set; }
    }


    public class SaveAbhiyanSwayamsevakforGruh
    {

        public String AbhiyanSwayamsevakID { get; set; }
        public String Geounitid { get; set; }
        public String AppUserID { get; set; }
    }



    public class GetDataforGruhAbhiyaanRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32 ispramukh { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? isswayamsevak { get; set; }
        public String AbhiyaanDate { get; set; }
    }
    //// dd/MM/yyyy

    public class SaveDataforGruhAbhiyaanRequest
    {
        public string AbhiyaanDate { get; set; }            // e.g. "22-10-2025"
        public int GeoUnitID { get; set; }
        public int SamparkitGhar { get; set; }
        public int VitaritKarpatra { get; set; }
        public int PustakVikriSankhya { get; set; }
        public int SamparkhetuSahbhagiSankhya { get; set; }
        public int SamparkhetuToliSankhya { get; set; }
        public string VisititAtithiSajjanShaktiIDs { get; set; }   // comma-separated IDs
        public string VisititAtithiAnyaPrabhaviLokamIDs { get; set; } // comma-separated IDs
        public int AppUserID { get; set; }
        public string AbhiyanSwayamsevakIDs { get; set; }   // comma-separated IDs

        public int ispramukh { get; set; }
        public int isswayamsevak { get; set; }
        public string swayamsevakIds { get; set; }
    }


    public class AbhiyaanKaryakarta
    {
        public int? pkid { get; set; }
        public int geounitid { get; set; }
        public int isvasti { get; set; }
        public string name { get; set; }
        public string mobileno { get; set; }
        public string email { get; set; }
        public int isfemale { get; set; }
        public string sanstha { get; set; }
        public string sansthaname { get; set; }
        public string padh { get; set; }
        public string daayitva { get; set; }
        public int isactive { get; set; }
        public int? isdefault { get; set; }
    }

    public class GetSwayamsevaksForGruhMRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? Geounitid { get; set; }
        public String SearchCriteria { get; set; }
    }

    public class saveabhiyaanKaryakartaRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? Geounitid { get; set; }
        public Int32? isvasti { get; set; }
        public string name { get; set; }
        public string mobileno { get; set; }
        public string email { get; set; }
        public int isfemale { get; set; }
        public string sanstha { get; set; }
        public string sansthaname { get; set; }
        public string padh { get; set; }
        public string daayitva { get; set; }
    }

    public class addtotoliRequest
    {
        public Int32? GeoUnitID { get; set; }
        public String AbhiyanSwayamsevakIDs { get; set; }
        public String SwayamsevakIDs { get; set; }
    }

    public class addpramukhtogruhRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? Geounitid { get; set; }
        public String SwayamsevakID { get; set; }
    }

    public class addpramukhtogruhvruttaRequest
    {
        public Int32 iAppUserID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? samparkhetusahbhagisankhya { get; set; }
        public Int32? samparkhetutolisankhya { get; set; }
        public String AbhiyaanDate { get; set; }
        public String AbhiyanSwayamsevakIDs { get; set; }
    }

    public class gruhsamparkareportRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? GeoUnitID { get; set; }
    }

    public class addaddvisheshgruhRequest
    {
        public Int32 AppUserID { get; set; }
        public string AbhiyaanDate { get; set; }            // e.g. "22-10-2025"
        public int GeoUnitID { get; set; }
        public string VisititAtithiSajjanShaktiIDs { get; set; }   // comma-separated IDs
        public string VisititAtithiAnyaPrabhaviLokamIDs { get; set; } // comma-separated IDs
    }

    public class removeswayamsevaktoliingruhabhiyaanRequest
    {
        public string ids { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? AppUserID { get; set; }
    }

    public class savehindusanmelanRequest
    {
        public Int32 geounitid { get; set; }
        public Int32 sajjanmukhyaatitiid { get; set; }
        public Int32 annyamukhyaatitiid { get; set; }
        public Int32 selectedgramcount { get; set; }
        public Int32 malecount { get; set; }
        public Int32 femalecount { get; set; }
        public string sanmelandesc { get; set; }
        public Int32 AppUserID { get; set; }
        public string sajjanvisheshtiid { get; set; }
        public string annyavisheshtiid { get; set; }
        public string gramids { get; set; }
        public string imgDesc { get; set; }
        public string advDesc { get; set; }
        public List<filedata> urls { get; set; }
        public List<hindusanmelanvattaType> hindusanmelanvatta { get; set; }
    }

    public class hindusanmelanvattaType
    {
        public int? pkid { get; set; }
        public int geounitid { get; set; }
        public string name { get; set; }
        public string desgination { get; set; }
        public int isactive { get; set; }
    }

    public class searchvisheshfromannyaRequest
    {
        public String search { get; set; }
        public int geounitid { get; set; } //added
    }

    public class savevisheshfromannyaRequest
    {
        public string sajjanvisheshtiid { get; set; }
        public string annyavisheshtiid { get; set; }
        public Int32? sajjanmukhyaatitiid { get; set; }
        public Int32? annyamukhyaatitiid { get; set; }
        public Int32? geounitid { get; set; }
        public Int32? AppUserID { get; set; }
    }

    public class vastisarvekshandatadumpRequest
    {
        public Int32? AppUserID { get; set; }
        public string type { get; set; }
        //vasahat sajjan anya mahatvacesana samajikkaryakram  mothevyavasayi motherugnalaya school maidan karyakram dhaarmik durjan hinduvirayadi
        public Int32? GeoUnitID { get; set; }

    }


    public class createupdatesadbhavbaithakRequest
    {
        public string name { get; set; }
        public string nagarids { get; set; }
        public Int32? pkid { get; set; }
        public Int32? levelid { get; set; }
        public Int32? geounitid { get; set; }
        public Int32? appuserid { get; set; }
    }


    public class chkbhaitakexistsRequest
    {
        public Int32? geounitid { get; set; }
        public Int32? stharid { get; set; }
        public Int32? appuserid { get; set; }
        public Int32? id { get; set; }
    }

    public class getallsadbhavbaithakRequest
    {
        public Int32? geounitid { get; set; }
        public Int32? levelid { get; set; }
        public Int32? appuserid { get; set; }
        public Int32? isdatewise { get; set; }
    }


    public class sadbhavbaithakvruttaRequest
    {
        public Int32 pkid { get; set; }
        public Int32 peoplecount { get; set; }
        public Int32 appuserid { get; set; }
        public string sajjanids { get; set; }
        public string annyaids { get; set; }
        public string date { get; set; }

    }


    public class createbaithakRequest
    {
        public Int32? id { get; set; }
        public Int32? appuserid { get; set; }
        public string date { get; set; }
    }

    public class deletesadbhavbaithakRequest
    {
        public string type { get; set; } //kendra/vrutta
        public Int32? id { get; set; }
    }

    public class abc
    {
        public int id { get; set; }
    }

    public class createyuvasangammasterreq
    {
        public string yuvadate { get; set; }
        public string shatapdistharlevelid { get; set; }
        public int geounitid { get; set; }
        public string trailids { get; set; }
        public string name { get; set; }
        public int cuserid { get; set; }
        public string nagarids { get; set; }
    }


    public class yuvavruttasaveRequeststep
    {
        public int pkid { get; set; }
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
        public int cuserid { get; set; }
        public string yuvadesc { get; set; }
        public string yuvasangampresentmahashaakha { get; set; }
        public string yuvasangampresentmahashaakhasankalpit { get; set; }
        public string yuvasangampresentvartmantarun { get; set; }
        public string yuvasangampresentvartmantarunsankalpit { get; set; }

        public List<yuvaspeaker> yuvaspeakerList { get; set; } = new List<yuvaspeaker>();
    }

    public class yuvaspeaker
    {
        public string name { get; set; }
        public string daaitva { get; set; }
        public string annyaname { get; set; }
        public int prakarid { get; set; }
        public int gatividhid { get; set; }
        public int isannya { get; set; }
    }


    #region Shaakhaa Vistar

    public class SaveShaakhaavistarAppDataRequest
    {
        public int? PkId { get; set; }

        public int? PraantID { get; set; }

        public int? ParentBhaagID { get; set; }

        public int? ParentNagarID { get; set; }

        public int? ParentMandalID { get; set; }

        public int? ParentGraamID { get; set; }

        public int? ParentVastiID { get; set; }

        public string ShaakhaaName { get; set; }

        public string ShaakhaaNameDevNaagari { get; set; }

        public int? FrequencyID { get; set; }

        public string DaysOfWeek { get; set; }

        public string DayOfMonth { get; set; }

        public int? VayogatID { get; set; }

        public string Location { get; set; }

        public string StartTimeStr { get; set; }

        public string EndTimeStr { get; set; }

        public string Remark { get; set; }

        public bool? IsSankalpit { get; set; }

        public string SankalpAadhaar { get; set; }

        public int? SankalpAadhaarSwayamsevakID { get; set; }

        public int? SankalpAadhaarShaakhaaID { get; set; }

        public int? SankalpCompletionMonth { get; set; }

        public int? SankalpCompletionYear { get; set; }

        public bool? HasToli { get; set; }

        public bool? HasPaalak { get; set; }

        public string OtherOptionalVishay { get; set; }

        public int? OptionalShaaririkVishayID { get; set; }

        public int? ModifiedBy { get; set; }
    }

    public class GetvistarShaakhaaVruttaListForAppRequest
    {
        public Int32? ShaakhaaID { get; set; }
        public Int32? pkid { get; set; }
        public string date { get; set; }
        public Int32? appuserid { get; set; }
    }
    public class SavevistarShaakhaaVruttaForAppRequest
    {
        public Int32? pkid { get; set; }
        public string date { get; set; }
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
        public Int32? appuserid { get; set; }
        public Int32? PravasiKaryakartaCount { get; set; }
        public Int32? AnyaPravasiKaryakartaCount { get; set; }
    }

    public class getreq
    {
        public Int32? Geounitid { get; set; }
        public Int32? appuserid { get; set; }
        public Int32? isnew { get; set; }
    }


    public class shakhaadailyRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? Geounitid { get; set; }
        public Int32? vayogat { get; set; }
        public Int32? days { get; set; }
        public Int32? startyear { get; set; }
        public Int32? endyear { get; set; }
        public String date { get; set; } = string.Empty;
    }

    public class karyakramRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? Geounitid { get; set; }
        public Int32? vayogat { get; set; }
        public Int32? days { get; set; }
        public Int32? isshakha { get; set; }
        public string kname { get; set; }
    }

    public class mylvlRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? Geounitid { get; set; }
        public Int32? day { get; set; }
        public Int32? level { get; set; }
        public Int32? vayogat { get; set; }
        public Int32? istotal { get; set; }
        public string kname { get; set; }
    }

    #endregion
    public class RefreshHomeScreenNamesForAppRequest
    {
        public Int32 AppUserID { get; set; }
        public Int32? TargetGeoUnitID { get; set; }
        public string type { get; set; }
    }
    public class SearchSwayamsevak
    {
        public int AppUserID { get; set; }
        public int? GeounitId { get; set; }
        public string SearchText { get; set; }
        public string From { get; set; } = string.Empty;
    }

    public static class ShaakhaaVruttaFileType
    {
        public const string SajjanShakti = "SajjanShakti";   // marker text written in Sheet1!A1 of the Sajjan Shakti template
        public const string AnyaPrabhavi = "AnyaPrabhavi";   // marker text written in Sheet1!A1 of the AnyaPrabhavi template
    }

    public class ImportShaakhaaVruttaExcelRequest
    {
        public int AppUserID { get; set; }
        public int TargetGeoUnitID { get; set; }
        public string type { get; set; }         // "SajjanShakti" or "AnyaPrabhavi"
        public string ExcelBase64 { get; set; }  // base64 content of the uploaded .xlsx
        public string FileName { get; set; }
    }

    #region shaakha pustika

    public class createupdateshaakhapustikaRequest
    {
        public int pkid { get; set; }
        public int karyakramid { get; set; }
        public int monthno { get; set; }
        public int yearno { get; set; }
        public int cuserid { get; set; }
        public string vayogatid { get; set; }
        public string subjecttext { get; set; }
        public string filepath { get; set; }
        public string urllink { get; set; } //text
        public string filebase64 { get; set; }
        public string anyapath { get; set; }
        public string anyabase64 { get; set; }
    }

    public class getshaakhapustikalistRequest
    {
        public int cuserid { get; set; }
        public int geounitid { get; set; }
        public int karyakramid { get; set; }
        public int monthno { get; set; }
        public int yearno { get; set; }
        public int vayogatid { get; set; }
    }

    public class offlineshaakhapustikaRequest
    {
        public int cuserid { get; set; }
        public string date { get; set; }
    }

    public class syncshaaandvistarvruttadataRequest
    { 
        public List<vrutta> shaakhavistarvruttaList { get; set; } = new List<vrutta>();
        public List<vrutta> shaakhavruttaList { get; set; } = new List<vrutta>();
    }

    public class vrutta
    {
        public Int32? UniqueKey { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? ShaakhaaID { get; set; }
        public Int32 pkid { get; set; } //vistarshaakhaid
        public string VruttaDate { get; set; }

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

        public Boolean? IsDoneDeepBreathing { get; set; }
        public Boolean? IsDoneDandaPrahaar { get; set; }
        public Boolean? IsDoneSooryaNamaskaar { get; set; }
        public Boolean? IsDoneSanchalanAbhyaas { get; set; }
        public Boolean? IsDoneSaanghikGeet { get; set; }
        public Boolean? IsDoneAmrutaVachan { get; set; }
        public Boolean? IsDoneSubhaashit { get; set; }

        public Boolean? IsOptionalShaaririk { get; set; }
        public Boolean? IsOptionalOther { get; set; }
        public string Remark { get; set; }

        public int ModifiedBy { get; set; }

        public Int32? PravasiKaryakartaCount { get; set; }
        public Int32? AnyaPravasiKaryakartaCount { get; set; }

        public Int32? BoudhikDaysId { get; set; }
        public string SewaDaysId { get; set; }
        public string AnyaBoudhikDays { get; set; }

        public Boolean? IsDoneUrdhvapad { get; set; }
        public Boolean? IsDoneBoodhKatha { get; set; }
        public Boolean? IsDoneBoudhikDays { get; set; }
        public Boolean? IsDoneSewaDays { get; set; }
    }

    #endregion

    public class edownloadRequest
    {
        public int cuserid { get; set; }
        public int geounitid { get; set; } 
        public int status { get; set; } 
    }

    public class efdownloadRequest
    {
        public int cuserid { get; set; }
        public int sajjanAnyaId { get; set; }
        public int sajjanAnyaType { get; set; }
    }

    public class deletesajjanshaktiAnyaprabhavilokamRequest
    {
        public string sajjanshaktiID { get; set; }
        public string anyaprabhavilokamid { get; set; }
    }


    public class updatesajjan
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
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
        public int? isfemale { get; set; }
        public string samparkasutraMobileNumber { get; set; }
    }

    public class updateAnyaprabhavilokam
    {
        public int? pkid { get; set; }
        public int? vastiid { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string doorabhaash { get; set; }
        public int? shreneeid { get; set; }
        public int? upshreneeid { get; set; }
        public int? NagarID { get; set; }
        public int? upshreneeid2 { get; set; }
        public int? visheshid { get; set; }
        public int? prabhaavkshetrid { get; set; }
        public string Anyavisesamahiti { get; set; }
        public int? samparksthitiid { get; set; }
        public string Samparkasutranav { get; set; }
        public string otherupshrenee { get; set; }
        public string otherupshrenee2 { get; set; }
        public string othervishesh { get; set; }
        public string selectedDropdownValueName { get; set; }
        public string selectedDropdownValueName1 { get; set; }
        public string selectedDropdownValueName2 { get; set; }
        public string selectedDropdownValueName3 { get; set; }
        public string selectedDropdownValueName4 { get; set; }
        public string selectedDropdownValueName5 { get; set; }
        public int? isactive { get; set; }
        public string samparkaSutraDoorbhash { get; set; }
        public int? isfemale { get; set; }
    }


    public class checkuserstatusRequest
    {
        public String MobileNumber { get; set; }
        public String Password { get; set; }       
    }


    public class changeGeoForSajjanAnyaRequest
    {
        public int AppUserID { get; set; }
        public String selectedSajjanIds { get; set; }
        public String selectedAnyaIds { get; set; }
        public int vastiGramId { get; set; }
    }

    public class checkmobilenoexitsRequest
    {
        public int AppUserID { get; set; }
        public String mobilno { get; set; } 
        public Int32? geoid { get; set; }
    }

}