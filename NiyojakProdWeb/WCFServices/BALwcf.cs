using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NiyojakProdWeb
{
    public class BALwcf
    {
    }

    public class PraantMasterBALwcf
    {
        public Int32 PraantID { get; set; }
        public String PraantCode { get; set; }
        public String PraantName { get; set; }
        public Int32? PasswordExpiryDayCount { get; set; }
    }

    public class AppVersionBALwcf
    {
        public String VersionNumber { get; set; }
        public String BuildNumber { get; set; }
    }

    public class StaticMasterBALwcf
    {
        public Int32 StaticID { get; set; }
        public Int32 PraantID { get; set; }
        public String EntityType { get; set; }
        public String Code { get; set; }
        public String CodeForDisplay { get; set; }

        public String showAnnualBaithak { get; set; }
        public String myear { get; set; }
        public Int32? DisplaySequence { get; set; }

        public Int32? ViewOnly { get; set; }

        public String CodeForDisplayEnglish { get; set; }
        public String CodeForDisplayMarathi { get; set; }
        public String CodeForDisplayHindi { get; set; }

    }

    public class StateMasterBALwcf
    {
        public Int32 StateID { get; set; }
        public String GSTStateCode { get; set; }
        public String Code { get; set; }
        public String StateName { get; set; }

        public String StateNameEnglish { get; set; }
        public String StateNameMarathi { get; set; }
        public String StateNameHindi { get; set; }
    }

    public class DistrictMasterBALwcf
    {
        public Int32? PraantID { get; set; }
        public Int32? StateID { get; set; }
        public Int32? DistrictID { get; set; }
        public String DistrictName { get; set; }
        public Boolean? IsInPraant { get; set; }
    }

    public class LevelMasterBALwcf
    {
        public Int32 LevelID { get; set; }
        public Int32 PraantID { get; set; }
        public String LevelName { get; set; }
        public Int32? Hierarchy { get; set; }
        public String NameForDisplay { get; set; }

        public String LevelEnglish { get; set; }
        public String LevelMarathi { get; set; }
        public String LevelHindi { get; set; }
    }

    public class GeoUnitMasterBALwcf
    {
        public Int32 GeoUnitID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? issankalpit { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? LevelID { get; set; }
        public String LevelName { get; set; }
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
        public Int32? canEdit { get; set; }
        public Int32? ParentUpaNagarID { get; set; }
        public Int32? isnew { get; set; }
        public Int32? anya { get; set; }
        public Boolean? HasGraaminKshetra { get; set; }

        public String GeoUnitNameEnglish { get; set; }
        public String GeoUnitNameMarathi { get; set; }
        public String GeoUnitNameHindi { get; set; }

    }

    public class GatividhiMasterBALwcf
    {
        public Int32 GatividhiID { get; set; }
        public Int32 PraantID { get; set; }
        public String GatividhiName { get; set; }
        public String GatividhiNameHindi { get; set; }
        public String GatividhiNameMarathi { get; set; }
        public String GatividhiNameEnglish { get; set; }
    }

    public class AayaamMasterBALwcf
    {
        public Int32 AayaamID { get; set; }
        public Int32 PraantID { get; set; }
        public String AayaamName { get; set; }
        public String AayaamNameHindi { get; set; }
        public String AayaamNameMarathi { get; set; }
        public String AayaamNameEnglish { get; set; }
    }

    public class DaayitvaMasterBALwcf
    {
        public Int32 DaayitvaID { get; set; }
        public Int32 PraantID { get; set; }
        public String DaayitvaName { get; set; }
        public Int32? DaayitvaForID { get; set; }
        public String DaayitvaForCode { get; set; }
        public Int32? levelid { get; set; }
        public String trail { get; set; }
        public String DaayitvaNameHindi { get; set; }
        public String DaayitvaNameMarathi { get; set; }
        public String DaayitvaNameEnglish { get; set; }
    }

    public class EducationUniversityBALwcf
    {
        public Int32 EducationUniversityID { get; set; }
        public Int32 PraantID { get; set; }
        public String UniversityName { get; set; }
        public Boolean IsForDistanceLearning { get; set; }
    }

    public class EducationInstitutionBALwcf
    {
        public Int32 EducationInstitutionID { get; set; }
        public Int32 EducationUniversityID { get; set; }
        public Int32 PraantID { get; set; }
        public String InstitutionName { get; set; }
    }

    public class EducationProgramBALwcf
    {
        public Int32 EducationProgramID { get; set; }
        public Int32 PraantID { get; set; }
        public Int32 EducationUniversityID { get; set; }
        public String ProgramName { get; set; }
    }

    public class EducationCourseBALwcf
    {
        public Int32 EducationCourseID { get; set; }
        public Int32 PraantID { get; set; }
        public Int32 EducationUniversityID { get; set; }
        public String CourseName { get; set; }
    }

    public class UserDetailBALwcf
    {
        public Int32 SwayamsevakID { get; set; }
        public Int32 PraantID { get; set; }
        public String FullName { get; set; }
        public String MobileNumber { get; set; }
        public String Email { get; set; }
        public DateTime? BirthDate { get; set; }
        public Int32? PreferredLanguageID { get; set; }
        public String PreferredLanguageCode { get; set; }
        public Int32? LinkedVastiID { get; set; }
        public String LinkedVastiName { get; set; }
        public Int32? LinkedGraamID { get; set; }
        public String LinkedGraamName { get; set; }
        public Int32? LinkedShaakhaaID { get; set; }
        public String LinkedShaakhaaName { get; set; }
        public Int32? DaayitvaID { get; set; }
        public String DaayitvaName { get; set; }
        public String DaayitvaNameforshow { get; set; }
        public Int32? LevelID { get; set; }
        public String LevelName { get; set; }
        public Int32? SwayamsevakDaayitvaID { get; set; }
        public Int32? DaayitvaGeoUnitID { get; set; }
        public String DaayitvaGeoUnitName { get; set; }
        public Int32? DaayitvaStartYear { get; set; }
        public String LinkedGeoUnitHierarchy { get; set; }
        public Boolean? IsFirstLogin { get; set; }
        public DateTime? LastLoginTimeStamp { get; set; }
        public String LastLoginTimeStampStr { get; set; }
        public DateTime? DataUpdatedTimeStamp { get; set; }
        public String DataUpdatedTimeStampStr { get; set; }
        public Boolean? IsPravaasiKaaryakartaa { get; set; }
        public Boolean? otpuser { get; set; }
        public Boolean? CanUseApp { get; set; }
        public Boolean? can_edit { get; set; }
        public Int32? isvistaruser { get; set; }
        public Int32? showpustika { get; set; }
        public String vayogatame { get; set; }
        public Int32? vayogatid { get; set; }
    }

    public class SwayamsevakForAppGridBALwcf
    {
        public Int32? SwayamsevakID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? IsPravaasiDaayitva { get; set; }
        public String FullName { get; set; }
        public String MobileNumber { get; set; }
        public String Email { get; set; }
        public Boolean? CanUseApp { get; set; }
        public Boolean? can_edit { get; set; }
        public Int32? PreferredLanguageID { get; set; }
        public String PreferredLanguageCode { get; set; }
        public String SansthaaName { get; set; }
        public Int32? SwayamsevakDaayitvaID { get; set; }
        public Int32? DaayitvaGeoUnitID { get; set; }
        public String DaayitvaGeoUnitName { get; set; }
        public Int32? DaayitvaID { get; set; }
        public String DaayitvaName { get; set; }
        public Int32? LevelID { get; set; }
        public String LevelName { get; set; }
        public Int32? DaayitvaStartYear { get; set; }
        public String GatividhiName { get; set; }
        public String AayaamName { get; set; }
        public String vastigram { get; set; }
        public String shaakha { get; set; }
        public String DaayitvaCode { get; set; }

        public double percentage { get; set; }

        public List<pendindpoints> pendindpoints { get; set; }
    }

    public class pendindpoints
    {
        public String module { get; set; }
        public List<string> pkeys { get; set; }

    }



    public class tempdto
    {
        public Int32? pkmoduleid { get; set; }
        public String modulename { get; set; }
        public Int32? fkmoduleid { get; set; }
        public String keyname { get; set; }
        public Int32? id { get; set; }
    }

    public class DaayitvaDataAsString
    {
        public Int32? DaayitvaForID { get; set; }
        public String DaayitvaForCode { get; set; }
        public String DaayitvaForCodeDisplay { get; set; }
        public Int32? DaayitvaDataID { get; set; }
        public Int32? iscurrent { get; set; }
        public String StringValue { get; set; }
    }

    public class SwayamsevakDaayitvaPageData
    {
        public Int32 SwayamsevakID { get; set; }
        public String MaxPastDaayitva { get; set; }
        public Int32? MaxPastDaayitvaFromYear { get; set; }
        public Int32? MaxPastDaayitvaToYear { get; set; }
        public Boolean? HasBeenVistaarak { get; set; }
        public Int32? VistaarakWeekCount { get; set; }
        public Int32? VistaarakMonthCount { get; set; }
        public Int32? VistaarakYearCount { get; set; }
        public Boolean? HasBeenPrachaarak { get; set; }
        public Int32? PrachaarakYearCount { get; set; }
        public String MaxDaayitvaWhenPrachaarak { get; set; }
        public List<DaayitvaDataAsString> DaayitvaDataList { get; set; }

    }
    public class SwayamsevakDaayitvaBALwcf
    {
        public Int32? SwayamsevakDaayitvaID { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? DaayitvaID { get; set; }
        public String DaayitvaName { get; set; }
        public Int32? LevelID { get; set; }
        public String LevelName { get; set; }
        public Int32? DaayitvaGeoUnitID { get; set; }
        public String DaayitvaGeoUnitName { get; set; }
        public Int32? GatividhiID { get; set; }
        public String GatividhiName { get; set; }
        public Int32? AayaamID { get; set; }
        public String AayaamName { get; set; }
        public Int32? StartYear { get; set; }
        public Int32? EndYear { get; set; }
        public Int32? Daayitvashreeni { get; set; }
        public Int32? DaayitvaVayogat { get; set; }
        public Boolean? IsCurrent { get; set; }
        public String anyamahiti { get; set; }
    }

    public class SwayamsevakOtherDaayitvaBALwcf
    {
        public Int32? SwayamsevakOtherDaayitvaID { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? SanghaPreritSansthaaID { get; set; }
        public String SanghaPreritSansthaaName { get; set; }
        public String SocialOrganizationName { get; set; }
        public String Designation { get; set; }
        public String Remark { get; set; }
        public Int32? StartYear { get; set; }
        public Int32? EndYear { get; set; }
        public Boolean? IsCurrent { get; set; }
        public String AreaOfOperationIDs { get; set; }
        public Int32? MainAreaOfOperationID { get; set; }
        public String anyamahiti { get; set; }
    }

    public class SwayamsevakMasterBALwcf
    {
        public Int32 SwayamsevakID { get; set; }
        public Int32 PraantID { get; set; }

        public String FullName { get; set; }
        public String MobileNumber { get; set; }
        public String Email { get; set; }
        public Int32? LinkedGeoUnitID { get; set; }
        public Int32? LinkedShaakhaaID { get; set; }
        public Int32? PreferredLanguageID { get; set; }
        public String PreferredLanguageCode { get; set; }
    }

    public class ShaakhaaToliSadasya
    {
        public Int32? SwayamsevakID { get; set; }
        public String FullName { get; set; }
        public String MobileNumber { get; set; }
        public String DaayitvaName { get; set; }
        public Int32? StartYear { get; set; }
    }
    public class SwayamsevakBasicInfoBALwcf
    {
        public Int32 SwayamsevakID { get; set; }
        public Int32 PraantID { get; set; }
        public String FullName { get; set; }
        public String MobileNumber { get; set; }
        public String BirthDateStr { get; set; }
        public String Email { get; set; }
        public Int32? LinkedGeoUnitID { get; set; }
        public String LinkedGeoUnitName { get; set; }
        public Int32? LinkedShaakhaaID { get; set; }
        public String LinkedShaakhaaName { get; set; }
        public Int32? PreferredLanguageID { get; set; }
        public String PreferredLanguageCode { get; set; }
        public Boolean? CanUseApp { get; set; } 
        public String DaayitvaName { get; set; }
        public String occupation { get; set; }
        public String sanghashikshan { get; set; }


        public string CanUseNiyojakApp { get; set; }
        public string DaayitvaGeoUnitName { get; set; }
        public string LevelName { get; set; }
        public string DaayitvaStartYear { get; set; }
        public string AayaamName { get; set; }
        public string GatividhiName { get; set; }
        public string CurrentAddressLine1 { get; set; }
        public string CurrentAddressLine2 { get; set; }
        public string CurrentGraamName { get; set; }
        public string CurrentPostOffice { get; set; }
        public string CurrentCity { get; set; }
        public string CurrentPinCode { get; set; }
        public string CurrentDistrict { get; set; }
        public string CurrentState { get; set; }
        public string PermanentAddressLine1 { get; set; }
        public string PermanentAddressLine2 { get; set; }
        public string PermanentGraamName { get; set; }
        public string PermanentPostOffice { get; set; }
        public string PermanentCity { get; set; }
        public string permanttDistrict { get; set; }
        public string PermanentState { get; set; }
        public string PermanentPinCode { get; set; }
        public string SecondaryMobileNumber { get; set; }
        public string OfficephoneNumber { get; set; }
        public string HomePhoneNumber { get; set; }
        public string WhatsAppNumber { get; set; }
        public string SecondaryEmail { get; set; }
        public string TwitterHandle { get; set; }
        public string InstagramHandle { get; set; }
        public string KooHandle { get; set; }
        public string IsPratidnyit { get; set; }
        public string PratidnyaYear { get; set; }
        public string GanaveshComplete { get; set; }
        public string HasCap { get; set; }
        public string HasShirt { get; set; }
        public string HasPant { get; set; }
        public string HasBelt { get; set; }
        public string HasShoes { get; set; }
        public string HasSocks { get; set; }
        public string HasDanda { get; set; }
        public string Has2WVehicle { get; set; }
        public string Has3WVehicle { get; set; }
        public string Has4WVehicle { get; set; }
        public string HasVehicleDriver { get; set; }
        public string BloodGroup { get; set; }
        public string MotherTongue { get; set; }
        public string BirthDate { get; set; }
        public string SanghaPraveshYear { get; set; }
        public string FacebookUsage { get; set; }
        public string KooUsage { get; set; }
        public string InstagramUsage { get; set; }
        public string Education { get; set; }
        public string ShaakhaaSanchaalanExperience { get; set; }
        public string SanghaPreritSansthaaName { get; set; }
        public string SanghaPreritSansthaaDesignation { get; set; }
        public string Remark { get; set; }
        public string OtherSocialOrganizationName { get; set; }
        public string OtherSocialOrganizationRemark { get; set; }
        public string PraathamikYear { get; set; }
        public string PrathamVarshaYear { get; set; }
        public string DwitiyaVarshaYear { get; set; }
        public string TrutiyaVarshaYear { get; set; }
        public string YearsAsPraathamikShikshak { get; set; }
        public string vanshi { get; set; }
        public string vanshiRachanaaCount { get; set; }
        public string vanshiLipi { get; set; }
        public string venu { get; set; }
        public string venuRachanaaCount { get; set; }
        public string venuLipi { get; set; }
        public string aanak { get; set; }
        public string aanakRachanaaCount { get; set; }
        public string aanakLipi { get; set; }
        public string shanka { get; set; }
        public string shankaRachanaaCount { get; set; }
        public string shankaLipi { get; set; }
        public string nagganga { get; set; }
        public string naggangaRachanaaCount { get; set; }
        public string naggangaLipi { get; set; }
        public string turya { get; set; }
        public string turyaVaadyaRachanaaCount { get; set; }
        public string turyaLipi { get; set; }
        public string swarada { get; set; }
        public string swaradaRachanaaCount { get; set; }
        public string swaradaLipi { get; set; }
        public string gomukha { get; set; }
        public string gomukhaRachanaaCount { get; set; }
        public string gomukhaLipi { get; set; }
        public string EducationUniversityName { get; set; }
        public string EducationInstitutionName { get; set; }
        public string EducationStandardName { get; set; }
        public string EducationProgramName { get; set; }
        public string EducationCourseName { get; set; }
        public string EducationExpectedCompletionYear { get; set; }
        public string GovernmentDepartment { get; set; }
        public string OrganizationName { get; set; }
        public string IndustryVertical { get; set; }
        public string Designation { get; set; }
        public string OfficeLocation { get; set; }
        public string WeeklyOffDayIDs { get; set; }
        public string OfficeTimingFrom { get; set; }
        public string OfficeTimingTo { get; set; }
        public string OrganizationAtRetirement { get; set; }
        public string DepartmentAtRetirement { get; set; }

    }



    public class SwayamsevakOtherInfoBALwcf
    {
        public Int32? SwayamsevakOtherInfoID { get; set; }
        public Int32 SwayamsevakID { get; set; }
        public Int32 PraantID { get; set; }
        public Int32? AddressID { get; set; }
        public String CurrentAddressLine1 { get; set; }
        public String CurrentAddressLine2 { get; set; }
        public String CurrentGraamName { get; set; }
        public String CurrentPostOffice { get; set; }
        public Int32? CurrentDistrictID { get; set; }
        public String CurrentDistrictName { get; set; }
        public String CurrentPinCode { get; set; }
        public Int32? CurrentStateID { get; set; }
        public String CurrentStateName { get; set; }
        public String PermanentAddressLine1 { get; set; }
        public String PermanentAddressLine2 { get; set; }
        public String PermanentGraamName { get; set; }
        public String PermanentPostOffice { get; set; }
        public Int32? PermanentDistrictID { get; set; }
        public String PermanentDistrictName { get; set; }
        public String PermanentPinCode { get; set; }
        public Int32? PermanentStateID { get; set; }
        public String PermanentStateName { get; set; }
        public Int32? BloodGroupID { get; set; }
        public String BloodGroupCode { get; set; }
        public Int32? MotherTongueID { get; set; }
        public String MotherTongueCode { get; set; }
        public DateTime? BirthDate { get; set; }
        public String BirthDateStr { get; set; }
        public Int32? SanghaPraveshYear { get; set; }
        public String FacebookUsage { get; set; }
        public String TwitterUsage { get; set; }
        public String KooUsage { get; set; }
        public String InstagramUsage { get; set; }
        public Boolean? IsPratidnyit { get; set; }
        public Int32? PratidnyaYear { get; set; }
        public Boolean? IsGanaveshComplete { get; set; }
        public Boolean? HasCap { get; set; }
        public Boolean? HasShirt { get; set; }
        public Boolean? HasPant { get; set; }
        public Boolean? HasBelt { get; set; }
        public Boolean? HasShoes { get; set; }
        public Boolean? HasSocks { get; set; }
        public Boolean? HasDanda { get; set; }
        public Boolean? HasShaakhaaSanchaalanExperience { get; set; }
        public Boolean? HasBaalShaakhaaExperience { get; set; }
        public Boolean? HasTarunVidyaarthiShaakhaaExperience { get; set; }
        public Boolean? HasTarunVyavasaayeeShaakhaaExperience { get; set; }
        public Boolean? HasProudhaVyavasaayeeShaakhaaExperience { get; set; }
        public Int32? ShaakhaaExperienceYearID { get; set; }
        public String ShaakhaaExperienceYearCode { get; set; }
        public Boolean? HasShaakhaaOpeningExperience { get; set; }
        public Boolean? HasBaalShaakhaaOpeningExperience { get; set; }
        public Boolean? HasTarunVidyaarthiShaakhaaOpeningExperience { get; set; }
        public Boolean? HasTarunVyavasaayeeShaakhaaOpeningExperience { get; set; }
        public Boolean? HasProudhaVyavasaayeeShaakhaaOpeningExperience { get; set; }
        public Boolean? haveDesiGai { get; set; }

        public Boolean? Has2WVehicle { get; set; }
        public Boolean? Has3WVehicle { get; set; }
        public Boolean? Has4WVehicle { get; set; }
        public Boolean? HasVehicleDriver { get; set; }
        public String AreaOfInterestIDs { get; set; }
        public String AreaOfExpertiseIDs { get; set; }
        public String SecondaryMobileNumber { get; set; }
        public String OfficePhoneNumber { get; set; }
        public String HomePhoneNumber { get; set; }
        public String WhatsAppNumber { get; set; }
        public String SecondaryEmail { get; set; }
        public String FacebookPage { get; set; }
        public String TwitterHandle { get; set; }
        public String InstagramHandle { get; set; }
        public String KooHandle { get; set; }
        public String MaxDaayitva { get; set; }
        public Boolean? HasBeenVistaarak { get; set; }
        public Boolean? HasBeenPrachaarak { get; set; }
        public Int32? VistaarakWeekCount { get; set; }
        public Int32? VistaarakMonthCount { get; set; }
        public Int32? VistaarakYearCount { get; set; }
        public Int32? PrachaarakYearCount { get; set; }
        public Int32? swayamsevakShaakhaaFreq { get; set; }
        public Int32? desiGaiCount { get; set; }
        public String jagaranPatrikaTypes { get; set; }
        public String anyaAreasOfInterest { get; set; }
        public String anyaAreasOfExpertise { get; set; }
        public String Email { get; set; }
        public String otherInfoDesc { get; set; }
    }

    public class SwayamsevakSanghaShikshanBALwcf
    {
        public Int32? SwayamsevakSanghaShikshanID { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? PraathamikYear { get; set; }
        public Int32? PrarambhikYear { get; set; }
        public Int32? PrathamVarshaYear { get; set; }
        public Int32? DwitiyaVarshaYear { get; set; }
        public Int32? TrutiyaVarshaYear { get; set; }
        public Int32? YearsAsPraathamikShikshak { get; set; }
        public Int32? YearsAsPrathamVarshaShikshak { get; set; }
        public Int32? YearsAsDwitiyaVarshaShikshak { get; set; }
        public Int32? YearsAsTrutiyaVarshaShikshak { get; set; }
    }

    public class SwayamsevakAllGhoshVishayBALwcf
    {
        public Int32 SwayamsevakID { get; set; }
        public String VanshiFamiliarity { get; set; }
        public Int32? VanshiRachanaaCount { get; set; }
        public Boolean? VanshiIsUnderstandLipi { get; set; }

        public String VenuFamiliarity { get; set; }
        public Int32? VenuRachanaaCount { get; set; }
        public Boolean? VenuIsUnderstandLipi { get; set; }

        public String AanakFamiliarity { get; set; }
        public Int32? AanakRachanaaCount { get; set; }
        public Boolean? AanakIsUnderstandLipi { get; set; }

        public String ShankhaFamiliarity { get; set; }
        public Int32? ShankhaRachanaaCount { get; set; }
        public Boolean? ShankhaIsUnderstandLipi { get; set; }

        public String NaagaangaFamiliarity { get; set; }
        public Int32? NaagaangaRachanaaCount { get; set; }
        public Boolean? NaagaangaIsUnderstandLipi { get; set; }

        public String TuryaFamiliarity { get; set; }
        public Int32? TuryaRachanaaCount { get; set; }
        public Boolean? TuryaIsUnderstandLipi { get; set; }

        public String SwaradaFamiliarity { get; set; }
        public Int32? SwaradaRachanaaCount { get; set; }
        public Boolean? SwaradaIsUnderstandLipi { get; set; }

        public String GomukhaFamiliarity { get; set; }
        public Int32? GomukhaRachanaaCount { get; set; }
        public Boolean? GomukhaIsUnderstandLipi { get; set; }
    }

    public class SwayamsevakGhoshVishayBALwcf
    {
        public Int32? SwayamsevakGhoshVishayID { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? VaadyaID { get; set; }
        public String VaadyaCode { get; set; }
        public Int32? VaadyaFamiliarity { get; set; }
        public Int32? RachanaaCount { get; set; }
        public Boolean? IsUnderstandLipi { get; set; }
    }

    public class SwayamsevakAllShaaririkVishayBALwcf
    {
        public Int32 SwayamsevakID { get; set; }
        public String DandaFamiliarity { get; set; }
        public String NiyuddhaFamiliarity { get; set; }
        public String YogaasanFamiliarity { get; set; }
        public String YogaChaapFamiliarity { get; set; }
        public String PadaVinyaasFamiliarity { get; set; }
        public String DandaYuddhaFamiliarity { get; set; }
    }
    public class SwayamsevakShaaririkVishayBALwcf
    {
        public Int32? SwayamsevakShaaririkVishayID { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? ShaaririkVishayID { get; set; }
        public String ShaaririkVishayCode { get; set; }
        public Int32? VishayFamiliarity { get; set; }
    }

    public class SwayamsevakShaaririkGhoshBALwcf
    {
        public List<SwayamsevakShaaririkVishayBALwcf> ListShaaririkVishay { get; set; }
        public List<SwayamsevakGhoshVishayBALwcf> ListGhoshVishay { get; set; }
    }

    public class SwayamsevakOccupationBALwcf
    {
        public Int32? SwayamsevakOccupationID { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? OccupationCategoryID { get; set; }
        public String OccupationCategoryCode { get; set; }
        public Int32? EducationUniversityID { get; set; }
        public String EducationUniversityName { get; set; }
        public Int32? EducationInstitutionID { get; set; }
        public String EducationInstitutionName { get; set; }
        public Int32? EducationStandardID { get; set; }
        public String EducationStandardName { get; set; }
        public Int32? EducationProgramID { get; set; }
        public String EducationProgramName { get; set; }
        public Int32? EducationCourseID { get; set; }
        public String EducationCourseName { get; set; }
        public Int32? EducationExpectedCompletionYear { get; set; }
        public String SchoolJuniorCollegeName { get; set; }
        public String JuniorCollegeProgramName { get; set; }
        public String GovernmentDepartment { get; set; }
        public String Designation { get; set; }
        public String OfficeLocation { get; set; }
        public String WeeklyOffDayIDs { get; set; }
        public Int32? WeeklyOffCycleID { get; set; }
        public Boolean? IsShiftDuty { get; set; }
        public String OfficeTimingFrom { get; set; }
        public String OfficeTimingTo { get; set; }
        public String IndustryVertical { get; set; }
        public String OrganizationName { get; set; }
        public String OrganizationAtRetirement { get; set; }
        public String DesignationAtRetirement { get; set; }
        public String DepartmentAtRetirement { get; set; }
        public String Education { get; set; }
        public Int32? pracharakYear { get; set; }
        public String currentCenter { get; set; }
        public Int32? fulltimeYear { get; set; }
        public String fulltimeCurrentCenter { get; set; }
        public Int32? vistarakYear { get; set; }
        public String vistarakCurrentCenter { get; set; }


    }

    public class SwayamsevakFullDetailBALwcf
    {

        public SwayamsevakBasicInfoBALwcf BasicInfo { get; set; }
        public SwayamsevakOtherInfoBALwcf OtherInfo { get; set; }
        public SwayamsevakSanghaShikshanBALwcf SanghaShikshan { get; set; }
        public SwayamsevakAllShaaririkVishayBALwcf AllShaaririkVishay { get; set; }
        public SwayamsevakShaaririkVishayBALwcf ShaaririkVishay { get; set; }
        public SwayamsevakAllGhoshVishayBALwcf AllGhoshVishay { get; set; }
        public SwayamsevakGhoshVishayBALwcf GhoshVishay { get; set; }
        public SwayamsevakOccupationBALwcf Occupation { get; set; }
        public SwayamsevakDaayitvaBALwcf CurrentDaayitva { get; set; }

    }

    public class pagination
    {
        public string noofpages { get; set; }
    }

    public class SwayamsevakFullDetailBALwcfforexcel
    {
        public pagination noofpage { get; set; }
        public SwayamsevakBasicInfoBALwcf BasicInfo { get; set; }
        public SwayamsevakOtherInfoBALwcf OtherInfo { get; set; }
        public SwayamsevakSanghaShikshanBALwcf SanghaShikshan { get; set; }
        public SwayamsevakAllShaaririkVishayBALwcf AllShaaririkVishay { get; set; }
        public SwayamsevakShaaririkVishayBALwcf ShaaririkVishay { get; set; }
        public SwayamsevakAllGhoshVishayBALwcf AllGhoshVishay { get; set; }
        public SwayamsevakGhoshVishayBALwcf GhoshVishay { get; set; }
        public SwayamsevakOccupationBALwcf Occupation { get; set; }
        public SwayamsevakDaayitvaBALwcf CurrentDaayitva { get; set; }

    }

    public class JoinRSSStatusHistoryBALwcf
    {
        public Int32 JoinRSSStatusHistoryID { get; set; }
        public Int32 JoinRSSID { get; set; }
        public Int32 PraantID { get; set; }
        public Int32? StatusID { get; set; }
        public String StatusCode { get; set; }
        public String StatusRemark { get; set; }
        public DateTime? StatusDate { get; set; }
        public String StatusDateStr { get; set; }
        public String FullName { get; set; }
        public String MobileNumber { get; set; }

    }

    public class JoinRSSBALwcf
    {
        public Int32? JoinRSSID { get; set; }
        public Int32? PraantID { get; set; }
        public String Name { get; set; }
        public String MobileNumber { get; set; }
        public String Email { get; set; }
        public String Address { get; set; }
        public Int32? GenderID { get; set; }
        public String GenderCode { get; set; }
        public String CityName { get; set; }
        public String DistrictName { get; set; }
        public String StateName { get; set; }
        public String Country { get; set; }
        public String Age { get; set; }
        public String Occupation { get; set; }
        public String Remark { get; set; }
        public DateTime? JoiningDate { get; set; }
        public String JoiningDateStr { get; set; }  // yyyy-MM-dd format
        public Int32? BhaagID { get; set; }
        public String BhaagName { get; set; }
        public Int32? ShaharID { get; set; }
        public String ShaharName { get; set; }
        public Int32? NagarID { get; set; }
        public String NagarName { get; set; }
        public Int32? StatusID { get; set; }
        public String StatusCode { get; set; }
        public DateTime? StatusDate { get; set; }
        public String StatusDateStr { get; set; }  // yyyy-MM-dd format
        public String StatusRemark { get; set; }
        public String JRSRemark { get; set; }
        public Int32? isSwayamsevak { get; set; }
        public List<JoinRSSStatusHistoryBALwcf> ListStatusHistory { get; set; }
    }

    public class SewaVastiMasterBALwcf
    {
        public Int32 SewaVastiID { get; set; }
        public Int32 PraantID { get; set; }
        public Int32? BhaagID { get; set; }
        public String BhaagName { get; set; }
        public Int32? ShaharID { get; set; }
        public String ShaharName { get; set; }
        public Int32? NagarID { get; set; }
        public String NagarName { get; set; }
        public String SewaVastiName { get; set; }
        public String Population { get; set; }
        public String NecessarySewaTypeIDs { get; set; }
        public String Remark { get; set; }

        public Int32? MahaanagarID { get; set; }
        public Int32? VibhaagID { get; set; }
        public String MandalID { get; set; }
        public String GraamID { get; set; }
        public Int32? VastiID { get; set; }
        public String MahaanagarName { get; set; }
        public String VibhaagName { get; set; }
        public String MandalName { get; set; }
        public String VastiName { get; set; }
        public String GraamName { get; set; }
    }

    public class ShaakhaaMasterBALwcf
    {
        public Int32 ShaakhaaID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? isnew { get; set; }
        public Int32? IsAnya { get; set; }
        public Int32? pkid { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public String GeoUnitNameDevNaagari { get; set; }
        public Int32? FrequencyID { get; set; }
        public String FrequencyCode { get; set; }
        public String DaysOfWeek { get; set; }
        public String DayNamesOfWeek { get; set; }
        public String DayOfMonth { get; set; }
        public Int32? VayogatID { get; set; }
        public String VayogatCode { get; set; }
        public String Location { get; set; }
        public String StartTimeStr { get; set; }
        public String EndTimeStr { get; set; }
        public String Remark { get; set; }
        public Boolean? IsSankalpit { get; set; }
        public String SankalpAadhaar { get; set; }
        public Int32? SankalpAadhaarSwayamsevakID { get; set; }
        public String SankalpAadhaarSwayamsevakName { get; set; }
        public Int32? SankalpAadhaarShaakhaaID { get; set; }
        public String SankalpAadhaarShaakhaaName { get; set; }
        public Int32? SankalpCompletionMonth { get; set; }
        public Int32? SankalpCompletionYear { get; set; }
        public Boolean? HasToli { get; set; }
        public Boolean? HasPaalak { get; set; }
        public Int32? OptionalShaaririkVishayID { get; set; }
        public String OptionalShaaririkVishayCode { get; set; }
        public String OtherOptionalVishay { get; set; }
        public Double? ShaakhaaLatitude { get; set; }
        public Double? ShaakhaaLongitude { get; set; }
        public String KaaryavaahName { get; set; }
        public String KaaryavaahMobileNumber { get; set; }
        public String SahaKaaryavaahName { get; set; }
        public String SahaKaaryavaahMobileNumber { get; set; }
        public String trail { get; set; }
        public Int32? ParentVastiID { get; set; }
        public Int32? ParentGraamID { get; set; }
        public Int32? ParentMandalID { get; set; }
        public Int32? ParentShaharID { get; set; }
        public Int32? ParentNagarID { get; set; }
        public Int32? ParentBhaagID { get; set; }
        public Int32? parentVibhaagID { get; set; }



        //public String Sankalp1Aadhaar { get; set; }
        //public Int32? Sankalp1AadhaarSwayamsevakID { get; set; }
        //public String Sankalp1AadhaarSwayamsevakName { get; set; }
        //public Int32? Sankalp1AadhaarShaakhaaID { get; set; }
        //public String Sankalp1AadhaarShaakhaaName { get; set; }

        //public String Sankalp2Aadhaar { get; set; }
        //public Int32? Sankalp2AadhaarSwayamsevakID { get; set; }
        //public String Sankalp2AadhaarSwayamsevakName { get; set; }
        //public Int32? Sankalp2AadhaarShaakhaaID { get; set; }
        //public String Sankalp2AadhaarShaakhaaName { get; set; }

        //public String Sankalp3Aadhaar { get; set; }
        //public Int32? Sankalp3AadhaarSwayamsevakID { get; set; }
        //public String Sankalp3AadhaarSwayamsevakName { get; set; }
        //public Int32? Sankalp3AadhaarShaakhaaID { get; set; }
        //public String Sankalp3AadhaarShaakhaaName { get; set; }

        //public Int32? Sankalp1CompletionMonth { get; set; }
        //public Int32? Sankalp1CompletionYear { get; set; }

        //public Int32? Sankalp2CompletionMonth { get; set; }
        //public Int32? Sankalp2CompletionYear { get; set; }

        //public Int32? Sankalp3CompletionMonth { get; set; }
        //public Int32? Sankalp3CompletionYear { get; set; }
    }

    public class ShaakhaaVruttaBALwcf
    {
        public Int32 ShaakhaaVruttaID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? ShaakhaaID { get; set; }
        public String ShaakhaaName { get; set; }
        public String VruttaDate { get; set; }
        public String VruttaDateStr { get; set; }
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

        public Int32? FrequencyID { get; set; }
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
        public String SewaDaysId { get; set; }

        public Boolean? IsDoneUrdhvapad { get; set; }
        public Boolean? IsDoneBoodhKatha { get; set; }
        public Boolean? IsDoneBoudhikDays { get; set; }
        public Boolean? IsDoneSewaDays { get; set; }
    }

    public class ShaakhaaSewaVastiLinkBALwcf
    {
        public Int32? ShaakhaaSewaVastiLinkID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? ShaakhaaID { get; set; }
        public String ShaakhaaName { get; set; }
        public String ShaakhaaNameDevNaagari { get; set; }
        public Int32? SewaVastiID { get; set; }
        public String SewaVastiName { get; set; }
        public Boolean? IsLinked { get; set; }
    }
    public class SoochiSharingBALwcf
    {
        public Int32 SoochiSharingID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? SoochiID { get; set; }
        public String SoochiName { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public String SwayamsevakFullName { get; set; }
        public String MobileNumber { get; set; }
        public String Email { get; set; }
        public Boolean? CanEdit { get; set; }
        public String DaayitvaGeoUnitName { get; set; }
        public String DaayitvaLevelName { get; set; }
        public String DaayitvaName { get; set; }
        public String BhaagName { get; set; }
        public String ShaharName { get; set; }
        public String NagarName { get; set; }
        public String MandalName { get; set; }
        public String GraamName { get; set; }
        public String VastiName { get; set; }
        public String ShaakhaaName { get; set; }
    }

    public class SoochiMemberBALwcf
    {
        public Int32 SoochiMemberID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? SoochiID { get; set; }
        public String SoochiName { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public String SwayamsevakFullName { get; set; }
        public String MobileNumber { get; set; }
        public String Email { get; set; }
        public String DaayitvaGeoUnitName { get; set; }
        public String DaayitvaLevelName { get; set; }
        public String DaayitvaName { get; set; }
        public String BhaagName { get; set; }
        public String ShaharName { get; set; }
        public String NagarName { get; set; }
        public String MandalName { get; set; }
        public String GraamName { get; set; }
        public String VastiName { get; set; }
        public String ShaakhaaName { get; set; }
    }

    public class SoochiMasterBALwcf
    {
        public Int32 SoochiID { get; set; }
        public Int32 ispublish { get; set; }
        public Int32? PraantID { get; set; }
        public String SoochiName { get; set; }
        public Int32? OwnerSwayamsevakID { get; set; }
        public String OwnerSwayamsevakFullName { get; set; }
        public String Remark { get; set; }
        public Int32? StatusID { get; set; }
        public String StatusCode { get; set; }
        public Int32? SoochiSharingCount { get; set; }
        public Int32? SoochiMemberCount { get; set; }
        public Boolean? AppUserIsOwner { get; set; }
        public Boolean? AppUserCanEdit { get; set; }
    }

    public class SanghaPreritSansthaaBALwcf
    {
        public Int32 SanghaPreritSansthaaID { get; set; }
        public Int32? PraantID { get; set; }
        public String SansthaaName { get; set; }
    }

    public class EventMasterBALwcf
    {
        public Int32 EventID { get; set; }
        public Int32 PraantID { get; set; }
        public String EventName { get; set; }
        public Int32? OwnerSwayamsevakID { get; set; }
        public String OwnerSwayamsevakName { get; set; }
        public String OwnerSwayamsevakMobileNumber { get; set; }
        public Int32? EventTypeID { get; set; }
        public String EventTypeCode { get; set; }
        public string GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public DateTime? EventDate { get; set; }
        public String EventDateStr { get; set; }
        public DateTime? FromDate { get; set; }
        public String FromDateStr { get; set; }
        public DateTime? ToDate { get; set; }
        public String ToDateStr { get; set; }
        public String FromTimeStr { get; set; }
        public String ToTimeStr { get; set; }
        public String Venue { get; set; }
        public String PreparationDetail { get; set; }
        public String lat { get; set; }
        public String lng { get; set; }
        public String Description { get; set; }
        public Int32? apekshitCnt { get; set; }
        public Int32? presentCnt { get; set; }
        public Int32? absentCnt { get; set; }
        public Int32? pStatus { get; set; }
        public Int32? aStatus { get; set; }
        public Int32? isowneralsopresent { get; set; }
        public Int32? isfuture { get; set; }
        public String reason { get; set; } = string.Empty;
        public String areason { get; set; } = string.Empty;
        public String MonthYear { get; set; } = string.Empty;
        public String DisplayMonthYear { get; set; } = string.Empty;
        public Int32 isSharing { get; set; }
        public Int32 enableattendence { get; set; }
        public Int32 ViewOnly { get; set; }
        public Int32 viewattend { get; set; }
        public Int32 isanya { get; set; }
        public Int32 uppresentCnt { get; set; }
        public Int32 upabscentCnt { get; set; }
        public Int32 uphalftimeCnt { get; set; }
        public Int32 upisneewCnt { get; set; }
        public Int32 halfCnt { get; set; }
        public Int32 noResponseCnt { get; set; }
        public Int32 notSureCnt { get; set; }

        public Int32 isowner { get; set; }
        public Int32 issharing { get; set; }
        public Int32 isapekshit { get; set; }
        public Int32 isnew { get; set; }


    }

    public class SwayamsevakCalendarBALwcf
    {
        public Int32 SwayamsevakCalendarID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public Int32? EventID { get; set; }
        public String EventName { get; set; }
        public Int32? EventOwnerSwayamsevakID { get; set; }
        //public DateTime? EventDate { get; set; }
        public String EventDateStr { get; set; }
        public DateTime? FromDate { get; set; }
        public String FromDateStr { get; set; }
        public DateTime? ToDate { get; set; }
        public String ToDateStr { get; set; }
        public String FromTimeStr { get; set; }
        public String ToTimeStr { get; set; }
        public String Description { get; set; }

    }

    public class EventApekshitSwayamsevakBALwcf
    {
        public Int32 EventApekshitSwayamsevakID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? EventID { get; set; }
        public String EventName { get; set; }
        public Int32? SwayamsevakID { get; set; }
        public String SwayamsevakName { get; set; }
        public String MobileNumber { get; set; }
        public String Email { get; set; }
        public Boolean? IsSharing { get; set; }
        public Boolean? IsApekshit { get; set; }
        public Boolean? IsPresent { get; set; }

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


    public class EventVruttaBALwcf
    {
        public Int32 EventVruttaID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? EventID { get; set; }
        public String EventName { get; set; }
        public String EventDateStr { get; set; }
        public String BinduTitle { get; set; }
        public String VruttaDetail { get; set; }
    }

    public class SwayamsevakTransferBALwcf
    {
        public Int32 SwayamsevakTransferID { get; set; }
        public Int32 SwayamsevakID { get; set; }
        public String FullName { get; set; }
        public String MobileNumber { get; set; }
        public String Email { get; set; }
        public Int32? SourceBhaagID { get; set; }
        public String SourceBhaagName { get; set; }
        public Int32? SourceLinkedGeoUnitID { get; set; }
        public Int32? DestinationBhaagID { get; set; }
        public String DestinationBhaagName { get; set; }
        public Int32? DestinationLinkedGeoUnitID { get; set; }
        public Int32? StatusID { get; set; }
        public String StatusCode { get; set; }
        public DateTime? TransferInitiatedDate { get; set; }
        public String TransferInitiatedDateStr { get; set; }
        public DateTime? TransferCompleteDate { get; set; }
        public String TransferCompleteDateStr { get; set; }
        public String Remark { get; set; }
        public Int32? VastiID { get; set; }
        public Int32? GraamID { get; set; }
        public Int32? ShaharID { get; set; }
        public Int32? MandalID { get; set; }
        public Int32? NagarID { get; set; }
    }

    public class AbhiyaanMasterBALwcf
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

    public class AbhiyaanVruttaBALwcf
    {
        public Int32 AbhiyaanVruttaID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? AbhiyaanID { get; set; }
        public DateTime? VruttaDate { get; set; }
        public String VruttaDateStr { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? MenCount { get; set; }
        public Int32? WomenCount { get; set; }
        public Int32? HouseCount { get; set; }
        public Int32? C1 { get; set; }
        public Int32? C2 { get; set; }
        public Int32? C3 { get; set; }
        public Int32? CashOnCoupon { get; set; }
        public Int32? CashOnRcpt { get; set; }
        public Int32? CashRcptCount { get; set; }
        public Int32? ChqRcptCount { get; set; }
        public Int32? ChqCount { get; set; }
        public Int32? ChqAmount { get; set; }
        public String Remark { get; set; }
        public Int32? ModifiedBy { get; set; }
    }

    public class AbhiyaanVruttaByGeoUnit
    {
        public Int32 MenCount { get; set; }
        public Int32 WomenCount { get; set; }
        public AbhiyaanVruttaBALwcf AbhiyaanVruttaSummary { get; set; }
        public List<AbhiyaanVruttaBALwcf> AbhiyaanVruttaList { get; set; }
        public Int32 AttendanceMen { get; set; }
        public Int32 AttendanceWomen { get; set; }
    }

    public class VisheshVyaktiMasterBALwcf
    {
        public Int32 VisheshVyaktiID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public String VisheshVyaktiName { get; set; }
        public String MobileNumber { get; set; }
        public Int32? VisheshVyaktiCategoryID { get; set; }
        public String VisheshVyaktiCategoryCode { get; set; }
        public String OtherCategoryCode { get; set; }
        public String Remark { get; set; }
        public Int32? CreatedBy { get; set; }
        public String CreatedByName { get; set; }
        public String CreatedByMobileNumber { get; set; }
        public String CreatedDate { get; set; } // dd/MM/yyyy format
    }

    public class AbhiyaanParticipantBALwcf
    {
        public Int32 AbhiyaanParticipantID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? AbhiyaanID { get; set; }
        public String ParticipantName { get; set; }
        public String MobileNumber { get; set; }
        public Int32? GenderID { get; set; }
        public String GenderCode { get; set; }
    }

    public class AbhiyaanParticipantCountBALwcf
    {
        public Int32? PraantID { get; set; }
        public Int32? AbhiyaanID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? MenCount { get; set; }
        public Int32? WomenCount { get; set; }
        public Int32? OtherCount { get; set; }
    }

    public class AbhiyaanAttendanceGridBALwcf
    {
        public Int32? AbhiyaanAttendanceID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? AbhiyaanID { get; set; }
        public Int32? AbhiyaanParticipantID { get; set; }
        public String ParticipantName { get; set; }
        public Int32? Jan15 { get; set; }
        public Int32? Jan16 { get; set; }
        public Int32? Jan17 { get; set; }
        public Int32? Jan18 { get; set; }
        public Int32? Jan19 { get; set; }
        public Int32? Jan20 { get; set; }
        public Int32? Jan21 { get; set; }
        public Int32? Jan22 { get; set; }
        public Int32? Jan23 { get; set; }
        public Int32? Jan24 { get; set; }
        public Int32? Jan25 { get; set; }
        public Int32? Jan26 { get; set; }
        public Int32? Jan27 { get; set; }
        public Int32? Jan28 { get; set; }
        public Int32? Jan29 { get; set; }
        public Int32? Jan30 { get; set; }
        public Int32? Jan31 { get; set; }
        public Int32? Feb01 { get; set; }
        public Int32? Feb02 { get; set; }
        public Int32? Feb03 { get; set; }
        public Int32? Feb04 { get; set; }
        public Int32? Feb05 { get; set; }
        public Int32? Feb06 { get; set; }
        public Int32? Feb07 { get; set; }
        public Int32? Feb08 { get; set; }
        public Int32? Feb09 { get; set; }
        public Int32? Feb10 { get; set; }
        public Int32? Feb11 { get; set; }
        public Int32? Feb12 { get; set; }
        public Int32? Feb13 { get; set; }
        public Int32? Feb14 { get; set; }
        public Int32? Feb15 { get; set; }
        public Int32? TotalDays { get; set; }
    }

    public class AbhiyaanAttendanceBALwcf
    {
        public Int32? AbhiyaanAttendanceID { get; set; }
        public Int32? PraantID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? AbhiyaanID { get; set; }
        public Int32? AbhiyaanParticipantID { get; set; }
        public String ParticipantName { get; set; }
        public DateTime? WorkDate { get; set; }
        public String WorkDateStr { get; set; }
        public Boolean? IsPresent { get; set; }
    }

    public class DateWiseData
    {
        public String DateStr { get; set; }
        public String DataValue { get; set; }
    }

    public class AbhiyaanVruttaSmmaryDetailByGeoUnit
    {
        public List<AbhiyaanVruttaSummaryByGeoUnit> VruttaSummaryList { get; set; }
        public List<AbhiyaanVruttaDetailByGeoUnit> VruttaDetailList { get; set; }
    }

    public class AbhiyaanVruttaSummaryByGeoUnit
    {
        public Int32? PraantID { get; set; }
        public String LevelName { get; set; }
        public Int32? TotalCount { get; set; }
        public Int32? RecordedCount { get; set; }
        public List<DateWiseData> DateWiseList { get; set; }
    }

    public class AbhiyaanVruttaDetailByGeoUnit
    {
        public Int32? PraantID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? HouseCount { get; set; }
        public Int32? TotalAmount { get; set; }
        public String Jan15 { get; set; }
        public String Jan16 { get; set; }
        public String Jan17 { get; set; }
        public String Jan18 { get; set; }
        public String Jan19 { get; set; }
        public String Jan20 { get; set; }
        public String Jan21 { get; set; }
        public String Jan22 { get; set; }
        public String Jan23 { get; set; }
        public String Jan24 { get; set; }
        public String Jan25 { get; set; }
        public String Jan26 { get; set; }
        public String Jan27 { get; set; }
        public String Jan28 { get; set; }
        public String Jan29 { get; set; }
        public String Jan30 { get; set; }
        public String Jan31 { get; set; }
        public String Feb01 { get; set; }
        public String Feb02 { get; set; }
        public String Feb03 { get; set; }
        public String Feb04 { get; set; }
        public String Feb05 { get; set; }
        public String Feb06 { get; set; }
        public String Feb07 { get; set; }
        public String Feb08 { get; set; }
        public String Feb09 { get; set; }
        public String Feb10 { get; set; }
        public String Feb11 { get; set; }
        public String Feb12 { get; set; }
        public String Feb13 { get; set; }
        public String Feb14 { get; set; }
        public String Feb15 { get; set; }
        public Int32? TotalMandalCount { get; set; }
        public Int32? AbhiyaanMandalCount { get; set; }
        public Int32? TotalGraamCount { get; set; }
        public Int32? AbhiyaanGraamCount { get; set; }
        public Int32? TotalVastiCount { get; set; }
        public Int32? AbhiyaanVastiCount { get; set; }
    }

    public class AbhiyaanVruttaGraphByGeoUnit
    {
        public Int32? PraantID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public String LevelName { get; set; }
        public Boolean? IsParent { get; set; }
        public String VruttaDateStr { get; set; }
        public Int32? HouseCount { get; set; }
        public Int32? ParticipantCount { get; set; }
        public Int32? TotalAmount { get; set; }
    }

    public class VersionCompatibilityReturnValue
    {
        public Boolean IsDataSyncRequired { get; set; }
        public Boolean IsVersionCompatible { get; set; }
    }

    public class SankalpMasterBALwcf
    {
        public Int32? SankalpID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? SankalpYear { get; set; }
        public Int32? VastiHasShaakhaaS { get; set; }
        public Int32? VastiHasSaaptaahikS { get; set; }
        public Int32? VastiHasMaasikS { get; set; }
        public Int32? VastiHasGatividhiS { get; set; }
        public Int32? GraamHasShaakhaaS { get; set; }
        public Int32? GraamHasSaaptaahikS { get; set; }
        public Int32? GraamHasMaasikS { get; set; }
        public Int32? GraamHasGatividhiS { get; set; }
        public Int32? MandalHasShaakhaaS { get; set; }
        public Int32? MandalHasSaaptaahikS { get; set; }
        public Int32? MandalHasMaasikS { get; set; }
        public Int32? MandalHasGatividhiS { get; set; }
        public Int32? SVShaakhaaCountS { get; set; }
        public Int32? MVShaakhaaCountS { get; set; }
        public Int32? TVShaakhaaCountS { get; set; }
        public Int32? PVShaakhaaCountS { get; set; }
        public Int32? SVSaaptaahikCountS { get; set; }
        public Int32? MVSaaptaahikCountS { get; set; }
        public Int32? TVSaaptaahikCountS { get; set; }
        public Int32? PVSaaptaahikCountS { get; set; }
        public Int32? MaasikCountS { get; set; }
        public Int32? MandaliCountS { get; set; }
        public Int32? PKAShaakhaaCountS { get; set; }
        public Int32? SKAShaakhaaCountS { get; set; }
        public Int32? SWAShaakhaaCountS { get; set; }
        public Int32? PKASaaptaahikCountS { get; set; }
        public Int32? SKASaaptaahikCountS { get; set; }
        public Int32? SWASaaptaahikCountS { get; set; }
        public Int32? PKAMaasikCountS { get; set; }
        public Int32? SKAMaasikCountS { get; set; }
        public Int32? SWAMaasikCountS { get; set; }
        public Int32? PKAGatividhiCountS { get; set; }
        public Int32? SKAGatividhiCountS { get; set; }
        public Int32? SWAGatividhiCountS { get; set; }
        public Int32? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public Boolean? IsSankalpOpen { get; set; }
    }

    public class KaaryaSthitiBALwcf
    {
        public Int32? KaaryaSthitiID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? KaaryaSthitiYear { get; set; }
        public Int32? KaaryaSthitiMonth { get; set; }
        public Int32? VastiHasShaakhaaA { get; set; }
        public Int32? VastiHasSaaptaahikA { get; set; }
        public Int32? VastiHasMaasikA { get; set; }
        public Int32? VastiHasGatividhiA { get; set; }
        public Int32? GraamHasShaakhaaA { get; set; }
        public Int32? GraamHasSaaptaahikA { get; set; }
        public Int32? GraamHasMaasikA { get; set; }
        public Int32? GraamHasGatividhiA { get; set; }
        public Int32? MandalHasShaakhaaA { get; set; }
        public Int32? MandalHasSaaptaahikA { get; set; }
        public Int32? MandalHasMaasikA { get; set; }
        public Int32? MandalHasGatividhiA { get; set; }
        public Int32? SVShaakhaaCountA { get; set; }
        public Int32? MVShaakhaaCountA { get; set; }
        public Int32? TVShaakhaaCountA { get; set; }
        public Int32? PVShaakhaaCountA { get; set; }
        public Int32? SVSaaptaahikCountA { get; set; }
        public Int32? MVSaaptaahikCountA { get; set; }
        public Int32? TVSaaptaahikCountA { get; set; }
        public Int32? PVSaaptaahikCountA { get; set; }
        public Int32? MaasikCountA { get; set; }
        public Int32? MandaliCountA { get; set; }
        public Int32? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

    }

    public class SankalpAndKaaryaSthiti
    {
        public SankalpMasterBALwcf SankalpInfo { get; set; }
        public KaaryaSthitiBALwcf KaaryaSthitiInfo { get; set; }
    }
    public class AnnualBaithakShaakhaaVruttaBALwcf
    {
        public Int32? AnnualBaithakShaakhaaVruttaID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public Int32? ShaakhaaVruttaCount { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public String AnnualBaithakTypeCode { get; set; }
        public Int32? FrequencyID { get; set; }
        public String FrequencyCode { get; set; }
        public Int32? VayogatID { get; set; }
        public String VayogatCode { get; set; }
        public Int32? ConductingDayCount { get; set; }
        public Int32? BaalAverage { get; set; }
        public Int32? TarunVidyaarthiAverage { get; set; }
        public Int32? TarunVyavasaayeeAverage { get; set; }
        public Int32? ProudhVyavasaayeeAverage { get; set; }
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
        public Boolean? IsActive { get; set; }
        public Int32? IsSadhyaSuruAahe { get; set; }
        public Int32? ShishuAverage { get; set; }
        public Int32? ShaakhaaToliBaithakCount { get; set; }
        public Int32? PatSankhyaa { get; set; }
        public Int32? SanghaDaayitvawaanSwCount { get; set; }
        public Int32? PreritSansthaaSangathanDaayitvawaanSwCount { get; set; }
        public Int32? GatividhiDaayitvawaanSwCount { get; set; }
        public Int32? AayaamDaayitvawaanSwCount { get; set; }
        public Int32? SociallyActiveSwCount { get; set; }
        public Boolean? IsVaarshikNiyojanDone { get; set; }
        public Int32? VaartaapatraCount { get; set; }



        public Int32? ParentPraantID { get; set; }
        public Int32? ParentMahaanagarID { get; set; }
        public Int32? ParentVibhaagID { get; set; }
        public Int32? ParentBhaagID { get; set; }
        public Int32? ParentNagarID { get; set; }
        public Int32? ParentShaharID { get; set; }
        public Int32? ParentMandalID { get; set; }
        public Int32? ParentGraamID { get; set; }
        public Int32? ParentVastiID { get; set; }
        public Int32? SewaDivasKitiVela { get; set; }


        public Int32? viewOnly { get; set; }


        public String PrantName { get; set; }
        public String MahaanagarName { get; set; }
        public String VibhaagName { get; set; }
        public String BhaagName { get; set; }
        public String ShaharName { get; set; }
        public String NagarName { get; set; }
        public String MandalName { get; set; }
        public String GraamName { get; set; }
        public String VastiName { get; set; }
    }

    public class AnnualBaithakShaakhaaViheenVruttaBALwcf
    {
        public Int32? AnnualBaithakShaakhaaViheenVruttaID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public String AnnualBaithakTypeCode { get; set; }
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
    }

    public class AnnualBaithakMukhyaMaargVruttaBALwcf
    {
        public Int32? AnnualBaithakMukhyaMaargVruttaID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public String AnnualBaithakTypeCode { get; set; }
        public String MukhyaMaargName { get; set; }
        public Int32? ShaakhaaCount { get; set; }
        public Int32? SaaptaahikCount { get; set; }
        public Int32? MaasikCount { get; set; }
        public String GraamPramukhName { get; set; }
    }

    public class AnnualBaithakGraamVikasVruttaBALwcf
    {
        public Int32? AnnualBaithakGraamVikasVruttaID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public String AnnualBaithakTypeCode { get; set; }
        public Boolean? IsUdayGraam { get; set; }
        public Boolean? IsPrabhaatGraam { get; set; }
    }

    public class AnnualBaithakNagarVruttaBALwcf
    {
        public Int32? AnnualBaithakNagarVruttaID { get; set; }
        public Int32? GeoUnitID { get; set; }
        public String GeoUnitName { get; set; }
        public Int32? AnnualBaithakTypeID { get; set; }
        public String AnnualBaithakTypeCode { get; set; }
        public Int32? SewaVastiCount { get; set; }
        public Int32? ShaakhaaYuktaSewaVastiCount { get; set; }
        public Int32? SewaKaaryaYuktaSewaVastiCount { get; set; }

    }

    public class AnnualBaithakEkatritVruttaBALwcf
    {
        public Int32? SambhagSam { get; set; }
        public Int32? VibhaagSam { get; set; }
        public Int32? JilhaSam { get; set; }
        public Int32? BhaagCount { get; set; }
        public Int32? NagarCount { get; set; }
        public Int32? VastiCount { get; set; }
        public Int32? GraaminVibhaagCount { get; set; }
        public Int32? GraaminJilhaCount { get; set; }
        public Int32? GraaminTaalukaaCount { get; set; }
        public Int32? GraaminMandalCount { get; set; }
        public Int32? GraaminNagarCount { get; set; }
        public Int32? GraaminVastiCount { get; set; }
        public Int32? MahaanagarShaakhaaYuktaNagarCount { get; set; }
        public Int32? MahaanagarSamparkYuktaNagarCount { get; set; }
        public Int32? MahaanagarShaakhaaYuktaVastiCount { get; set; }
        public Int32? MahaanagarSamparkYuktaVastiCount { get; set; }
        public Int32? AnyaNagarShaakhaaYuktaNagarCount { get; set; }
        public Int32? AnyaNagarSamparkYuktaNagarCount { get; set; }
        public Int32? AnyaNagarMinTwoShaakhaaCount { get; set; }
        public Int32? AnyaNagarShaakhaaYuktaVastiCount { get; set; }
        public Int32? AnyaNagarSamparkYuktaVastiCount { get; set; }
        public Int32? ShaakhaaYuktaJilhaCount { get; set; }
        public Int32? MinFiveShaakhaaJilhaKendraCount { get; set; }
        public Int32? ShaakhaaYuktaTaalukaaCount { get; set; }
        public Int32? ShaakhaaYuktaTaalukaaKendraCount { get; set; }
        public Int32? ShaakhaaYuktaMandalCount { get; set; }
        public Int32? SaaptaahikYuktaMandalCount { get; set; }
        public Int32? SamparkYuktaMandalCount { get; set; }
        public Int32? SewaVastiCount { get; set; }
        public Int32? ShaakhaaYuktaSewaVastiCount { get; set; }
        public Int32? SewaKaaryaYuktaSewaVastiCount { get; set; }
        public Int32? SewaVastiSamparkShaakhaaCount { get; set; }
        public Int32? SewaUpakramShaakhaaCount { get; set; }
        public Int32? AnyaUpakramShaakhaaCount { get; set; }
        public Int32? TotalUpakramShaakhaaCount { get; set; }
        public Int32? PraathamikPratinidhitShaakhaaCount { get; set; }
        public Int32? PraathamikPratinidhitAnyaSthaanCount { get; set; }
        public Int32? PraathamikPratinidhitTotalCount { get; set; }
        public Int32? PoornaJilhaKendraCount { get; set; }
        public Int32? PoornaJilhaCount { get; set; }
        public Int32? PoornaTaalukaaCount { get; set; }
        public Int32? JilhaWithPoornaTaalukaaCount { get; set; }
        public Int32? TotalTaalukaaCountOfJilhaWithPoornaTaalukaa { get; set; }
        public Int32? PoornaMandalCount { get; set; }
        public Int32? TaalukaaWithPoornaMandalCount { get; set; }
        public Int32? SankalpaPoornaJilhaKendraCount { get; set; }
        public Int32? SankalpaPoornaJilhaCount { get; set; }
        public Int32? SankalpaPoornaTaalukaaCount { get; set; }
        public Int32? SankalpaJilhaWithPoornaTaalukaaCount { get; set; }
        public Int32? SankalpaTotalTaalukaaCountOfJilhaWithPoornaTaalukaa { get; set; }
        public Int32? SankalpaPoornaMandalCount { get; set; }
        public Int32? SankalpaTaalukaaWithPoornaMandalCount { get; set; }
        public Int32? MukhyaMaargCount { get; set; }
        public Int32? MukhyaMaargGraamPramukhCount { get; set; }
        public Int32? MukhyaMaargGraamCount { get; set; }
        public Int32? MukhyaMaargShaakhaaYuktaGraamCount { get; set; }
        public Int32? MukhyaMaargSaaptaahikYuktaGraamCount { get; set; }
        public Int32? MukhyaMaargKaaryaViheenGraamWithGraamPramukhCount { get; set; }
        public Int32? MukhyaMaargRemainingGraamCount { get; set; }
        public Int32? MukhyaMaargPastShaakhaaGraamCount { get; set; }

        public Int32? PrathamGeneralShikshaarthiCount { get; set; }
        public Int32? PrathamGeneralSthaanCount { get; set; }
        public Int32? PrathamGeneralTaalukaaCount { get; set; }
        public Int32? DwitiyaGeneralShikshaarthiCount { get; set; }
        public Int32? DwitiyaGeneralSthaanCount { get; set; }
        public Int32? DwitiyaGeneralJilhaCount { get; set; }
        public Int32? TrutiyaGeneralShikshaarthiCount { get; set; }
        public Int32? TrutiyaGeneralSthaanCount { get; set; }
        public Int32? TrutiyaGeneralVibhaagCount { get; set; }
        public Int32? PrathamSpecialShikshaarthiCount { get; set; }
        public Int32? PrathamSpecialSthaanCount { get; set; }
        public Int32? BaalSahaakhaaCount { get; set; }
        public Int32? TarunVidyaarthiShaakhaaCount { get; set; }
        public Int32? TarunVyavasaayeeShaakhaaCount { get; set; }
        public Int32? ProudhShaakhaaCount { get; set; }
        public Int32? TotalShaakhaaCount { get; set; }
        public Int32? SankalpaBaalSahaakhaaCount { get; set; }
        public Int32? SankalpaTarunVidyaarthiShaakhaaCount { get; set; }
        public Int32? SankalpaTarunVyavasaayeeShaakhaaCount { get; set; }
        public Int32? SankalpaProudhShaakhaaCount { get; set; }
        public Int32? SankalpaTotalShaakhaaCount { get; set; }
        public Int32? BaalAverageShaakhaa { get; set; }
        public Int32? TarunVidyaarthiAverageShaakhaa { get; set; }
        public Int32? TarunVyavasaayeeAverageShaakhaa { get; set; }
        public Int32? ProudhAverageShaakhaa { get; set; }
        public Int32? TotalAverageShaakhaa { get; set; }
        public Int32? ShishuAverageShaakhaa { get; set; }
        public Int32? NagariyaBaalSaaptaahikCount { get; set; }
        public Int32? NagariyaTarunVidyaarthiSaaptaahikCount { get; set; }
        public Int32? NagariyaTarunVyavasaayeeSaaptaahikCount { get; set; }
        public Int32? NagariyaProudhSaaptaahikCount { get; set; }
        public Int32? NagariyaTotalSaaptaahikCount { get; set; }
        public Int32? SankalpaNagariyaBaalSaaptaahikCount { get; set; }
        public Int32? SankalpaNagariyaTarunVidyaarthiSaaptaahikCount { get; set; }
        public Int32? SankalpaNagariyaTarunVyavasaayeeSaaptaahikCount { get; set; }
        public Int32? SankalpaNagariyaProudhSaaptaahikCount { get; set; }
        public Int32? SankalpaNagariyaTotalSaaptaahikCount { get; set; }
        public Int32? GraaminBaalSaaptaahikCount { get; set; }
        public Int32? GraaminTarunVidyaarthiSaaptaahikCount { get; set; }
        public Int32? GraaminTarunVyavasaayeeSaaptaahikCount { get; set; }
        public Int32? GraaminProudhSaaptaahikCount { get; set; }
        public Int32? GraaminTotalSaaptaahikCount { get; set; }
        public Int32? SankalpaGraaminBaalSaaptaahikCount { get; set; }
        public Int32? SankalpaGraaminTarunVidyaarthiSaaptaahikCount { get; set; }
        public Int32? SankalpaGraaminTarunVyavasaayeeSaaptaahikCount { get; set; }
        public Int32? SankalpaGraaminProudhSaaptaahikCount { get; set; }
        public Int32? SankalpaGraaminTotalSaaptaahikCount { get; set; }
        public Int32? BaalAverageNagariyaSaaptaahik { get; set; }
        public Int32? TarunVidyaarthiAverageNagariyaSaaptaahik { get; set; }
        public Int32? TarunVyavasaayeeAverageNagariyaSaaptaahik { get; set; }
        public Int32? ProudhAverageNagariyaSaaptaahik { get; set; }
        public Int32? TotalAverageNagariyaSaaptaahik { get; set; }
        public Int32? ShishuAverageNagariyaSaaptaahik { get; set; }
        public Int32? BaalAverageGraaminSaaptaahik { get; set; }
        public Int32? TarunVidyaarthiAverageGraaminSaaptaahik { get; set; }
        public Int32? TarunVyavasaayeeAverageGraaminSaaptaahik { get; set; }
        public Int32? ProudhAverageGraaminSaaptaahik { get; set; }
        public Int32? TotalAverageGraaminSaaptaahik { get; set; }
        public Int32? ShishuAverageGraaminSaaptaahik { get; set; }
        public Int32? VidyaarthiMaasikCount { get; set; }
        public Int32? VyavasaayeeMaasikCount { get; set; }
        public Int32? TotalMaasikCount { get; set; }
        public Int32? SankalpaVidyaarthiMaasikCount { get; set; }
        public Int32? SankalpaVyavasaayeeMaasikCount { get; set; }
        public Int32? SankalpaTotalMaasikCount { get; set; }
        public Int32? BaalShaakhaaToliYuktaCount { get; set; }
        public Int32? TarunVidyaarthiShaakhaaToliYuktaCount { get; set; }
        public Int32? TarunVyavasaayeeShaakhaaToliYuktaCount { get; set; }
        public Int32? ProudhShaakhaaToliYuktaCount { get; set; }
        public Int32? TotalShaakhaaToliYuktaCount { get; set; }
        public Int32? BaalShaakhaaPaalakYuktaCount { get; set; }
        public Int32? VaarshikotsavCount { get; set; }
        public Int32? SewaVastiIdentifiedShaakhaaCount { get; set; }
        public Int32? SewaPramukhIdentifiedShaakhaaCount { get; set; }
        public Int32? SewaUpakramCount { get; set; }
        public Int32? SewaVastiSampark4Times { get; set; }
        public Int32? SewaVastiSamparkThrice { get; set; }
        public Int32? SewaVastiSamparkTwice { get; set; }
        public Int32? SewaVastiSamparkOnes { get; set; }
        public Int32? MahaanagarMin2ShaakhaaYuktaNagarCount { get; set; }
        public Int32? AnyaNagarMin2ShaakhaaYuktaNagarCount { get; set; }
        public Int32? MahaanagarMaasikYuktaNagarCount { get; set; }
        public Int32? MahaanagarMaasikYuktaVastiCount { get; set; }
        public Int32? AnyaNagarMaasikYuktaNagarCount { get; set; }
        public Int32? AnyaNagarMaasikYuktaVastiCount { get; set; }
        public Int32? GraaminMandaliYuktaGraamCount { get; set; }
        public Int32? GraamVikasCount { get; set; }
        public Int32? UdayGraamCount { get; set; }
        public Int32? PrabhaatGraamCount { get; set; }
        public Int32? VastiCountWithPastShaakhaa { get; set; }
        public Int32? VastiCountWithPastSaaptaahik { get; set; }
        public Int32? GraamCountWithPastShaakhaa { get; set; }
        public Int32? GraamCountWithPastSaaptaahik { get; set; }
        public Int32? ShaakhaaYuktaGraamCount { get; set; }
        public Int32? TotalShaakhaaYuktaSthaanCount { get; set; }
        public Int32? VaartaapatraGraamCount { get; set; }
        public Int32? VaartaapatraCountInGraam { get; set; }
        public Int32? VaartaapatraVastiCount { get; set; }
        public Int32? VaartaapatraCountInVasti { get; set; }
        public Boolean? HasGraaminKshetra { get; set; }
        public Int32? BaalSamparkYuktaGraamCount { get; set; }
        public Int32? MahaavidyaalayeenSamparkYuktaGraamCount { get; set; }
        public Int32? VyavasaayeeSamparkYuktaGraamCount { get; set; }
        public Int32? ProudhaSamparkYuktaGraamCount { get; set; }


        public Int32? BalSaaptaahikMilanToliCount { get; set; }
        public Int32? TarunSaaptaahikMilanToliCount { get; set; }
        public Int32? TarunVyavasaayeeSaaptaahikMilanToliCount { get; set; }
        public Int32? ProudhSaaptaahikMilanToliCount { get; set; }
        public Int32? TotalSaaptaahikMilanToliCount { get; set; }
        public Int32? BalBaithakShaakaaCount { get; set; }
        public Int32? TarunBaithakShaakaaCount { get; set; }
        public Int32? TarunVyavasaayeeBaithakShaakaaCount { get; set; }
        public Int32? ProudhBaithakShaakaaCount { get; set; }
        public Int32? TotalBaithakShaakhaaCount { get; set; }
        public Int32? BalBaithakSaaptaahikMilanToliCount { get; set; }
        public Int32? TarunBaithakSaaptaahikMilanToliCount { get; set; }
        public Int32? TarunVyavasaayeeBaithakSaaptaahikMilanToliCount { get; set; }
        public Int32? ProudhBaithakSaaptaahikMilanToliCount { get; set; }
        public Int32? TotalProudhBaithakSaaptaahikMilanToliCount { get; set; }


        public Int32? balShaakhaaEQ0 { get; set; }
        public Int32? balShaakhaa1To24 { get; set; }
        public Int32? balShaakhaaGTE25 { get; set; }
        public Int32? balShaakhaaEQ30 { get; set; }
        public Int32? balSaaptaahikEQ0 { get; set; }
        public Int32? balSaaptaahik1To3 { get; set; }
        public Int32? balSaaptaahik1To2 { get; set; }
        public Int32? balSaaptaahik3 { get; set; }
        public Int32? balSaaptaahikGTE4 { get; set; }
        public Int32? balMaasikEQ0 { get; set; }
        public Int32? balMaasikEQ1 { get; set; }


        public Int32? TarunShaakhaaEQ0 { get; set; }
        public Int32? TarunShaakhaa1To24 { get; set; }
        public Int32? TarunShaakhaaGTE25 { get; set; }
        public Int32? TarunShaakhaaEQ30 { get; set; }
        public Int32? TarunSaaptaahikEQ0 { get; set; }
        public Int32? TarunSaaptaahik1To3 { get; set; }
        public Int32? TarunSaaptaahik1To2 { get; set; }
        public Int32? TarunSaaptaahik3 { get; set; }
        public Int32? TarunSaaptaahikGTE4 { get; set; }
        public Int32? TarunMaasikEQ0 { get; set; }
        public Int32? TarunMaasikEQ1 { get; set; }


        public Int32? MahavidyaShaakhaaEQ0 { get; set; }
        public Int32? MahavidyaShaakhaa1To24 { get; set; }
        public Int32? MahavidyaShaakhaaGTE25 { get; set; }
        public Int32? MahavidyaShaakhaaEQ30 { get; set; }
        public Int32? MahavidyataahikEQ0 { get; set; }
        public Int32? MahavidyaSaaptaahik1To3 { get; set; }
        public Int32? MahavidyaSaaptaahik1To2 { get; set; }
        public Int32? MahavidyaSaaptaahik3 { get; set; }
        public Int32? MahavidyaSaaptaahikGTE4 { get; set; }
        public Int32? MahavidyaMaasikEQ0 { get; set; }
        public Int32? MahavidyaMaasikEQ1 { get; set; }

        public Int32? ProudhShaakhaaEQ0 { get; set; }
        public Int32? ProudhShaakhaa1To24 { get; set; }
        public Int32? ProudhShaakhaaGTE25 { get; set; }
        public Int32? ProudhShaakhaaEQ30 { get; set; }
        public Int32? ProudhSaaptaahikEQ0 { get; set; }
        public Int32? ProudhSaaptaahik1To3 { get; set; }
        public Int32? ProudhSaaptaahik1To2 { get; set; }
        public Int32? ProudhSaaptaahik3 { get; set; }
        public Int32? ProudhSaaptaahikGTE4 { get; set; }
        public Int32? ProudhMaasikEQ0 { get; set; }
        public Int32? ProudhMaasikEQ1 { get; set; }



        public Int32? shakhapalakBaalShaakhaaToliYuktaCount { get; set; }
        public Int32? shakhapalakTarunVidyaarthiShaakhaaToliYuktaCount { get; set; }
        public Int32? shakhapalakTarunVyavasaayeeShaakhaaToliYuktaCount { get; set; }
        public Int32? shakhapalakProudhShaakhaaToliYuktaCount { get; set; }
        public Int32? shakhapalakTotalShaakhaaToliYuktaCount { get; set; }

        public Int32? issankalpitshakhapalakBaalShaakhaaToliYuktaCount { get; set; }
        public Int32? issankalpitshakhapalakTarunVidyaarthiShaakhaaToliYuktaCount { get; set; }
        public Int32? issankalpitshakhapalakTarunVyavasaayeeShaakhaaToliYuktaCount { get; set; }
        public Int32? issankalpitshakhapalakProudhShaakhaaToliYuktaCount { get; set; }
        public Int32? issankalpitshakhapalakTotalShaakhaaToliYuktaCount { get; set; }

        public Int32? varshikmahotsavBaalShaakhaaToliYuktaCount { get; set; }
        public Int32? varshikmahotsavTarunVidyaarthiShaakhaaToliYuktaCount { get; set; }
        public Int32? varshikmahotsavTarunVyavasaayeeShaakhaaToliYuktaCount { get; set; }
        public Int32? varshikmahotsavProudhShaakhaaToliYuktaCount { get; set; }
        public Int32? varshikmahotsavTotalShaakhaaToliYuktaCount { get; set; }

        public Int32? varshikmahotsavsankalpitBaalShaakhaaToliYuktaCount { get; set; }
        public Int32? varshikmahotsavsankalpitTarunVidyaarthiShaakhaaToliYuktaCount { get; set; }
        public Int32? varshikmahotsavsankalpitTarunVyavasaayeeShaakhaaToliYuktaCount { get; set; }
        public Int32? varshikmahotsavsankalpitProudhShaakhaaToliYuktaCount { get; set; }
        public Int32? varshikmahotsavsankalpitTotalShaakhaaToliYuktaCount { get; set; }


        public Int32? SankalpaPoornanagarCount { get; set; }
        public Int32? PoornanagarCount { get; set; }
        public Int32? SankalpaTotalnagarCountOfJilhaWithPoornanagar { get; set; }
        public Int32? TotalnagarCountOfJilhaWithPoornanagar { get; set; }
        public Int32? SankalpaJilhaWithPoornanagarCount { get; set; }
        public Int32? JilhaWithPoornanagarCount { get; set; }

        public Int32? TotalSankalpitSanghaMandaliCount { get; set; }
        public Int32? TotalSankalpitMaasikMilanCount { get; set; }
        public Int32? TotalSankalpitSaaptaahikCount { get; set; }
        public Int32? TotatSankalpitShaakhaaCount { get; set; }


        public Int32? BaalTotalSankalpitShaakhaCount { get; set; }
        public Int32? BaalTotalSankalpitSaptahikMilanCount { get; set; }
        public Int32? BaalTotalSankalpitMaasikMilanCount { get; set; }
        public Int32? BaalTotalSankalpitSanghaMandaliCount { get; set; }

        public Int32? MahavidyalayinTotalSankalpitShaakhaCount { get; set; }
        public Int32? MahavidyalayinTotalSankalpitSaptahikMilanCount { get; set; }
        public Int32? MahavidyalayinTotalSankalpitMaasikMilanCount { get; set; }
        public Int32? MahavidyalayinTotalSankalpitSanghaMandaliCount { get; set; }


        public Int32? TarunTotalSankalpitShaakhaCount { get; set; }
        public Int32? TarunTotalSankalpitSaptahikMilanCount { get; set; }
        public Int32? TarunTotalSankalpitMaasikMilanCount { get; set; }
        public Int32? TarunTotalSankalpitSanghaMandaliCount { get; set; }

        public Int32? ProudhTotalSankalpitShaakhaCount { get; set; }
        public Int32? ProudhTotalSankalpitSaptahikMilanCount { get; set; }
        public Int32? ProudhTotalSankalpitMaasikMilanCount { get; set; }
        public Int32? ProudhTotalSankalpitSanghaMandaliCount { get; set; }


        public Int32? AllVayogatTotalSankalpitShaakhaCount { get; set; }
        public Int32? AllVayogatTotalSankalpitSaptahikMilanCount { get; set; }
        public Int32? AllVayogatTotalSankalpitMaasikMilanCount { get; set; }
        public Int32? AllVayogatTotalSankalpitSanghaMandaliCount { get; set; }
        public Int32? shakhaJilhaKendra { get; set; }

        public Int32? MaasikMilanVidyaarthiMaasikCount { get; set; }
        public Int32? MaasikMilanSankalpaVidyaarthiMaasikCount { get; set; }
        public Int32? MaasikMilanVyavasaayeeMaasikCount { get; set; }
        public Int32? MaasikMilanSankalpaVyavasaayeeMaasikCount { get; set; }
        public Int32? MaasikMilanTotalMaasikCount { get; set; }
        public Int32? MaasikMilanSankalpaTotalMaasikCount { get; set; }
        public Int32? SanghMandaliVidyaarthiMaasikCount { get; set; }
        public Int32? SanghMandaliSankalpaVidyaarthiMaasikCount { get; set; }
        public Int32? SanghMandaliVyavasaayeeMaasikCount { get; set; }
        public Int32? SanghMandaliSankalpaVyavasaayeeMaasikCount { get; set; }
        public Int32? SanghMandaliTotalMaasikCount { get; set; }
        public Int32? SanghMandaliSankalpaTotalMaasikCount { get; set; }
        public Int32? MandaliSthanVidyaarthiMaasikCount { get; set; }
        public Int32? MandaliSthanSankalpaVidyaarthiMaasikCount { get; set; }
        public Int32? MandaliSthanVyavasaayeeMaasikCount { get; set; }
        public Int32? MandaliSthanSankalpaVyavasaayeeMaasikCount { get; set; }
        public Int32? MandaliSthanTotalMaasikCount { get; set; }
        public Int32? MandaliSthanSankalpaTotalMaasikCount { get; set; }


        public Int32? SewaVastiSamparkToal { get; set; }
        public Int32? SewaDivas4Times { get; set; }
        public Int32? SewaDivasThrice { get; set; }
        public Int32? SewaDivasTwice { get; set; }
        public Int32? SewaDivasOnes { get; set; }
        public Int32? SewaDivasTotal { get; set; }

    }

    public class HelpVideoBALwcf
    {
        public Int32? HelpVideoID { get; set; }
        public Int32? PraantID { get; set; }
        public String ResourceLabel { get; set; }
        public String ButtonLabel { get; set; }
        public String ResourceLink { get; set; }
    }

    public class AbhiyanSwayamsevakBALwcf
    {
        public Int32? AbhiyanSwayamsevakID { get; set; }
        public string FullName { get; set; }

        public string MobileNumber { get; set; }

        public string Email { get; set; }

        public Int32? PreferredLanguageID { get; set; }

        public string PreferredLanguageCode { get; set; }

        public Int32? GeoUnitID { get; set; }
        public string GeoUnitName { get; set; }

        public string LevelName { get; set; }

        public Int32? ParentBhaagID { get; set; }


        public Int32? ParentNagarID { get; set; }


        public Int32? ParentMandalID { get; set; }


        public Int32? AbhiyaDaayitvaID { get; set; }

        public Int32? ParentVibhaagID { get; set; }


        public Int32? ParentMahaanagarID { get; set; }


        public string DaayityaName { get; set; }


    }








}