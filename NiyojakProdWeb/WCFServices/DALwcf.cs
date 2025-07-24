using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using DAL;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Web;
using System.Web.DynamicData;
using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json;
//using MySql.Data.MySqlClient;

namespace NiyojakProdWeb
{
    public class DALwcf
    {
        public static LogInData ValidateAppUser(String MobileNumber, String Password, String LastSyncTimeStamp, Int32 otplogin, String token)
        {

            LogInData logInData = new LogInData();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spValidateAppUSer";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iMobileNumber", MobileNumber);
                    cmd.Parameters.AddWithValue("@iPassword", Password);
                    cmd.Parameters.AddWithValue("@otplogin", otplogin);
                    cmd.Parameters.AddWithValue("@token", token);
                    cmd.Parameters.AddWithValue("@iLastSyncTimeStamp", LastSyncTimeStamp);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Praant
                        PraantMasterBALwcf pmObject = new PraantMasterBALwcf();
                        while (drReader.Read())
                        {
                            pmObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            pmObject.PraantCode = drReader["PraantCode"].ToString();
                            pmObject.PraantName = drReader["PraantName"].ToString();
                            pmObject.PasswordExpiryDayCount = (drReader["PasswordExpiryDayCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PasswordExpiryDayCount"]));
                        }
                        logInData.PraantData = pmObject;
                        #endregion

                        #region StaticMaster
                        List<StaticMasterBALwcf> smList = new List<StaticMasterBALwcf>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            StaticMasterBALwcf staticObj = new StaticMasterBALwcf();
                            staticObj.StaticID = Convert.ToInt32(drReader["StaticID"]);
                            staticObj.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            staticObj.EntityType = drReader["EntityType"].ToString();
                            staticObj.Code = drReader["Code"].ToString();
                            staticObj.CodeForDisplay = drReader["CodeForDisplay"].ToString();
                            staticObj.showAnnualBaithak = drReader["IsShow"].ToString();
                            staticObj.DisplaySequence = Convert.ToInt32(drReader["DisplaySequence"]);
                            staticObj.ViewOnly = Convert.ToInt32(drReader["ViewOnly"]);
                            staticObj.myear = drReader["myear"].ToString();

                            smList.Add(staticObj);
                        }
                        logInData.StaticMasterList = smList;
                        #endregion

                        #region StateMaster
                        List<StateMasterBALwcf> stateList = new List<StateMasterBALwcf>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            StateMasterBALwcf stateObj = new StateMasterBALwcf();
                            stateObj.StateID = Convert.ToInt32(drReader["StateID"]);
                            stateObj.GSTStateCode = drReader["GSTStateCode"].ToString();
                            stateObj.Code = drReader["Code"].ToString();
                            stateObj.StateName = drReader["StateName"].ToString();
                            stateList.Add(stateObj);
                        }
                        logInData.StateMasterList = stateList;
                        #endregion

                        #region LevelMaster
                        List<LevelMasterBALwcf> lmList = new List<LevelMasterBALwcf>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            LevelMasterBALwcf lmObj = new LevelMasterBALwcf();
                            lmObj.LevelID = Convert.ToInt32(drReader["LevelID"]);
                            lmObj.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            lmObj.LevelName = drReader["LevelName"].ToString();
                            lmObj.Hierarchy = Convert.ToInt32(drReader["Hierarchy"]);
                            lmObj.NameForDisplay = drReader["NameForDisplay"].ToString();
                            lmList.Add(lmObj);
                        }
                        logInData.LevelMasterList = lmList;
                        #endregion

                        #region Gatividhi
                        List<GatividhiMasterBALwcf> gmList = new List<GatividhiMasterBALwcf>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            GatividhiMasterBALwcf gmObj = new GatividhiMasterBALwcf();
                            gmObj.GatividhiID = Convert.ToInt32(drReader["GatividhiID"]);
                            gmObj.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            gmObj.GatividhiName = drReader["GatividhiName"].ToString();
                            gmList.Add(gmObj);
                        }
                        logInData.GatividhiMasterList = gmList;
                        #endregion

                        #region Aayaam
                        List<AayaamMasterBALwcf> amList = new List<AayaamMasterBALwcf>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            AayaamMasterBALwcf amObj = new AayaamMasterBALwcf();
                            amObj.AayaamID = Convert.ToInt32(drReader["AayaamID"]);
                            amObj.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            amObj.AayaamName = drReader["AayaamName"].ToString();
                            amList.Add(amObj);
                        }
                        logInData.AayaamMasterList = amList;
                        #endregion

                        #region Daayitva
                        List<DaayitvaMasterBALwcf> dmList = new List<DaayitvaMasterBALwcf>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            DaayitvaMasterBALwcf dmObj = new DaayitvaMasterBALwcf();
                            dmObj.DaayitvaID = Convert.ToInt32(drReader["DaayitvaID"]);
                            dmObj.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            dmObj.DaayitvaName = drReader["DaayitvaName"].ToString();
                            dmObj.DaayitvaForID = Convert.ToInt32(drReader["DaayitvaForID"]);
                            dmObj.DaayitvaForCode = drReader["DaayitvaForCode"].ToString();
                            dmList.Add(dmObj);
                        }
                        logInData.DaayitvaMasterList = dmList;
                        #endregion

                        #region GeoUnits accessible to the user
                        List<GeoUnitMasterBALwcf> guList = new List<GeoUnitMasterBALwcf>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            GeoUnitMasterBALwcf guObj = new GeoUnitMasterBALwcf();
                            guObj.GeoUnitID = Convert.ToInt32(drReader["GeoUnitID"]);
                            guObj.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            guObj.GeoUnitName = drReader["GeoUnitName"].ToString();
                            guObj.LevelID = (drReader["LevelID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LevelID"]));
                            guObj.DisplaySequence = (drReader["DisplaySequence"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DisplaySequence"]));
                            guObj.HasGraaminKshetra = (drReader["HasGraaminKshetra"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasGraaminKshetra"]));
                            guObj.ParentKshetraID = (drReader["ParentKshetraID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentKshetraID"]));
                            guObj.ParentPraantID = (drReader["ParentPraantID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentPraantID"]));
                            guObj.ParentMahaanagarID = (drReader["ParentMahaanagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentMahaanagarID"]));
                            guObj.ParentVibhaagID = (drReader["ParentVibhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentVibhaagID"]));
                            guObj.ParentBhaagID = (drReader["ParentBhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentBhaagID"]));
                            guObj.ParentNagarID = (drReader["ParentNagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentNagarID"]));
                            guObj.ParentShaharID = (drReader["ParentShaharID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentShaharID"]));
                            guObj.ParentMandalID = (drReader["ParentMandalID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentMandalID"]));
                            guObj.ParentGraamID = (drReader["ParentGraamID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentGraamID"]));
                            guObj.ParentVastiID = (drReader["ParentVastiID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentVastiID"]));

                            guList.Add(guObj);
                        }
                        logInData.GeoUnitList = guList;
                        #endregion

                        #region UserData
                        UserDetailBALwcf udObject = new UserDetailBALwcf();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            udObject.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            udObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            udObject.FullName = drReader["FullName"].ToString();
                            udObject.MobileNumber = drReader["MobileNumber"].ToString();
                            udObject.Email = drReader["Email"].ToString();
                            udObject.BirthDate = (drReader["BirthDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["BirthDate"]));
                            udObject.PreferredLanguageID = (drReader["PreferredLanguageID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PreferredLanguageID"]));
                            udObject.PreferredLanguageCode = drReader["PreferredLanguageCode"].ToString();
                            udObject.LinkedVastiID = (drReader["LinkedVastiID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LinkedVastiID"]));
                            udObject.LinkedVastiName = drReader["LinkedVastiName"].ToString();
                            udObject.LinkedGraamID = (drReader["LinkedGraamID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LinkedGraamID"]));
                            udObject.LinkedGraamName = drReader["LinkedGraamName"].ToString();
                            udObject.LinkedShaakhaaID = (drReader["LinkedShaakhaaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LinkedShaakhaaID"]));
                            udObject.LinkedShaakhaaName = drReader["LinkedShaakhaaName"].ToString();
                            udObject.DaayitvaID = (drReader["DaayitvaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaID"]));
                            udObject.DaayitvaName = drReader["DaayitvaName"].ToString();
                            udObject.DaayitvaNameforshow = drReader["DaayitvaNameforshow"].ToString();
                            udObject.LevelID = (drReader["LevelID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LevelID"]));
                            udObject.LevelName = drReader["LevelName"].ToString();
                            udObject.SwayamsevakDaayitvaID = (drReader["SwayamsevakDaayitvaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SwayamsevakDaayitvaID"]));
                            udObject.DaayitvaGeoUnitID = (drReader["DaayitvaGeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaGeoUnitID"]));
                            udObject.DaayitvaGeoUnitName = drReader["DaayitvaGeoUnitName"].ToString();
                            udObject.DaayitvaStartYear = (drReader["DaayitvaStartYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaStartYear"]));
                            udObject.LinkedGeoUnitHierarchy = drReader["LinkedGeoUnitHierarchy"].ToString();
                            udObject.IsFirstLogin = (drReader["IsFirstLogin"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsFirstLogin"]));
                            udObject.LastLoginTimeStamp = (drReader["LastLoginTimeStamp"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["LastLoginTimeStamp"]));
                            udObject.LastLoginTimeStampStr = (drReader["LastLoginTimeStamp"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["LastLoginTimeStamp"]).ToString("yyyy-MM-dd HH:mm:ss"));
                            udObject.DataUpdatedTimeStamp = (drReader["DataUpdatedTimeStamp"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["DataUpdatedTimeStamp"]));
                            udObject.DataUpdatedTimeStampStr = (drReader["DataUpdatedTimeStamp"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["DataUpdatedTimeStamp"]).ToString("yyyy-MM-dd HH:mm:ss"));
                            udObject.IsPravaasiKaaryakartaa = (drReader["IsPravaasiDaayitva"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsPravaasiDaayitva"]));
                            udObject.otpuser = (drReader["otpuser"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["otpuser"]));
                            udObject.can_edit = (drReader["can_edit"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["can_edit"]));
                        }
                        logInData.UserData = udObject;

                        List<AbhiyanSwayamsevakBALwcf> udObjectAbhiyanList = new List<AbhiyanSwayamsevakBALwcf>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            AbhiyanSwayamsevakBALwcf udObjectAbhiyan = new AbhiyanSwayamsevakBALwcf();
                            udObjectAbhiyan.AbhiyanSwayamsevakID = Convert.ToInt32(drReader["AbhiyanSwayamsevakID"]);
                            udObjectAbhiyan.FullName = drReader["FullName"].ToString();
                            udObjectAbhiyan.MobileNumber = drReader["MobileNumber"].ToString();
                            udObjectAbhiyan.Email = drReader["Email"].ToString();
                            udObjectAbhiyan.PreferredLanguageID = (drReader["PreferredLanguageID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PreferredLanguageID"]));
                            udObjectAbhiyan.PreferredLanguageCode = drReader["PreferredLanguageCode"].ToString();
                            udObjectAbhiyan.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            udObjectAbhiyan.GeoUnitName = drReader["GeoUnitName"].ToString();
                            udObjectAbhiyan.LevelName = drReader["LevelName"].ToString();
                            udObjectAbhiyan.ParentBhaagID = (drReader["ParentBhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentBhaagID"]));
                            udObjectAbhiyan.ParentNagarID = (drReader["ParentNagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentNagarID"]));
                            udObjectAbhiyan.ParentMandalID = (drReader["ParentMandalID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentMandalID"]));
                            udObjectAbhiyan.AbhiyaDaayitvaID = (drReader["AbhiyaDaayitvaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AbhiyaDaayitvaID"]));
                            udObjectAbhiyan.ParentMahaanagarID = (drReader["ParentMahaanagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentMahaanagarID"]));
                            udObjectAbhiyan.ParentVibhaagID = (drReader["ParentVibhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentVibhaagID"]));
                            udObjectAbhiyan.DaayityaName = drReader["DaayityaName"].ToString();
                            udObjectAbhiyanList.Add(udObjectAbhiyan);
                        }

                        logInData.AbhiyanSwayamsevakData = udObjectAbhiyanList;

                        #endregion

                    }

                }

            }
            catch (Exception e)
            {
                throw e;
            }

            return logInData;
        }

        public static List<SwayamsevakForAppGridBALwcf> GetSwayamsevaksForAppGrid(GetSwayamsevaksForAppGridRequest reqObj)
        {
            List<SwayamsevakForAppGridBALwcf> swList = new List<SwayamsevakForAppGridBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevaksForAppGrid";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    #region Parameters
                    cmd.Parameters.AddWithValue("@iAppUserID", reqObj.AppUserID);
                    cmd.Parameters.AddWithValue("@iSearchCriteria", reqObj.SearchCriteria);
                    cmd.Parameters.AddWithValue("@iBloodGroupID", reqObj.BloodGroupID);
                    cmd.Parameters.AddWithValue("@iMotherTongueID", reqObj.MotherTongueID);
                    cmd.Parameters.AddWithValue("@iShaakhaaExperienceYearID", reqObj.ShaakhaaExperienceYearID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", reqObj.GeoUnitID);
                    cmd.Parameters.AddWithValue("@iIsPratidnyit", reqObj.IsPratidnyit);
                    cmd.Parameters.AddWithValue("@iPratidnyaYear", reqObj.PratidnyaYear);
                    cmd.Parameters.AddWithValue("@iIsGanaveshComplete", reqObj.IsGanaveshComplete);
                    cmd.Parameters.AddWithValue("@iNoCap", reqObj.NoCap);
                    cmd.Parameters.AddWithValue("@iNoShirt", reqObj.NoShirt);
                    cmd.Parameters.AddWithValue("@iNoPant", reqObj.NoPant);
                    cmd.Parameters.AddWithValue("@iNoBelt", reqObj.NoBelt);
                    cmd.Parameters.AddWithValue("@iNoShoes", reqObj.NoShoes);
                    cmd.Parameters.AddWithValue("@iNoSocks", reqObj.NoSocks);
                    cmd.Parameters.AddWithValue("@iNoDanda", reqObj.NoDanda);
                    cmd.Parameters.AddWithValue("@iVehicleType", reqObj.VehicleType);
                    cmd.Parameters.AddWithValue("@iHasDriver", reqObj.HasDriver);
                    cmd.Parameters.AddWithValue("@iSanghaShikshanCode", reqObj.SanghaShikshanCode);
                    cmd.Parameters.AddWithValue("@iSanghaShikshanYearFrom", reqObj.SanghaShikshanYearFrom);
                    cmd.Parameters.AddWithValue("@iSanghaShikshanYearTo", reqObj.SanghaShikshanYearTo);
                    cmd.Parameters.AddWithValue("@iHasBeenOTCShikshak", reqObj.HasBeenOTCShikshak);
                    cmd.Parameters.AddWithValue("@iMukhyaShaaririkVishayCodes", reqObj.MukhyaShaaririkVishayCodes);
                    cmd.Parameters.AddWithValue("@iAnyaShaaririkVishayCodes", reqObj.AnyaShaaririkVishayCodes);
                    cmd.Parameters.AddWithValue("@iPrathamVaadyaCodes", reqObj.PrathamVaadyaCodes);
                    cmd.Parameters.AddWithValue("@iDwitiyaVaadyaCodes", reqObj.DwitiyaVaadyaCodes);
                    cmd.Parameters.AddWithValue("@iTrutiyaVaadyaCodes", reqObj.TrutiyaVaadyaCodes);
                    cmd.Parameters.AddWithValue("@iAnyaVaadyaCodes", reqObj.AnyaVaadyaCodes);
                    cmd.Parameters.AddWithValue("@iIsUnderstandLipiPrathamVaadya", reqObj.IsUnderstandLipiPrathamVaadya);
                    cmd.Parameters.AddWithValue("@iIsUnderstandLipiDwitiyaVaadya", reqObj.IsUnderstandLipiDwitiyaVaadya);
                    cmd.Parameters.AddWithValue("@iIsUnderstandLipiTrutiyaVaadya", reqObj.IsUnderstandLipiTrutiyaVaadya);
                    cmd.Parameters.AddWithValue("@iIsUnderstandLipiAnyaVaadya", reqObj.IsUnderstandLipiAnyaVaadya);
                    cmd.Parameters.AddWithValue("@iRachanaaCountPrathamVaadya", reqObj.RachanaaCountPrathamVaadya);
                    cmd.Parameters.AddWithValue("@iRachanaaCountDwitiyaVaadya", reqObj.RachanaaCountDwitiyaVaadya);
                    cmd.Parameters.AddWithValue("@iRachanaaCountTrutiyaVaadya", reqObj.RachanaaCountTrutiyaVaadya);
                    cmd.Parameters.AddWithValue("@iRachanaaCountAnyaVaadya", reqObj.RachanaaCountAnyaVaadya);
                    cmd.Parameters.AddWithValue("@iOccupationCategoryID", reqObj.OccupationCategoryID);
                    cmd.Parameters.AddWithValue("@iEducationUniversityID", reqObj.EducationUniversityID);
                    cmd.Parameters.AddWithValue("@iEducationUniversityName", reqObj.EducationUniversityName);
                    cmd.Parameters.AddWithValue("@iEducationInstitutionID", reqObj.EducationInstitutionID);
                    cmd.Parameters.AddWithValue("@iEducationInstitutionName", reqObj.EducationInstitutionName);
                    cmd.Parameters.AddWithValue("@iEducationProgramID", reqObj.EducationProgramID);
                    cmd.Parameters.AddWithValue("@iEducationProgramName", reqObj.EducationProgramName);
                    cmd.Parameters.AddWithValue("@iEducationCourseID", reqObj.EducationCourseID);
                    cmd.Parameters.AddWithValue("@iEducationCourseName", reqObj.EducationCourseName);
                    cmd.Parameters.AddWithValue("@iEducationStandardID", reqObj.EducationStandardID);
                    cmd.Parameters.AddWithValue("@iEducationStandardName", reqObj.EducationStandardName);
                    cmd.Parameters.AddWithValue("@iGovernmentDepartment", reqObj.GovernmentDepartment);
                    cmd.Parameters.AddWithValue("@iDesignation", reqObj.Designation);
                    cmd.Parameters.AddWithValue("@iOfficeLocation", reqObj.OfficeLocation);
                    cmd.Parameters.AddWithValue("@iWeeklyOffDayIDs", reqObj.WeeklyOffDayIDs);
                    cmd.Parameters.AddWithValue("@iOrganizationName", reqObj.OrganizationName);
                    cmd.Parameters.AddWithValue("@iIndustryVertical", reqObj.IndustryVertical);
                    cmd.Parameters.AddWithValue("@iOrganizationAtRetirement", reqObj.OrganizationAtRetirement);
                    cmd.Parameters.AddWithValue("@iDesignationAtRetirement", reqObj.DesignationAtRetirement);
                    cmd.Parameters.AddWithValue("@iDepartmentAtRetirement", reqObj.DepartmentAtRetirement);
                    cmd.Parameters.AddWithValue("@iDaayitvaForID", reqObj.DaayitvaForID);
                    cmd.Parameters.AddWithValue("@iDaayitvaID", reqObj.DaayitvaID);
                    cmd.Parameters.AddWithValue("@iDaayitvaLevelID", reqObj.DaayitvaLevelID);
                    cmd.Parameters.AddWithValue("@iDaayitvaGeoUnitID", reqObj.DaayitvaGeoUnitID);
                    cmd.Parameters.AddWithValue("@iIsNoDaayitva", reqObj.IsNoDaayitva);
                    cmd.Parameters.AddWithValue("@iIsPravaasi", reqObj.IsPravaasi);
                    cmd.Parameters.AddWithValue("@iSanghaPreritSansthaaID", reqObj.SanghaPreritSansthaaID);
                    cmd.Parameters.AddWithValue("@iSocialOrganizationName", reqObj.SocialOrganizationName);
                    cmd.Parameters.AddWithValue("@iSortOrder", reqObj.SortOrder);

                    #endregion

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Swayamsevaks
                        while (drReader.Read())
                        {
                            if (swList.Exists(swItem => swItem.SwayamsevakID == Convert.ToInt32(drReader["SwayamsevakID"])))
                                continue;
                            SwayamsevakForAppGridBALwcf swObject = new SwayamsevakForAppGridBALwcf();

                            swObject.SwayamsevakID = (drReader["SwayamsevakID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SwayamsevakID"]));
                            swObject.PraantID = (drReader["PraantID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraantID"]));
                            swObject.IsPravaasiDaayitva = (drReader["IsPravaasiDaayitva"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["IsPravaasiDaayitva"]));


                            //swObject.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            //swObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            //swObject.IsPravaasiDaayitva = Convert.ToInt32(drReader["IsPravaasiDaayitva"]);
                            swObject.FullName = drReader["FullName"].ToString();
                            swObject.MobileNumber = drReader["MobileNumber"].ToString();
                            swObject.Email = drReader["Email"].ToString();
                            swObject.CanUseApp = (drReader["CanUseApp"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["CanUseApp"]));
                            //swObject.PreferredLanguageID = (drReader["PreferredLanguageID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PreferredLanguageID"]));
                            //swObject.PreferredLanguageCode = drReader["PreferredLanguageCode"].ToString();
                            swObject.SwayamsevakDaayitvaID = (drReader["SwayamsevakDaayitvaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SwayamsevakDaayitvaID"]));
                            swObject.DaayitvaGeoUnitID = (drReader["DaayitvaGeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaGeoUnitID"]));
                            swObject.DaayitvaGeoUnitName = drReader["DaayitvaGeoUnitName"].ToString();
                            swObject.DaayitvaID = (drReader["DaayitvaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaID"]));
                            swObject.DaayitvaName = drReader["DaayitvaName"].ToString();
                            swObject.LevelID = (drReader["LevelID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LevelID"]));
                            swObject.LevelName = drReader["LevelName"].ToString();
                            swObject.DaayitvaStartYear = (drReader["DaayitvaStartYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaStartYear"]));
                            swObject.GatividhiName = drReader["GatividhiName"].ToString();
                            swObject.AayaamName = drReader["AayaamName"].ToString();
                            swObject.can_edit = (drReader["can_edit"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["can_edit"]));
                            swList.Add(swObject);
                        }
                        #endregion


                        return swList;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static void DeleteSwayamsevakDataForApp(Int32 swayamsevakID)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spDeleteSwayamsevakDataForApp";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static List<SwayamsevakFullDetailBALwcfforexcel> SwayamsevakExportForApp(SwayamsevakExportForAppRequest reqObj)
        {
            List<SwayamsevakFullDetailBALwcfforexcel> swList = new List<SwayamsevakFullDetailBALwcfforexcel>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spSwayamsevakExportForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;
                    #region Parameters
                    cmd.Parameters.AddWithValue("@iAppUserID", reqObj.AppUserID);
                    cmd.Parameters.AddWithValue("@iSearchCriteria", reqObj.SearchCriteria);
                    cmd.Parameters.AddWithValue("@iBloodGroupID", reqObj.BloodGroupID);
                    cmd.Parameters.AddWithValue("@iMotherTongueID", reqObj.MotherTongueID);
                    cmd.Parameters.AddWithValue("@iShaakhaaExperienceYearID", reqObj.ShaakhaaExperienceYearID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", reqObj.GeoUnitID);
                    cmd.Parameters.AddWithValue("@iIsPratidnyit", reqObj.IsPratidnyit);
                    cmd.Parameters.AddWithValue("@iPratidnyaYear", reqObj.PratidnyaYear);
                    cmd.Parameters.AddWithValue("@iIsGanaveshComplete", reqObj.IsGanaveshComplete);
                    cmd.Parameters.AddWithValue("@iNoCap", reqObj.NoCap);
                    cmd.Parameters.AddWithValue("@iNoShirt", reqObj.NoShirt);
                    cmd.Parameters.AddWithValue("@iNoPant", reqObj.NoPant);
                    cmd.Parameters.AddWithValue("@iNoBelt", reqObj.NoBelt);
                    cmd.Parameters.AddWithValue("@iNoShoes", reqObj.NoShoes);
                    cmd.Parameters.AddWithValue("@iNoSocks", reqObj.NoSocks);
                    cmd.Parameters.AddWithValue("@iNoDanda", reqObj.NoDanda);
                    cmd.Parameters.AddWithValue("@iVehicleType", reqObj.VehicleType);
                    cmd.Parameters.AddWithValue("@iHasDriver", reqObj.HasDriver);
                    cmd.Parameters.AddWithValue("@iSanghaShikshanCode", reqObj.SanghaShikshanCode);
                    cmd.Parameters.AddWithValue("@iSanghaShikshanYearFrom", reqObj.SanghaShikshanYearFrom);
                    cmd.Parameters.AddWithValue("@iSanghaShikshanYearTo", reqObj.SanghaShikshanYearTo);
                    cmd.Parameters.AddWithValue("@iHasBeenOTCShikshak", reqObj.HasBeenOTCShikshak);
                    cmd.Parameters.AddWithValue("@iMukhyaShaaririkVishayCodes", reqObj.MukhyaShaaririkVishayCodes);
                    cmd.Parameters.AddWithValue("@iAnyaShaaririkVishayCodes", reqObj.AnyaShaaririkVishayCodes);
                    cmd.Parameters.AddWithValue("@iPrathamVaadyaCodes", reqObj.PrathamVaadyaCodes);
                    cmd.Parameters.AddWithValue("@iDwitiyaVaadyaCodes", reqObj.DwitiyaVaadyaCodes);
                    cmd.Parameters.AddWithValue("@iTrutiyaVaadyaCodes", reqObj.TrutiyaVaadyaCodes);
                    cmd.Parameters.AddWithValue("@iAnyaVaadyaCodes", reqObj.AnyaVaadyaCodes);
                    cmd.Parameters.AddWithValue("@iIsUnderstandLipiPrathamVaadya", reqObj.IsUnderstandLipiPrathamVaadya);
                    cmd.Parameters.AddWithValue("@iIsUnderstandLipiDwitiyaVaadya", reqObj.IsUnderstandLipiDwitiyaVaadya);
                    cmd.Parameters.AddWithValue("@iIsUnderstandLipiTrutiyaVaadya", reqObj.IsUnderstandLipiTrutiyaVaadya);
                    cmd.Parameters.AddWithValue("@iIsUnderstandLipiAnyaVaadya", reqObj.IsUnderstandLipiAnyaVaadya);
                    cmd.Parameters.AddWithValue("@iRachanaaCountPrathamVaadya", reqObj.RachanaaCountPrathamVaadya);
                    cmd.Parameters.AddWithValue("@iRachanaaCountDwitiyaVaadya", reqObj.RachanaaCountDwitiyaVaadya);
                    cmd.Parameters.AddWithValue("@iRachanaaCountTrutiyaVaadya", reqObj.RachanaaCountTrutiyaVaadya);
                    cmd.Parameters.AddWithValue("@iRachanaaCountAnyaVaadya", reqObj.RachanaaCountAnyaVaadya);

                    cmd.Parameters.AddWithValue("@iOccupationCategoryID", reqObj.OccupationCategoryID);
                    cmd.Parameters.AddWithValue("@iEducationUniversityID", reqObj.EducationUniversityID);
                    cmd.Parameters.AddWithValue("@iEducationUniversityName", reqObj.EducationUniversityName);
                    cmd.Parameters.AddWithValue("@iEducationInstitutionID", reqObj.EducationInstitutionID);
                    cmd.Parameters.AddWithValue("@iEducationInstitutionName", reqObj.EducationInstitutionName);
                    cmd.Parameters.AddWithValue("@iEducationProgramID", reqObj.EducationProgramID);
                    cmd.Parameters.AddWithValue("@iEducationProgramName", reqObj.EducationProgramName);
                    cmd.Parameters.AddWithValue("@iEducationCourseID", reqObj.EducationCourseID);
                    cmd.Parameters.AddWithValue("@iEducationCourseName", reqObj.EducationCourseName);
                    cmd.Parameters.AddWithValue("@iEducationStandardID", reqObj.EducationStandardID);
                    cmd.Parameters.AddWithValue("@iEducationStandardName", reqObj.EducationStandardName);

                    cmd.Parameters.AddWithValue("@iGovernmentDepartment", reqObj.GovernmentDepartment);
                    cmd.Parameters.AddWithValue("@iDesignation", reqObj.Designation);
                    cmd.Parameters.AddWithValue("@iOfficeLocation", reqObj.OfficeLocation);
                    cmd.Parameters.AddWithValue("@iWeeklyOffDayIDs", reqObj.WeeklyOffDayIDs);
                    cmd.Parameters.AddWithValue("@iOrganizationName", reqObj.OrganizationName);
                    cmd.Parameters.AddWithValue("@iIndustryVertical", reqObj.IndustryVertical);
                    cmd.Parameters.AddWithValue("@iOrganizationAtRetirement", reqObj.OrganizationAtRetirement);
                    cmd.Parameters.AddWithValue("@iDesignationAtRetirement", reqObj.DesignationAtRetirement);
                    cmd.Parameters.AddWithValue("@iDepartmentAtRetirement", reqObj.DepartmentAtRetirement);
                    cmd.Parameters.AddWithValue("@iDaayitvaForID", reqObj.DaayitvaForID);
                    cmd.Parameters.AddWithValue("@iDaayitvaID", reqObj.DaayitvaID);
                    cmd.Parameters.AddWithValue("@iDaayitvaLevelID", reqObj.DaayitvaLevelID);
                    cmd.Parameters.AddWithValue("@iDaayitvaGeoUnitID", reqObj.DaayitvaGeoUnitID);
                    cmd.Parameters.AddWithValue("@iIsNoDaayitva", reqObj.IsNoDaayitva);
                    cmd.Parameters.AddWithValue("@iIsPravaasi", reqObj.IsPravaasi);
                    cmd.Parameters.AddWithValue("@iSanghaPreritSansthaaID", reqObj.SanghaPreritSansthaaID);
                    cmd.Parameters.AddWithValue("@iSocialOrganizationName", reqObj.SocialOrganizationName);
                    cmd.Parameters.AddWithValue("@iSortOrder", reqObj.SortOrder);
                    cmd.Parameters.AddWithValue("@pagenumber", reqObj.pageno);
                    #endregion

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            if (swList.Exists(swItem => swItem.BasicInfo.SwayamsevakID == Convert.ToInt32(drReader["SwayamsevakID"])))
                                continue;

                            SwayamsevakFullDetailBALwcfforexcel swObject = new SwayamsevakFullDetailBALwcfforexcel();

                            swObject.noofpage = new pagination();
                            swObject.noofpage.noofpages = drReader["noofpage"].ToString();


                            #region Basic Info
                            swObject.BasicInfo = new SwayamsevakBasicInfoBALwcf();
                            swObject.BasicInfo.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swObject.BasicInfo.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swObject.BasicInfo.FullName = drReader["FullName"].ToString();
                            swObject.BasicInfo.MobileNumber = drReader["MobileNumber"].ToString();
                            swObject.BasicInfo.Email = drReader["Email"].ToString();
                            swObject.BasicInfo.LinkedGeoUnitID = (drReader["LinkedGeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LinkedGeoUnitID"]));
                            swObject.BasicInfo.LinkedGeoUnitName = drReader["LinkedGeoUnitName"].ToString();
                            swObject.BasicInfo.LinkedShaakhaaID = (drReader["LinkedShaakhaaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LinkedShaakhaaID"]));
                            swObject.BasicInfo.LinkedShaakhaaName = drReader["LinkedShaakhaaName"].ToString();
                            swObject.BasicInfo.PreferredLanguageID = (drReader["PreferredLanguageID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PreferredLanguageID"]));
                            swObject.BasicInfo.PreferredLanguageCode = drReader["PreferredLanguageCode"].ToString();
                            swObject.BasicInfo.CanUseApp = (drReader["CanUseApp"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["CanUseApp"]));
                            #endregion

                            #region Other Info
                            swObject.OtherInfo = new SwayamsevakOtherInfoBALwcf();
                            swObject.OtherInfo.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swObject.OtherInfo.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swObject.OtherInfo.SwayamsevakOtherInfoID = (drReader["SwayamsevakOtherInfoID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SwayamsevakOtherInfoID"]));
                            swObject.OtherInfo.AddressID = (drReader["AddressID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AddressID"]));
                            swObject.OtherInfo.CurrentAddressLine1 = drReader["CurrentAddressLine1"].ToString();
                            swObject.OtherInfo.CurrentAddressLine2 = drReader["CurrentAddressLine2"].ToString();
                            swObject.OtherInfo.CurrentGraamName = drReader["CurrentGraamName"].ToString();
                            swObject.OtherInfo.CurrentPostOffice = drReader["CurrentPostOffice"].ToString();
                            swObject.OtherInfo.CurrentDistrictID = (drReader["CurrentDistrictID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CurrentDistrictID"]));
                            swObject.OtherInfo.CurrentDistrictName = drReader["CurrentDistrictName"].ToString();
                            swObject.OtherInfo.CurrentPinCode = drReader["CurrentPinCode"].ToString();
                            swObject.OtherInfo.CurrentStateID = (drReader["CurrentStateID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CurrentStateID"]));
                            swObject.OtherInfo.CurrentStateName = drReader["CurrentStateName"].ToString();
                            swObject.OtherInfo.PermanentAddressLine1 = drReader["PermanentAddressLine1"].ToString();
                            swObject.OtherInfo.PermanentAddressLine2 = drReader["PermanentAddressLine2"].ToString();
                            swObject.OtherInfo.PermanentGraamName = drReader["PermanentGraamName"].ToString();
                            swObject.OtherInfo.PermanentPostOffice = drReader["PermanentPostOffice"].ToString();
                            swObject.OtherInfo.PermanentDistrictID = (drReader["PermanentDistrictID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PermanentDistrictID"]));
                            swObject.OtherInfo.PermanentDistrictName = drReader["PermanentDistrictName"].ToString();
                            swObject.OtherInfo.PermanentPinCode = drReader["PermanentPinCode"].ToString();
                            swObject.OtherInfo.PermanentStateID = (drReader["PermanentStateID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PermanentStateID"]));
                            swObject.OtherInfo.PermanentStateName = drReader["PermanentStateName"].ToString();
                            swObject.OtherInfo.BloodGroupID = (drReader["BloodGroupID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BloodGroupID"]));
                            swObject.OtherInfo.BloodGroupCode = drReader["BloodGroupCode"].ToString();
                            swObject.OtherInfo.MotherTongueID = (drReader["MotherTongueID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MotherTongueID"]));
                            swObject.OtherInfo.MotherTongueCode = drReader["MotherTongueCode"].ToString();
                            swObject.OtherInfo.BirthDate = (drReader["BirthDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["BirthDate"]));
                            swObject.OtherInfo.BirthDateStr = (drReader["BirthDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["BirthDate"]).ToString("yyyy-MM-dd"));
                            swObject.OtherInfo.SanghaPraveshYear = (drReader["SanghaPraveshYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SanghaPraveshYear"]));
                            swObject.OtherInfo.FacebookUsage = drReader["FacebookUsage"].ToString();
                            swObject.OtherInfo.TwitterUsage = drReader["TwitterUsage"].ToString();
                            swObject.OtherInfo.KooUsage = drReader["KooUsage"].ToString();
                            swObject.OtherInfo.InstagramUsage = drReader["InstagramUsage"].ToString();
                            swObject.OtherInfo.IsPratidnyit = (drReader["IsPratidnyit"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsPratidnyit"]));
                            swObject.OtherInfo.PratidnyaYear = (drReader["PratidnyaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PratidnyaYear"]));
                            swObject.OtherInfo.IsGanaveshComplete = (drReader["IsGanaveshComplete"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsGanaveshComplete"]));
                            swObject.OtherInfo.HasCap = (drReader["HasCap"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasCap"]));
                            swObject.OtherInfo.HasShirt = (drReader["HasShirt"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasShirt"]));
                            swObject.OtherInfo.HasPant = (drReader["HasPant"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasPant"]));
                            swObject.OtherInfo.HasBelt = (drReader["HasBelt"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBelt"]));
                            swObject.OtherInfo.HasShoes = (drReader["HasShoes"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasShoes"]));
                            swObject.OtherInfo.HasSocks = (drReader["HasSocks"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasSocks"]));
                            swObject.OtherInfo.HasDanda = (drReader["HasDanda"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasDanda"]));

                            swObject.OtherInfo.HasShaakhaaSanchaalanExperience = (drReader["HasShaakhaaSanchaalanExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasShaakhaaSanchaalanExperience"]));
                            swObject.OtherInfo.HasBaalShaakhaaExperience = (drReader["HasBaalShaakhaaExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBaalShaakhaaExperience"]));
                            swObject.OtherInfo.HasTarunVidyaarthiShaakhaaExperience = (drReader["HasTarunVidyaarthiShaakhaaExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasTarunVidyaarthiShaakhaaExperience"]));
                            swObject.OtherInfo.HasTarunVyavasaayeeShaakhaaExperience = (drReader["HasTarunVyavasaayeeShaakhaaExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasTarunVyavasaayeeShaakhaaExperience"]));
                            swObject.OtherInfo.HasProudhaVyavasaayeeShaakhaaExperience = (drReader["HasProudhaVyavasaayeeShaakhaaExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasProudhaVyavasaayeeShaakhaaExperience"]));
                            swObject.OtherInfo.ShaakhaaExperienceYearID = (drReader["ShaakhaaExperienceYearID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaExperienceYearID"]));
                            swObject.OtherInfo.ShaakhaaExperienceYearCode = drReader["ShaakhaaExperienceYearCode"].ToString();
                            swObject.OtherInfo.HasShaakhaaOpeningExperience = (drReader["HasShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasShaakhaaOpeningExperience"]));
                            swObject.OtherInfo.HasBaalShaakhaaOpeningExperience = (drReader["HasBaalShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBaalShaakhaaOpeningExperience"]));
                            swObject.OtherInfo.HasTarunVidyaarthiShaakhaaOpeningExperience = (drReader["HasTarunVidyaarthiShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasTarunVidyaarthiShaakhaaOpeningExperience"]));
                            swObject.OtherInfo.HasTarunVyavasaayeeShaakhaaOpeningExperience = (drReader["HasTarunVyavasaayeeShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasTarunVyavasaayeeShaakhaaOpeningExperience"]));
                            swObject.OtherInfo.HasProudhaVyavasaayeeShaakhaaOpeningExperience = (drReader["HasProudhaVyavasaayeeShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasProudhaVyavasaayeeShaakhaaOpeningExperience"]));

                            swObject.OtherInfo.Has2WVehicle = (drReader["Has4WVehicle"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["Has2WVehicle"]));
                            swObject.OtherInfo.Has3WVehicle = (drReader["Has3WVehicle"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["Has3WVehicle"]));
                            swObject.OtherInfo.Has4WVehicle = (drReader["Has4WVehicle"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["Has4WVehicle"]));
                            swObject.OtherInfo.HasVehicleDriver = (drReader["HasVehicleDriver"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasVehicleDriver"]));
                            swObject.OtherInfo.AreaOfInterestIDs = drReader["AreaOfInterestIDs"].ToString();
                            swObject.OtherInfo.AreaOfExpertiseIDs = drReader["AreaOfExpertiseIDs"].ToString();
                            swObject.OtherInfo.SecondaryMobileNumber = drReader["SecondaryMobileNumber"].ToString();
                            swObject.OtherInfo.OfficePhoneNumber = drReader["OfficePhoneNumber"].ToString();
                            swObject.OtherInfo.HomePhoneNumber = drReader["HomePhoneNumber"].ToString();
                            swObject.OtherInfo.WhatsAppNumber = drReader["WhatsAppNumber"].ToString();
                            swObject.OtherInfo.SecondaryEmail = drReader["SecondaryEmail"].ToString();
                            swObject.OtherInfo.FacebookPage = drReader["FacebookPage"].ToString();
                            swObject.OtherInfo.TwitterHandle = drReader["TwitterHandle"].ToString();
                            swObject.OtherInfo.InstagramHandle = drReader["InstagramHandle"].ToString();
                            swObject.OtherInfo.KooHandle = drReader["KooHandle"].ToString();
                            swObject.OtherInfo.MaxDaayitva = drReader["MaxDaayitva"].ToString();
                            swObject.OtherInfo.HasBeenVistaarak = (drReader["HasBeenVistaarak"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBeenVistaarak"]));
                            swObject.OtherInfo.HasBeenPrachaarak = (drReader["HasBeenPrachaarak"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBeenPrachaarak"]));
                            swObject.OtherInfo.VistaarakWeekCount = (drReader["VistaarakWeekCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VistaarakWeekCount"]));
                            swObject.OtherInfo.VistaarakMonthCount = (drReader["VistaarakMonthCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VistaarakMonthCount"]));
                            swObject.OtherInfo.VistaarakYearCount = (drReader["VistaarakYearCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VistaarakYearCount"]));
                            swObject.OtherInfo.PrachaarakYearCount = (drReader["PrachaarakYearCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrachaarakYearCount"]));
                            #endregion

                            #region Sangha Shikshan
                            swObject.SanghaShikshan = new SwayamsevakSanghaShikshanBALwcf();
                            swObject.SanghaShikshan.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swObject.SanghaShikshan.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swObject.SanghaShikshan.SwayamsevakSanghaShikshanID = (drReader["SwayamsevakSanghaShikshanID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SwayamsevakSanghaShikshanID"]));
                            swObject.SanghaShikshan.PraathamikYear = (drReader["PraathamikYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraathamikYear"]));
                            swObject.SanghaShikshan.PrathamVarshaYear = (drReader["PrathamVarshaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamVarshaYear"]));
                            swObject.SanghaShikshan.DwitiyaVarshaYear = (drReader["DwitiyaVarshaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaVarshaYear"]));
                            swObject.SanghaShikshan.TrutiyaVarshaYear = (drReader["TrutiyaVarshaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaVarshaYear"]));
                            swObject.SanghaShikshan.YearsAsPraathamikShikshak = (drReader["YearsAsPraathamikShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsPraathamikShikshak"]));
                            swObject.SanghaShikshan.YearsAsPrathamVarshaShikshak = (drReader["YearsAsPrathamVarshaShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsPrathamVarshaShikshak"]));
                            swObject.SanghaShikshan.YearsAsDwitiyaVarshaShikshak = (drReader["YearsAsDwitiyaVarshaShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsDwitiyaVarshaShikshak"]));
                            swObject.SanghaShikshan.YearsAsTrutiyaVarshaShikshak = (drReader["YearsAsTrutiyaVarshaShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsTrutiyaVarshaShikshak"]));
                            #endregion

                            #region All Shaaririk Vishay
                            swObject.AllShaaririkVishay = new SwayamsevakAllShaaririkVishayBALwcf();
                            swObject.AllShaaririkVishay.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swObject.AllShaaririkVishay.DandaFamiliarity = drReader["DandaFamiliarity"].ToString();
                            swObject.AllShaaririkVishay.NiyuddhaFamiliarity = drReader["NiyuddhaFamiliarity"].ToString();
                            swObject.AllShaaririkVishay.YogaasanFamiliarity = drReader["YogaasanFamiliarity"].ToString();
                            swObject.AllShaaririkVishay.YogaChaapFamiliarity = drReader["YogaChaapFamiliarity"].ToString();
                            swObject.AllShaaririkVishay.PadaVinyaasFamiliarity = drReader["PadaVinyaasFamiliarity"].ToString();
                            swObject.AllShaaririkVishay.DandaYuddhaFamiliarity = drReader["DandaYuddhaFamiliarity"].ToString();
                            #endregion

                            #region All Ghosh Vishay
                            swObject.AllGhoshVishay = new SwayamsevakAllGhoshVishayBALwcf();
                            swObject.AllGhoshVishay.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swObject.AllGhoshVishay.VanshiFamiliarity = drReader["VanshiFamiliarity"].ToString();
                            swObject.AllGhoshVishay.VanshiRachanaaCount = (drReader["VanshiRachanaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VanshiRachanaaCount"]));
                            swObject.AllGhoshVishay.VanshiIsUnderstandLipi = (drReader["VanshiIsUnderstandLipi"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["VanshiIsUnderstandLipi"]));

                            swObject.AllGhoshVishay.VenuFamiliarity = drReader["VenuFamiliarity"].ToString();
                            swObject.AllGhoshVishay.VenuRachanaaCount = (drReader["VenuRachanaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VenuRachanaaCount"]));
                            swObject.AllGhoshVishay.VenuIsUnderstandLipi = (drReader["VenuIsUnderstandLipi"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["VenuIsUnderstandLipi"]));

                            swObject.AllGhoshVishay.AanakFamiliarity = drReader["AanakFamiliarity"].ToString();
                            swObject.AllGhoshVishay.AanakRachanaaCount = (drReader["AanakRachanaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AanakRachanaaCount"]));
                            swObject.AllGhoshVishay.AanakIsUnderstandLipi = (drReader["AanakIsUnderstandLipi"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["AanakIsUnderstandLipi"]));

                            swObject.AllGhoshVishay.ShankhaFamiliarity = drReader["ShankhaFamiliarity"].ToString();
                            swObject.AllGhoshVishay.ShankhaRachanaaCount = (drReader["ShankhaRachanaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShankhaRachanaaCount"]));
                            swObject.AllGhoshVishay.ShankhaIsUnderstandLipi = (drReader["ShankhaIsUnderstandLipi"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["ShankhaIsUnderstandLipi"]));

                            swObject.AllGhoshVishay.NaagaangaFamiliarity = drReader["NaagaangaFamiliarity"].ToString();
                            swObject.AllGhoshVishay.NaagaangaRachanaaCount = (drReader["NaagaangaRachanaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["NaagaangaRachanaaCount"]));
                            swObject.AllGhoshVishay.NaagaangaIsUnderstandLipi = (drReader["NaagaangaIsUnderstandLipi"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["NaagaangaIsUnderstandLipi"]));

                            swObject.AllGhoshVishay.TuryaFamiliarity = drReader["TuryaFamiliarity"].ToString();
                            swObject.AllGhoshVishay.TuryaRachanaaCount = (drReader["TuryaRachanaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TuryaRachanaaCount"]));
                            swObject.AllGhoshVishay.TuryaIsUnderstandLipi = (drReader["TuryaIsUnderstandLipi"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["TuryaIsUnderstandLipi"]));

                            swObject.AllGhoshVishay.SwaradaFamiliarity = drReader["SwaradaFamiliarity"].ToString();
                            swObject.AllGhoshVishay.SwaradaRachanaaCount = (drReader["SwaradaRachanaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SwaradaRachanaaCount"]));
                            swObject.AllGhoshVishay.SwaradaIsUnderstandLipi = (drReader["SwaradaIsUnderstandLipi"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["SwaradaIsUnderstandLipi"]));

                            swObject.AllGhoshVishay.GomukhaFamiliarity = drReader["GomukhaFamiliarity"].ToString();
                            swObject.AllGhoshVishay.GomukhaRachanaaCount = (drReader["GomukhaRachanaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GomukhaRachanaaCount"]));
                            swObject.AllGhoshVishay.GomukhaIsUnderstandLipi = (drReader["GomukhaIsUnderstandLipi"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["GomukhaIsUnderstandLipi"]));
                            #endregion

                            #region Sharirik Vishay
                            swObject.ShaaririkVishay = null;
                            #endregion

                            #region Ghosh Vishay
                            swObject.GhoshVishay = null;
                            #endregion

                            #region Occupation
                            swObject.Occupation = new SwayamsevakOccupationBALwcf();
                            swObject.Occupation.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swObject.Occupation.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swObject.Occupation.SwayamsevakOccupationID = (drReader["SwayamsevakOccupationID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SwayamsevakOccupationID"]));
                            swObject.Occupation.OccupationCategoryID = (drReader["OccupationCategoryID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["OccupationCategoryID"]));
                            swObject.Occupation.OccupationCategoryCode = drReader["OccupationCategoryCode"].ToString();

                            swObject.Occupation.EducationUniversityID = (drReader["EducationUniversityID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationUniversityID"]));
                            swObject.Occupation.EducationUniversityName = drReader["EducationUniversityName"].ToString();
                            swObject.Occupation.EducationInstitutionID = (drReader["EducationInstitutionID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationInstitutionID"]));
                            swObject.Occupation.EducationInstitutionName = drReader["EducationInstitutionName"].ToString();
                            swObject.Occupation.EducationStandardID = (drReader["EducationStandardID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationStandardID"]));
                            swObject.Occupation.EducationStandardName = drReader["EducationStandardName"].ToString();
                            swObject.Occupation.EducationProgramID = (drReader["EducationProgramID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationProgramID"]));
                            swObject.Occupation.EducationProgramName = drReader["EducationProgramName"].ToString();
                            swObject.Occupation.EducationCourseID = (drReader["EducationCourseID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationCourseID"]));
                            swObject.Occupation.EducationCourseName = drReader["EducationCourseName"].ToString();

                            swObject.Occupation.EducationExpectedCompletionYear = (drReader["EducationExpectedCompletionYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationExpectedCompletionYear"]));
                            swObject.Occupation.SchoolJuniorCollegeName = drReader["SchoolJuniorCollegeName"].ToString();
                            swObject.Occupation.JuniorCollegeProgramName = drReader["JuniorCollegeProgramName"].ToString();
                            swObject.Occupation.GovernmentDepartment = drReader["GovernmentDepartment"].ToString();
                            swObject.Occupation.Designation = drReader["Designation"].ToString();
                            swObject.Occupation.OfficeLocation = drReader["OfficeLocation"].ToString();
                            swObject.Occupation.WeeklyOffDayIDs = drReader["WeeklyOffDayIDs"].ToString();
                            swObject.Occupation.WeeklyOffCycleID = (drReader["WeeklyOffCycleID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["WeeklyOffCycleID"]));
                            swObject.Occupation.IsShiftDuty = (drReader["IsShiftDuty"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsShiftDuty"]));
                            swObject.Occupation.OfficeTimingFrom = drReader["OfficeTimingFrom"].ToString();
                            swObject.Occupation.OfficeTimingTo = drReader["OfficeTimingTo"].ToString();
                            swObject.Occupation.IndustryVertical = drReader["IndustryVertical"].ToString();
                            swObject.Occupation.OrganizationName = drReader["OrganizationName"].ToString();
                            swObject.Occupation.OrganizationAtRetirement = drReader["OrganizationAtRetirement"].ToString();
                            swObject.Occupation.DesignationAtRetirement = drReader["DesignationAtRetirement"].ToString();
                            swObject.Occupation.DepartmentAtRetirement = drReader["DepartmentAtRetirement"].ToString();
                            swObject.Occupation.Education = drReader["Education"].ToString();
                            #endregion

                            #region Daayitva
                            swObject.CurrentDaayitva = new SwayamsevakDaayitvaBALwcf();
                            swObject.CurrentDaayitva.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swObject.CurrentDaayitva.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swObject.CurrentDaayitva.SwayamsevakDaayitvaID = (drReader["SwayamsevakDaayitvaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SwayamsevakDaayitvaID"]));
                            swObject.CurrentDaayitva.DaayitvaID = (drReader["DaayitvaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaID"]));
                            swObject.CurrentDaayitva.DaayitvaName = drReader["DaayitvaName"].ToString();
                            swObject.CurrentDaayitva.LevelID = (drReader["LevelID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LevelID"]));
                            swObject.CurrentDaayitva.LevelName = drReader["LevelName"].ToString();
                            swObject.CurrentDaayitva.DaayitvaGeoUnitID = (drReader["DaayitvaGeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaGeoUnitID"]));
                            swObject.CurrentDaayitva.DaayitvaGeoUnitName = drReader["DaayitvaGeoUnitName"].ToString();
                            swObject.CurrentDaayitva.GatividhiID = (drReader["GatividhiID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GatividhiID"]));
                            swObject.CurrentDaayitva.GatividhiName = drReader["GatividhiName"].ToString();
                            swObject.CurrentDaayitva.AayaamID = (drReader["AayaamID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AayaamID"]));
                            swObject.CurrentDaayitva.AayaamName = drReader["AayaamName"].ToString();
                            swObject.CurrentDaayitva.StartYear = (drReader["StartYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["StartYear"]));
                            swObject.CurrentDaayitva.IsCurrent = (drReader["IsCurrent"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsCurrent"]));
                            #endregion

                            swList.Add(swObject);
                        }


                        return swList;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static SwayamsevakFullDetailBALwcf GetSwayamsevakDetailsForApp(Int32 appUserID, Int32 swayamsevakID)
        {
            SwayamsevakFullDetailBALwcf swFull = new SwayamsevakFullDetailBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakDetailsForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            #region Basic Info
                            swFull.BasicInfo = new SwayamsevakBasicInfoBALwcf();
                            swFull.BasicInfo.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swFull.BasicInfo.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swFull.BasicInfo.FullName = drReader["FullName"].ToString();
                            swFull.BasicInfo.MobileNumber = drReader["MobileNumber"].ToString();
                            swFull.BasicInfo.Email = drReader["Email"].ToString();
                            swFull.BasicInfo.LinkedGeoUnitID = (drReader["LinkedGeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LinkedGeoUnitID"]));
                            swFull.BasicInfo.LinkedGeoUnitName = drReader["LinkedGeoUnitName"].ToString();
                            swFull.BasicInfo.LinkedShaakhaaID = (drReader["LinkedShaakhaaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LinkedShaakhaaID"]));
                            swFull.BasicInfo.LinkedShaakhaaName = drReader["LinkedShaakhaaName"].ToString();
                            swFull.BasicInfo.PreferredLanguageID = (drReader["PreferredLanguageID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PreferredLanguageID"]));
                            swFull.BasicInfo.PreferredLanguageCode = drReader["PreferredLanguageCode"].ToString();
                            swFull.BasicInfo.CanUseApp = (drReader["CanUseApp"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["CanUseApp"]));
                            #endregion

                            #region Other Info
                            swFull.OtherInfo = new SwayamsevakOtherInfoBALwcf();
                            swFull.OtherInfo.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swFull.OtherInfo.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swFull.OtherInfo.SwayamsevakOtherInfoID = Convert.ToInt32(drReader["SwayamsevakOtherInfoID"]);
                            swFull.OtherInfo.AddressID = (drReader["AddressID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AddressID"]));
                            swFull.OtherInfo.CurrentAddressLine1 = drReader["CurrentAddressLine1"].ToString();
                            swFull.OtherInfo.CurrentAddressLine2 = drReader["CurrentAddressLine2"].ToString();
                            swFull.OtherInfo.CurrentGraamName = drReader["CurrentGraamName"].ToString();
                            swFull.OtherInfo.CurrentPostOffice = drReader["CurrentPostOffice"].ToString();
                            swFull.OtherInfo.CurrentDistrictID = (drReader["CurrentDistrictID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CurrentDistrictID"]));
                            swFull.OtherInfo.CurrentDistrictName = drReader["CurrentDistrictName"].ToString();
                            swFull.OtherInfo.CurrentPinCode = drReader["CurrentPinCode"].ToString();
                            swFull.OtherInfo.CurrentStateID = (drReader["CurrentStateID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CurrentStateID"]));
                            swFull.OtherInfo.PermanentAddressLine1 = drReader["PermanentAddressLine1"].ToString();
                            swFull.OtherInfo.PermanentAddressLine2 = drReader["PermanentAddressLine2"].ToString();
                            swFull.OtherInfo.PermanentGraamName = drReader["PermanentGraamName"].ToString();
                            swFull.OtherInfo.PermanentPostOffice = drReader["PermanentPostOffice"].ToString();
                            swFull.OtherInfo.PermanentDistrictID = (drReader["PermanentDistrictID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PermanentDistrictID"]));
                            swFull.OtherInfo.PermanentStateName = drReader["PermanentStateName"].ToString();
                            swFull.OtherInfo.PermanentPinCode = drReader["PermanentPinCode"].ToString();
                            swFull.OtherInfo.PermanentStateID = (drReader["PermanentStateID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PermanentStateID"]));
                            swFull.OtherInfo.BloodGroupID = (drReader["BloodGroupID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BloodGroupID"]));
                            swFull.OtherInfo.BloodGroupCode = drReader["BloodGroupCode"].ToString();
                            swFull.OtherInfo.MotherTongueID = (drReader["MotherTongueID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MotherTongueID"]));
                            swFull.OtherInfo.MotherTongueCode = drReader["MotherTongueCode"].ToString();
                            swFull.OtherInfo.BirthDate = (drReader["BirthDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["BirthDate"]));
                            swFull.OtherInfo.BirthDateStr = (drReader["BirthDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["BirthDate"]).ToString("yyyy-MM-dd"));
                            swFull.OtherInfo.SanghaPraveshYear = (drReader["SanghaPraveshYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SanghaPraveshYear"]));
                            swFull.OtherInfo.FacebookUsage = drReader["FacebookUsage"].ToString();
                            swFull.OtherInfo.TwitterUsage = drReader["TwitterUsage"].ToString();
                            swFull.OtherInfo.KooUsage = drReader["KooUsage"].ToString();
                            swFull.OtherInfo.InstagramUsage = drReader["InstagramUsage"].ToString();
                            swFull.OtherInfo.IsPratidnyit = (drReader["IsPratidnyit"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsPratidnyit"]));
                            swFull.OtherInfo.PratidnyaYear = (drReader["PratidnyaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PratidnyaYear"]));
                            swFull.OtherInfo.IsGanaveshComplete = (drReader["IsGanaveshComplete"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsGanaveshComplete"]));
                            swFull.OtherInfo.HasCap = (drReader["HasCap"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasCap"]));
                            swFull.OtherInfo.HasShirt = (drReader["HasShirt"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasShirt"]));
                            swFull.OtherInfo.HasPant = (drReader["HasPant"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasPant"]));
                            swFull.OtherInfo.HasBelt = (drReader["HasBelt"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBelt"]));
                            swFull.OtherInfo.HasShoes = (drReader["HasShoes"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasShoes"]));
                            swFull.OtherInfo.HasSocks = (drReader["HasSocks"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasSocks"]));
                            swFull.OtherInfo.HasDanda = (drReader["HasDanda"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasDanda"]));

                            swFull.OtherInfo.HasShaakhaaSanchaalanExperience = (drReader["HasShaakhaaSanchaalanExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasShaakhaaSanchaalanExperience"]));
                            swFull.OtherInfo.HasBaalShaakhaaExperience = (drReader["HasBaalShaakhaaExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBaalShaakhaaExperience"]));
                            swFull.OtherInfo.HasTarunVidyaarthiShaakhaaExperience = (drReader["HasTarunVidyaarthiShaakhaaExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasTarunVidyaarthiShaakhaaExperience"]));
                            swFull.OtherInfo.HasTarunVyavasaayeeShaakhaaExperience = (drReader["HasTarunVyavasaayeeShaakhaaExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasTarunVyavasaayeeShaakhaaExperience"]));
                            swFull.OtherInfo.HasProudhaVyavasaayeeShaakhaaExperience = (drReader["HasProudhaVyavasaayeeShaakhaaExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasProudhaVyavasaayeeShaakhaaExperience"]));
                            swFull.OtherInfo.ShaakhaaExperienceYearID = (drReader["ShaakhaaExperienceYearID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaExperienceYearID"]));
                            swFull.OtherInfo.ShaakhaaExperienceYearCode = drReader["ShaakhaaExperienceYearCode"].ToString();
                            swFull.OtherInfo.HasShaakhaaOpeningExperience = (drReader["HasShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasShaakhaaOpeningExperience"]));
                            swFull.OtherInfo.HasBaalShaakhaaOpeningExperience = (drReader["HasBaalShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBaalShaakhaaOpeningExperience"]));
                            swFull.OtherInfo.HasTarunVidyaarthiShaakhaaOpeningExperience = (drReader["HasTarunVidyaarthiShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasTarunVidyaarthiShaakhaaOpeningExperience"]));
                            swFull.OtherInfo.HasTarunVyavasaayeeShaakhaaOpeningExperience = (drReader["HasTarunVyavasaayeeShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasTarunVyavasaayeeShaakhaaOpeningExperience"]));
                            swFull.OtherInfo.HasProudhaVyavasaayeeShaakhaaOpeningExperience = (drReader["HasProudhaVyavasaayeeShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasProudhaVyavasaayeeShaakhaaOpeningExperience"]));

                            swFull.OtherInfo.Has2WVehicle = (drReader["Has4WVehicle"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["Has2WVehicle"]));
                            swFull.OtherInfo.Has3WVehicle = (drReader["Has3WVehicle"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["Has3WVehicle"]));
                            swFull.OtherInfo.Has4WVehicle = (drReader["Has4WVehicle"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["Has4WVehicle"]));
                            swFull.OtherInfo.HasVehicleDriver = (drReader["HasVehicleDriver"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasVehicleDriver"]));
                            swFull.OtherInfo.AreaOfInterestIDs = drReader["AreaOfInterestIDs"].ToString();
                            swFull.OtherInfo.AreaOfExpertiseIDs = drReader["AreaOfExpertiseIDs"].ToString();
                            swFull.OtherInfo.SecondaryMobileNumber = drReader["SecondaryMobileNumber"].ToString();
                            swFull.OtherInfo.OfficePhoneNumber = drReader["OfficePhoneNumber"].ToString();
                            swFull.OtherInfo.HomePhoneNumber = drReader["HomePhoneNumber"].ToString();
                            swFull.OtherInfo.WhatsAppNumber = drReader["WhatsAppNumber"].ToString();
                            swFull.OtherInfo.SecondaryEmail = drReader["SecondaryEmail"].ToString();
                            swFull.OtherInfo.FacebookPage = drReader["FacebookPage"].ToString();
                            swFull.OtherInfo.TwitterHandle = drReader["TwitterHandle"].ToString();
                            swFull.OtherInfo.InstagramHandle = drReader["InstagramHandle"].ToString();
                            swFull.OtherInfo.KooHandle = drReader["KooHandle"].ToString();

                            swFull.OtherInfo.MaxDaayitva = drReader["MaxDaayitva"].ToString();
                            swFull.OtherInfo.HasBeenVistaarak = (drReader["HasBeenVistaarak"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBeenVistaarak"]));
                            swFull.OtherInfo.HasBeenPrachaarak = (drReader["HasBeenPrachaarak"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBeenPrachaarak"]));
                            swFull.OtherInfo.VistaarakWeekCount = (drReader["VistaarakWeekCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VistaarakWeekCount"]));
                            swFull.OtherInfo.VistaarakMonthCount = (drReader["VistaarakMonthCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VistaarakMonthCount"]));
                            swFull.OtherInfo.VistaarakYearCount = (drReader["VistaarakYearCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VistaarakYearCount"]));
                            swFull.OtherInfo.PrachaarakYearCount = (drReader["PrachaarakYearCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrachaarakYearCount"]));
                            #endregion

                            #region Sangha Shikshan
                            swFull.SanghaShikshan = new SwayamsevakSanghaShikshanBALwcf();
                            swFull.SanghaShikshan.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swFull.SanghaShikshan.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swFull.SanghaShikshan.SwayamsevakSanghaShikshanID = Convert.ToInt32(drReader["SwayamsevakSanghaShikshanID"]);
                            swFull.SanghaShikshan.PraathamikYear = (drReader["PraathamikYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraathamikYear"]));
                            swFull.SanghaShikshan.PrathamVarshaYear = (drReader["PrathamVarshaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamVarshaYear"]));
                            swFull.SanghaShikshan.DwitiyaVarshaYear = (drReader["DwitiyaVarshaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaVarshaYear"]));
                            swFull.SanghaShikshan.TrutiyaVarshaYear = (drReader["TrutiyaVarshaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaVarshaYear"]));
                            swFull.SanghaShikshan.YearsAsPraathamikShikshak = (drReader["YearsAsPraathamikShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsPraathamikShikshak"]));
                            swFull.SanghaShikshan.YearsAsPrathamVarshaShikshak = (drReader["YearsAsPrathamVarshaShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsPrathamVarshaShikshak"]));
                            swFull.SanghaShikshan.YearsAsDwitiyaVarshaShikshak = (drReader["YearsAsDwitiyaVarshaShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsDwitiyaVarshaShikshak"]));
                            swFull.SanghaShikshan.YearsAsTrutiyaVarshaShikshak = (drReader["YearsAsTrutiyaVarshaShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsTrutiyaVarshaShikshak"]));
                            #endregion

                            #region Sharirik Vishay
                            swFull.ShaaririkVishay = new SwayamsevakShaaririkVishayBALwcf();
                            // TBD
                            #endregion

                            #region Ghosh Vishay
                            swFull.GhoshVishay = new SwayamsevakGhoshVishayBALwcf();
                            // TBD
                            #endregion

                            #region Occupation
                            swFull.Occupation = new SwayamsevakOccupationBALwcf();
                            swFull.Occupation.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swFull.Occupation.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swFull.Occupation.SwayamsevakOccupationID = Convert.ToInt32(drReader["SwayamsevakOccupationID"]);
                            swFull.Occupation.OccupationCategoryID = (drReader["OccupationCategoryID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["OccupationCategoryID"]));
                            swFull.Occupation.OccupationCategoryCode = drReader["OccupationCategoryCode"].ToString();

                            swFull.Occupation.EducationUniversityID = (drReader["EducationUniversityID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationUniversityID"]));
                            swFull.Occupation.EducationUniversityName = drReader["EducationUniversityName"].ToString();
                            swFull.Occupation.EducationInstitutionID = (drReader["EducationInstitutionID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationInstitutionID"]));
                            swFull.Occupation.EducationInstitutionName = drReader["EducationInstitutionName"].ToString();
                            swFull.Occupation.EducationStandardID = (drReader["EducationStandardID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationStandardID"]));
                            swFull.Occupation.EducationStandardName = drReader["EducationStandardName"].ToString();
                            swFull.Occupation.EducationProgramID = (drReader["EducationProgramID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationProgramID"]));
                            swFull.Occupation.EducationProgramName = drReader["EducationProgramName"].ToString();
                            swFull.Occupation.EducationCourseID = (drReader["EducationCourseID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationCourseID"]));
                            swFull.Occupation.EducationCourseName = drReader["EducationCourseName"].ToString();

                            swFull.Occupation.EducationExpectedCompletionYear = (drReader["EducationExpectedCompletionYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationExpectedCompletionYear"]));
                            swFull.Occupation.SchoolJuniorCollegeName = drReader["SchoolJuniorCollegeName"].ToString();
                            swFull.Occupation.JuniorCollegeProgramName = drReader["JuniorCollegeProgramName"].ToString();
                            swFull.Occupation.GovernmentDepartment = drReader["GovernmentDepartment"].ToString();
                            swFull.Occupation.Designation = drReader["Designation"].ToString();
                            swFull.Occupation.OfficeLocation = drReader["OfficeLocation"].ToString();
                            swFull.Occupation.WeeklyOffDayIDs = drReader["WeeklyOffDayIDs"].ToString();
                            swFull.Occupation.WeeklyOffCycleID = (drReader["WeeklyOffCycleID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["WeeklyOffCycleID"]));
                            swFull.Occupation.IsShiftDuty = (drReader["IsShiftDuty"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsShiftDuty"]));
                            swFull.Occupation.OfficeTimingFrom = drReader["OfficeTimingFrom"].ToString();
                            swFull.Occupation.OfficeTimingTo = drReader["OfficeTimingTo"].ToString();
                            swFull.Occupation.IndustryVertical = drReader["IndustryVertical"].ToString();
                            swFull.Occupation.OrganizationName = drReader["OrganizationName"].ToString();
                            swFull.Occupation.OrganizationAtRetirement = drReader["OrganizationAtRetirement"].ToString();
                            swFull.Occupation.DesignationAtRetirement = drReader["DesignationAtRetirement"].ToString();
                            swFull.Occupation.DepartmentAtRetirement = drReader["DepartmentAtRetirement"].ToString();
                            swFull.Occupation.Education = drReader["Education"].ToString();
                            #endregion

                            #region Daayitva
                            swFull.CurrentDaayitva = new SwayamsevakDaayitvaBALwcf();
                            swFull.CurrentDaayitva.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swFull.CurrentDaayitva.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swFull.CurrentDaayitva.SwayamsevakDaayitvaID = Convert.ToInt32(drReader["SwayamsevakDaayitvaID"]);
                            swFull.CurrentDaayitva.DaayitvaID = (drReader["DaayitvaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaID"]));
                            swFull.CurrentDaayitva.DaayitvaName = drReader["DaayitvaName"].ToString();
                            swFull.CurrentDaayitva.LevelID = (drReader["LevelID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LevelID"]));
                            swFull.CurrentDaayitva.LevelName = drReader["LevelName"].ToString();
                            swFull.CurrentDaayitva.DaayitvaGeoUnitID = (drReader["DaayitvaGeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaGeoUnitID"]));
                            swFull.CurrentDaayitva.DaayitvaGeoUnitName = drReader["DaayitvaGeoUnitName"].ToString();
                            swFull.CurrentDaayitva.GatividhiID = (drReader["GatividhiID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GatividhiID"]));
                            swFull.CurrentDaayitva.GatividhiName = drReader["GatividhiName"].ToString();
                            swFull.CurrentDaayitva.AayaamID = (drReader["AayaamID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AayaamID"]));
                            swFull.CurrentDaayitva.AayaamName = drReader["AayaamName"].ToString();
                            swFull.CurrentDaayitva.StartYear = (drReader["StartYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["StartYear"]));
                            swFull.CurrentDaayitva.IsCurrent = (drReader["IsCurrent"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsCurrent"]));
                            #endregion

                        }

                        return swFull;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        #region Sankalp
        public static SankalpMasterBALwcf GetSankalpMasterForApp(Int32? appUserID, Int32? geoUnitID, Int32? sankalpYear)
        {
            SankalpMasterBALwcf sankalp = new SankalpMasterBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSankalpMasterForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@iSankalpYear", sankalpYear);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            sankalp.SankalpID = Convert.ToInt32(drReader["SankalpID"]);
                            sankalp.GeoUnitID = Convert.ToInt32(drReader["GeoUnitID"]);
                            sankalp.GeoUnitName = drReader["GeoUnitName"].ToString();
                            sankalp.SankalpYear = (drReader["SankalpYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpYear"]));
                            sankalp.VastiHasShaakhaaS = (drReader["VastiHasShaakhaaS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasShaakhaaS"]));
                            sankalp.VastiHasSaaptaahikS = (drReader["VastiHasSaaptaahikS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasSaaptaahikS"]));
                            sankalp.VastiHasMaasikS = (drReader["VastiHasMaasikS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasMaasikS"]));
                            sankalp.VastiHasGatividhiS = (drReader["VastiHasGatividhiS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasGatividhiS"]));
                            sankalp.GraamHasShaakhaaS = (drReader["GraamHasShaakhaaS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasShaakhaaS"]));
                            sankalp.GraamHasSaaptaahikS = (drReader["GraamHasSaaptaahikS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasSaaptaahikS"]));
                            sankalp.GraamHasMaasikS = (drReader["GraamHasMaasikS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasMaasikS"]));
                            sankalp.GraamHasGatividhiS = (drReader["GraamHasGatividhiS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasGatividhiS"]));
                            sankalp.MandalHasShaakhaaS = (drReader["MandalHasShaakhaaS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasShaakhaaS"]));
                            sankalp.MandalHasSaaptaahikS = (drReader["MandalHasSaaptaahikS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasSaaptaahikS"]));
                            sankalp.MandalHasMaasikS = (drReader["MandalHasMaasikS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasMaasikS"]));
                            sankalp.MandalHasGatividhiS = (drReader["MandalHasGatividhiS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasGatividhiS"]));
                            sankalp.SVShaakhaaCountS = (drReader["SVShaakhaaCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SVShaakhaaCountS"]));
                            sankalp.MVShaakhaaCountS = (drReader["MVShaakhaaCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MVShaakhaaCountS"]));
                            sankalp.TVShaakhaaCountS = (drReader["TVShaakhaaCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TVShaakhaaCountS"]));
                            sankalp.PVShaakhaaCountS = (drReader["PVShaakhaaCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PVShaakhaaCountS"]));
                            sankalp.SVSaaptaahikCountS = (drReader["SVSaaptaahikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SVSaaptaahikCountS"]));
                            sankalp.MVSaaptaahikCountS = (drReader["MVSaaptaahikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MVSaaptaahikCountS"]));
                            sankalp.TVSaaptaahikCountS = (drReader["TVSaaptaahikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TVSaaptaahikCountS"]));
                            sankalp.PVSaaptaahikCountS = (drReader["PVSaaptaahikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PVSaaptaahikCountS"]));
                            sankalp.MaasikCountS = (drReader["MaasikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaasikCountS"]));
                            sankalp.MandaliCountS = (drReader["MandaliCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandaliCountS"]));
                            sankalp.PKAShaakhaaCountS = (drReader["PKAShaakhaaCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PKAShaakhaaCountS"]));
                            sankalp.SKAShaakhaaCountS = (drReader["SKAShaakhaaCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SKAShaakhaaCountS"]));
                            sankalp.SWAShaakhaaCountS = (drReader["SWAShaakhaaCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SWAShaakhaaCountS"]));
                            sankalp.PKASaaptaahikCountS = (drReader["PKASaaptaahikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PKASaaptaahikCountS"]));
                            sankalp.SKASaaptaahikCountS = (drReader["SKASaaptaahikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SKASaaptaahikCountS"]));
                            sankalp.SWASaaptaahikCountS = (drReader["SWASaaptaahikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SWASaaptaahikCountS"]));
                            sankalp.PKAMaasikCountS = (drReader["PKAMaasikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PKAMaasikCountS"]));
                            sankalp.SKAMaasikCountS = (drReader["SKAMaasikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SKAMaasikCountS"]));
                            sankalp.SWAMaasikCountS = (drReader["SWAMaasikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SWAMaasikCountS"]));
                            sankalp.PKAGatividhiCountS = (drReader["PKAGatividhiCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PKAGatividhiCountS"]));
                            sankalp.SKAGatividhiCountS = (drReader["SKAGatividhiCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SKAGatividhiCountS"]));
                            sankalp.SWAGatividhiCountS = (drReader["SWAGatividhiCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SWAGatividhiCountS"]));
                            sankalp.ModifiedBy = (drReader["ModifiedBy"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ModifiedBy"]));
                            sankalp.ModifiedDate = (drReader["ModifiedDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["ModifiedDate"]));
                            sankalp.IsSankalpOpen = (drReader["IsSankalpOpen"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsSankalpOpen"]));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return sankalp;
        }

        public static KaaryaSthitiBALwcf GetKaaryaSthitiForApp(Int32? appUserID, Int32? geoUnitID, Int32? kaaryaSthitiYear, Int32? kaaryaSthitiMonth)
        {
            KaaryaSthitiBALwcf kSthiti = new KaaryaSthitiBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetKaaryaSthitiForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@iKaaryaSthitiYear", kaaryaSthitiYear);
                    cmd.Parameters.AddWithValue("@iKaaryaSthitiMonth", kaaryaSthitiMonth);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            kSthiti.KaaryaSthitiID = Convert.ToInt32(drReader["KaaryaSthitiID"]);
                            kSthiti.GeoUnitID = Convert.ToInt32(drReader["GeoUnitID"]);
                            kSthiti.GeoUnitName = drReader["GeoUnitName"].ToString();
                            kSthiti.KaaryaSthitiYear = (drReader["KaaryaSthitiYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryaSthitiYear"]));
                            kSthiti.KaaryaSthitiMonth = (drReader["KaaryaSthitiMonth"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryaSthitiMonth"]));

                            kSthiti.VastiHasShaakhaaA = (drReader["VastiHasShaakhaaA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasShaakhaaA"]));
                            kSthiti.VastiHasSaaptaahikA = (drReader["VastiHasSaaptaahikA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasSaaptaahikA"]));
                            kSthiti.VastiHasMaasikA = (drReader["VastiHasMaasikA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasMaasikA"]));
                            kSthiti.VastiHasGatividhiA = (drReader["VastiHasGatividhiA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasGatividhiA"]));
                            kSthiti.GraamHasShaakhaaA = (drReader["GraamHasShaakhaaA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasShaakhaaA"]));
                            kSthiti.GraamHasSaaptaahikA = (drReader["GraamHasSaaptaahikA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasSaaptaahikA"]));
                            kSthiti.GraamHasMaasikA = (drReader["GraamHasMaasikA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasMaasikA"]));
                            kSthiti.GraamHasGatividhiA = (drReader["GraamHasGatividhiA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasGatividhiA"]));
                            kSthiti.MandalHasShaakhaaA = (drReader["MandalHasShaakhaaA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasShaakhaaA"]));
                            kSthiti.MandalHasSaaptaahikA = (drReader["MandalHasSaaptaahikA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasSaaptaahikA"]));
                            kSthiti.MandalHasMaasikA = (drReader["MandalHasMaasikA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasMaasikA"]));
                            kSthiti.MandalHasGatividhiA = (drReader["MandalHasGatividhiA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasGatividhiA"]));
                            kSthiti.SVShaakhaaCountA = (drReader["SVShaakhaaCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SVShaakhaaCountA"]));
                            kSthiti.MVShaakhaaCountA = (drReader["MVShaakhaaCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MVShaakhaaCountA"]));
                            kSthiti.TVShaakhaaCountA = (drReader["TVShaakhaaCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TVShaakhaaCountA"]));
                            kSthiti.PVShaakhaaCountA = (drReader["PVShaakhaaCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PVShaakhaaCountA"]));
                            kSthiti.SVSaaptaahikCountA = (drReader["SVSaaptaahikCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SVSaaptaahikCountA"]));
                            kSthiti.MVSaaptaahikCountA = (drReader["MVSaaptaahikCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MVSaaptaahikCountA"]));
                            kSthiti.TVSaaptaahikCountA = (drReader["TVSaaptaahikCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TVSaaptaahikCountA"]));
                            kSthiti.PVSaaptaahikCountA = (drReader["PVSaaptaahikCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PVSaaptaahikCountA"]));
                            kSthiti.MaasikCountA = (drReader["MaasikCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaasikCountA"]));
                            kSthiti.MandaliCountA = (drReader["MandaliCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandaliCountA"]));
                            kSthiti.ModifiedBy = (drReader["ModifiedBy"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ModifiedBy"]));
                            kSthiti.ModifiedDate = (drReader["ModifiedDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["ModifiedDate"]));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return kSthiti;
        }

        public static SankalpAndKaaryaSthiti GetSankalpAndKaaryaSthitiForApp(Int32? appUserID, Int32? geoUnitID, Int32? sankalpYear, Int32? kaaryaSthitiMonth)
        {
            SankalpAndKaaryaSthiti skObject = new SankalpAndKaaryaSthiti();
            SankalpMasterBALwcf sankalp = new SankalpMasterBALwcf();
            KaaryaSthitiBALwcf kSthiti = new KaaryaSthitiBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSankalpAndKaaryaSthitiForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@iSankalpYear", sankalpYear);
                    cmd.Parameters.AddWithValue("@iKaaryaSthitiMonth", kaaryaSthitiMonth);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            sankalp.SankalpID = Convert.ToInt32(drReader["SankalpID"]);
                            sankalp.GeoUnitID = Convert.ToInt32(drReader["GeoUnitID"]);
                            sankalp.GeoUnitName = drReader["GeoUnitName"].ToString();
                            sankalp.SankalpYear = (drReader["SankalpYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpYear"]));
                            sankalp.VastiHasShaakhaaS = (drReader["VastiHasShaakhaaS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasShaakhaaS"]));
                            sankalp.VastiHasSaaptaahikS = (drReader["VastiHasSaaptaahikS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasSaaptaahikS"]));
                            sankalp.VastiHasMaasikS = (drReader["VastiHasMaasikS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasMaasikS"]));
                            sankalp.VastiHasGatividhiS = (drReader["VastiHasGatividhiS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasGatividhiS"]));
                            sankalp.GraamHasShaakhaaS = (drReader["GraamHasShaakhaaS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasShaakhaaS"]));
                            sankalp.GraamHasSaaptaahikS = (drReader["GraamHasSaaptaahikS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasSaaptaahikS"]));
                            sankalp.GraamHasMaasikS = (drReader["GraamHasMaasikS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasMaasikS"]));
                            sankalp.GraamHasGatividhiS = (drReader["GraamHasGatividhiS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasGatividhiS"]));
                            sankalp.MandalHasShaakhaaS = (drReader["MandalHasShaakhaaS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasShaakhaaS"]));
                            sankalp.MandalHasSaaptaahikS = (drReader["MandalHasSaaptaahikS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasSaaptaahikS"]));
                            sankalp.MandalHasMaasikS = (drReader["MandalHasMaasikS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasMaasikS"]));
                            sankalp.MandalHasGatividhiS = (drReader["MandalHasGatividhiS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasGatividhiS"]));
                            sankalp.SVShaakhaaCountS = (drReader["SVShaakhaaCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SVShaakhaaCountS"]));
                            sankalp.MVShaakhaaCountS = (drReader["MVShaakhaaCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MVShaakhaaCountS"]));
                            sankalp.TVShaakhaaCountS = (drReader["TVShaakhaaCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TVShaakhaaCountS"]));
                            sankalp.PVShaakhaaCountS = (drReader["PVShaakhaaCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PVShaakhaaCountS"]));
                            sankalp.SVSaaptaahikCountS = (drReader["SVSaaptaahikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SVSaaptaahikCountS"]));
                            sankalp.MVSaaptaahikCountS = (drReader["MVSaaptaahikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MVSaaptaahikCountS"]));
                            sankalp.TVSaaptaahikCountS = (drReader["TVSaaptaahikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TVSaaptaahikCountS"]));
                            sankalp.PVSaaptaahikCountS = (drReader["PVSaaptaahikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PVSaaptaahikCountS"]));
                            sankalp.MaasikCountS = (drReader["MaasikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaasikCountS"]));
                            sankalp.MandaliCountS = (drReader["MandaliCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandaliCountS"]));
                            sankalp.PKAShaakhaaCountS = (drReader["PKAShaakhaaCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PKAShaakhaaCountS"]));
                            sankalp.SKAShaakhaaCountS = (drReader["SKAShaakhaaCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SKAShaakhaaCountS"]));
                            sankalp.SWAShaakhaaCountS = (drReader["SWAShaakhaaCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SWAShaakhaaCountS"]));
                            sankalp.PKASaaptaahikCountS = (drReader["PKASaaptaahikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PKASaaptaahikCountS"]));
                            sankalp.SKASaaptaahikCountS = (drReader["SKASaaptaahikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SKASaaptaahikCountS"]));
                            sankalp.SWASaaptaahikCountS = (drReader["SWASaaptaahikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SWASaaptaahikCountS"]));
                            sankalp.PKAMaasikCountS = (drReader["PKAMaasikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PKAMaasikCountS"]));
                            sankalp.SKAMaasikCountS = (drReader["SKAMaasikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SKAMaasikCountS"]));
                            sankalp.SWAMaasikCountS = (drReader["SWAMaasikCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SWAMaasikCountS"]));
                            sankalp.PKAGatividhiCountS = (drReader["PKAGatividhiCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PKAGatividhiCountS"]));
                            sankalp.SKAGatividhiCountS = (drReader["SKAGatividhiCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SKAGatividhiCountS"]));
                            sankalp.SWAGatividhiCountS = (drReader["SWAGatividhiCountS"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SWAGatividhiCountS"]));
                            sankalp.ModifiedBy = (drReader["ModifiedBy"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ModifiedBy"]));
                            sankalp.ModifiedDate = (drReader["ModifiedDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["ModifiedDate"]));
                            sankalp.IsSankalpOpen = (drReader["IsSankalpOpen"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsSankalpOpen"]));
                        }
                        skObject.SankalpInfo = sankalp;

                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            kSthiti.KaaryaSthitiID = Convert.ToInt32(drReader["KaaryaSthitiID"]);
                            kSthiti.GeoUnitID = Convert.ToInt32(drReader["GeoUnitID"]);
                            kSthiti.GeoUnitName = drReader["GeoUnitName"].ToString();
                            kSthiti.KaaryaSthitiYear = (drReader["KaaryaSthitiYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryaSthitiYear"]));
                            kSthiti.KaaryaSthitiMonth = (drReader["KaaryaSthitiMonth"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryaSthitiMonth"]));

                            kSthiti.VastiHasShaakhaaA = (drReader["VastiHasShaakhaaA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasShaakhaaA"]));
                            kSthiti.VastiHasSaaptaahikA = (drReader["VastiHasSaaptaahikA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasSaaptaahikA"]));
                            kSthiti.VastiHasMaasikA = (drReader["VastiHasMaasikA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasMaasikA"]));
                            kSthiti.VastiHasGatividhiA = (drReader["VastiHasGatividhiA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiHasGatividhiA"]));
                            kSthiti.GraamHasShaakhaaA = (drReader["GraamHasShaakhaaA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasShaakhaaA"]));
                            kSthiti.GraamHasSaaptaahikA = (drReader["GraamHasSaaptaahikA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasSaaptaahikA"]));
                            kSthiti.GraamHasMaasikA = (drReader["GraamHasMaasikA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasMaasikA"]));
                            kSthiti.GraamHasGatividhiA = (drReader["GraamHasGatividhiA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamHasGatividhiA"]));
                            kSthiti.MandalHasShaakhaaA = (drReader["MandalHasShaakhaaA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasShaakhaaA"]));
                            kSthiti.MandalHasSaaptaahikA = (drReader["MandalHasSaaptaahikA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasSaaptaahikA"]));
                            kSthiti.MandalHasMaasikA = (drReader["MandalHasMaasikA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasMaasikA"]));
                            kSthiti.MandalHasGatividhiA = (drReader["MandalHasGatividhiA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalHasGatividhiA"]));
                            kSthiti.SVShaakhaaCountA = (drReader["SVShaakhaaCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SVShaakhaaCountA"]));
                            kSthiti.MVShaakhaaCountA = (drReader["MVShaakhaaCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MVShaakhaaCountA"]));
                            kSthiti.TVShaakhaaCountA = (drReader["TVShaakhaaCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TVShaakhaaCountA"]));
                            kSthiti.PVShaakhaaCountA = (drReader["PVShaakhaaCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PVShaakhaaCountA"]));
                            kSthiti.SVSaaptaahikCountA = (drReader["SVSaaptaahikCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SVSaaptaahikCountA"]));
                            kSthiti.MVSaaptaahikCountA = (drReader["MVSaaptaahikCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MVSaaptaahikCountA"]));
                            kSthiti.TVSaaptaahikCountA = (drReader["TVSaaptaahikCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TVSaaptaahikCountA"]));
                            kSthiti.PVSaaptaahikCountA = (drReader["PVSaaptaahikCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PVSaaptaahikCountA"]));
                            kSthiti.MaasikCountA = (drReader["MaasikCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaasikCountA"]));
                            kSthiti.MandaliCountA = (drReader["MandaliCountA"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandaliCountA"]));
                            kSthiti.ModifiedBy = (drReader["ModifiedBy"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ModifiedBy"]));
                            kSthiti.ModifiedDate = (drReader["ModifiedDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["ModifiedDate"]));
                        }
                        skObject.KaaryaSthitiInfo = kSthiti;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return skObject;
        }

        public static Int32 SaveSankalpForApp(SankalpMasterBALwcf sankalp, Int32? modifiedBy)
        {
            Int32 oSankalpID = (Int32)sankalp.SankalpID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveSankalpForApp";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSankalpID", sankalp.SankalpID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", sankalp.GeoUnitID);
                    cmd.Parameters.AddWithValue("@iSankalpYear", sankalp.SankalpYear);
                    cmd.Parameters.AddWithValue("@iVastiHasShaakhaaS", sankalp.VastiHasShaakhaaS);
                    cmd.Parameters.AddWithValue("@iVastiHasSaaptaahikS", sankalp.VastiHasSaaptaahikS);
                    cmd.Parameters.AddWithValue("@iVastiHasMaasikS", sankalp.VastiHasMaasikS);
                    cmd.Parameters.AddWithValue("@iVastiHasGatividhiS", sankalp.VastiHasGatividhiS);
                    cmd.Parameters.AddWithValue("@iGraamHasShaakhaaS", sankalp.GraamHasShaakhaaS);
                    cmd.Parameters.AddWithValue("@iGraamHasSaaptaahikS", sankalp.GraamHasSaaptaahikS);
                    cmd.Parameters.AddWithValue("@iGraamHasMaasikS", sankalp.GraamHasMaasikS);
                    cmd.Parameters.AddWithValue("@iGraamHasGatividhiS", sankalp.GraamHasGatividhiS);
                    cmd.Parameters.AddWithValue("@iMandalHasShaakhaaS", sankalp.MandalHasShaakhaaS);
                    cmd.Parameters.AddWithValue("@iMandalHasSaaptaahikS", sankalp.MandalHasSaaptaahikS);
                    cmd.Parameters.AddWithValue("@iMandalHasMaasikS", sankalp.MandalHasMaasikS);
                    cmd.Parameters.AddWithValue("@iMandalHasGatividhiS", sankalp.MandalHasGatividhiS);
                    cmd.Parameters.AddWithValue("@iSVShaakhaaCountS", sankalp.SVShaakhaaCountS);
                    cmd.Parameters.AddWithValue("@iMVShaakhaaCountS", sankalp.MVShaakhaaCountS);
                    cmd.Parameters.AddWithValue("@iTVShaakhaaCountS", sankalp.TVShaakhaaCountS);
                    cmd.Parameters.AddWithValue("@iPVShaakhaaCountS", sankalp.PVShaakhaaCountS);
                    cmd.Parameters.AddWithValue("@iSVSaaptaahikCountS", sankalp.SVSaaptaahikCountS);
                    cmd.Parameters.AddWithValue("@iMVSaaptaahikCountS", sankalp.MVSaaptaahikCountS);
                    cmd.Parameters.AddWithValue("@iTVSaaptaahikCountS", sankalp.TVSaaptaahikCountS);
                    cmd.Parameters.AddWithValue("@iPVSaaptaahikCountS", sankalp.PVSaaptaahikCountS);
                    cmd.Parameters.AddWithValue("@iMaasikCountS", sankalp.MaasikCountS);
                    cmd.Parameters.AddWithValue("@iMandaliCountS", sankalp.MandaliCountS);
                    cmd.Parameters.AddWithValue("@iPKAShaakhaaCountS", sankalp.PKAShaakhaaCountS);
                    cmd.Parameters.AddWithValue("@iSKAShaakhaaCountS", sankalp.SKAShaakhaaCountS);
                    cmd.Parameters.AddWithValue("@iSWAShaakhaaCountS", sankalp.SWAShaakhaaCountS);
                    cmd.Parameters.AddWithValue("@iPKASaaptaahikCountS", sankalp.PKASaaptaahikCountS);
                    cmd.Parameters.AddWithValue("@iSKASaaptaahikCountS", sankalp.SKASaaptaahikCountS);
                    cmd.Parameters.AddWithValue("@iSWASaaptaahikCountS", sankalp.SWASaaptaahikCountS);
                    cmd.Parameters.AddWithValue("@iPKAMaasikCountS", sankalp.PKAMaasikCountS);
                    cmd.Parameters.AddWithValue("@iSKAMaasikCountS", sankalp.SKAMaasikCountS);
                    cmd.Parameters.AddWithValue("@iSWAMaasikCountS", sankalp.SWAMaasikCountS);
                    cmd.Parameters.AddWithValue("@iPKAGatividhiCountS", sankalp.PKAGatividhiCountS);
                    cmd.Parameters.AddWithValue("@iSKAGatividhiCountS", sankalp.SKAGatividhiCountS);
                    cmd.Parameters.AddWithValue("@iSWAGatividhiCountS", sankalp.SWAGatividhiCountS);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oSankalpID", 0);
                    cmd.Parameters["@oSankalpID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oSankalpID = Convert.ToInt32(cmd.Parameters["@oSankalpID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oSankalpID;
        }
        #endregion


        #region Static/Master Data
        public static List<SanghaPreritSansthaaBALwcf> GetSanghaPreritSansthaaListForApp(Int32? appUserID,
            Int32? praantID, Int32? sansthaaID, String sansthaaName)
        {
            List<SanghaPreritSansthaaBALwcf> lstSansthaa = new List<SanghaPreritSansthaaBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSanghaPreritSansthaaListForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iSansthaaID", sansthaaID);
                    cmd.Parameters.AddWithValue("@iSansthaaName", sansthaaName);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            SanghaPreritSansthaaBALwcf objSansthaa = new SanghaPreritSansthaaBALwcf();
                            objSansthaa.SanghaPreritSansthaaID = Convert.ToInt32(drReader["SanghaPreritSansthaaID"]);
                            objSansthaa.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objSansthaa.SansthaaName = drReader["SansthaaName"].ToString();
                            lstSansthaa.Add(objSansthaa);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lstSansthaa;
        }

        public static List<EducationUniversityBALwcf> GetEducationUniversitysForApp(Int32 praantID, Int32? universityID,
            String universityName, Boolean? isForDistanceLearning)
        {
            List<EducationUniversityBALwcf> lstUniv = new List<EducationUniversityBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetEducationUniversitysForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iUniversityID", universityID);
                    cmd.Parameters.AddWithValue("@iUniversityName", universityName);
                    cmd.Parameters.AddWithValue("@iIsForDistanceLearning", isForDistanceLearning);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            EducationUniversityBALwcf univObject = new EducationUniversityBALwcf();
                            univObject.EducationUniversityID = Convert.ToInt32(drReader["EducationUniversityID"]);
                            univObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            univObject.UniversityName = drReader["UniversityName"].ToString();
                            univObject.IsForDistanceLearning = Convert.ToBoolean(drReader["IsForDistanceLearning"]);
                            lstUniv.Add(univObject);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lstUniv;
        }

        public static List<EducationInstitutionBALwcf> GetEducationInstitutionsForApp(Int32 praantID, Int32? universityID,
            Int32? institutionID, String institutionName)
        {
            List<EducationInstitutionBALwcf> lstInst = new List<EducationInstitutionBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetEducationInstitutionsForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iUniversityID", universityID);
                    cmd.Parameters.AddWithValue("@iInstitutionID", institutionID);
                    cmd.Parameters.AddWithValue("@iInstitutionName", institutionName);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            EducationInstitutionBALwcf instObject = new EducationInstitutionBALwcf();
                            instObject.EducationInstitutionID = Convert.ToInt32(drReader["EducationInstitutionID"]);
                            instObject.EducationUniversityID = Convert.ToInt32(drReader["EducationUniversityID"]);
                            instObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            instObject.InstitutionName = drReader["InstitutionName"].ToString();
                            lstInst.Add(instObject);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lstInst;
        }

        public static List<EducationProgramBALwcf> GetEducationProgramsForApp(Int32 praantID, Int32? universityID,
            Int32? programID, String programName)
        {
            List<EducationProgramBALwcf> lstProgram = new List<EducationProgramBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetEducationProgramsForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iUniversityID", universityID);
                    cmd.Parameters.AddWithValue("@iProgramID", programID);
                    cmd.Parameters.AddWithValue("@iProgramName", programName);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            EducationProgramBALwcf progObject = new EducationProgramBALwcf();
                            progObject.EducationProgramID = Convert.ToInt32(drReader["EducationProgramID"]);
                            progObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            progObject.EducationUniversityID = Convert.ToInt32(drReader["EducationUniversityID"]);
                            progObject.ProgramName = drReader["ProgramName"].ToString();
                            lstProgram.Add(progObject);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lstProgram;
        }

        public static List<EducationCourseBALwcf> GetEducationCoursesForApp(Int32 praantID, Int32? universityID,
            Int32? courseID, String courseName)
        {
            List<EducationCourseBALwcf> lstCourse = new List<EducationCourseBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetEducationCoursesForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iUniversityID", universityID);
                    cmd.Parameters.AddWithValue("@iCourseID", courseID);
                    cmd.Parameters.AddWithValue("@iCourseName", courseName);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            EducationCourseBALwcf objCourse = new EducationCourseBALwcf();
                            objCourse.EducationUniversityID = Convert.ToInt32(drReader["EducationUniversityID"]);
                            objCourse.EducationCourseID = Convert.ToInt32(drReader["EducationCourseID"]);
                            objCourse.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objCourse.CourseName = drReader["CourseName"].ToString();
                            lstCourse.Add(objCourse);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lstCourse;
        }

        public static List<DistrictMasterBALwcf> GetDistrictsForApp(Int32? praantID, Int32? appUserID, Int32? stateID, Int32? districtID)
        {
            List<DistrictMasterBALwcf> lstDistrict = new List<DistrictMasterBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetDistrictsForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iStateID", stateID);
                    cmd.Parameters.AddWithValue("@iDistrictID", districtID);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            DistrictMasterBALwcf objDistrict = new DistrictMasterBALwcf();
                            objDistrict.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objDistrict.StateID = Convert.ToInt32(drReader["StateID"]);
                            objDistrict.DistrictID = Convert.ToInt32(drReader["DistrictID"]);
                            objDistrict.DistrictName = drReader["DistrictName"].ToString();
                            objDistrict.IsInPraant = (drReader["IsInPraant"] == DBNull.Value ? false : Convert.ToBoolean(drReader["IsInPraant"]));
                            lstDistrict.Add(objDistrict);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lstDistrict;
        }

        public static List<GeoUnitMasterBALwcf> GetGeoUnitMasterForApp(Int32 appUserID, Int32? geoUnitID, Int32? praantID, String geoUnitName,
            Int32? levelID, Int32? parentMahaanagarID, Int32? parentVibhaagID, Int32? parentBhaagID, Int32? parentShaharID,
            Int32? parentNagarID, Int32? parentMandalID, Int32? parentGraamID, Int32? parentVastiID)
        {
            List<GeoUnitMasterBALwcf> lstGeoUnits = new List<GeoUnitMasterBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetGeoUnitMasterForGrid";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@I_AppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@I_GeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@I_PraantID", praantID);
                    cmd.Parameters.AddWithValue("@I_GeoUnitName", geoUnitName);
                    cmd.Parameters.AddWithValue("@I_LevelID", levelID);
                    //cmd.Parameters.AddWithValue("@I_ParentMahaanagarID", parentMahaanagarID);
                    //cmd.Parameters.AddWithValue("@I_ParentVibhaagID", parentVibhaagID);
                    cmd.Parameters.AddWithValue("@I_ParentBhaagID", parentBhaagID);
                    cmd.Parameters.AddWithValue("@I_ParentShaharID", parentShaharID);
                    cmd.Parameters.AddWithValue("@I_ParentNagarID", parentNagarID);
                    cmd.Parameters.AddWithValue("@I_ParentMandalID", parentMandalID);
                    cmd.Parameters.AddWithValue("@I_ParentGraamID", parentGraamID);
                    cmd.Parameters.AddWithValue("@I_ParentVastiID", parentVastiID);
                    cmd.Parameters.AddWithValue("@I_IsActive", true);
                    cmd.Parameters.AddWithValue("@I_PageNo", 1);
                    cmd.Parameters.AddWithValue("@I_PageSize", 100000);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            GeoUnitMasterBALwcf objGeoUnit = new GeoUnitMasterBALwcf();
                            objGeoUnit.GeoUnitID = Convert.ToInt32(drReader["GeoUnitID"]);
                            objGeoUnit.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objGeoUnit.GeoUnitName = drReader["GeoUnitName"].ToString();
                            objGeoUnit.LevelID = Convert.ToInt32(drReader["LevelID"]);
                            objGeoUnit.LevelName = drReader["LevelName"].ToString();
                            objGeoUnit.DisplaySequence = (drReader["DisplaySequence"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DisplaySequence"]));
                            objGeoUnit.HasGraaminKshetra = (drReader["HasGraaminKshetra"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasGraaminKshetra"]));

                            objGeoUnit.ParentKshetraID = (drReader["ParentKshetraID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentKshetraID"]));
                            objGeoUnit.ParentPraantID = (drReader["ParentPraantID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentPraantID"]));
                            objGeoUnit.ParentMahaanagarID = (drReader["ParentMahaanagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentMahaanagarID"]));
                            objGeoUnit.ParentVibhaagID = (drReader["ParentVibhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentVibhaagID"]));
                            objGeoUnit.ParentBhaagID = (drReader["ParentBhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentBhaagID"]));
                            objGeoUnit.ParentShaharID = (drReader["ParentShaharID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentShaharID"]));
                            objGeoUnit.ParentNagarID = (drReader["ParentNagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentNagarID"]));
                            objGeoUnit.ParentMandalID = (drReader["ParentMandalID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentMandalID"]));
                            objGeoUnit.ParentGraamID = (drReader["ParentGraamID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentGraamID"]));
                            objGeoUnit.ParentVastiID = (drReader["ParentVastiID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentVastiID"]));
                            lstGeoUnits.Add(objGeoUnit);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lstGeoUnits;
        }
        #endregion

        #region Get Swayamsevak Pages in App
        public static SwayamsevakBasicInfoBALwcf GetSwayamsevakBasicInfoForApp(Int32 swayamsevakID)
        {
            SwayamsevakBasicInfoBALwcf swBasic = new SwayamsevakBasicInfoBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakBasicInfoForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            swBasic.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swBasic.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swBasic.FullName = drReader["FullName"].ToString();
                            swBasic.MobileNumber = drReader["MobileNumber"].ToString();
                            swBasic.Email = drReader["Email"].ToString();
                            swBasic.LinkedGeoUnitID = (drReader["LinkedGeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LinkedGeoUnitID"]));
                            swBasic.LinkedGeoUnitName = drReader["LinkedGeoUnitName"].ToString();
                            swBasic.LinkedShaakhaaID = (drReader["LinkedShaakhaaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LinkedShaakhaaID"]));
                            swBasic.LinkedShaakhaaName = drReader["LinkedShaakhaaName"].ToString();
                            swBasic.PreferredLanguageID = (drReader["PreferredLanguageID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PreferredLanguageID"]));
                            swBasic.PreferredLanguageCode = drReader["PreferredLanguageCode"].ToString();
                            swBasic.CanUseApp = (drReader["CanUseApp"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["CanUseApp"]));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return swBasic;
        }

        public static SwayamsevakOtherInfoBALwcf GetSwayamsevakOtherInfoForApp(Int32? appUserID, Int32 swayamsevakID)
        {
            SwayamsevakOtherInfoBALwcf swOther = new SwayamsevakOtherInfoBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakOtherInfoForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            // Other Info
                            swOther.SwayamsevakOtherInfoID = Convert.ToInt32(drReader["SwayamsevakOtherInfoID"]);
                            swOther.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swOther.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swOther.BloodGroupID = (drReader["BloodGroupID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BloodGroupID"]));
                            swOther.BloodGroupCode = drReader["BloodGroupCode"].ToString();
                            swOther.MotherTongueID = (drReader["MotherTongueID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MotherTongueID"]));
                            swOther.MotherTongueCode = drReader["MotherTongueCode"].ToString();
                            swOther.BirthDate = (drReader["BirthDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["BirthDate"]));
                            swOther.BirthDateStr = (drReader["BirthDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["BirthDate"]).ToString("yyyy-MM-dd"));
                            swOther.SanghaPraveshYear = (drReader["SanghaPraveshYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SanghaPraveshYear"]));
                            swOther.FacebookUsage = drReader["FacebookUsage"].ToString();
                            swOther.TwitterUsage = drReader["TwitterUsage"].ToString();
                            swOther.KooUsage = drReader["KooUsage"].ToString();
                            swOther.InstagramUsage = drReader["InstagramUsage"].ToString();
                            swOther.IsPratidnyit = (drReader["IsPratidnyit"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsPratidnyit"]));
                            swOther.PratidnyaYear = (drReader["PratidnyaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PratidnyaYear"]));
                            swOther.IsGanaveshComplete = (drReader["IsGanaveshComplete"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsGanaveshComplete"]));
                            swOther.HasCap = (drReader["HasCap"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["HasCap"]));
                            swOther.HasShirt = (drReader["HasShirt"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["HasShirt"]));
                            swOther.HasPant = (drReader["HasPant"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["HasPant"]));
                            swOther.HasBelt = (drReader["HasBelt"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["HasBelt"]));
                            swOther.HasShoes = (drReader["HasShoes"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["HasShoes"]));
                            swOther.HasSocks = (drReader["HasSocks"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["HasSocks"]));
                            swOther.HasDanda = (drReader["HasDanda"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["HasDanda"]));

                            swOther.HasShaakhaaSanchaalanExperience = (drReader["HasShaakhaaSanchaalanExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasShaakhaaSanchaalanExperience"]));
                            swOther.HasBaalShaakhaaExperience = (drReader["HasBaalShaakhaaExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBaalShaakhaaExperience"]));
                            swOther.HasTarunVidyaarthiShaakhaaExperience = (drReader["HasTarunVidyaarthiShaakhaaExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasTarunVidyaarthiShaakhaaExperience"]));
                            swOther.HasTarunVyavasaayeeShaakhaaExperience = (drReader["HasTarunVyavasaayeeShaakhaaExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasTarunVyavasaayeeShaakhaaExperience"]));
                            swOther.HasProudhaVyavasaayeeShaakhaaExperience = (drReader["HasProudhaVyavasaayeeShaakhaaExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasProudhaVyavasaayeeShaakhaaExperience"]));
                            swOther.ShaakhaaExperienceYearID = (drReader["ShaakhaaExperienceYearID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaExperienceYearID"]));
                            swOther.ShaakhaaExperienceYearCode = drReader["ShaakhaaExperienceYearCode"].ToString();
                            swOther.HasShaakhaaOpeningExperience = (drReader["HasShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasShaakhaaOpeningExperience"]));
                            swOther.HasBaalShaakhaaOpeningExperience = (drReader["HasBaalShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBaalShaakhaaOpeningExperience"]));
                            swOther.HasTarunVidyaarthiShaakhaaOpeningExperience = (drReader["HasTarunVidyaarthiShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasTarunVidyaarthiShaakhaaOpeningExperience"]));
                            swOther.HasTarunVyavasaayeeShaakhaaOpeningExperience = (drReader["HasTarunVyavasaayeeShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasTarunVyavasaayeeShaakhaaOpeningExperience"]));
                            swOther.HasProudhaVyavasaayeeShaakhaaOpeningExperience = (drReader["HasProudhaVyavasaayeeShaakhaaOpeningExperience"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasProudhaVyavasaayeeShaakhaaOpeningExperience"]));

                            swOther.Has2WVehicle = (drReader["Has2WVehicle"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["Has2WVehicle"]));
                            swOther.Has3WVehicle = (drReader["Has3WVehicle"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["Has3WVehicle"]));
                            swOther.Has4WVehicle = (drReader["Has4WVehicle"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["Has4WVehicle"]));
                            swOther.HasVehicleDriver = (drReader["HasVehicleDriver"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["HasVehicleDriver"]));
                            swOther.AreaOfExpertiseIDs = drReader["AreaOfExpertiseIDs"].ToString();
                            swOther.AreaOfInterestIDs = drReader["AreaOfInterestIDs"].ToString();
                            swOther.SecondaryMobileNumber = drReader["SecondaryMobileNumber"].ToString();
                            swOther.OfficePhoneNumber = drReader["OfficePhoneNumber"].ToString();
                            swOther.HomePhoneNumber = drReader["HomePhoneNumber"].ToString();
                            swOther.WhatsAppNumber = drReader["WhatsAppNumber"].ToString();
                            swOther.SecondaryEmail = drReader["SecondaryEmail"].ToString();
                            swOther.FacebookPage = drReader["FacebookPage"].ToString();
                            swOther.TwitterHandle = drReader["TwitterHandle"].ToString();
                            swOther.InstagramHandle = drReader["InstagramHandle"].ToString();
                            swOther.KooHandle = drReader["KooHandle"].ToString();
                            swOther.MaxDaayitva = drReader["MaxDaayitva"].ToString();
                            swOther.HasBeenVistaarak = (drReader["HasBeenVistaarak"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBeenVistaarak"]));
                            swOther.HasBeenPrachaarak = (drReader["HasBeenPrachaarak"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBeenPrachaarak"]));
                            swOther.VistaarakWeekCount = (drReader["VistaarakWeekCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VistaarakWeekCount"]));
                            swOther.VistaarakMonthCount = (drReader["VistaarakMonthCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VistaarakMonthCount"]));
                            swOther.VistaarakYearCount = (drReader["VistaarakYearCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VistaarakYearCount"]));
                            swOther.PrachaarakYearCount = (drReader["PrachaarakYearCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrachaarakYearCount"]));

                            // Address Master
                            swOther.AddressID = (drReader["AddressID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AddressID"]));
                            swOther.CurrentAddressLine1 = drReader["CurrentAddressLine1"].ToString();
                            swOther.CurrentAddressLine2 = drReader["CurrentAddressLine2"].ToString();
                            swOther.CurrentGraamName = drReader["CurrentGraamName"].ToString();
                            swOther.CurrentPostOffice = drReader["CurrentPostOffice"].ToString();
                            swOther.CurrentDistrictID = (drReader["CurrentDistrictID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CurrentDistrictID"]));
                            swOther.CurrentDistrictName = drReader["CurrentDistrictName"].ToString();
                            swOther.CurrentPinCode = drReader["CurrentPinCode"].ToString();
                            swOther.CurrentStateID = (drReader["CurrentStateID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CurrentStateID"]));
                            swOther.CurrentStateName = drReader["CurrentStateName"].ToString();
                            swOther.PermanentAddressLine1 = drReader["PermanentAddressLine1"].ToString();
                            swOther.PermanentAddressLine2 = drReader["PermanentAddressLine2"].ToString();
                            swOther.PermanentGraamName = drReader["PermanentGraamName"].ToString();
                            swOther.PermanentPostOffice = drReader["PermanentPostOffice"].ToString();
                            swOther.PermanentDistrictID = (drReader["PermanentDistrictID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PermanentDistrictID"]));
                            swOther.PermanentDistrictName = drReader["PermanentDistrictName"].ToString();
                            swOther.PermanentPinCode = drReader["PermanentPinCode"].ToString();
                            swOther.PermanentStateID = (drReader["PermanentStateID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PermanentStateID"]));
                            swOther.PermanentStateName = drReader["PermanentStateName"].ToString();
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return swOther;
        }

        public static SwayamsevakSanghaShikshanShaaririkVishay GetSwayamsevakSanghaShikshanShaaririkVishay(Int32 swayamsevakID)
        {
            SwayamsevakSanghaShikshanShaaririkVishay swSanghaShikshanShaaririk = new SwayamsevakSanghaShikshanShaaririkVishay();
            swSanghaShikshanShaaririk.SwayamsevakSanghaShikshan = new SwayamsevakSanghaShikshanBALwcf();
            swSanghaShikshanShaaririk.ListShaaririkVishay = new List<SwayamsevakShaaririkVishayBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakSanghaShikshanShaaririkVishayForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            swSanghaShikshanShaaririk.SwayamsevakSanghaShikshan.SwayamsevakSanghaShikshanID = Convert.ToInt32(drReader["SwayamsevakSanghaShikshanID"]);
                            swSanghaShikshanShaaririk.SwayamsevakSanghaShikshan.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swSanghaShikshanShaaririk.SwayamsevakSanghaShikshan.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swSanghaShikshanShaaririk.SwayamsevakSanghaShikshan.PraathamikYear = (drReader["PraathamikYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraathamikYear"]));
                            swSanghaShikshanShaaririk.SwayamsevakSanghaShikshan.PrarambhikYear = (drReader["PrarambhikYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrarambhikYear"]));
                            swSanghaShikshanShaaririk.SwayamsevakSanghaShikshan.PrathamVarshaYear = (drReader["PrathamVarshaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamVarshaYear"]));
                            swSanghaShikshanShaaririk.SwayamsevakSanghaShikshan.DwitiyaVarshaYear = (drReader["DwitiyaVarshaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaVarshaYear"]));
                            swSanghaShikshanShaaririk.SwayamsevakSanghaShikshan.TrutiyaVarshaYear = (drReader["TrutiyaVarshaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaVarshaYear"]));
                            swSanghaShikshanShaaririk.SwayamsevakSanghaShikshan.YearsAsPraathamikShikshak = (drReader["YearsAsPraathamikShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsPraathamikShikshak"]));
                            swSanghaShikshanShaaririk.SwayamsevakSanghaShikshan.YearsAsPrathamVarshaShikshak = (drReader["YearsAsPrathamVarshaShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsPrathamVarshaShikshak"]));
                            swSanghaShikshanShaaririk.SwayamsevakSanghaShikshan.YearsAsDwitiyaVarshaShikshak = (drReader["YearsAsDwitiyaVarshaShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsDwitiyaVarshaShikshak"]));
                            swSanghaShikshanShaaririk.SwayamsevakSanghaShikshan.YearsAsTrutiyaVarshaShikshak = (drReader["YearsAsTrutiyaVarshaShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsTrutiyaVarshaShikshak"]));
                        }

                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SwayamsevakShaaririkVishayBALwcf objShaaririk = new SwayamsevakShaaririkVishayBALwcf();
                            objShaaririk.SwayamsevakShaaririkVishayID = Convert.ToInt32(drReader["SwayamsevakShaaririkVishayID"]);
                            objShaaririk.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            objShaaririk.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objShaaririk.ShaaririkVishayID = (drReader["ShaaririkVishayID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaaririkVishayID"]));
                            objShaaririk.ShaaririkVishayCode = drReader["ShaaririkVishayCode"].ToString();
                            objShaaririk.VishayFamiliarity = (drReader["VishayFamiliarity"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VishayFamiliarity"]));
                            swSanghaShikshanShaaririk.ListShaaririkVishay.Add(objShaaririk);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return swSanghaShikshanShaaririk;
        }

        public static SwayamsevakSanghaShikshanBALwcf GetSwayamsevakSanghaShikshanForApp(Int32 swayamsevakID)
        {
            SwayamsevakSanghaShikshanBALwcf swShikshan = new SwayamsevakSanghaShikshanBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakSanghaShikshanForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            swShikshan.SwayamsevakSanghaShikshanID = Convert.ToInt32(drReader["SwayamsevakSanghaShikshanID"]);
                            swShikshan.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swShikshan.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swShikshan.PraathamikYear = (drReader["PraathamikYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraathamikYear"]));
                            swShikshan.PrathamVarshaYear = (drReader["PrathamVarshaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamVarshaYear"]));
                            swShikshan.DwitiyaVarshaYear = (drReader["DwitiyaVarshaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaVarshaYear"]));
                            swShikshan.TrutiyaVarshaYear = (drReader["TrutiyaVarshaYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaVarshaYear"]));
                            swShikshan.YearsAsPraathamikShikshak = (drReader["YearsAsPraathamikShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsPraathamikShikshak"]));
                            swShikshan.YearsAsPrathamVarshaShikshak = (drReader["YearsAsPrathamVarshaShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsPrathamVarshaShikshak"]));
                            swShikshan.YearsAsDwitiyaVarshaShikshak = (drReader["YearsAsDwitiyaVarshaShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsDwitiyaVarshaShikshak"]));
                            swShikshan.YearsAsTrutiyaVarshaShikshak = (drReader["YearsAsTrutiyaVarshaShikshak"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["YearsAsTrutiyaVarshaShikshak"]));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return swShikshan;
        }

        public static SwayamsevakOccupationBALwcf GetSwayamsevakOccupationForApp(Int32 swayamsevakID)
        {
            SwayamsevakOccupationBALwcf swOccupation = new SwayamsevakOccupationBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakOccupationForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            swOccupation.SwayamsevakOccupationID = Convert.ToInt32(drReader["SwayamsevakOccupationID"]);
                            swOccupation.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swOccupation.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swOccupation.OccupationCategoryID = (drReader["OccupationCategoryID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["OccupationCategoryID"]));
                            swOccupation.OccupationCategoryCode = drReader["OccupationCategoryCode"].ToString();

                            swOccupation.EducationUniversityID = (drReader["EducationUniversityID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationUniversityID"]));
                            swOccupation.EducationUniversityName = drReader["EducationUniversityName"].ToString();
                            swOccupation.EducationInstitutionID = (drReader["EducationInstitutionID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationInstitutionID"]));
                            swOccupation.EducationInstitutionName = drReader["EducationInstitutionName"].ToString();
                            swOccupation.EducationStandardID = (drReader["EducationStandardID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationStandardID"]));
                            swOccupation.EducationStandardName = drReader["EducationStandardName"].ToString();
                            swOccupation.EducationProgramID = (drReader["EducationProgramID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationProgramID"]));
                            swOccupation.EducationProgramName = drReader["EducationProgramName"].ToString();
                            swOccupation.EducationCourseID = (drReader["EducationCourseID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationCourseID"]));
                            swOccupation.EducationCourseName = drReader["EducationCourseName"].ToString();

                            swOccupation.EducationExpectedCompletionYear = (drReader["EducationExpectedCompletionYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EducationExpectedCompletionYear"]));
                            swOccupation.SchoolJuniorCollegeName = drReader["SchoolJuniorCollegeName"].ToString();
                            swOccupation.JuniorCollegeProgramName = drReader["JuniorCollegeProgramName"].ToString();
                            swOccupation.GovernmentDepartment = drReader["GovernmentDepartment"].ToString();
                            swOccupation.Designation = drReader["Designation"].ToString();
                            swOccupation.OfficeLocation = drReader["OfficeLocation"].ToString();
                            swOccupation.WeeklyOffDayIDs = drReader["WeeklyOffDayIDs"].ToString();
                            swOccupation.WeeklyOffCycleID = (drReader["WeeklyOffCycleID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["WeeklyOffCycleID"]));
                            swOccupation.IsShiftDuty = (drReader["IsShiftDuty"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsShiftDuty"]));
                            swOccupation.OfficeTimingFrom = drReader["OfficeTimingFrom"].ToString();
                            swOccupation.OfficeTimingTo = drReader["OfficeTimingTo"].ToString();
                            swOccupation.OrganizationName = drReader["OrganizationName"].ToString();
                            swOccupation.IndustryVertical = drReader["IndustryVertical"].ToString();
                            swOccupation.OrganizationAtRetirement = drReader["OrganizationAtRetirement"].ToString();
                            swOccupation.DesignationAtRetirement = drReader["DesignationAtRetirement"].ToString();
                            swOccupation.DepartmentAtRetirement = drReader["DepartmentAtRetirement"].ToString();

                            swOccupation.Education = drReader["Education"].ToString();

                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return swOccupation;
        }

        public static List<SwayamsevakGhoshVishayBALwcf> GetSwayamsevakGhoshForApp(Int32 swayamsevakID)
        {
            List<SwayamsevakGhoshVishayBALwcf> lstGhosh = new List<SwayamsevakGhoshVishayBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakGhoshForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            SwayamsevakGhoshVishayBALwcf objGhosh = new SwayamsevakGhoshVishayBALwcf();
                            objGhosh.SwayamsevakGhoshVishayID = Convert.ToInt32(drReader["SwayamsevakGhoshVishayID"]);
                            objGhosh.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            objGhosh.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objGhosh.VaadyaID = (drReader["VaadyaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VaadyaID"]));
                            objGhosh.VaadyaCode = drReader["VaadyaCode"].ToString();
                            objGhosh.VaadyaFamiliarity = (drReader["VaadyaFamiliarity"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VaadyaFamiliarity"]));
                            objGhosh.RachanaaCount = (drReader["RachanaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["RachanaaCount"]));
                            objGhosh.IsUnderstandLipi = (drReader["IsUnderstandLipi"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsUnderstandLipi"]));
                            lstGhosh.Add(objGhosh);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lstGhosh;

        }

        public static SwayamsevakShaaririkGhoshBALwcf GetSwayamsevakShaaririkGhoshForApp(Int32 swayamsevakID)
        {
            SwayamsevakShaaririkGhoshBALwcf swShaaririkGhosh = new SwayamsevakShaaririkGhoshBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakShaaririkGhoshForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Shaaririk Vishay
                        List<SwayamsevakShaaririkVishayBALwcf> lstShaaririk = new List<SwayamsevakShaaririkVishayBALwcf>();
                        while (drReader.Read())
                        {
                            SwayamsevakShaaririkVishayBALwcf objShaaririk = new SwayamsevakShaaririkVishayBALwcf();
                            objShaaririk.SwayamsevakShaaririkVishayID = Convert.ToInt32(drReader["SwayamsevakShaaririkVishayID"]);
                            objShaaririk.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            objShaaririk.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objShaaririk.ShaaririkVishayID = (drReader["ShaaririkVishayID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaaririkVishayID"]));
                            objShaaririk.ShaaririkVishayCode = drReader["ShaaririkVishayCode"].ToString();
                            objShaaririk.VishayFamiliarity = (drReader["VishayFamiliarity"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VishayFamiliarity"]));
                            lstShaaririk.Add(objShaaririk);
                        }
                        swShaaririkGhosh.ListShaaririkVishay = lstShaaririk;
                        #endregion

                        #region Ghosh Vishay
                        drReader.NextResult();
                        List<SwayamsevakGhoshVishayBALwcf> lstGhosh = new List<SwayamsevakGhoshVishayBALwcf>();
                        while (drReader.Read())
                        {
                            SwayamsevakGhoshVishayBALwcf objGhosh = new SwayamsevakGhoshVishayBALwcf();
                            objGhosh.SwayamsevakGhoshVishayID = Convert.ToInt32(drReader["SwayamsevakGhoshVishayID"]);
                            objGhosh.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            objGhosh.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objGhosh.VaadyaID = (drReader["VaadyaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VaadyaID"]));
                            objGhosh.VaadyaCode = drReader["VaadyaCode"].ToString();
                            objGhosh.VaadyaFamiliarity = (drReader["VaadyaFamiliarity"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VaadyaFamiliarity"]));
                            objGhosh.RachanaaCount = (drReader["RachanaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["RachanaaCount"]));
                            objGhosh.IsUnderstandLipi = (drReader["IsUnderstandLipi"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsUnderstandLipi"]));
                            lstGhosh.Add(objGhosh);
                        }
                        swShaaririkGhosh.ListGhoshVishay = lstGhosh;
                        #endregion
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return swShaaririkGhosh;

        }

        public static SwayamsevakDaayitvaPageData GetSwayamsevakDaayitvaPageData(Int32? appUserID, Int32 swayamsevakID)
        {
            SwayamsevakDaayitvaPageData pageData = new SwayamsevakDaayitvaPageData();
            List<DaayitvaDataAsString> lstString = new List<DaayitvaDataAsString>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakDaayitvaPageData";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            pageData.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            pageData.MaxPastDaayitva = drReader["MaxPastDaayitva"].ToString();
                            pageData.MaxPastDaayitvaFromYear = (drReader["MaxPastDaayitvaFromYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaxPastDaayitvaFromYear"]));
                            pageData.MaxPastDaayitvaToYear = (drReader["MaxPastDaayitvaToYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaxPastDaayitvaToYear"]));
                            pageData.HasBeenVistaarak = (drReader["HasBeenVistaarak"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBeenVistaarak"]));
                            pageData.VistaarakWeekCount = (drReader["VistaarakWeekCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VistaarakWeekCount"]));
                            pageData.VistaarakMonthCount = (drReader["VistaarakMonthCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VistaarakMonthCount"]));
                            pageData.VistaarakYearCount = (drReader["VistaarakYearCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VistaarakYearCount"]));
                            pageData.HasBeenPrachaarak = (drReader["HasBeenPrachaarak"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasBeenPrachaarak"]));
                            pageData.PrachaarakYearCount = (drReader["PrachaarakYearCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrachaarakYearCount"]));
                            pageData.MaxDaayitvaWhenPrachaarak = drReader["MaxDaayitvaWhenPrachaarak"].ToString();
                        }

                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            DaayitvaDataAsString objDaayitva = new DaayitvaDataAsString();
                            objDaayitva.DaayitvaForID = Convert.ToInt32(drReader["DaayitvaForID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaForID"]));
                            objDaayitva.DaayitvaForCode = drReader["DaayitvaForCode"].ToString();
                            objDaayitva.DaayitvaDataID = Convert.ToInt32(drReader["DaayitvaDataID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaDataID"]));
                            objDaayitva.StringValue = drReader["StringValue"].ToString();
                            lstString.Add(objDaayitva);
                        }
                        pageData.DaayitvaDataList = lstString;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return pageData;

        }

        public static List<SwayamsevakOtherDaayitvaBALwcf> GetSwayamsevakOtherDaayitvaForApp(Int32? appUserID, Int32? swayamsevakID, Int32? swayamsevakOtherDaayitvaID)
        {
            List<SwayamsevakOtherDaayitvaBALwcf> lstDaayitva = new List<SwayamsevakOtherDaayitvaBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakOtherDaayitvaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakOtherDaayitvaID", swayamsevakOtherDaayitvaID);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            SwayamsevakOtherDaayitvaBALwcf objDaayitva = new SwayamsevakOtherDaayitvaBALwcf();
                            objDaayitva.SwayamsevakOtherDaayitvaID = Convert.ToInt32(drReader["SwayamsevakOtherDaayitvaID"]);
                            objDaayitva.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            objDaayitva.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objDaayitva.SanghaPreritSansthaaID = (drReader["SanghaPreritSansthaaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SanghaPreritSansthaaID"]));
                            objDaayitva.SanghaPreritSansthaaName = drReader["SanghaPreritSansthaaName"].ToString();
                            objDaayitva.SocialOrganizationName = drReader["SocialOrganizationName"].ToString();
                            objDaayitva.Designation = drReader["Designation"].ToString();
                            objDaayitva.Remark = drReader["Remark"].ToString();
                            objDaayitva.StartYear = (drReader["StartYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["StartYear"]));
                            objDaayitva.EndYear = (drReader["EndYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EndYear"]));
                            objDaayitva.IsCurrent = (drReader["IsCurrent"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsCurrent"]));
                            objDaayitva.AreaOfOperationIDs = drReader["AreaOfOperationIDs"].ToString();
                            objDaayitva.MainAreaOfOperationID = (drReader["MainAreaOfOperationID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MainAreaOfOperationID"]));
                            lstDaayitva.Add(objDaayitva);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lstDaayitva;
        }

        public static List<SwayamsevakDaayitvaBALwcf> GetSwayamsevakDaayitvaForApp(Int32? appUserID, Int32? swayamsevakID, Int32? swayamsevakDaayitvaID)
        {
            List<SwayamsevakDaayitvaBALwcf> lstDaayitva = new List<SwayamsevakDaayitvaBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakDaayitvaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakDaayitvaID", swayamsevakDaayitvaID);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            SwayamsevakDaayitvaBALwcf objDaayitva = new SwayamsevakDaayitvaBALwcf();
                            objDaayitva.SwayamsevakDaayitvaID = Convert.ToInt32(drReader["SwayamsevakDaayitvaID"]);
                            objDaayitva.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            objDaayitva.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objDaayitva.DaayitvaID = (drReader["DaayitvaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaID"]));
                            objDaayitva.DaayitvaName = drReader["DaayitvaName"].ToString();
                            objDaayitva.LevelID = (drReader["LevelID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LevelID"]));
                            objDaayitva.LevelName = drReader["LevelName"].ToString();
                            objDaayitva.DaayitvaGeoUnitID = (drReader["DaayitvaGeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaGeoUnitID"]));
                            objDaayitva.DaayitvaGeoUnitName = drReader["DaayitvaGeoUnitName"].ToString();
                            objDaayitva.GatividhiID = (drReader["GatividhiID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GatividhiID"]));
                            objDaayitva.GatividhiName = drReader["GatividhiName"].ToString();
                            objDaayitva.AayaamID = (drReader["AayaamID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AayaamID"]));
                            objDaayitva.AayaamName = drReader["AayaamName"].ToString();
                            objDaayitva.StartYear = (drReader["StartYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["StartYear"]));
                            objDaayitva.EndYear = (drReader["EndYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EndYear"]));
                            objDaayitva.IsCurrent = (drReader["IsCurrent"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsCurrent"]));
                            lstDaayitva.Add(objDaayitva);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lstDaayitva;
        }

        public static SwayamsevakSoochis GetSwayamsevakSoochisForApp(Int32 swayamsevakID)
        {
            SwayamsevakSoochis soochis = new SwayamsevakSoochis();
            List<SoochiMemberBALwcf> taggedList = new List<SoochiMemberBALwcf>();
            List<SoochiSharingBALwcf> sharedList = new List<SoochiSharingBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakSoochisForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            if (drReader["SoochiID"] == DBNull.Value)
                            {
                                continue;
                            }
                            SoochiMemberBALwcf objMember = new SoochiMemberBALwcf();
                            objMember.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            objMember.SoochiID = Convert.ToInt32(drReader["SoochiID"]);
                            objMember.SoochiName = drReader["SoochiName"].ToString();

                            taggedList.Add(objMember);
                        }
                        soochis.TaggedSoochi = taggedList;

                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            if (drReader["SoochiID"] == DBNull.Value)
                            {
                                continue;
                            }
                            SoochiSharingBALwcf objSharing = new SoochiSharingBALwcf();
                            objSharing.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            objSharing.SoochiID = Convert.ToInt32(drReader["SoochiID"]);
                            objSharing.SoochiName = drReader["SoochiName"].ToString();
                            objSharing.CanEdit = (drReader["CanEdit"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["CanEdit"]));

                            sharedList.Add(objSharing);
                        }
                        soochis.SharedSoochi = sharedList;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return soochis;
        }
        #endregion

        #region Save Swayamsevak Pages in App
        public static Int32 SaveSwayamsevakBasicInfo(SwayamsevakBasicInfoBALwcf basicInfo, Int32 modifiedBy)
        {
            Int32 oSwayamsevakID = basicInfo.SwayamsevakID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveSwayamsevakBasicInfo";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", basicInfo.SwayamsevakID);
                    cmd.Parameters.AddWithValue("@iPraantID", basicInfo.PraantID);
                    cmd.Parameters.AddWithValue("@iFullName", basicInfo.FullName);
                    cmd.Parameters.AddWithValue("@iMobileNumber", basicInfo.MobileNumber);
                    cmd.Parameters.AddWithValue("@iEmail", basicInfo.Email);
                    cmd.Parameters.AddWithValue("@iLinkedGeoUnitID", basicInfo.LinkedGeoUnitID);
                    cmd.Parameters.AddWithValue("@iLinkedShaakhaaID", basicInfo.LinkedShaakhaaID);
                    cmd.Parameters.AddWithValue("@iCanUseApp", basicInfo.CanUseApp == false ? 0 : 1);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oSwayamsevakID", 0);
                    cmd.Parameters["@oSwayamsevakID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oSwayamsevakID = Convert.ToInt32(cmd.Parameters["@oSwayamsevakID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oSwayamsevakID;
        }

        public static Int32 SaveSwayamsevakOtherInfo(SwayamsevakOtherInfoBALwcf otherInfo, Int32 modifiedBy)
        {
            Int32 oSwayamsevakID = otherInfo.SwayamsevakID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveSwayamsevakOtherInfo";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", otherInfo.SwayamsevakID);
                    cmd.Parameters.AddWithValue("@iPraantID", otherInfo.PraantID);
                    cmd.Parameters.AddWithValue("@iCurrentAddressLine1", otherInfo.CurrentAddressLine1);
                    cmd.Parameters.AddWithValue("@iCurrentAddressLine2", otherInfo.CurrentAddressLine2);
                    cmd.Parameters.AddWithValue("@iCurrentGraamName", otherInfo.CurrentGraamName);
                    cmd.Parameters.AddWithValue("@iCurrentPostOffice", otherInfo.CurrentPostOffice);
                    cmd.Parameters.AddWithValue("@iCurrentDistrictID", otherInfo.CurrentDistrictID);
                    cmd.Parameters.AddWithValue("@iCurrentPinCode", otherInfo.CurrentPinCode);
                    cmd.Parameters.AddWithValue("@iCurrentStateID", otherInfo.CurrentStateID);
                    cmd.Parameters.AddWithValue("@iPermanentAddressLine1", otherInfo.PermanentAddressLine1);
                    cmd.Parameters.AddWithValue("@iPermanentAddressLine2", otherInfo.PermanentAddressLine2);
                    cmd.Parameters.AddWithValue("@iPermanentGraamName", otherInfo.PermanentGraamName);
                    cmd.Parameters.AddWithValue("@iPermanentPostOffice", otherInfo.PermanentPostOffice);
                    cmd.Parameters.AddWithValue("@iPermanentDistrictID", otherInfo.PermanentDistrictID);
                    cmd.Parameters.AddWithValue("@iPermanentPinCode", otherInfo.PermanentPinCode);
                    cmd.Parameters.AddWithValue("@iPermanentStateID", otherInfo.PermanentStateID);
                    cmd.Parameters.AddWithValue("@iBloodGroupID", otherInfo.BloodGroupID);
                    cmd.Parameters.AddWithValue("@iMotherTongueID", otherInfo.MotherTongueID);
                    cmd.Parameters.AddWithValue("@iMotherTongueCode", otherInfo.MotherTongueCode);
                    cmd.Parameters.AddWithValue("@iBirthDate", otherInfo.BirthDateStr);
                    cmd.Parameters.AddWithValue("@iSanghaPraveshYear", otherInfo.SanghaPraveshYear);
                    cmd.Parameters.AddWithValue("@iFacebookUsage", otherInfo.FacebookUsage);
                    cmd.Parameters.AddWithValue("@iTwitterUsage", otherInfo.TwitterUsage);
                    cmd.Parameters.AddWithValue("@iKooUsage", otherInfo.KooUsage);
                    cmd.Parameters.AddWithValue("@iInstagramUsage", otherInfo.InstagramUsage);
                    cmd.Parameters.AddWithValue("@iIsPratidnyit", otherInfo.IsPratidnyit);
                    cmd.Parameters.AddWithValue("@iPratidnyaYear", otherInfo.PratidnyaYear);
                    cmd.Parameters.AddWithValue("@iHasCap", otherInfo.HasCap);
                    cmd.Parameters.AddWithValue("@iHasShirt", otherInfo.HasShirt);
                    cmd.Parameters.AddWithValue("@iHasPant", otherInfo.HasPant);
                    cmd.Parameters.AddWithValue("@iHasBelt", otherInfo.HasBelt);
                    cmd.Parameters.AddWithValue("@iHasShoes", otherInfo.HasShoes);
                    cmd.Parameters.AddWithValue("@iHasSocks", otherInfo.HasSocks);
                    cmd.Parameters.AddWithValue("@iHasDanda", otherInfo.HasDanda);

                    cmd.Parameters.AddWithValue("@iHasShaakhaaSanchaalanExperience", otherInfo.HasShaakhaaSanchaalanExperience);
                    cmd.Parameters.AddWithValue("@iHasBaalShaakhaaExperience", otherInfo.HasBaalShaakhaaExperience);
                    cmd.Parameters.AddWithValue("@iHasTarunVidyaarthiShaakhaaExperience", otherInfo.HasTarunVidyaarthiShaakhaaExperience);
                    cmd.Parameters.AddWithValue("@iHasTarunVyavasaayeeShaakhaaExperience", otherInfo.HasTarunVyavasaayeeShaakhaaExperience);
                    cmd.Parameters.AddWithValue("@iHasProudhaVyavasaayeeShaakhaaExperience", otherInfo.HasProudhaVyavasaayeeShaakhaaExperience);
                    cmd.Parameters.AddWithValue("@iShaakhaaExperienceYearID", otherInfo.ShaakhaaExperienceYearID);
                    cmd.Parameters.AddWithValue("@iHasShaakhaaOpeningExperience", otherInfo.HasShaakhaaOpeningExperience);
                    cmd.Parameters.AddWithValue("@iHasBaalShaakhaaOpeningExperience", otherInfo.HasBaalShaakhaaOpeningExperience);
                    cmd.Parameters.AddWithValue("@iHasTarunVidyaarthiShaakhaaOpeningExperience", otherInfo.HasTarunVidyaarthiShaakhaaOpeningExperience);
                    cmd.Parameters.AddWithValue("@iHasTarunVyavasaayeeShaakhaaOpeningExperience", otherInfo.HasTarunVyavasaayeeShaakhaaOpeningExperience);
                    cmd.Parameters.AddWithValue("@iHasProudhaVyavasaayeeShaakhaaOpeningExperience", otherInfo.HasProudhaVyavasaayeeShaakhaaOpeningExperience);

                    cmd.Parameters.AddWithValue("@iHas2WVehicle", otherInfo.Has2WVehicle);
                    cmd.Parameters.AddWithValue("@iHas3WVehicle", otherInfo.Has3WVehicle);
                    cmd.Parameters.AddWithValue("@iHas4WVehicle", otherInfo.Has4WVehicle);
                    cmd.Parameters.AddWithValue("@iHasVehicleDriver", otherInfo.HasVehicleDriver);
                    cmd.Parameters.AddWithValue("@iAreaOfInterestIDs", otherInfo.AreaOfInterestIDs);
                    cmd.Parameters.AddWithValue("@iAreaOfExpertiseIDs", otherInfo.AreaOfExpertiseIDs);
                    cmd.Parameters.AddWithValue("@iSecondaryMobileNumber", otherInfo.SecondaryMobileNumber);
                    cmd.Parameters.AddWithValue("@iOfficePhoneNumber", otherInfo.OfficePhoneNumber);
                    cmd.Parameters.AddWithValue("@iHomePhoneNumber", otherInfo.HomePhoneNumber);
                    cmd.Parameters.AddWithValue("@iWhatsAppNumber", otherInfo.WhatsAppNumber);
                    cmd.Parameters.AddWithValue("@iSecondaryEmail", otherInfo.SecondaryEmail);
                    cmd.Parameters.AddWithValue("@iFacebookPage", otherInfo.FacebookPage);
                    cmd.Parameters.AddWithValue("@iTwitterHandle", otherInfo.TwitterHandle);
                    cmd.Parameters.AddWithValue("@iInstagramHandle", otherInfo.InstagramHandle);
                    cmd.Parameters.AddWithValue("@iKooHandle", otherInfo.KooHandle);

                    cmd.Parameters.AddWithValue("@iMaxDaayitva", otherInfo.MaxDaayitva);
                    cmd.Parameters.AddWithValue("@iHasBeenVistaarak", otherInfo.HasBeenVistaarak);
                    cmd.Parameters.AddWithValue("@iHasBeenPrachaarak", otherInfo.HasBeenPrachaarak);
                    cmd.Parameters.AddWithValue("@iVistaarakWeekCount", otherInfo.VistaarakWeekCount);
                    cmd.Parameters.AddWithValue("@iVistaarakMonthCount", otherInfo.VistaarakMonthCount);
                    cmd.Parameters.AddWithValue("@iVistaarakYearCount", otherInfo.VistaarakYearCount);
                    cmd.Parameters.AddWithValue("@iPrachaarakYearCount", otherInfo.PrachaarakYearCount);

                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oSwayamsevakID", 0);
                    cmd.Parameters["@oSwayamsevakID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oSwayamsevakID = Convert.ToInt32(cmd.Parameters["@oSwayamsevakID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oSwayamsevakID;
        }

        public static Int32 SaveSwayamsevakSanghaShikshanShaaririkVishay(SwayamsevakSanghaShikshanBALwcf sanghaShikshan,
            List<SwayamsevakShaaririkVishayBALwcf> lstShaaririk, Int32 modifiedBy)
        {
            Int32 oSwayamsevakID = (Int32)sanghaShikshan.SwayamsevakID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    /* Sangha Shikshan */
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveSwayamsevakSanghaShikshan";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", sanghaShikshan.SwayamsevakID);
                    cmd.Parameters.AddWithValue("@iPraantID", sanghaShikshan.PraantID);
                    cmd.Parameters.AddWithValue("@iPraathamikYear", sanghaShikshan.PraathamikYear);
                    cmd.Parameters.AddWithValue("@iPrarambhikYear", sanghaShikshan.PrarambhikYear);
                    cmd.Parameters.AddWithValue("@iPrathamVarshaYear", sanghaShikshan.PrathamVarshaYear);
                    cmd.Parameters.AddWithValue("@iDwitiyaVarshaYear", sanghaShikshan.DwitiyaVarshaYear);
                    cmd.Parameters.AddWithValue("@iTrutiyaVarshaYear", sanghaShikshan.TrutiyaVarshaYear);
                    cmd.Parameters.AddWithValue("@iYearsAsPraathamikShikshak", sanghaShikshan.YearsAsPraathamikShikshak);
                    cmd.Parameters.AddWithValue("@iYearsAsPrathamVarshaShikshak", sanghaShikshan.YearsAsPrathamVarshaShikshak);
                    cmd.Parameters.AddWithValue("@iYearsAsDwitiyaVarshaShikshak", sanghaShikshan.YearsAsDwitiyaVarshaShikshak);
                    cmd.Parameters.AddWithValue("@iYearsAsTrutiyaVarshaShikshak", sanghaShikshan.YearsAsTrutiyaVarshaShikshak);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oSwayamsevakID", 0);
                    cmd.Parameters["@oSwayamsevakID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oSwayamsevakID = Convert.ToInt32(cmd.Parameters["@oSwayamsevakID"].Value.ToString());

                    /* Shaaririk Vishay */
                    //MySqlCommand cmd1 = new MySqlCommand();
                    SqlCommand cmd1 = new SqlCommand();
                    cmd1.CommandType = CommandType.StoredProcedure;
                    cmd1.CommandText = "spSaveSwayamsevakShaaririkVishay";
                    cmd1.Connection = con;
                    cmd1.CommandTimeout = 0;

                    foreach (SwayamsevakShaaririkVishayBALwcf objShaaririk in lstShaaririk)
                    {
                        cmd1.Parameters.Clear();
                        cmd1.Parameters.AddWithValue("@iSwayamsevakID", objShaaririk.SwayamsevakID);
                        cmd1.Parameters.AddWithValue("@iPraantID", objShaaririk.PraantID);
                        //cmd.Parameters.AddWithValue("@iShaaririkVishayID", objShaaririk.ShaaririkVishayID);
                        cmd1.Parameters.AddWithValue("@iShaaririkVishayCode", objShaaririk.ShaaririkVishayCode);
                        cmd1.Parameters.AddWithValue("@iVishayFamiliarity", objShaaririk.VishayFamiliarity);
                        cmd1.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                        cmd1.Parameters.AddWithValue("@oSwayamsevakID", 0);
                        cmd1.Parameters["@oSwayamsevakID"].Direction = ParameterDirection.Output;

                        cmd1.ExecuteNonQuery();
                        oSwayamsevakID = Convert.ToInt32(cmd1.Parameters["@oSwayamsevakID"].Value.ToString());
                    }

                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oSwayamsevakID;
        }

        public static Int32 SaveSwayamsevakSanghaShikshan(SwayamsevakSanghaShikshanBALwcf sanghaShikshan, Int32 modifiedBy)
        {
            Int32 oSwayamsevakID = (Int32)sanghaShikshan.SwayamsevakID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveSwayamsevakSanghaShikshan";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", sanghaShikshan.SwayamsevakID);
                    cmd.Parameters.AddWithValue("@iPraantID", sanghaShikshan.PraantID);
                    cmd.Parameters.AddWithValue("@iPraathamikYear", sanghaShikshan.PraathamikYear);
                    cmd.Parameters.AddWithValue("@iPrathamVarshaYear", sanghaShikshan.PrathamVarshaYear);
                    cmd.Parameters.AddWithValue("@iDwitiyaVarshaYear", sanghaShikshan.DwitiyaVarshaYear);
                    cmd.Parameters.AddWithValue("@iTrutiyaVarshaYear", sanghaShikshan.TrutiyaVarshaYear);
                    cmd.Parameters.AddWithValue("@iYearsAsPraathamikShikshak", sanghaShikshan.YearsAsPraathamikShikshak);
                    cmd.Parameters.AddWithValue("@iYearsAsPrathamVarshaShikshak", sanghaShikshan.YearsAsPrathamVarshaShikshak);
                    cmd.Parameters.AddWithValue("@iYearsAsDwitiyaVarshaShikshak", sanghaShikshan.YearsAsDwitiyaVarshaShikshak);
                    cmd.Parameters.AddWithValue("@iYearsAsTrutiyaVarshaShikshak", sanghaShikshan.YearsAsTrutiyaVarshaShikshak);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oSwayamsevakID", 0);
                    cmd.Parameters["@oSwayamsevakID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oSwayamsevakID = Convert.ToInt32(cmd.Parameters["@oSwayamsevakID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oSwayamsevakID;
        }

        public static Int32 SaveSwayamsevakOccupation(SwayamsevakOccupationBALwcf occupation, Int32 modifiedBy)
        {
            Int32 oSwayamsevakID = (Int32)occupation.SwayamsevakID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveSwayamsevakOccupation";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", occupation.SwayamsevakID);
                    cmd.Parameters.AddWithValue("@iPraantID", occupation.PraantID);
                    cmd.Parameters.AddWithValue("@iOccupationCategoryID", occupation.OccupationCategoryID);

                    cmd.Parameters.AddWithValue("@iEducationUniversityID", occupation.EducationUniversityID);
                    cmd.Parameters.AddWithValue("@iEducationUniversityName", occupation.EducationUniversityName);
                    cmd.Parameters.AddWithValue("@iEducationInstitutionID", occupation.EducationInstitutionID);
                    cmd.Parameters.AddWithValue("@iEducationInstitutionName", occupation.EducationInstitutionName);
                    cmd.Parameters.AddWithValue("@iEducationStandardID", occupation.EducationStandardID);
                    cmd.Parameters.AddWithValue("@iEducationStandardName", occupation.EducationStandardName);
                    cmd.Parameters.AddWithValue("@iEducationProgramID", occupation.EducationProgramID);
                    cmd.Parameters.AddWithValue("@iEducationProgramName", occupation.EducationProgramName);
                    cmd.Parameters.AddWithValue("@iEducationCourseID", occupation.EducationCourseID);
                    cmd.Parameters.AddWithValue("@iEducationCourseName", occupation.EducationCourseName);

                    cmd.Parameters.AddWithValue("@iEducationExpectedCompletionYear", occupation.EducationExpectedCompletionYear);
                    cmd.Parameters.AddWithValue("@iSchoolJuniorCollegeName", occupation.SchoolJuniorCollegeName);
                    cmd.Parameters.AddWithValue("@iJuniorCollegeProgramName", occupation.JuniorCollegeProgramName);
                    cmd.Parameters.AddWithValue("@iGovernmentDepartment", occupation.GovernmentDepartment);
                    cmd.Parameters.AddWithValue("@iDesignation", occupation.Designation);
                    cmd.Parameters.AddWithValue("@iOfficeLocation", occupation.OfficeLocation);
                    cmd.Parameters.AddWithValue("@iWeeklyOffDayIDs", occupation.WeeklyOffDayIDs);
                    cmd.Parameters.AddWithValue("@iWeeklyOffCycleID", occupation.WeeklyOffCycleID);
                    cmd.Parameters.AddWithValue("@iIsShiftDuty", occupation.IsShiftDuty);

                    cmd.Parameters.AddWithValue("@iOfficeTimingFrom", occupation.OfficeTimingFrom);
                    cmd.Parameters.AddWithValue("@iOfficeTimingTo", occupation.OfficeTimingTo);
                    cmd.Parameters.AddWithValue("@iOrganizationName", occupation.OrganizationName);
                    cmd.Parameters.AddWithValue("@iIndustryVertical", occupation.IndustryVertical);
                    cmd.Parameters.AddWithValue("@iOrganizationAtRetirement", occupation.OrganizationAtRetirement);
                    cmd.Parameters.AddWithValue("@iDesignationAtRetirement", occupation.DesignationAtRetirement);
                    cmd.Parameters.AddWithValue("@iDepartmentAtRetirement", occupation.DepartmentAtRetirement);
                    cmd.Parameters.AddWithValue("@iEducation", occupation.Education);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oSwayamsevakID", 0);
                    cmd.Parameters["@oSwayamsevakID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oSwayamsevakID = Convert.ToInt32(cmd.Parameters["@oSwayamsevakID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oSwayamsevakID;
        }

        public static Int32 SaveSwayamsevakGhosh(List<SwayamsevakGhoshVishayBALwcf> lstGhosh, Int32 modifiedBy)
        {
            Int32 oSwayamsevakID = -1;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd1 = new MySqlCommand();
                    SqlCommand cmd1 = new SqlCommand();
                    cmd1.CommandType = CommandType.StoredProcedure;
                    cmd1.CommandText = "spSaveSwayamsevakGhoshVishay";
                    cmd1.Connection = con;
                    cmd1.CommandTimeout = 0;

                    foreach (SwayamsevakGhoshVishayBALwcf objGhosh in lstGhosh)
                    {
                        cmd1.Parameters.Clear();
                        cmd1.Parameters.AddWithValue("@iSwayamsevakID", objGhosh.SwayamsevakID);
                        cmd1.Parameters.AddWithValue("@iPraantID", objGhosh.PraantID);
                        //cmd1.Parameters.AddWithValue("@iVaadyaID", objGhosh.VaadyaID);
                        cmd1.Parameters.AddWithValue("@iVaadyaCode", objGhosh.VaadyaCode);
                        cmd1.Parameters.AddWithValue("@iVaadyaFamiliarity", objGhosh.VaadyaFamiliarity);
                        cmd1.Parameters.AddWithValue("@iRachanaaCount", objGhosh.RachanaaCount);
                        cmd1.Parameters.AddWithValue("@iIsUnderstandLipi", objGhosh.IsUnderstandLipi);
                        cmd1.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                        cmd1.Parameters.AddWithValue("@oSwayamsevakID", 0);
                        cmd1.Parameters["@oSwayamsevakID"].Direction = ParameterDirection.Output;

                        cmd1.ExecuteNonQuery();
                        oSwayamsevakID = Convert.ToInt32(cmd1.Parameters["@oSwayamsevakID"].Value.ToString());
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oSwayamsevakID;
        }

        public static Int32 SaveSwayamsevakShaaririkGhosh(List<SwayamsevakShaaririkVishayBALwcf> lstShaaririk,
            List<SwayamsevakGhoshVishayBALwcf> lstGhosh, Int32 modifiedBy)
        {
            Int32 oSwayamsevakID = -1;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Shaaririk Vishay
                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveSwayamsevakShaaririkVishay";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    foreach (SwayamsevakShaaririkVishayBALwcf objShaaririk in lstShaaririk)
                    {
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@iSwayamsevakID", objShaaririk.SwayamsevakID);
                        cmd.Parameters.AddWithValue("@iPraantID", objShaaririk.PraantID);
                        //cmd.Parameters.AddWithValue("@iShaaririkVishayID", objShaaririk.ShaaririkVishayID);
                        cmd.Parameters.AddWithValue("@iShaaririkVishayCode", objShaaririk.ShaaririkVishayCode);
                        cmd.Parameters.AddWithValue("@iVishayFamiliarity", objShaaririk.VishayFamiliarity);
                        cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                        cmd.Parameters.AddWithValue("@oSwayamsevakID", 0);
                        cmd.Parameters["@oSwayamsevakID"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();
                        oSwayamsevakID = Convert.ToInt32(cmd.Parameters["@oSwayamsevakID"].Value.ToString());
                    }

                    // Ghosh Vishay

                    //MySqlCommand cmd1 = new MySqlCommand();
                    SqlCommand cmd1 = new SqlCommand();
                    cmd1.CommandType = CommandType.StoredProcedure;
                    cmd1.CommandText = "spSaveSwayamsevakGhoshVishay";
                    cmd1.Connection = con;
                    cmd1.CommandTimeout = 0;

                    foreach (SwayamsevakGhoshVishayBALwcf objGhosh in lstGhosh)
                    {
                        cmd1.Parameters.Clear();
                        cmd1.Parameters.AddWithValue("@iSwayamsevakID", objGhosh.SwayamsevakID);
                        cmd1.Parameters.AddWithValue("@iPraantID", objGhosh.PraantID);
                        //cmd1.Parameters.AddWithValue("@iVaadyaID", objGhosh.VaadyaID);
                        cmd1.Parameters.AddWithValue("@iVaadyaCode", objGhosh.VaadyaCode);
                        cmd1.Parameters.AddWithValue("@iVaadyaFamiliarity", objGhosh.VaadyaFamiliarity);
                        cmd1.Parameters.AddWithValue("@iRachanaaCount", objGhosh.RachanaaCount);
                        cmd1.Parameters.AddWithValue("@iIsUnderstandLipi", objGhosh.IsUnderstandLipi);
                        cmd1.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                        cmd1.Parameters.AddWithValue("@oSwayamsevakID", 0);
                        cmd1.Parameters["@oSwayamsevakID"].Direction = ParameterDirection.Output;

                        cmd1.ExecuteNonQuery();
                        oSwayamsevakID = Convert.ToInt32(cmd1.Parameters["@oSwayamsevakID"].Value.ToString());
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oSwayamsevakID;
        }

        public static Int32 SaveSwayamsevakDaayitvaPageData(SwayamsevakDaayitvaPageData pageData, Int32 modifiedBy)
        {
            Int32 oSwayamsevakID = pageData.SwayamsevakID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveSwayamsevakDaayitvaPageData";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", pageData.SwayamsevakID);
                    cmd.Parameters.AddWithValue("@iMaxPastDaayitva", pageData.MaxPastDaayitva);
                    cmd.Parameters.AddWithValue("@iMaxPastDaayitvaFromYear", pageData.MaxPastDaayitvaFromYear);
                    cmd.Parameters.AddWithValue("@iMaxPastDaayitvaToYear", pageData.MaxPastDaayitvaToYear);
                    cmd.Parameters.AddWithValue("@iHasBeenVistaarak", pageData.HasBeenVistaarak);
                    cmd.Parameters.AddWithValue("@iVistaarakWeekCount", pageData.VistaarakWeekCount);
                    cmd.Parameters.AddWithValue("@iVistaarakMonthCount", pageData.VistaarakMonthCount);
                    cmd.Parameters.AddWithValue("@iVistaarakYearCount", pageData.VistaarakYearCount);
                    cmd.Parameters.AddWithValue("@iHasBeenPrachaarak", pageData.HasBeenPrachaarak);
                    cmd.Parameters.AddWithValue("@iPrachaarakYearCount", pageData.PrachaarakYearCount);
                    cmd.Parameters.AddWithValue("@iMaxDaayitvaWhenPrachaarak", pageData.MaxDaayitvaWhenPrachaarak);

                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oSwayamsevakID", 0);
                    cmd.Parameters["@oSwayamsevakID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oSwayamsevakID = Convert.ToInt32(cmd.Parameters["@oSwayamsevakID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oSwayamsevakID;
        }

        public static Int32 SaveSwayamsevakDaayitva(Int32 swayamsevakID, Int32? daayitvaForID, Int32? levelID,
            Int32? geoUnitID, Int32? daayitvaID, Int32? startYear, Int32? endYear, Int32? gatividhiID,
            Int32? aayaamID, Int32? sanghaPreritSansthaaID, String socialOrganizationName, String otherDesignation,
            String otherRemark, Boolean? isCurrent, String areaOfOperationIDs, Int32? mainAreaOfOperationID, Int32 modifiedBy)
        {
            Int32 oSwayamsevakID = swayamsevakID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveSwayamsevakDaayitva";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    cmd.Parameters.AddWithValue("@iDaayitvaForID", daayitvaForID);
                    cmd.Parameters.AddWithValue("@iLevelID", levelID);
                    cmd.Parameters.AddWithValue("@iDaayitvaGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@iDaayitvaID", daayitvaID);
                    cmd.Parameters.AddWithValue("@iStartYear", startYear);
                    cmd.Parameters.AddWithValue("@iEndYear", endYear);
                    cmd.Parameters.AddWithValue("@iGatividhiID", gatividhiID);
                    cmd.Parameters.AddWithValue("@iAayaamID", aayaamID);
                    cmd.Parameters.AddWithValue("@iSanghaPreritSansthaaID", sanghaPreritSansthaaID);
                    cmd.Parameters.AddWithValue("@iSocialOrganizationName", socialOrganizationName);
                    cmd.Parameters.AddWithValue("@iOtherDesignation", otherDesignation);
                    cmd.Parameters.AddWithValue("@iOtherRemark", otherRemark);
                    cmd.Parameters.AddWithValue("@iIsCurrent", isCurrent);
                    cmd.Parameters.AddWithValue("@iAreaOfOperationIDs", areaOfOperationIDs);
                    cmd.Parameters.AddWithValue("@iMainAreaOfOperationID", mainAreaOfOperationID);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oSwayamsevakID", 0);
                    cmd.Parameters["@oSwayamsevakID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oSwayamsevakID = Convert.ToInt32(cmd.Parameters["@oSwayamsevakID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oSwayamsevakID;
        }

        public static Int32 DeleteSwayamsevakDaayitva(Int32? swayamsevakDaayitvaID, Int32? swayamsevakOtherDaayitvaID)
        {
            Int32 oSwayamsevakID = 0;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spDeleteSwayamsevakDaayitva";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakDaayitvaID", swayamsevakDaayitvaID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakOtherDaayitvaID", swayamsevakOtherDaayitvaID);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oSwayamsevakID;
        }
        #endregion

        public static void SaveMyProfileAppData(Int32 swayamsevakID, String fieldName, String fieldValue)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spSaveMyProfileAppData";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    cmd.Parameters.AddWithValue("@iFieldName", fieldName);
                    cmd.Parameters.AddWithValue("@iFieldValue", fieldValue);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        #region Join RSS
        public static List<JoinRSSByStatus> GetJoinRSSGridByStatus(Int32 appUserID)
        {
            List<JoinRSSByStatus> lstJRByStatus = new List<JoinRSSByStatus>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetJoinRSSGridByStatus";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            JoinRSSByStatus objJRByStatus = new JoinRSSByStatus();
                            objJRByStatus.StatusID = Convert.ToInt32(drReader["StatusID"]);
                            objJRByStatus.StatusCode = drReader["StatusCode"].ToString();
                            objJRByStatus.MaleCountByStatus = (drReader["MaleCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaleCount"]));
                            objJRByStatus.FemaleCountByStatus = (drReader["FemaleCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["FemaleCount"]));

                            lstJRByStatus.Add(objJRByStatus);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lstJRByStatus;
        }

        public static GetJoinRSSGridForAppTrans GetJoinRSSGridForApp(Int32 appUserID, String searchCriteria,
                    Int32? geoUnitID, Int32? statusID, String joiningDateFrom, String joiningDateTo, Int32? fromage, Int32? toage, Int32? ismale,String type)
        {
            GetJoinRSSGridForAppTrans transObj = new GetJoinRSSGridForAppTrans();
            List<JoinRSSBALwcf> lstJoinRSS = new List<JoinRSSBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetJoinRSSGridForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iSearchCriteria", searchCriteria);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@iStatusID", statusID);
                    cmd.Parameters.AddWithValue("@ismale", ismale);
                    cmd.Parameters.AddWithValue("@fromage", fromage);
                    cmd.Parameters.AddWithValue("@toage", toage);
                    cmd.Parameters.AddWithValue("@iJoiningDateFrom", joiningDateFrom);  // dd-MM-yyyy
                    cmd.Parameters.AddWithValue("@iJoiningDateTo", joiningDateTo);      // dd-MM-yyyy
                    cmd.Parameters.AddWithValue("@type", type);      // dd-MM-yyyy

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        // Join RSS details
                        while (drReader.Read())
                        {
                            JoinRSSBALwcf objJR = new JoinRSSBALwcf();
                            objJR.JoinRSSID = Convert.ToInt32(drReader["JoinRSSID"]);
                            objJR.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objJR.Name = drReader["Name"].ToString();
                            objJR.MobileNumber = drReader["MobileNumber"].ToString();
                            objJR.Email = drReader["Email"].ToString();
                            objJR.Address = drReader["Address"].ToString();
                            objJR.GenderID = (drReader["GenderID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GenderID"]));
                            objJR.GenderCode = drReader["GenderCode"].ToString();
                            objJR.Age = drReader["Age"].ToString();
                            objJR.JoiningDate = (drReader["JoiningDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["JoiningDate"]));
                            objJR.JoiningDateStr = (drReader["JoiningDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["JoiningDate"]).ToString("dd-MM-yyyy"));
                            objJR.StatusID = (drReader["StatusID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["StatusID"]));
                            objJR.StatusCode = drReader["StatusCode"].ToString();
                            objJR.StatusDate = (drReader["StatusDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["StatusDate"]));
                            objJR.StatusDateStr = (drReader["StatusDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["StatusDate"]).ToString("dd-MM-yyyy"));
                            objJR.StatusRemark = drReader["StatusRemark"].ToString();

                            objJR.CityName = drReader["CityName"].ToString();
                            objJR.DistrictName = drReader["DistrictName"].ToString();
                            objJR.StateName = drReader["StateName"].ToString();
                            objJR.Country = drReader["Country"].ToString();
                            objJR.Occupation = drReader["Occupation"].ToString();
                            objJR.Remark = drReader["Remark"].ToString();
                            //objJR.BhaagID = (drReader["BhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BhaagID"]));
                            //objJR.ShaharID = (drReader["ShaharID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaharID"]));
                            //objJR.NagarID = (drReader["NagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["NagarID"]));
                            objJR.JRSRemark = drReader["JRSRemark"].ToString();
                            objJR.BhaagName = drReader["BhaagName"].ToString();
                            objJR.ShaharName = drReader["ShaharName"].ToString();
                            objJR.NagarName = drReader["NagarName"].ToString();

                            lstJoinRSS.Add(objJR);
                        }
                        transObj.ListJoinRSS = lstJoinRSS;

                        // Status-wise grouping
                        List<JoinRSSByStatus> lstJRByStatus = new List<JoinRSSByStatus>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            JoinRSSByStatus objJRByStatus = new JoinRSSByStatus();
                            objJRByStatus.StatusID = drReader["StatusID"] != DBNull.Value ? Convert.ToInt32(drReader["StatusID"]) : 0;
                            objJRByStatus.StatusCode = drReader["StatusCode"].ToString();
                            objJRByStatus.MaleCountByStatus = (drReader["MaleCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaleCount"]));
                            objJRByStatus.FemaleCountByStatus = (drReader["FemaleCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["FemaleCount"]));

                            lstJRByStatus.Add(objJRByStatus);
                        }
                        transObj.ListJoinRSSByStatus = lstJRByStatus;

                        List<JoinRSSByStatustypewise> lstJRByStatustypeiwse = new List<JoinRSSByStatustypewise>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            JoinRSSByStatustypewise objJRByStatus = new JoinRSSByStatustypewise();
                            objJRByStatus.StatusID = drReader["StatusID"] != DBNull.Value ? Convert.ToInt32(drReader["StatusID"]) : 0;
                            objJRByStatus.StatusCode = drReader["StatusCode"].ToString();
                            objJRByStatus.naav = drReader["naav"].ToString();
                            objJRByStatus.MaleCountByStatus = (drReader["MaleCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaleCount"]));
                            objJRByStatus.FemaleCountByStatus = (drReader["FemaleCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["FemaleCount"]));

                            lstJRByStatustypeiwse.Add(objJRByStatus);
                        }
                        transObj.ListJoinRSSByStatustypewise = lstJRByStatustypeiwse;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return transObj;
        }

        public static JoinRSSBALwcf GetJoinRSSDataForApp(Int32 appUserID, Int32 joinRSSID)
        {
            JoinRSSBALwcf jrData = new JoinRSSBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetJoinRSSDataForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iJoinRSSID", joinRSSID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            jrData.JoinRSSID = Convert.ToInt32(drReader["JoinRSSID"]);
                            jrData.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            jrData.Name = drReader["Name"].ToString();
                            jrData.MobileNumber = drReader["MobileNumber"].ToString();
                            jrData.Email = drReader["Email"].ToString();
                            jrData.Address = drReader["Address"].ToString();
                            jrData.GenderID = (drReader["GenderID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GenderID"]));
                            jrData.GenderCode = drReader["GenderCode"].ToString();
                            jrData.CityName = drReader["CityName"].ToString();
                            jrData.DistrictName = drReader["DistrictName"].ToString();
                            jrData.StateName = drReader["StateName"].ToString();
                            jrData.Country = drReader["Country"].ToString();
                            jrData.Age = drReader["Age"].ToString();
                            jrData.Occupation = drReader["Occupation"].ToString();
                            jrData.Remark = drReader["Remark"].ToString();
                            jrData.JoiningDate = (drReader["JoiningDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["JoiningDate"]));
                            jrData.JoiningDateStr = (drReader["JoiningDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["JoiningDate"]).ToString("yyyy-MM-dd"));
                            jrData.BhaagID = (drReader["BhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BhaagID"]));
                            jrData.BhaagName = drReader["BhaagName"].ToString();
                            jrData.ShaharID = (drReader["ShaharID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaharID"]));
                            jrData.ShaharName = drReader["ShaharName"].ToString();
                            jrData.NagarID = (drReader["NagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["NagarID"]));
                            jrData.NagarName = drReader["NagarName"].ToString();
                            jrData.StatusID = (drReader["StatusID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["StatusID"]));
                            jrData.StatusCode = drReader["StatusCode"].ToString();
                            jrData.StatusDate = (drReader["StatusDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["StatusDate"]));
                            jrData.StatusDateStr = (drReader["StatusDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["StatusDate"]).ToString("yyyy-MM-dd"));
                            jrData.StatusRemark = drReader["StatusRemark"].ToString();
                            jrData.JRSRemark = drReader["JRSRemark"].ToString();
                            jrData.ListStatusHistory = new List<JoinRSSStatusHistoryBALwcf>();
                        }

                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            JoinRSSStatusHistoryBALwcf statusObj = new JoinRSSStatusHistoryBALwcf();
                            statusObj.JoinRSSStatusHistoryID = Convert.ToInt32(drReader["JoinRSSStatusHistoryID"]);
                            statusObj.JoinRSSID = Convert.ToInt32(drReader["JoinRSSID"]);
                            statusObj.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            statusObj.StatusID = (drReader["StatusID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["StatusID"]));
                            statusObj.StatusCode = drReader["StatusCode"].ToString();
                            statusObj.StatusDate = (drReader["StatusDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["StatusDate"]));
                            statusObj.StatusDateStr = (drReader["StatusDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["StatusDate"]).ToString("yyyy-MM-dd"));
                            statusObj.StatusRemark = drReader["StatusRemark"].ToString();

                            jrData.ListStatusHistory.Add(statusObj);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return jrData;
        }

        public static Int32 SaveJoinRSSForApp(JoinRSSBALwcf jrObj, Int32 modifiedBy)
        {
            Int32 oJoinRssID = (Int32)jrObj.JoinRSSID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                Common cs = new Common();
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveJoinRSSForApp";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iJoinRSSID", jrObj.JoinRSSID);
                    cmd.Parameters.AddWithValue("@iPraantID", jrObj.PraantID);
                    cmd.Parameters.AddWithValue("@iName", jrObj.Name);
                    cmd.Parameters.AddWithValue("@iMobileNumber", jrObj.MobileNumber);
                    cmd.Parameters.AddWithValue("@iEmail", jrObj.Email);
                    cmd.Parameters.AddWithValue("@iAddress", jrObj.Address);
                    cmd.Parameters.AddWithValue("@iGenderID", jrObj.GenderID);
                    cmd.Parameters.AddWithValue("@iCityName", jrObj.CityName);
                    cmd.Parameters.AddWithValue("@iDistrictName", jrObj.DistrictName);
                    cmd.Parameters.AddWithValue("@iStateName", jrObj.StateName);
                    cmd.Parameters.AddWithValue("@iCountry", jrObj.Country);
                    cmd.Parameters.AddWithValue("@iAge", jrObj.Age);
                    cmd.Parameters.AddWithValue("@iOccupation", jrObj.Occupation);
                    cmd.Parameters.AddWithValue("@iRemark", jrObj.Remark);
                    cmd.Parameters.AddWithValue("@iJoiningDate", jrObj.JoiningDateStr);
                    cmd.Parameters.AddWithValue("@iBhaagID", jrObj.BhaagID);
                    cmd.Parameters.AddWithValue("@iShaharID", jrObj.ShaharID);
                    cmd.Parameters.AddWithValue("@iNagarID", jrObj.NagarID);
                    cmd.Parameters.AddWithValue("@iStatusID", jrObj.StatusID);
                    cmd.Parameters.AddWithValue("@iStatusRemark", jrObj.StatusRemark);
                    cmd.Parameters.AddWithValue("@iStatusDate", jrObj.StatusDateStr);
                    cmd.Parameters.AddWithValue("@iJRSRemark", jrObj.JRSRemark);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oJoinRSSID", 0);
                    cmd.Parameters["@oJoinRSSID"].Direction = ParameterDirection.Output;

                    //cmd.ExecuteNonQuery();
                    oJoinRssID = Convert.ToInt32(cmd.Parameters["@oJoinRSSID"].Value.ToString());

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            string DeviceID= drReader["devicekey"] != DBNull.Value ? drReader["devicekey"].ToString() : "";
                            string MsgTitle = drReader["msgtitle"] != DBNull.Value ? drReader["msgtitle"].ToString() : "";
                            string msgtxt = drReader["msgtext"] != DBNull.Value ? drReader["msgtext"].ToString() : "";
                            string refid = drReader["refid"] != DBNull.Value ? drReader["refid"].ToString() : "";
                            string activity = drReader["activity"] != DBNull.Value ? drReader["activity"].ToString() : "";
                            string MsgID = drReader["msgid"] != DBNull.Value ? drReader["msgid"].ToString() : "";

                            cs.PushAndroidNotification(DeviceID, MsgTitle, msgtxt, refid, activity, MsgID);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oJoinRssID;
        }
        public static void DeleteJoinRSSForApp(Int32? joinRSSID)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spDeleteJoinRSSForApp";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iJoinRSSID", joinRSSID);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        #endregion

        #region Sewa Vasti
        public static List<SewaVastiMasterBALwcf> GetSewaVastiForApp(Int32? appUserID, Int32? bhaagID,
            Int32? shaharID, Int32? nagarID, Int32? sewaVastiID, Int32? Mahanagarid, Int32? VibhaagID, Int32? MandalID, Int32? GraamID, Int32? VastiID)
        {
            List<SewaVastiMasterBALwcf> svList = new List<SewaVastiMasterBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSewaVastiForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iBhaagID", bhaagID);
                    cmd.Parameters.AddWithValue("@iShaharID", shaharID);
                    cmd.Parameters.AddWithValue("@iNagarID", nagarID);
                    cmd.Parameters.AddWithValue("@iSewaVastiID", sewaVastiID);

                    cmd.Parameters.AddWithValue("@MahaanagarID", Mahanagarid);
                    cmd.Parameters.AddWithValue("@VibhaagID", VibhaagID);
                    cmd.Parameters.AddWithValue("@MandalID", MandalID);
                    cmd.Parameters.AddWithValue("@GraamID", GraamID);
                    cmd.Parameters.AddWithValue("@VastiID", VastiID); 

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            SewaVastiMasterBALwcf svObj = new SewaVastiMasterBALwcf();
                            svObj.SewaVastiID = Convert.ToInt32(drReader["SewaVastiID"]);
                            svObj.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            svObj.BhaagID = (drReader["BhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BhaagID"]));
                            svObj.BhaagName = drReader["BhaagName"].ToString();
                            svObj.ShaharID = (drReader["ShaharID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaharID"]));
                            svObj.ShaharName = drReader["ShaharName"].ToString();
                            svObj.NagarID = (drReader["NagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["NagarID"]));
                            svObj.NagarName = drReader["NagarName"].ToString();
                            svObj.SewaVastiName = drReader["SewaVastiName"].ToString();
                            svObj.Population = drReader["Population"].ToString();
                            svObj.NecessarySewaTypeIDs = drReader["NecessarySewaTypeIDs"].ToString();
                            svObj.Remark = drReader["Remark"].ToString();

                            //added
                            svObj.MahaanagarID = (drReader["MahaanagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MahaanagarID"]));
                            svObj.MahaanagarName = drReader["MahaanagarName"]?.ToString() ?? "";
                            svObj.VibhaagID = (drReader["VibhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VibhaagID"]));
                            svObj.VibhaagName = drReader["VibhaagName"]?.ToString() ?? "";
                            svObj.MandalID = (drReader["MandalID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalID"]));
                            svObj.MandalName = drReader["MandalName"]?.ToString() ?? "";
                            svObj.GraamID = (drReader["GraamID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamID"]));
                            svObj.GraamName = drReader["GraamName"]?.ToString() ?? "";
                            svObj.VastiID = (drReader["VastiID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiID"]));
                            svObj.VastiName = drReader["VastiName"]?.ToString() ?? "";
                            svList.Add(svObj);
                        }

                        return svList;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static Int32 SaveSewaVastiForApp(Int32 sewaVastiID, Int32 praantID, Int32? bhaagID,
            Int32? shaharID, Int32? nagarID, String sewaVastiName, String population, String necessarySewaTypeIDs,
            String remark, Int32? modifiedBy, Int32? geounitid, String type)
        {
            Int32 oSewaVastiID = sewaVastiID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveSewaVastiForApp";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSewaVastiID", sewaVastiID);
                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iBhaagID", bhaagID);
                    cmd.Parameters.AddWithValue("@iShaharID", shaharID);
                    cmd.Parameters.AddWithValue("@iNagarID", nagarID);
                    cmd.Parameters.AddWithValue("@iSewaVastiName", sewaVastiName);
                    cmd.Parameters.AddWithValue("@iPopulation", population);
                    cmd.Parameters.AddWithValue("@iNecessarySewaTypeIDs", necessarySewaTypeIDs);
                    cmd.Parameters.AddWithValue("@iRemark", remark);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);
                    cmd.Parameters.AddWithValue("@type", type);
                    cmd.Parameters.AddWithValue("@geounitid", geounitid);

                    cmd.Parameters.AddWithValue("@oSewaVastiID", 0);
                    cmd.Parameters["@oSewaVastiID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oSewaVastiID = Convert.ToInt32(cmd.Parameters["@oSewaVastiID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oSewaVastiID;
        }

        public static void DeleteSewaVastiForApp(Int32 sewaVastiID)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spDeleteSewaVastiForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSewaVastiID", sewaVastiID);

                    cmd.ExecuteNonQuery();

                    return;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        #endregion

        #region Shaakhaa Pages in App
        public static List<ShaakhaaMasterBALwcf> GetShaakhaasForAppGrid(Int32 appUserID, Int32? geoUnitID,
            Int32? frequencyID, Int32? vayogatID, String shaakhaaName)
        {
            List<ShaakhaaMasterBALwcf> skList = new List<ShaakhaaMasterBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetShaakhaasForAppGrid";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@iFrequencyID", frequencyID);
                    cmd.Parameters.AddWithValue("@iVayogatID", vayogatID);
                    cmd.Parameters.AddWithValue("@iShaakhaaName", shaakhaaName);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            ShaakhaaMasterBALwcf shaakhaaObject = new ShaakhaaMasterBALwcf();
                            shaakhaaObject.ShaakhaaID = Convert.ToInt32(drReader["ShaakhaaID"]);
                            shaakhaaObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            shaakhaaObject.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            shaakhaaObject.GeoUnitName = drReader["GeoUnitName"].ToString();
                            shaakhaaObject.FrequencyID = (drReader["FrequencyID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["FrequencyID"]));
                            shaakhaaObject.FrequencyCode = drReader["FrequencyCode"].ToString();
                            shaakhaaObject.DaysOfWeek = drReader["DaysOfWeek"].ToString();
                            shaakhaaObject.DayNamesOfWeek = drReader["DayNamesOfWeek"].ToString();
                            shaakhaaObject.DayOfMonth = drReader["DayOfMonth"].ToString();
                            shaakhaaObject.VayogatID = (drReader["VayogatID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VayogatID"]));
                            shaakhaaObject.VayogatCode = drReader["VayogatCode"].ToString();
                            shaakhaaObject.Location = drReader["Location"].ToString();
                            shaakhaaObject.StartTimeStr = drReader["StartTimeStr"].ToString();
                            shaakhaaObject.EndTimeStr = drReader["EndTimeStr"].ToString();
                            shaakhaaObject.Remark = drReader["Remark"].ToString();
                            shaakhaaObject.IsSankalpit = (drReader["IsSankalpit"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsSankalpit"]));
                            shaakhaaObject.SankalpAadhaar = drReader["SankalpAadhaar"].ToString();
                            shaakhaaObject.SankalpAadhaarSwayamsevakID = (drReader["SankalpAadhaarSwayamsevakID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarSwayamsevakID"]));
                            shaakhaaObject.SankalpAadhaarSwayamsevakName = drReader["SankalpAadhaarSwayamsevakName"].ToString();
                            shaakhaaObject.SankalpAadhaarShaakhaaID = (drReader["SankalpAadhaarShaakhaaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarShaakhaaID"]));
                            shaakhaaObject.SankalpAadhaarShaakhaaName = drReader["SankalpAadhaarShaakhaaName"].ToString();
                            shaakhaaObject.SankalpCompletionMonth = (drReader["SankalpCompletionMonth"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpCompletionMonth"]));
                            shaakhaaObject.SankalpCompletionYear = (drReader["SankalpCompletionYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpCompletionYear"]));
                            shaakhaaObject.HasToli = (drReader["HasToli"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasToli"]));
                            shaakhaaObject.HasPaalak = (drReader["HasPaalak"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasPaalak"]));
                            shaakhaaObject.OtherOptionalVishay = drReader["OtherOptionalVishay"].ToString();
                            shaakhaaObject.OptionalShaaririkVishayID = (drReader["OptionalShaaririkVishayID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["OptionalShaaririkVishayID"]));
                            shaakhaaObject.OptionalShaaririkVishayCode = drReader["OptionalShaaririkVishayCode"].ToString();
                            shaakhaaObject.ShaakhaaLatitude = (drReader["ShaakhaaLatitude"] == DBNull.Value ? null : (Double?)Convert.ToDouble(drReader["ShaakhaaLatitude"]));
                            shaakhaaObject.ShaakhaaLongitude = (drReader["ShaakhaaLongitude"] == DBNull.Value ? null : (Double?)Convert.ToDouble(drReader["ShaakhaaLongitude"]));
                            shaakhaaObject.KaaryavaahName = drReader["KaaryavaahName"].ToString();
                            shaakhaaObject.KaaryavaahMobileNumber = drReader["KaaryavaahMobileNumber"].ToString();
                            shaakhaaObject.SahaKaaryavaahName = drReader["SahaKaaryavaahName"].ToString();
                            shaakhaaObject.SahaKaaryavaahMobileNumber = drReader["SahaKaaryavaahMobileNumber"].ToString();

                            //shaakhaaObject.Sankalp1Aadhaar = drReader["Sankalp1Aadhaar"].ToString();
                            //shaakhaaObject.Sankalp1AadhaarSwayamsevakID = (drReader["Sankalp1AadhaarSwayamsevakID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarSwayamsevakID"]));
                            //shaakhaaObject.Sankalp1AadhaarSwayamsevakName = drReader["Sankalp1AadhaarSwayamsevakName"].ToString();
                            //shaakhaaObject.Sankalp1AadhaarShaakhaaID = (drReader["Sankalp1AadhaarShaakhaaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarShaakhaaID"]));
                            //shaakhaaObject.Sankalp1AadhaarShaakhaaName = drReader["Sankalp1AadhaarShaakhaaName"].ToString();
                            //shaakhaaObject.Sankalp2Aadhaar = drReader["Sankalp2Aadhaar"].ToString();
                            //shaakhaaObject.Sankalp2AadhaarSwayamsevakID = (drReader["Sankalp2AadhaarSwayamsevakID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarSwayamsevakID"]));
                            //shaakhaaObject.Sankalp2AadhaarSwayamsevakName = drReader["Sankalp2AadhaarSwayamsevakName"].ToString();
                            //shaakhaaObject.Sankalp2AadhaarShaakhaaID = (drReader["Sankalp2AadhaarShaakhaaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarShaakhaaID"]));
                            //shaakhaaObject.Sankalp2AadhaarShaakhaaName = drReader["Sankalp2AadhaarShaakhaaName"].ToString();
                            //shaakhaaObject.Sankalp3Aadhaar = drReader["Sankalp3Aadhaar"].ToString();
                            //shaakhaaObject.Sankalp3AadhaarSwayamsevakID = (drReader["Sankalp3AadhaarSwayamsevakID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarSwayamsevakID"]));
                            //shaakhaaObject.Sankalp3AadhaarSwayamsevakName = drReader["Sankalp3AadhaarSwayamsevakName"].ToString();
                            //shaakhaaObject.Sankalp3AadhaarShaakhaaID = (drReader["Sankalp3AadhaarShaakhaaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarShaakhaaID"]));
                            //shaakhaaObject.Sankalp3AadhaarShaakhaaName = drReader["Sankalp3AadhaarShaakhaaName"].ToString();


                            shaakhaaObject.ParentVastiID = (drReader["ParentVastiID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentVastiID"]));
                            shaakhaaObject.ParentGraamID = (drReader["ParentGraamID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentGraamID"]));
                            shaakhaaObject.ParentMandalID = (drReader["ParentMandalID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentMandalID"]));
                            shaakhaaObject.ParentShaharID = (drReader["ParentShaharID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentShaharID"]));
                            shaakhaaObject.ParentNagarID = (drReader["ParentNagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentNagarID"]));
                            shaakhaaObject.ParentBhaagID = (drReader["ParentBhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentBhaagID"]));
                            skList.Add(shaakhaaObject);
                        }

                        return skList;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static ShaakhaaMasterBALwcf GetShaakhaaDetailsForApp(Int32 shaakhaaID)
        {
            ShaakhaaMasterBALwcf shaakhaaObject = new ShaakhaaMasterBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetShaakhaaDetailsForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iShaakhaaID", shaakhaaID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            shaakhaaObject.ShaakhaaID = Convert.ToInt32(drReader["ShaakhaaID"]);
                            shaakhaaObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            shaakhaaObject.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            shaakhaaObject.GeoUnitName = drReader["GeoUnitName"].ToString();
                            shaakhaaObject.FrequencyID = (drReader["FrequencyID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["FrequencyID"]));
                            shaakhaaObject.FrequencyCode = drReader["FrequencyCode"].ToString();
                            shaakhaaObject.DaysOfWeek = drReader["DaysOfWeek"].ToString();
                            shaakhaaObject.DayOfMonth = drReader["DayOfMonth"].ToString();
                            shaakhaaObject.VayogatID = (drReader["VayogatID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VayogatID"]));
                            shaakhaaObject.VayogatCode = drReader["VayogatCode"].ToString();
                            shaakhaaObject.Location = drReader["Location"].ToString();
                            shaakhaaObject.StartTimeStr = drReader["StartTimeStr"].ToString();
                            shaakhaaObject.EndTimeStr = drReader["EndTimeStr"].ToString();
                            shaakhaaObject.Remark = drReader["Remark"].ToString();
                            shaakhaaObject.IsSankalpit = (drReader["IsSankalpit"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsSankalpit"]));
                            shaakhaaObject.SankalpAadhaar = drReader["SankalpAadhaar"].ToString();
                            shaakhaaObject.SankalpAadhaarSwayamsevakID = (drReader["SankalpAadhaarSwayamsevakID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarSwayamsevakID"]));
                            shaakhaaObject.SankalpAadhaarSwayamsevakName = drReader["SankalpAadhaarSwayamsevakName"].ToString();
                            shaakhaaObject.SankalpAadhaarShaakhaaID = (drReader["SankalpAadhaarShaakhaaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarShaakhaaID"]));
                            shaakhaaObject.SankalpAadhaarShaakhaaName = drReader["SankalpAadhaarShaakhaaName"].ToString();
                            shaakhaaObject.SankalpCompletionMonth = (drReader["SankalpCompletionMonth"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpCompletionMonth"]));
                            shaakhaaObject.SankalpCompletionYear = (drReader["SankalpCompletionYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpCompletionYear"]));
                            shaakhaaObject.HasToli = (drReader["HasToli"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasToli"]));
                            shaakhaaObject.HasPaalak = (drReader["HasPaalak"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasPaalak"]));
                            shaakhaaObject.OtherOptionalVishay = drReader["OtherOptionalVishay"].ToString();
                            shaakhaaObject.OptionalShaaririkVishayID = (drReader["OptionalShaaririkVishayID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["OptionalShaaririkVishayID"]));
                            shaakhaaObject.OptionalShaaririkVishayCode = drReader["OptionalShaaririkVishayCode"].ToString();
                            shaakhaaObject.ShaakhaaLatitude = (drReader["ShaakhaaLatitude"] == DBNull.Value ? null : (Double?)Convert.ToDouble(drReader["ShaakhaaLatitude"]));
                            shaakhaaObject.ShaakhaaLongitude = (drReader["ShaakhaaLongitude"] == DBNull.Value ? null : (Double?)Convert.ToDouble(drReader["ShaakhaaLongitude"]));
                            shaakhaaObject.ParentVastiID = (drReader["ParentVastiID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentVastiID"]));
                            shaakhaaObject.ParentGraamID = (drReader["ParentGraamID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentGraamID"]));
                            shaakhaaObject.ParentMandalID = (drReader["ParentMandalID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentMandalID"]));
                            shaakhaaObject.ParentShaharID = (drReader["ParentShaharID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentShaharID"]));
                            shaakhaaObject.ParentNagarID = (drReader["ParentNagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentNagarID"]));
                            shaakhaaObject.ParentBhaagID = (drReader["ParentBhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentBhaagID"]));


                            //shaakhaaObject.Sankalp1Aadhaar = drReader["Sankalp1Aadhaar"].ToString();
                            //shaakhaaObject.Sankalp1AadhaarSwayamsevakID = (drReader["Sankalp1AadhaarSwayamsevakID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarSwayamsevakID"]));
                            //shaakhaaObject.Sankalp1AadhaarSwayamsevakName = drReader["Sankalp1AadhaarSwayamsevakName"].ToString();
                            //shaakhaaObject.Sankalp1AadhaarShaakhaaID = (drReader["Sankalp1AadhaarShaakhaaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarShaakhaaID"]));
                            //shaakhaaObject.Sankalp1AadhaarShaakhaaName = drReader["Sankalp1AadhaarShaakhaaName"].ToString();
                            //shaakhaaObject.Sankalp1CompletionMonth = (drReader["Sankalp1CompletionMonth"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["Sankalp1CompletionMonth"]));
                            //shaakhaaObject.Sankalp1CompletionYear = (drReader["Sankalp1CompletionYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["Sankalp1CompletionYear"]));


                            //shaakhaaObject.Sankalp2Aadhaar = drReader["Sankalp2Aadhaar"].ToString();
                            //shaakhaaObject.Sankalp2AadhaarSwayamsevakID = (drReader["Sankalp2AadhaarSwayamsevakID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarSwayamsevakID"]));
                            //shaakhaaObject.Sankalp2AadhaarSwayamsevakName = drReader["Sankalp2AadhaarSwayamsevakName"].ToString();
                            //shaakhaaObject.Sankalp2AadhaarShaakhaaID = (drReader["Sankalp2AadhaarShaakhaaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarShaakhaaID"]));
                            //shaakhaaObject.Sankalp2AadhaarShaakhaaName = drReader["Sankalp2AadhaarShaakhaaName"].ToString();
                            //shaakhaaObject.Sankalp2CompletionMonth = (drReader["Sankalp2CompletionMonth"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["Sankalp2CompletionMonth"]));
                            //shaakhaaObject.Sankalp2CompletionYear = (drReader["Sankalp2CompletionYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["Sankalp2CompletionYear"]));


                            //shaakhaaObject.Sankalp3Aadhaar = drReader["Sankalp3Aadhaar"].ToString();
                            //shaakhaaObject.Sankalp3AadhaarSwayamsevakID = (drReader["Sankalp3AadhaarSwayamsevakID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarSwayamsevakID"]));
                            //shaakhaaObject.Sankalp3AadhaarSwayamsevakName = drReader["Sankalp3AadhaarSwayamsevakName"].ToString();
                            //shaakhaaObject.Sankalp3AadhaarShaakhaaID = (drReader["Sankalp3AadhaarShaakhaaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpAadhaarShaakhaaID"]));
                            //shaakhaaObject.Sankalp3AadhaarShaakhaaName = drReader["Sankalp3AadhaarShaakhaaName"].ToString();
                            //shaakhaaObject.Sankalp3CompletionMonth = (drReader["Sankalp3CompletionMonth"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["Sankalp3CompletionMonth"]));
                            //shaakhaaObject.Sankalp3CompletionYear = (drReader["Sankalp3CompletionYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["Sankalp3CompletionYear"]));

                        }

                        return shaakhaaObject;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static List<ShaakhaaToliSadasya> GetShaakhaaToliSadasyaForApp(Int32 shaakhaaID)
        {
            List<ShaakhaaToliSadasya> lstSadasya = new List<ShaakhaaToliSadasya>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetShaakhaaToliSadasyaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iShaakhaaID", shaakhaaID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            ShaakhaaToliSadasya swObj = new ShaakhaaToliSadasya();
                            swObj.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swObj.FullName = drReader["FullName"].ToString();
                            swObj.MobileNumber = drReader["MobileNumber"].ToString();
                            swObj.DaayitvaName = drReader["DaayitvaName"].ToString();
                            swObj.StartYear = (drReader["StartYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["StartYear"]));

                            lstSadasya.Add(swObj);
                        }
                        return lstSadasya;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static List<SwayamsevakBasicInfoBALwcf> GetShaakhaaPatForApp(Int32 shaakhaaID)
        {
            List<SwayamsevakBasicInfoBALwcf> shaakhaaPat = new List<SwayamsevakBasicInfoBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetShaakhaaPatForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iShaakhaaID", shaakhaaID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            SwayamsevakBasicInfoBALwcf swObj = new SwayamsevakBasicInfoBALwcf();
                            swObj.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swObj.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swObj.FullName = drReader["FullName"].ToString();
                            swObj.MobileNumber = drReader["MobileNumber"].ToString();
                            swObj.Email = drReader["Email"].ToString();
                            swObj.LinkedGeoUnitName = drReader["LinkedGeoUnitName"].ToString();
                            swObj.LinkedShaakhaaName = drReader["LinkedShaakhaaName"].ToString();
                            swObj.PreferredLanguageCode = drReader["PreferredLanguageCode"].ToString();
                            swObj.CanUseApp = (drReader["CanUseApp"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["CanUseApp"]));
                            swObj.DaayitvaName = drReader["DaayitvaName"].ToString();

                            swObj.CanUseNiyojakApp = drReader["CanUseNiyojakApp"] != DBNull.Value ? drReader["CanUseNiyojakApp"].ToString() : "";
                            swObj.DaayitvaGeoUnitName = drReader["DaayitvaGeoUnitName"] != DBNull.Value ? drReader["DaayitvaGeoUnitName"].ToString() : "";
                            swObj.LevelName = drReader["LevelName"] != DBNull.Value ? drReader["LevelName"].ToString() : "";
                            swObj.DaayitvaStartYear = drReader["DaayitvaStartYear"] != DBNull.Value ? drReader["DaayitvaStartYear"].ToString() : "";
                            swObj.AayaamName = drReader["AayaamName"] != DBNull.Value ? drReader["AayaamName"].ToString() : "";
                            swObj.GatividhiName = drReader["GatividhiName"] != DBNull.Value ? drReader["GatividhiName"].ToString() : "";
                            swObj.CurrentAddressLine1 = drReader["CurrentAddressLine1"] != DBNull.Value ? drReader["CurrentAddressLine1"].ToString() : "";
                            swObj.CurrentAddressLine2 = drReader["CurrentAddressLine2"] != DBNull.Value ? drReader["CurrentAddressLine2"].ToString() : "";
                            swObj.CurrentGraamName = drReader["CurrentGraamName"] != DBNull.Value ? drReader["CurrentGraamName"].ToString() : "";
                            swObj.CurrentPostOffice = drReader["CurrentPostOffice"] != DBNull.Value ? drReader["CurrentPostOffice"].ToString() : "";
                            swObj.CurrentCity = drReader["CurrentCity"] != DBNull.Value ? drReader["CurrentCity"].ToString() : "";
                            swObj.CurrentPinCode = drReader["CurrentPinCode"] != DBNull.Value ? drReader["CurrentPinCode"].ToString() : "";
                            swObj.CurrentDistrict = drReader["CurrentDistrict"] != DBNull.Value ? drReader["CurrentDistrict"].ToString() : "";
                            swObj.CurrentState = drReader["CurrentState"] != DBNull.Value ? drReader["CurrentState"].ToString() : "";
                            swObj.PermanentAddressLine1 = drReader["PermanentAddressLine1"] != DBNull.Value ? drReader["PermanentAddressLine1"].ToString() : "";
                            swObj.PermanentAddressLine2 = drReader["PermanentAddressLine2"] != DBNull.Value ? drReader["PermanentAddressLine2"].ToString() : "";
                            swObj.PermanentGraamName = drReader["PermanentGraamName"] != DBNull.Value ? drReader["PermanentGraamName"].ToString() : "";
                            swObj.PermanentPostOffice = drReader["PermanentPostOffice"] != DBNull.Value ? drReader["PermanentPostOffice"].ToString() : "";
                            swObj.PermanentCity = drReader["PermanentCity"] != DBNull.Value ? drReader["PermanentCity"].ToString() : "";
                            swObj.permanttDistrict = drReader["permanttDistrict"] != DBNull.Value ? drReader["permanttDistrict"].ToString() : "";
                            swObj.PermanentState = drReader["PermanentState"] != DBNull.Value ? drReader["PermanentState"].ToString() : "";
                            swObj.PermanentPinCode = drReader["PermanentPinCode"] != DBNull.Value ? drReader["PermanentPinCode"].ToString() : "";
                            swObj.SecondaryMobileNumber = drReader["SecondaryMobileNumber"] != DBNull.Value ? drReader["SecondaryMobileNumber"].ToString() : "";
                            swObj.OfficephoneNumber = drReader["OfficephoneNumber"] != DBNull.Value ? drReader["OfficephoneNumber"].ToString() : "";
                            swObj.HomePhoneNumber = drReader["HomePhoneNumber"] != DBNull.Value ? drReader["HomePhoneNumber"].ToString() : "";
                            swObj.WhatsAppNumber = drReader["WhatsAppNumber"] != DBNull.Value ? drReader["WhatsAppNumber"].ToString() : "";
                            swObj.SecondaryEmail = drReader["SecondaryEmail"] != DBNull.Value ? drReader["SecondaryEmail"].ToString() : "";
                            swObj.TwitterHandle = drReader["TwitterHandle"] != DBNull.Value ? drReader["TwitterHandle"].ToString() : "";
                            swObj.InstagramHandle = drReader["InstagramHandle"] != DBNull.Value ? drReader["InstagramHandle"].ToString() : "";
                            swObj.KooHandle = drReader["KooHandle"] != DBNull.Value ? drReader["KooHandle"].ToString() : "";
                            swObj.IsPratidnyit = drReader["IsPratidnyit"] != DBNull.Value ? drReader["IsPratidnyit"].ToString() : "";
                            swObj.PratidnyaYear = drReader["PratidnyaYear"] != DBNull.Value ? drReader["PratidnyaYear"].ToString() : "";
                            swObj.GanaveshComplete = drReader["GanaveshComplete"] != DBNull.Value ? drReader["GanaveshComplete"].ToString() : "";
                            swObj.HasCap = drReader["HasCap"] != DBNull.Value ? drReader["HasCap"].ToString() : "";
                            swObj.HasShirt = drReader["HasShirt"] != DBNull.Value ? drReader["HasShirt"].ToString() : "";
                            swObj.HasPant = drReader["HasPant"] != DBNull.Value ? drReader["HasPant"].ToString() : "";
                            swObj.HasBelt = drReader["HasBelt"] != DBNull.Value ? drReader["HasBelt"].ToString() : "";
                            swObj.HasShoes = drReader["HasShoes"] != DBNull.Value ? drReader["HasShoes"].ToString() : "";
                            swObj.HasSocks = drReader["HasSocks"] != DBNull.Value ? drReader["HasSocks"].ToString() : "";
                            swObj.HasDanda = drReader["HasDanda"] != DBNull.Value ? drReader["HasDanda"].ToString() : "";
                            swObj.Has2WVehicle = drReader["Has2WVehicle"] != DBNull.Value ? drReader["Has2WVehicle"].ToString() : "";
                            swObj.Has3WVehicle = drReader["Has3WVehicle"] != DBNull.Value ? drReader["Has3WVehicle"].ToString() : "";
                            swObj.Has4WVehicle = drReader["Has4WVehicle"] != DBNull.Value ? drReader["Has4WVehicle"].ToString() : "";
                            swObj.HasVehicleDriver = drReader["HasVehicleDriver"] != DBNull.Value ? drReader["HasVehicleDriver"].ToString() : "";
                            swObj.BloodGroup = drReader["BloodGroup"] != DBNull.Value ? drReader["BloodGroup"].ToString() : "";
                            swObj.MotherTongue = drReader["MotherTongue"] != DBNull.Value ? drReader["MotherTongue"].ToString() : "";
                            swObj.BirthDate = drReader["BirthDate"] != DBNull.Value ? drReader["BirthDate"].ToString() : "";
                            swObj.SanghaPraveshYear = drReader["SanghaPraveshYear"] != DBNull.Value ? drReader["SanghaPraveshYear"].ToString() : "";
                            swObj.FacebookUsage = drReader["FacebookUsage"] != DBNull.Value ? drReader["FacebookUsage"].ToString() : "";
                            swObj.KooUsage = drReader["KooUsage"] != DBNull.Value ? drReader["KooUsage"].ToString() : "";
                            swObj.InstagramUsage = drReader["InstagramUsage"] != DBNull.Value ? drReader["InstagramUsage"].ToString() : "";
                            swObj.Education = drReader["Education"] != DBNull.Value ? drReader["Education"].ToString() : "";
                            swObj.ShaakhaaSanchaalanExperience = drReader["ShaakhaaSanchaalanExperience"] != DBNull.Value ? drReader["ShaakhaaSanchaalanExperience"].ToString() : "";
                            swObj.SanghaPreritSansthaaName = drReader["SanghaPreritSansthaaName"] != DBNull.Value ? drReader["SanghaPreritSansthaaName"].ToString() : "";
                            swObj.SanghaPreritSansthaaDesignation = drReader["SanghaPreritSansthaaDesignation"] != DBNull.Value ? drReader["SanghaPreritSansthaaDesignation"].ToString() : "";
                            swObj.Remark = drReader["Remark"] != DBNull.Value ? drReader["Remark"].ToString() : "";
                            swObj.OtherSocialOrganizationName = drReader["OtherSocialOrganizationName"] != DBNull.Value ? drReader["OtherSocialOrganizationName"].ToString() : "";
                            swObj.OtherSocialOrganizationRemark = drReader["OtherSocialOrganizationRemark"] != DBNull.Value ? drReader["OtherSocialOrganizationRemark"].ToString() : "";
                            swObj.PraathamikYear = drReader["PraathamikYear"] != DBNull.Value ? drReader["PraathamikYear"].ToString() : "";
                            swObj.PrathamVarshaYear = drReader["PrathamVarshaYear"] != DBNull.Value ? drReader["PrathamVarshaYear"].ToString() : "";
                            swObj.DwitiyaVarshaYear = drReader["DwitiyaVarshaYear"] != DBNull.Value ? drReader["DwitiyaVarshaYear"].ToString() : "";
                            swObj.TrutiyaVarshaYear = drReader["TrutiyaVarshaYear"] != DBNull.Value ? drReader["TrutiyaVarshaYear"].ToString() : "";
                            swObj.YearsAsPraathamikShikshak = drReader["YearsAsPraathamikShikshak"] != DBNull.Value ? drReader["YearsAsPraathamikShikshak"].ToString() : "";
                            swObj.vanshi = drReader["vanshi"] != DBNull.Value ? drReader["vanshi"].ToString() : "";
                            swObj.vanshiRachanaaCount = drReader["vanshiRachanaaCount"] != DBNull.Value ? drReader["vanshiRachanaaCount"].ToString() : "";
                            swObj.vanshiLipi = drReader["vanshiLipi"] != DBNull.Value ? drReader["vanshiLipi"].ToString() : "";
                            swObj.venu = drReader["venu"] != DBNull.Value ? drReader["venu"].ToString() : "";
                            swObj.venuRachanaaCount = drReader["venuRachanaaCount"] != DBNull.Value ? drReader["venuRachanaaCount"].ToString() : "";
                            swObj.venuLipi = drReader["venuLipi"] != DBNull.Value ? drReader["venuLipi"].ToString() : "";
                            swObj.aanak = drReader["aanak"] != DBNull.Value ? drReader["aanak"].ToString() : "";
                            swObj.aanakRachanaaCount = drReader["aanakRachanaaCount"] != DBNull.Value ? drReader["aanakRachanaaCount"].ToString() : "";
                            swObj.aanakLipi = drReader["aanakLipi"] != DBNull.Value ? drReader["aanakLipi"].ToString() : "";
                            swObj.venu = drReader["shanka"] != DBNull.Value ? drReader["shanka"].ToString() : "";
                            swObj.shankaRachanaaCount = drReader["shankaRachanaaCount"] != DBNull.Value ? drReader["shankaRachanaaCount"].ToString() : "";
                            swObj.shankaLipi = drReader["shankaLipi"] != DBNull.Value ? drReader["shankaLipi"].ToString() : "";
                            swObj.nagganga = drReader["nagganga"] != DBNull.Value ? drReader["nagganga"].ToString() : "";
                            swObj.naggangaRachanaaCount = drReader["naggangaRachanaaCount"] != DBNull.Value ? drReader["naggangaRachanaaCount"].ToString() : "";
                            swObj.naggangaLipi = drReader["naggangaLipi"] != DBNull.Value ? drReader["naggangaLipi"].ToString() : "";
                            swObj.turya = drReader["turya"] != DBNull.Value ? drReader["turya"].ToString() : "";
                            swObj.turyaVaadyaRachanaaCount = drReader["turyaVaadyaRachanaaCount"] != DBNull.Value ? drReader["turyaVaadyaRachanaaCount"].ToString() : "";
                            swObj.turyaLipi = drReader["turyaLipi"] != DBNull.Value ? drReader["turyaLipi"].ToString() : "";
                            swObj.swarada = drReader["swarada"] != DBNull.Value ? drReader["swarada"].ToString() : "";
                            swObj.shankaRachanaaCount = drReader["swaradaRachanaaCount"] != DBNull.Value ? drReader["swaradaRachanaaCount"].ToString() : "";
                            swObj.shankaLipi = drReader["swaradaLipi"] != DBNull.Value ? drReader["swaradaLipi"].ToString() : "";
                            swObj.gomukha = drReader["gomukha"] != DBNull.Value ? drReader["gomukha"].ToString() : "";
                            swObj.gomukhaRachanaaCount = drReader["gomukhaRachanaaCount"] != DBNull.Value ? drReader["gomukhaRachanaaCount"].ToString() : "";
                            swObj.gomukhaLipi = drReader["gomukhaLipi"] != DBNull.Value ? drReader["gomukhaLipi"].ToString() : "";
                            swObj.EducationUniversityName = drReader["EducationUniversityName"] != DBNull.Value ? drReader["EducationUniversityName"].ToString() : "";
                            swObj.EducationInstitutionName = drReader["EducationInstitutionName"] != DBNull.Value ? drReader["EducationInstitutionName"].ToString() : "";
                            swObj.EducationStandardName = drReader["EducationStandardName"] != DBNull.Value ? drReader["EducationStandardName"].ToString() : "";
                            swObj.EducationProgramName = drReader["EducationProgramName"] != DBNull.Value ? drReader["EducationProgramName"].ToString() : "";
                            swObj.EducationCourseName = drReader["EducationCourseName"] != DBNull.Value ? drReader["EducationCourseName"].ToString() : "";
                            swObj.EducationExpectedCompletionYear = drReader["EducationExpectedCompletionYear"] != DBNull.Value ? drReader["EducationExpectedCompletionYear"].ToString() : "";
                            swObj.GovernmentDepartment = drReader["GovernmentDepartment"] != DBNull.Value ? drReader["GovernmentDepartment"].ToString() : "";
                            swObj.OrganizationName = drReader["OrganizationName"] != DBNull.Value ? drReader["OrganizationName"].ToString() : "";
                            swObj.IndustryVertical = drReader["IndustryVertical"] != DBNull.Value ? drReader["IndustryVertical"].ToString() : "";
                            swObj.Designation = drReader["Designation"] != DBNull.Value ? drReader["Designation"].ToString() : "";
                            swObj.OfficeLocation = drReader["OfficeLocation"] != DBNull.Value ? drReader["OfficeLocation"].ToString() : "";
                            swObj.WeeklyOffDayIDs = drReader["WeeklyOffDayIDs"] != DBNull.Value ? drReader["WeeklyOffDayIDs"].ToString() : "";
                            swObj.OfficeTimingFrom = drReader["OfficeTimingFrom"] != DBNull.Value ? drReader["OfficeTimingFrom"].ToString() : "";
                            swObj.OfficeTimingTo = drReader["OfficeTimingTo"] != DBNull.Value ? drReader["OfficeTimingTo"].ToString() : "";
                            swObj.OrganizationAtRetirement = drReader["OrganizationAtRetirement"] != DBNull.Value ? drReader["OrganizationAtRetirement"].ToString() : "";
                            swObj.DepartmentAtRetirement = drReader["DepartmentAtRetirement"] != DBNull.Value ? drReader["DepartmentAtRetirement"].ToString() : "";






                            swObj.LinkedGeoUnitID = (drReader["LinkedGeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LinkedGeoUnitID"]));


                            swObj.PreferredLanguageID = (drReader["PreferredLanguageID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PreferredLanguageID"]));



                            swObj.DaayitvaName = drReader["DaayitvaName"].ToString();
                            swObj.occupation = drReader["occupation"].ToString();
                            swObj.sanghashikshan = drReader["sanghashikshan"].ToString();

                            shaakhaaPat.Add(swObj);
                        }

                        return shaakhaaPat;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static Int32 SaveShaakhaaAppData(Int32 praantID, Int32 parentBhaagID, Int32? parentShaharID,
            Int32 parentNagarID, Int32? parentMandalID, Int32? parentGraamID, Int32? parentVastiID, Int32 shaakhaaID,
            String shaakhaaName, String shaakhaaNameDevNaagari, Int32 frequencyID, String daysOfWeek, String dayOfMonth,
            Int32 vayogatID, String location, String startTimeStr, String endTimeStr, String remark, Boolean? isSankalpit,
            String sankalpAadhaar, Int32? sankalpAadhaarSwayamsevakID, Int32? sankalpAadhaarShaakhaaID,
            Int32? sankalpCompletionMonth, Int32? sankalpCompletionYear, Boolean? hasToli, Boolean? hasPaalak,
            String otherOptionalVishay, Int32? optionalShaaririkVishayID, Int32 modifiedBy)
            //,String sankalp1Aadhaar, Int32? sankalp1AadhaarSwayamsevakID, Int32? sankalp1AadhaarShaakhaaID,
            //Int32? sankalp1CompletionMonth, Int32? sankalp1CompletionYear,
            //String sankalp2Aadhaar, Int32? sankalp2AadhaarSwayamsevakID, Int32? sankalp2AadhaarShaakhaaID,
            //Int32? sankalp2CompletionMonth, Int32? sankalp2CompletionYear,
            //String sankalp3Aadhaar, Int32? sankalp3AadhaarSwayamsevakID, Int32? sankalp3AadhaarShaakhaaID,
            //Int32? sankalp3CompletionMonth, Int32? sankalp3CompletionYear)
        {
            Int32 oShaakhaaID = shaakhaaID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spSaveShaakhaaAppData";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iParentBhaagID", parentBhaagID);
                    cmd.Parameters.AddWithValue("@iParentShaharID", parentShaharID);
                    cmd.Parameters.AddWithValue("@iParentNagarID", parentNagarID);
                    cmd.Parameters.AddWithValue("@iParentMandalID", parentMandalID);
                    cmd.Parameters.AddWithValue("@iParentGraamID", parentGraamID);
                    cmd.Parameters.AddWithValue("@iParentVastiID", parentVastiID);
                    cmd.Parameters.AddWithValue("@iShaakhaaID", shaakhaaID);
                    cmd.Parameters.AddWithValue("@iShaakhaaName", shaakhaaName);
                    cmd.Parameters.AddWithValue("@iShaakhaaNameDevNaagari", shaakhaaNameDevNaagari);
                    cmd.Parameters.AddWithValue("@iFrequencyID", frequencyID);
                    cmd.Parameters.AddWithValue("@iDaysOfWeek", daysOfWeek);
                    cmd.Parameters.AddWithValue("@iDayOfMonth", dayOfMonth);
                    cmd.Parameters.AddWithValue("@iVayogatID", vayogatID);
                    cmd.Parameters.AddWithValue("@iLocation", location);
                    cmd.Parameters.AddWithValue("@iStartTimeStr", startTimeStr);
                    cmd.Parameters.AddWithValue("@iEndTimeStr", endTimeStr);
                    cmd.Parameters.AddWithValue("@iRemark", remark);
                    cmd.Parameters.AddWithValue("@iIsSankalpit", isSankalpit);
                    cmd.Parameters.AddWithValue("@iSankalpAadhaar", sankalpAadhaar);
                    cmd.Parameters.AddWithValue("@iSankalpAadhaarSwayamsevakID", sankalpAadhaarSwayamsevakID);
                    cmd.Parameters.AddWithValue("@iSankalpAadhaarShaakhaaID", sankalpAadhaarShaakhaaID);
                    cmd.Parameters.AddWithValue("@iSankalpCompletionMonth", sankalpCompletionMonth);
                    cmd.Parameters.AddWithValue("@iSankalpCompletionYear", sankalpCompletionYear);
                    cmd.Parameters.AddWithValue("@iHasToli", hasToli);
                    cmd.Parameters.AddWithValue("@iHasPaalak", hasPaalak);
                    cmd.Parameters.AddWithValue("@iOtherOptionalVishay", otherOptionalVishay);
                    cmd.Parameters.AddWithValue("@iOptionalShaaririkVishayID", optionalShaaririkVishayID);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    //cmd.Parameters.AddWithValue("@iSankalp1Aadhaar", sankalp1Aadhaar);
                    //cmd.Parameters.AddWithValue("@iSankalp1AadhaarSwayamsevakID", sankalp1AadhaarSwayamsevakID);
                    //cmd.Parameters.AddWithValue("@iSankalp1AadhaarShaakhaaID", sankalp1AadhaarShaakhaaID);
                    //cmd.Parameters.AddWithValue("@iSankalp1CompletionMonth", sankalp1CompletionMonth);
                    //cmd.Parameters.AddWithValue("@iSankalp1CompletionYear", sankalp1CompletionYear);

                    //cmd.Parameters.AddWithValue("@iSankalp2Aadhaar", sankalp2Aadhaar);
                    //cmd.Parameters.AddWithValue("@iSankalp2AadhaarSwayamsevakID", sankalp2AadhaarSwayamsevakID);
                    //cmd.Parameters.AddWithValue("@iSankalp2AadhaarShaakhaaID", sankalp2AadhaarShaakhaaID);
                    //cmd.Parameters.AddWithValue("@iSankalp2CompletionMonth", sankalp2CompletionMonth);
                    //cmd.Parameters.AddWithValue("@iSankalp2CompletionYear", sankalp2CompletionYear);

                    //cmd.Parameters.AddWithValue("@iSankalp3Aadhaar", sankalp3Aadhaar);
                    //cmd.Parameters.AddWithValue("@iSankalp3AadhaarSwayamsevakID", sankalp3AadhaarSwayamsevakID);
                    //cmd.Parameters.AddWithValue("@iSankalp3AadhaarShaakhaaID", sankalp3AadhaarShaakhaaID);
                    //cmd.Parameters.AddWithValue("@iSankalp3CompletionMonth", sankalp3CompletionMonth);
                    //cmd.Parameters.AddWithValue("@iSankalp3CompletionYear", sankalp3CompletionYear);

                    cmd.Parameters.AddWithValue("@oShaakhaaID", 0);
                    cmd.Parameters["@oShaakhaaID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oShaakhaaID = Convert.ToInt32(cmd.Parameters["@oShaakhaaID"].Value.ToString());

                    return oShaakhaaID;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static void SaveShaakhaaCoordinatesForApp(Int32? praantID, Int32? shaakhaaID,
            Double? shaakhaaLatitude, Double? shaakhaaLongitude, Int32? modifiedBy)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spSaveShaakhaaCoordinatesForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iShaakhaaID", shaakhaaID);
                    cmd.Parameters.AddWithValue("@iShaakhaaLatitude", shaakhaaLatitude);
                    cmd.Parameters.AddWithValue("@iShaakhaaLongitude", shaakhaaLongitude);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static List<ShaakhaaVruttaBALwcf> GetShaakhaaVruttaListForApp(Int32? shaakhaaID, Int32? shaakhaaVruttaID)
        {
            List<ShaakhaaVruttaBALwcf> svList = new List<ShaakhaaVruttaBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetShaakhaaVruttaListForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iShaakhaaID", shaakhaaID);
                    cmd.Parameters.AddWithValue("@iShaakhaaVruttaID", shaakhaaVruttaID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            ShaakhaaVruttaBALwcf svObject = new ShaakhaaVruttaBALwcf();
                            svObject.ShaakhaaVruttaID = Convert.ToInt32(drReader["ShaakhaaVruttaID"]);
                            svObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            svObject.ShaakhaaID = Convert.ToInt32(drReader["ShaakhaaID"]);
                            svObject.ShaakhaaName = drReader["ShaakhaaName"].ToString();
                            svObject.VruttaDate = (drReader["VruttaDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["VruttaDate"]));
                            svObject.VruttaDateStr = (drReader["VruttaDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["VruttaDate"]).ToString("yyyy/MM/dd"));
                            svObject.ShishuCount = (drReader["ShishuCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShishuCount"]));
                            svObject.BaalVidyaarthiCount = (drReader["BaalVidyaarthiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BaalVidyaarthiCount"]));
                            svObject.TarunVidyaarthiCount = (drReader["TarunVidyaarthiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVidyaarthiCount"]));
                            svObject.TarunVyavasaayeeCount = (drReader["TarunVyavasaayeeCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVyavasaayeeCount"]));
                            svObject.ProudhaVyavasaayeeCount = (drReader["ProudhaVyavasaayeeCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ProudhaVyavasaayeeCount"]));
                            svObject.AbhyaagatCount = (drReader["AbhyaagatCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AbhyaagatCount"]));
                            svObject.IsDoneDeepBreathing = (drReader["IsDoneDeepBreathing"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsDoneDeepBreathing"]));
                            svObject.IsDoneDandaPrahaar = (drReader["IsDoneDandaPrahaar"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsDoneDandaPrahaar"]));
                            svObject.IsDoneSooryaNamaskaar = (drReader["IsDoneSooryaNamaskaar"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsDoneSooryaNamaskaar"]));
                            svObject.IsDoneSanchalanAbhyaas = (drReader["IsDoneSanchalanAbhyaas"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsDoneSanchalanAbhyaas"]));
                            svObject.IsDoneSaanghikGeet = (drReader["IsDoneSaanghikGeet"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsDoneSaanghikGeet"]));
                            svObject.IsDoneAmrutaVachan = (drReader["IsDoneAmrutaVachan"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsDoneAmrutaVachan"]));
                            svObject.IsDoneSubhaashit = (drReader["IsDoneSubhaashit"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsDoneSubhaashit"]));
                            svObject.IsOptionalShaaririk = (drReader["IsOptionalShaaririk"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsOptionalShaaririk"]));
                            svObject.IsOptionalOther = (drReader["IsOptionalOther"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsOptionalOther"]));
                            svObject.Remark = drReader["Remark"].ToString();

                            svList.Add(svObject);
                        }

                        return svList;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static Int32 SaveShaakhaaVruttaForApp(Int32? shaakhaaVruttaID, Int32? praantID, Int32? shaakhaaID,
            String vruttaDateStr, Int32? shishuCount, Int32? baalVidyaarthiCount, Int32? tarunVidyaarthiCount,
            Int32? tarunVyavasaayeeCount, Int32? proudhaVyavasaayeeCount, Int32? abhyaagatCount,
            Boolean? isDoneDeepBreathing, Boolean? isDoneDandaPrahaar, Boolean? isDoneSooryaNamaskaar,
            Boolean? isDoneSanchalanAbhyaas, Boolean? isDoneSaanghikGeet, Boolean? isDoneAmrutaVachan,
            Boolean? isDoneSubhaashit, Boolean? isOptionalShaaririk, Boolean? isOptionalOther, String remark,
            Int32? modifiedBy)
        {
            Int32 oShaakhaaVruttaID = (Int32)shaakhaaVruttaID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spSaveShaakhaaVruttaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iShaakhaaVruttaID", shaakhaaVruttaID);
                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iShaakhaaID", shaakhaaID);
                    cmd.Parameters.AddWithValue("@iVruttaDateStr", vruttaDateStr);
                    cmd.Parameters.AddWithValue("@iShishuCount", shishuCount);
                    cmd.Parameters.AddWithValue("@iBaalVidyaarthiCount", baalVidyaarthiCount);
                    cmd.Parameters.AddWithValue("@iTarunVidyaarthiCount", tarunVidyaarthiCount);
                    cmd.Parameters.AddWithValue("@iTarunVyavasaayeeCount", tarunVyavasaayeeCount);
                    cmd.Parameters.AddWithValue("@iProudhaVyavasaayeeCount", proudhaVyavasaayeeCount);
                    cmd.Parameters.AddWithValue("@iAbhyaagatCount", abhyaagatCount);
                    cmd.Parameters.AddWithValue("@iIsDoneDeepBreathing", isDoneDeepBreathing);
                    cmd.Parameters.AddWithValue("@iIsDoneDandaPrahaar", isDoneDandaPrahaar);
                    cmd.Parameters.AddWithValue("@iIsDoneSooryaNamaskaar", isDoneSooryaNamaskaar);
                    cmd.Parameters.AddWithValue("@iIsDoneSanchalanAbhyaas", isDoneSanchalanAbhyaas);
                    cmd.Parameters.AddWithValue("@iIsDoneSaanghikGeet", isDoneSaanghikGeet);
                    cmd.Parameters.AddWithValue("@iIsDoneAmrutaVachan", isDoneAmrutaVachan);
                    cmd.Parameters.AddWithValue("@iIsDoneSubhaashit", isDoneSubhaashit);
                    cmd.Parameters.AddWithValue("@iIsOptionalShaaririk", isOptionalShaaririk);
                    cmd.Parameters.AddWithValue("@iIsOptionalOther", isOptionalOther);
                    cmd.Parameters.AddWithValue("@iRemark", remark);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oShaakhaaVruttaID", 0);
                    cmd.Parameters["@oShaakhaaVruttaID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oShaakhaaVruttaID = Convert.ToInt32(cmd.Parameters["@oShaakhaaVruttaID"].Value.ToString());

                    return oShaakhaaVruttaID;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static void DeleteShaakhaaVruttaForApp(Int32? shaakhaaVruttaID, Int32? modifiedBy)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spDeleteShaakhaaVruttaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iShaakhaaVruttaID", shaakhaaVruttaID);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.ExecuteNonQuery();

                    return;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static void DeleteShaakhaaForApp(Int32 shaakhaaID, Int32 modifiedBy)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spDeleteShaakhaaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iShaakhaaID", shaakhaaID);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.ExecuteNonQuery();

                    return;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static List<ShaakhaaSewaVastiLinkBALwcf> GetShaakhaaSewaVastiLinksForApp(Int32 shaakhaaID)
        {
            List<ShaakhaaSewaVastiLinkBALwcf> ssvList = new List<ShaakhaaSewaVastiLinkBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetShaakhaaSewaVastiLinksForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iShaakhaaID", shaakhaaID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            ShaakhaaSewaVastiLinkBALwcf ssvObject = new ShaakhaaSewaVastiLinkBALwcf();
                            ssvObject.ShaakhaaSewaVastiLinkID = (drReader["ShaakhaaSewaVastiLinkID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaSewaVastiLinkID"]));
                            ssvObject.PraantID = (drReader["PraantID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraantID"]));
                            ssvObject.ShaakhaaID = (drReader["ShaakhaaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaID"]));
                            ssvObject.ShaakhaaName = drReader["ShaakhaaName"].ToString();
                            ssvObject.ShaakhaaNameDevNaagari = drReader["ShaakhaaNameDevNaagari"].ToString();
                            ssvObject.SewaVastiID = (drReader["SewaVastiID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaVastiID"]));
                            ssvObject.SewaVastiName = drReader["SewaVastiName"].ToString();
                            ssvObject.IsLinked = (drReader["IsLinked"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsLinked"]));

                            ssvList.Add(ssvObject);
                        }

                        return ssvList;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static Int32 SaveShaakhaaSewaVastiLinkForApp(List<ShaakhaaSewaVastiLinkBALwcf> lstLink, Int32? modifiedBy)
        {
            Int32 oShaakhaaID = -1;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spSaveShaakhaaSewaVastiLinkForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    foreach (ShaakhaaSewaVastiLinkBALwcf linkObj in lstLink)
                    {
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@iPraantID", linkObj.PraantID);
                        cmd.Parameters.AddWithValue("@iShaakhaaID", linkObj.ShaakhaaID);
                        cmd.Parameters.AddWithValue("@iSewaVastiID", linkObj.SewaVastiID);
                        cmd.Parameters.AddWithValue("@iIsLinked", linkObj.IsLinked);
                        cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);
                        cmd.Parameters.AddWithValue("@oShaakhaaID", 0);
                        cmd.Parameters["@oShaakhaaID"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();
                        oShaakhaaID = Convert.ToInt32(cmd.Parameters["@oShaakhaaID"].Value.ToString());
                    }


                    return oShaakhaaID;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }
        #endregion

        #region Soochi Pages in App
        public static List<SoochiMasterBALwcf> GetSoochisForAppGrid(Int32 appUserID, String searchCriteria,
            Boolean? includeOwned, Boolean? includeShared)
        {
            List<SoochiMasterBALwcf> soochiList = new List<SoochiMasterBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSoochisForAppGrid";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iSearchCriteria", searchCriteria);
                    cmd.Parameters.AddWithValue("@iIncludeOwned", includeOwned);
                    cmd.Parameters.AddWithValue("@iIncludeShared", includeShared);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            SoochiMasterBALwcf soochiObject = new SoochiMasterBALwcf();
                            soochiObject.SoochiID = Convert.ToInt32(drReader["SoochiID"]);
                            soochiObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            soochiObject.OwnerSwayamsevakID = (drReader["OwnerSwayamsevakID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["OwnerSwayamsevakID"]));
                            soochiObject.OwnerSwayamsevakFullName = drReader["OwnerSwayamsevakFullName"].ToString();
                            soochiObject.SoochiName = drReader["SoochiName"].ToString();
                            soochiObject.Remark = drReader["Remark"].ToString();
                            soochiObject.StatusID = (drReader["StatusID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["StatusID"]));
                            soochiObject.StatusCode = drReader["StatusCode"].ToString();
                            soochiObject.SoochiMemberCount = (drReader["SoochiMemberCount"] == DBNull.Value ? 0 : (Int32?)Convert.ToInt32(drReader["SoochiMemberCount"]));
                            soochiObject.SoochiSharingCount = (drReader["SoochiSharingCount"] == DBNull.Value ? 0 : (Int32?)Convert.ToInt32(drReader["SoochiSharingCount"]));
                            soochiObject.AppUserIsOwner = (drReader["AppUserIsOwner"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["AppUserIsOwner"]));
                            soochiObject.AppUserCanEdit = (drReader["AppUserCanEdit"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["AppUserCanEdit"]));
                            soochiList.Add(soochiObject);
                        }

                        return soochiList;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static SoochiMasterBALwcf GetSoochiDetailsForApp(Int32 soochiID)
        {

            SoochiMasterBALwcf soochiObject = new SoochiMasterBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSoochiDetailsForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSoochiID", soochiID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            soochiObject.SoochiID = Convert.ToInt32(drReader["SoochiID"]);
                            soochiObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            soochiObject.SoochiName = drReader["SoochiName"].ToString();
                            soochiObject.OwnerSwayamsevakID = (drReader["OwnerSwayamsevakID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["OwnerSwayamsevakID"]));
                            soochiObject.OwnerSwayamsevakFullName = drReader["OwnerSwayamsevakFullName"].ToString();
                            soochiObject.Remark = drReader["Remark"].ToString();
                            soochiObject.StatusID = (drReader["StatusID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["StatusID"]));
                            soochiObject.StatusCode = drReader["StatusCode"].ToString();
                            soochiObject.SoochiSharingCount = (drReader["SoochiSharingCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SoochiSharingCount"]));
                            soochiObject.SoochiMemberCount = (drReader["SoochiMemberCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SoochiMemberCount"]));
                        }
                    }
                }
                return soochiObject;
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static List<SoochiMemberBALwcf> GetSoochiMembersForApp(Int32 soochiID)
        {

            List<SoochiMemberBALwcf> memberList = new List<SoochiMemberBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSoochiMembersForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSoochiID", soochiID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            if (drReader["SoochiID"] == DBNull.Value)
                            {
                                continue;
                            }
                            SoochiMemberBALwcf memberObj = new SoochiMemberBALwcf();
                            memberObj.SoochiMemberID = Convert.ToInt32(drReader["SoochiMemberID"]);
                            memberObj.SoochiID = Convert.ToInt32(drReader["SoochiID"]);
                            memberObj.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            memberObj.SoochiName = drReader["SoochiName"].ToString();
                            memberObj.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            memberObj.SwayamsevakFullName = drReader["SwayamsevakFullName"].ToString();
                            memberObj.MobileNumber = drReader["MobileNumber"].ToString();
                            memberObj.Email = drReader["Email"].ToString();
                            memberObj.DaayitvaGeoUnitName = drReader["DaayitvaGeoUnitName"].ToString();
                            memberObj.DaayitvaLevelName = drReader["DaayitvaLevelName"].ToString();
                            memberObj.DaayitvaName = drReader["DaayitvaName"].ToString();
                            memberObj.BhaagName = drReader["BhaagName"].ToString();
                            memberObj.ShaharName = drReader["ShaharName"].ToString();
                            memberObj.NagarName = drReader["NagarName"].ToString();
                            memberObj.MandalName = drReader["MandalName"].ToString();
                            memberObj.GraamName = (drReader["MandalName"].ToString().Equals("") ? "" : drReader["VastiGraamName"].ToString());
                            memberObj.VastiName = (drReader["MandalName"].ToString().Equals("") ? drReader["VastiGraamName"].ToString() : "");
                            memberObj.ShaakhaaName = drReader["ShaakhaaName"].ToString();
                            memberList.Add(memberObj);
                        }

                    }

                }

                return memberList;
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static List<SoochiSharingBALwcf> GetSoochiSharingsForApp(Int32 soochiID)
        {

            List<SoochiSharingBALwcf> sharingList = new List<SoochiSharingBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSoochiSharingsForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSoochiID", soochiID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            if (drReader["SoochiID"] == DBNull.Value)
                            {
                                continue;
                            }
                            SoochiSharingBALwcf sharingObj = new SoochiSharingBALwcf();
                            sharingObj.SoochiSharingID = Convert.ToInt32(drReader["SoochiSharingID"]);
                            sharingObj.SoochiID = Convert.ToInt32(drReader["SoochiID"]);
                            sharingObj.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            sharingObj.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            sharingObj.SwayamsevakFullName = drReader["SwayamsevakFullName"].ToString();
                            sharingObj.MobileNumber = drReader["MobileNumber"].ToString();
                            sharingObj.Email = drReader["Email"].ToString();
                            sharingObj.CanEdit = (drReader["CanEdit"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["CanEdit"]));
                            sharingObj.DaayitvaGeoUnitName = drReader["DaayitvaGeoUnitName"].ToString();
                            sharingObj.DaayitvaLevelName = drReader["DaayitvaLevelName"].ToString();
                            sharingObj.DaayitvaName = drReader["DaayitvaName"].ToString();
                            sharingObj.BhaagName = drReader["BhaagName"].ToString();
                            sharingObj.ShaharName = drReader["ShaharName"].ToString();
                            sharingObj.NagarName = drReader["NagarName"].ToString();
                            sharingObj.MandalName = drReader["MandalName"].ToString();
                            sharingObj.GraamName = (drReader["MandalName"].ToString().Equals("") ? "" : drReader["VastiGraamName"].ToString());
                            sharingObj.VastiName = (drReader["MandalName"].ToString().Equals("") ? drReader["VastiGraamName"].ToString() : "");
                            sharingObj.ShaakhaaName = drReader["ShaakhaaName"].ToString();
                            sharingList.Add(sharingObj);
                        }

                    }

                }

                return sharingList;
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static Int32 SaveSoochiAppData(Int32 soochiID, Int32 praantID, Int32? ownerSwayamsevakID,
            String soochiName, String remark, Int32 statusID, Int32 modifiedBy)
        {
            Int32 oSoochiID = soochiID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spSaveSoochiAppData";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSoochiID", soochiID);
                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iOwnerSwayamsevakID", ownerSwayamsevakID);
                    cmd.Parameters.AddWithValue("@iSoochiName", soochiName);
                    cmd.Parameters.AddWithValue("@iRemark", remark);
                    cmd.Parameters.AddWithValue("@iStatusID", statusID);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oSoochiID", 0);
                    cmd.Parameters["@oSoochiID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oSoochiID = Convert.ToInt32(cmd.Parameters["@oSoochiID"].Value.ToString());

                    return oSoochiID;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static void DeleteSoochiSharingAppData(Int32 soochiID, Int32 soochiSharingID, Int32 modifiedBy)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spDeleteSoochiSharingAppData";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSoochiID", soochiID);
                    cmd.Parameters.AddWithValue("@iSoochiSharingID", soochiSharingID);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.ExecuteNonQuery();

                    return;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static void DeleteSoochiForApp(Int32 soochiID, Int32 modifiedBy)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spDeleteSoochiForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSoochiID", soochiID);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.ExecuteNonQuery();

                    return;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static void DeleteSoochiMemberAppData(Int32 soochiID, Int32 soochiMemberID, Int32 modifiedBy)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spDeleteSoochiMemberAppData";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSoochiID", soochiID);
                    cmd.Parameters.AddWithValue("@iSoochiMemberID", soochiMemberID);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.ExecuteNonQuery();

                    return;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static List<SwayamsevakForAppGridBALwcf> GetSwayamsevaksByHierarchyForApp(Int32 appUserID,
            String searchPattern, Boolean onlyKaaryakartaa, Boolean onlyLowerOrEqual)
        {
            List<SwayamsevakForAppGridBALwcf> swList = new List<SwayamsevakForAppGridBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevaksByHierarchyForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iSearchPattern", searchPattern);
                    cmd.Parameters.AddWithValue("@iOnlyKaaryakartaa", onlyKaaryakartaa);
                    cmd.Parameters.AddWithValue("@iOnlyLowerOrEqual", onlyLowerOrEqual);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Swayamsevaks
                        while (drReader.Read())
                        {
                            if (swList.Exists(swItem => swItem.SwayamsevakID == Convert.ToInt32(drReader["SwayamsevakID"])))
                                continue;
                            SwayamsevakForAppGridBALwcf swObject = new SwayamsevakForAppGridBALwcf();
                            swObject.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            swObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            swObject.FullName = drReader["FullName"].ToString();
                            swObject.MobileNumber = drReader["MobileNumber"].ToString();
                            swObject.Email = drReader["Email"].ToString();
                            swObject.PreferredLanguageID = (drReader["PreferredLanguageID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PreferredLanguageID"]));
                            swObject.PreferredLanguageCode = drReader["PreferredLanguageCode"].ToString();
                            swObject.SwayamsevakDaayitvaID = (drReader["SwayamsevakDaayitvaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SwayamsevakDaayitvaID"]));
                            swObject.DaayitvaGeoUnitID = (drReader["DaayitvaGeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaGeoUnitID"]));
                            swObject.DaayitvaGeoUnitName = drReader["DaayitvaGeoUnitName"].ToString();
                            swObject.DaayitvaID = (drReader["DaayitvaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaID"]));
                            swObject.DaayitvaName = drReader["DaayitvaName"].ToString();
                            swObject.LevelID = (drReader["LevelID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LevelID"]));
                            swObject.LevelName = drReader["LevelName"].ToString();
                            swObject.DaayitvaStartYear = (drReader["DaayitvaStartYear"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DaayitvaStartYear"]));
                            swObject.GatividhiName = drReader["GatividhiName"].ToString();
                            swObject.AayaamName = drReader["AayaamName"].ToString();
                            swList.Add(swObject);
                        }
                        #endregion

                        return swList;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static Int32 SaveSoochiMemberAppData(Int32 soochiMemberID, Int32? praantID, Int32? soochiID,
                    string swayamsevakID, Int32? sourceSoochiID, Int32? modifiedBy)
        {
            Int32 oSoochiMemberID = soochiMemberID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spSaveSoochiMemberAppData";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSoochiMemberID", soochiMemberID);
                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iSoochiID", soochiID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    cmd.Parameters.AddWithValue("@iSourceSoochiID", sourceSoochiID);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oSoochiMemberID", 0);
                    cmd.Parameters["@oSoochiMemberID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oSoochiMemberID = Convert.ToInt32(cmd.Parameters["@oSoochiMemberID"].Value.ToString());

                    return oSoochiMemberID;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static Int32 SaveSoochiSharingAppData(Int32 soochiSharingID, Int32? praantID, Int32? soochiID,
                    Int32? swayamsevakID, Boolean? canEdit, Int32? sourceSoochiID, Int32? modifiedBy)
        {
            Int32 oSoochiSharingID = soochiSharingID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spSaveSoochiSharingAppData";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSoochiSharingID", soochiSharingID);
                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iSoochiID", soochiID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    cmd.Parameters.AddWithValue("@iCanEdit", canEdit);
                    cmd.Parameters.AddWithValue("@iSourceSoochiID", sourceSoochiID);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oSoochiSharingID", 0);
                    cmd.Parameters["@oSoochiSharingID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oSoochiSharingID = Convert.ToInt32(cmd.Parameters["@oSoochiSharingID"].Value.ToString());

                    return oSoochiSharingID;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }
        #endregion

        #region Events
        public static List<EventMasterBALwcf> GetEventListForApp(Int32? eventID, Int32? appUserID,
            String eventName, String fromDateStr, String toDateStr)
        {
            List<EventMasterBALwcf> lstEvent = new List<EventMasterBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetEventListForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iEventID", eventID);
                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iEventName", eventName);
                    cmd.Parameters.AddWithValue("@iFromDateStr", fromDateStr);
                    cmd.Parameters.AddWithValue("@iToDateStr", toDateStr);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            EventMasterBALwcf objEvent = new EventMasterBALwcf();
                            objEvent.EventID = Convert.ToInt32(drReader["EventID"]);
                            objEvent.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objEvent.EventName = drReader["EventName"].ToString();
                            objEvent.OwnerSwayamsevakID = (drReader["OwnerSwayamsevakID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["OwnerSwayamsevakID"]));
                            objEvent.OwnerSwayamsevakName = drReader["OwnerSwayamsevakName"].ToString();
                            objEvent.OwnerSwayamsevakMobileNumber = drReader["OwnerSwayamsevakMobileNumber"].ToString();
                            objEvent.EventTypeID = (drReader["EventTypeID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EventTypeID"]));
                            objEvent.EventTypeCode = drReader["EventTypeCode"].ToString();
                            objEvent.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            objEvent.GeoUnitName = drReader["GeoUnitName"].ToString();
                            objEvent.EventDate = (drReader["EventDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["EventDate"]));
                            objEvent.EventDateStr = (drReader["EventDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["EventDate"]).ToString("yyyy-MM-dd"));
                            objEvent.FromDate = (drReader["FromDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["FromDate"]));
                            objEvent.FromDateStr = (drReader["FromDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["FromDate"]).ToString("yyyy-MM-dd"));
                            objEvent.ToDate = (drReader["ToDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["ToDate"]));
                            objEvent.ToDateStr = (drReader["ToDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["ToDate"]).ToString("yyyy-MM-dd"));
                            objEvent.FromTimeStr = drReader["FromTimeStr"].ToString();
                            objEvent.ToTimeStr = drReader["ToTimeStr"].ToString();
                            objEvent.Venue = drReader["Venue"].ToString();
                            objEvent.PreparationDetail = drReader["PreparationDetail"].ToString();
                            objEvent.Description = drReader["Description"].ToString();

                            lstEvent.Add(objEvent);
                        }

                        return lstEvent;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static Int32 SaveEventDataForApp(Int32? eventID, Int32? praantID,
            String eventName, Int32? ownerSwayamsevakID, Int32? eventTypeID, Int32? geoUnitID,
            String fromDateStr, String toDateStr,
            String fromTimeStr, String toTimeStr, String venue,
            String preparationDetail, String description, Int32? modifiedBy)
        {
            Int32 oEventID = (Int32)eventID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveEventDataForApp";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iEventID", eventID);
                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iEventName", eventName);
                    cmd.Parameters.AddWithValue("@iOwnerSwayamsevakID", ownerSwayamsevakID);
                    cmd.Parameters.AddWithValue("@iEventTypeID", eventTypeID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@iFromDateStr", fromDateStr);
                    cmd.Parameters.AddWithValue("@iToDateStr", toDateStr);
                    cmd.Parameters.AddWithValue("@iFromTimeStr", fromTimeStr);
                    cmd.Parameters.AddWithValue("@iToTimeStr", toTimeStr);
                    cmd.Parameters.AddWithValue("@iVenue", venue);
                    cmd.Parameters.AddWithValue("@iPreparationDetail", preparationDetail);
                    cmd.Parameters.AddWithValue("@iDescription", description);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oEventID", 0);
                    cmd.Parameters["@oEventID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oEventID = Convert.ToInt32(cmd.Parameters["@oEventID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oEventID;
        }

        public static List<SwayamsevakCalendarBALwcf> GetSwayamsevakCalendarForApp(Int32? swayamsevakCalendarID,
            Int32? swayamsevakID, Int32? calendarMonth, Int32? calendarYear)
        {
            List<SwayamsevakCalendarBALwcf> lstCalendar = new List<SwayamsevakCalendarBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakCalendarForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakCalendarID", swayamsevakCalendarID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    cmd.Parameters.AddWithValue("@iCalendarMonth", calendarMonth);
                    cmd.Parameters.AddWithValue("@iCalendarYear", calendarYear);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            SwayamsevakCalendarBALwcf objCalendar = new SwayamsevakCalendarBALwcf();
                            objCalendar.SwayamsevakCalendarID = Convert.ToInt32(drReader["SwayamsevakCalendarID"]);
                            objCalendar.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objCalendar.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            objCalendar.EventID = Convert.ToInt32(drReader["EventID"]);
                            objCalendar.EventName = drReader["EventName"].ToString();
                            objCalendar.EventDateStr = (drReader["EventDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["EventDate"]).ToString("yyyy-MM-dd"));
                            objCalendar.FromDate = (drReader["FromDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["FromDate"]));
                            objCalendar.FromDateStr = (drReader["FromDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["FromDate"]).ToString("yyyy-MM-dd"));
                            objCalendar.ToDate = (drReader["ToDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["ToDate"]));
                            objCalendar.ToDateStr = (drReader["ToDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["ToDate"]).ToString("yyyy-MM-dd"));
                            objCalendar.FromTimeStr = drReader["FromTimeStr"].ToString();
                            objCalendar.ToTimeStr = drReader["ToTimeStr"].ToString();
                            objCalendar.Description = drReader["Description"].ToString();
                            objCalendar.EventOwnerSwayamsevakID = (drReader["EventOwnerSwayamsevakID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["EventOwnerSwayamsevakID"]));

                            lstCalendar.Add(objCalendar);
                        }

                        return lstCalendar;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static List<EventApekshitSwayamsevakBALwcf> GetEventApekshitListForApp(Int32? eventID,
            Int32? swayamsevakID, String apekshitOrSharing)
        {
            List<EventApekshitSwayamsevakBALwcf> lstApekshit = new List<EventApekshitSwayamsevakBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetEventApekshitListForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iEventID", eventID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    cmd.Parameters.AddWithValue("@iApekshitOrSharing", apekshitOrSharing);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            EventApekshitSwayamsevakBALwcf objApekshit = new EventApekshitSwayamsevakBALwcf();
                            objApekshit.EventApekshitSwayamsevakID = Convert.ToInt32(drReader["EventApekshitSwayamsevakID"]);
                            objApekshit.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objApekshit.EventID = Convert.ToInt32(drReader["EventID"]);
                            objApekshit.EventName = drReader["EventName"].ToString();
                            objApekshit.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            objApekshit.SwayamsevakName = drReader["SwayamsevakName"].ToString();
                            objApekshit.MobileNumber = drReader["MobileNumber"].ToString();
                            objApekshit.Email = drReader["Email"].ToString();
                            objApekshit.IsSharing = (drReader["IsSharing"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsSharing"]));
                            objApekshit.IsApekshit = (drReader["IsApekshit"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsApekshit"]));
                            objApekshit.IsPresent = (drReader["IsPresent"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsPresent"]));

                            lstApekshit.Add(objApekshit);
                        }

                        return lstApekshit;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static Int32 SaveEventApekshitSwayamsevakForApp(Int32? praantID, Int32? eventID, Int32? swayamsevakID, Int32? soochiID,
            String apekshitOrSharing, Int32? modifiedBy)
        {
            Int32 oEventID = (Int32)eventID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveEventApekshitSwayamsevakForApp";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iEventID", eventID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    cmd.Parameters.AddWithValue("@iSoochiID", soochiID);
                    cmd.Parameters.AddWithValue("@iApekshitOrSharing", apekshitOrSharing);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oEventID", 0);
                    cmd.Parameters["@oEventID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oEventID = Convert.ToInt32(cmd.Parameters["@oEventID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oEventID;
        }

        public static void DeleteEventApekshitSwayamsevakForApp(Int32? eventID, Int32? swayamsevakID,
            String apekshitOrSharing, Int32? modifiedBy)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spDeleteEventApekshitSwayamsevakForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iEventID", eventID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    cmd.Parameters.AddWithValue("@iApekshitOrSharing", apekshitOrSharing);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.ExecuteNonQuery();

                    return;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static void ChangeEventOwnerForApp(Int32? eventID, Int32? newOwnerSwayamsevakID,
            Int32? modifiedBy)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spChangeEventOwnerForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iEventID", eventID);
                    cmd.Parameters.AddWithValue("@iNewOwnerSwayamsevakID", newOwnerSwayamsevakID);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.ExecuteNonQuery();

                    return;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static List<EventVruttaBALwcf> GetEventVruttaListForApp(Int32? eventID, Int32? eventVruttaID)
        {
            List<EventVruttaBALwcf> lstVrutta = new List<EventVruttaBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetEventVruttaListForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iEventID", eventID);
                    cmd.Parameters.AddWithValue("@iEventVruttaID", eventVruttaID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            EventVruttaBALwcf objVrutta = new EventVruttaBALwcf();
                            objVrutta.EventVruttaID = Convert.ToInt32(drReader["EventVruttaID"]);
                            objVrutta.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objVrutta.EventID = Convert.ToInt32(drReader["EventID"]);
                            objVrutta.EventName = drReader["EventName"].ToString();
                            objVrutta.EventDateStr = (drReader["EventDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["EventDate"]).ToString("yyyy-MM-dd"));
                            objVrutta.BinduTitle = drReader["BinduTitle"].ToString();
                            objVrutta.VruttaDetail = drReader["VruttaDetail"].ToString();

                            lstVrutta.Add(objVrutta);
                        }

                        return lstVrutta;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static void SaveEventVruttaForApp(List<EventVruttaBALwcf> lstVrutta, Int32? modifiedBy)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Shaaririk Vishay
                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveEventVruttaForApp";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    foreach (EventVruttaBALwcf objVrutta in lstVrutta)
                    {
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@iEventVruttaID", objVrutta.EventVruttaID);
                        cmd.Parameters.AddWithValue("@iPraantID", objVrutta.PraantID);
                        cmd.Parameters.AddWithValue("@iEventID", objVrutta.EventID);
                        cmd.Parameters.AddWithValue("@iBinduTitle", objVrutta.BinduTitle);
                        cmd.Parameters.AddWithValue("@iVruttaDetail", objVrutta.VruttaDetail);
                        cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                        cmd.ExecuteNonQuery();
                    }

                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static void DeleteEventVruttaForApp(Int32? eventVruttaID, Int32? modifiedBy)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spDeleteEventVruttaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iEventVruttaID", eventVruttaID);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.ExecuteNonQuery();

                    return;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }
        #endregion

        #region Swayamsevak Transfer
        public static List<SwayamsevakTransferBALwcf> GetSwayamsevakTransferForAppGrid(Int32? appUserID,
            Int32? sourceBhaagID, Int32? destinationBhaagID, String searchString, String fromDateStr,
            String toDateStr)
        {
            List<SwayamsevakTransferBALwcf> transferList = new List<SwayamsevakTransferBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakTransferForAppGrid";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iSourceBhaagID", sourceBhaagID);
                    cmd.Parameters.AddWithValue("@iDestinationBhaagID", destinationBhaagID);
                    cmd.Parameters.AddWithValue("@iSearchString", searchString);
                    cmd.Parameters.AddWithValue("@iFromDateStr", fromDateStr);
                    cmd.Parameters.AddWithValue("@iToDateStr", toDateStr);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            SwayamsevakTransferBALwcf objTransfer = new SwayamsevakTransferBALwcf();
                            objTransfer.SwayamsevakTransferID = Convert.ToInt32(drReader["SwayamsevakTransferID"]);
                            objTransfer.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            objTransfer.FullName = drReader["FullName"].ToString();
                            objTransfer.MobileNumber = drReader["MobileNumber"].ToString();
                            objTransfer.Email = drReader["Email"].ToString();
                            objTransfer.SourceBhaagID = (drReader["SourceBhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SourceBhaagID"]));
                            objTransfer.SourceBhaagName = drReader["SourceBhaagName"].ToString();
                            objTransfer.SourceLinkedGeoUnitID = (drReader["SourceLinkedGeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SourceLinkedGeoUnitID"]));
                            objTransfer.DestinationBhaagID = (drReader["DestinationBhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DestinationBhaagID"]));
                            objTransfer.DestinationBhaagName = drReader["DestinationBhaagName"].ToString();
                            objTransfer.DestinationLinkedGeoUnitID = (drReader["DestinationLinkedGeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DestinationLinkedGeoUnitID"]));
                            objTransfer.StatusID = (drReader["StatusID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["StatusID"]));
                            objTransfer.StatusCode = drReader["StatusCode"].ToString();
                            objTransfer.TransferInitiatedDate = (drReader["TransferInitiatedDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["TransferInitiatedDate"]));
                            objTransfer.TransferInitiatedDateStr = (drReader["TransferInitiatedDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["TransferInitiatedDate"]).ToString("yyyy-MM-dd"));
                            objTransfer.TransferCompleteDate = (drReader["TransferCompleteDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["TransferCompleteDate"]));
                            objTransfer.TransferCompleteDateStr = (drReader["TransferCompleteDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["TransferCompleteDate"]).ToString("yyyy-MM-dd"));
                            objTransfer.Remark = drReader["Remark"].ToString();

                            transferList.Add(objTransfer);
                        }

                        return transferList;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static SwayamsevakTransferBALwcf GetSwayamsevakTransferDetailsForApp(Int32 appUserID,
            Int32? swayamsevakTransferID, Int32? swayamsevakID)
        {
            SwayamsevakTransferBALwcf transferObj = new SwayamsevakTransferBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetSwayamsevakTransferDetailsForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakTransferID", swayamsevakTransferID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            transferObj.SwayamsevakTransferID = (drReader["SwayamsevakTransferID"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["SwayamsevakTransferID"]));
                            transferObj.SwayamsevakID = Convert.ToInt32(drReader["SwayamsevakID"]);
                            transferObj.FullName = drReader["FullName"].ToString();
                            transferObj.MobileNumber = drReader["MobileNumber"].ToString();
                            transferObj.Email = drReader["Email"].ToString();
                            transferObj.SourceBhaagID = (drReader["SourceBhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SourceBhaagID"]));
                            transferObj.SourceBhaagName = drReader["SourceBhaagName"].ToString();
                            transferObj.SourceLinkedGeoUnitID = (drReader["SourceLinkedGeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SourceLinkedGeoUnitID"]));
                            transferObj.DestinationBhaagID = (drReader["DestinationBhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DestinationBhaagID"]));
                            transferObj.DestinationBhaagName = drReader["DestinationBhaagName"].ToString();
                            transferObj.DestinationLinkedGeoUnitID = (drReader["DestinationLinkedGeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DestinationLinkedGeoUnitID"]));
                            transferObj.StatusID = (drReader["StatusID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["StatusID"]));
                            transferObj.StatusCode = drReader["StatusCode"].ToString();
                            transferObj.TransferInitiatedDate = (drReader["TransferInitiatedDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["TransferInitiatedDate"]));
                            transferObj.TransferInitiatedDateStr = (drReader["TransferInitiatedDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["TransferInitiatedDate"]).ToString("yyyy-MM-dd"));
                            transferObj.TransferCompleteDate = (drReader["TransferCompleteDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["TransferCompleteDate"]));
                            transferObj.TransferCompleteDateStr = (drReader["TransferCompleteDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["TransferCompleteDate"]).ToString("yyyy-MM-dd"));
                            transferObj.Remark = drReader["Remark"].ToString();
                            transferObj.VastiID = (drReader["VastiID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiID"]));
                            transferObj.GraamID = (drReader["GraamID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamID"]));
                            transferObj.ShaharID = (drReader["ShaharID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaharID"]));
                            transferObj.MandalID = (drReader["MandalID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalID"]));
                            transferObj.NagarID = (drReader["NagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["NagarID"]));
                        }

                        return transferObj;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static void DeleteSwayamsevakTransferForApp(Int32 swayamsevakTransferID)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spDeleteSwayamsevakTransferForApp";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakTransferID", swayamsevakTransferID);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static Int32 SaveSwayamsevakTransferForApp(Int32? swayamsevakTransferID, Int32? swayamsevakID,
                    Int32? sourceBhaagID, Int32? sourceLinkedGeoUnitID, Int32? destinationBhaagID, Int32? destinationLinkedGeoUnitID,
                    Int32? statusID, String remark, Int32? modifiedBy)
        {
            Int32 oTransferID = -1;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spSaveSwayamsevakTransferForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakTransferID", swayamsevakTransferID);
                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);
                    cmd.Parameters.AddWithValue("@iSourceBhaagID", sourceBhaagID);
                    cmd.Parameters.AddWithValue("@iSourceLinkedGeoUnitID", sourceLinkedGeoUnitID);
                    cmd.Parameters.AddWithValue("@iDestinationBhaagID", destinationBhaagID);
                    cmd.Parameters.AddWithValue("@iDestinationLinkedGeoUnitID", destinationLinkedGeoUnitID);
                    cmd.Parameters.AddWithValue("@iStatusID", statusID);
                    cmd.Parameters.AddWithValue("@iRemark", remark);
                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oSwayamsevakTransferID", 0);
                    cmd.Parameters["@oSwayamsevakTransferID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oTransferID = Convert.ToInt32(cmd.Parameters["@oSwayamsevakTransferID"].Value.ToString());

                    return oTransferID;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }
        #endregion

        #region NidhiSankalanVrutta
        public static List<NidhiSankalanParticipantVisheshVyakti> GetNidhiSankalanParticipantVisheshVyaktiForApp(Int32? geoUnitID,
            String participantOrVisheshVyakti, String searchString)
        {
            List<NidhiSankalanParticipantVisheshVyakti> pvLst = new List<NidhiSankalanParticipantVisheshVyakti>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetNidhiSankalanParticipantVisheshVyaktiForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@iParticipantOrVisheshVyakti", participantOrVisheshVyakti);
                    cmd.Parameters.AddWithValue("@iSearchString", searchString);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            NidhiSankalanParticipantVisheshVyakti pvObj = new NidhiSankalanParticipantVisheshVyakti();
                            pvObj.GeoUnitName = drReader["GeoUnitName"].ToString();
                            pvObj.PersonName = drReader["PersonName"].ToString();
                            pvObj.MobileNumber = drReader["MobileNumber"].ToString();
                            pvObj.GenderID = (drReader["GenderID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GenderID"]));
                            pvObj.GenderCode = drReader["GenderCode"].ToString();
                            pvObj.CategoryID = (drReader["CategoryID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CategoryID"]));
                            pvObj.CategoryCode = drReader["CategoryCode"].ToString();
                            pvObj.Remark = drReader["Remark"].ToString();
                            pvObj.CreatedByName = drReader["CreatedByName"].ToString();

                            pvLst.Add(pvObj);
                        }

                        return pvLst;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        #endregion

        #region Abhiyaan
        public static List<AbhiyaanVruttaBALwcf> SaveAbhiyaanVruttaAppData(List<AbhiyaanVruttaBALwcf> inputList)
        {
            List<AbhiyaanVruttaBALwcf> oList = new List<AbhiyaanVruttaBALwcf>();
            Int32 oAbhiyaanVruttaID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spSaveAbhiyaanVruttaAppData";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    foreach (AbhiyaanVruttaBALwcf inputItem in inputList)
                    {
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@iAbhiyaanVruttaID", inputItem.AbhiyaanVruttaID);
                        cmd.Parameters.AddWithValue("@iPraantID", inputItem.PraantID);
                        cmd.Parameters.AddWithValue("@iAbhiyaanID", inputItem.AbhiyaanID);
                        cmd.Parameters.AddWithValue("@iVruttaDate", inputItem.VruttaDateStr);
                        cmd.Parameters.AddWithValue("@iGeoUnitID", inputItem.GeoUnitID);
                        cmd.Parameters.AddWithValue("@iMenCount", inputItem.MenCount);
                        cmd.Parameters.AddWithValue("@iWomenCount", inputItem.WomenCount);
                        cmd.Parameters.AddWithValue("@iHouseCount", inputItem.HouseCount);
                        cmd.Parameters.AddWithValue("@iC1", inputItem.C1);
                        cmd.Parameters.AddWithValue("@iC2", inputItem.C2);
                        cmd.Parameters.AddWithValue("@iC3", inputItem.C3);
                        cmd.Parameters.AddWithValue("@iCashOnRcpt", inputItem.CashOnRcpt);
                        cmd.Parameters.AddWithValue("@iCashRcptCount", inputItem.CashRcptCount);
                        cmd.Parameters.AddWithValue("@iChqRcptCount", inputItem.ChqRcptCount);
                        cmd.Parameters.AddWithValue("@iChqCount", inputItem.ChqCount);
                        cmd.Parameters.AddWithValue("@iChqAmount", inputItem.ChqAmount);
                        cmd.Parameters.AddWithValue("@iRemark", inputItem.Remark);
                        cmd.Parameters.AddWithValue("@iModifiedBy", inputItem.ModifiedBy);

                        cmd.Parameters.AddWithValue("@oAbhiyaanVruttaID", 0);
                        cmd.Parameters["@oAbhiyaanVruttaID"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        oAbhiyaanVruttaID = Convert.ToInt32(cmd.Parameters["@oAbhiyaanVruttaID"].Value.ToString());

                        AbhiyaanVruttaBALwcf outputItem = new AbhiyaanVruttaBALwcf();
                        outputItem.AbhiyaanVruttaID = oAbhiyaanVruttaID;
                        outputItem.AbhiyaanID = inputItem.AbhiyaanID;
                        outputItem.GeoUnitID = inputItem.GeoUnitID;
                        outputItem.VruttaDateStr = inputItem.VruttaDateStr;
                        oList.Add(outputItem);
                    }


                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oList;

        }

        public static List<AbhiyaanVruttaBALwcf> GetAbhiyaanVruttaForApp(Int32 appUserID, Int32 abhiyaanID,
            String vruttaDateFrom, String vruttaDateTo, Int32 lastAVid)
        {
            List<AbhiyaanVruttaBALwcf> avList = new List<AbhiyaanVruttaBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetAbhiyaanVruttaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iAbhiyaanID", abhiyaanID);
                    cmd.Parameters.AddWithValue("@iVruttaDateFrom", vruttaDateFrom);
                    cmd.Parameters.AddWithValue("@iVruttaDateTo", vruttaDateTo);
                    cmd.Parameters.AddWithValue("@iLastAVID", lastAVid);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Swayamsevaks
                        while (drReader.Read())
                        {
                            AbhiyaanVruttaBALwcf avObject = new AbhiyaanVruttaBALwcf();
                            avObject.AbhiyaanVruttaID = Convert.ToInt32(drReader["AbhiyaanVruttaID"]);
                            avObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            avObject.AbhiyaanID = (drReader["AbhiyaanID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AbhiyaanID"]));
                            avObject.VruttaDate = (drReader["VruttaDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["VruttaDate"]));
                            avObject.VruttaDateStr = (drReader["VruttaDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["VruttaDate"]).ToString("yyyy-MM-dd"));
                            avObject.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            avObject.GeoUnitName = drReader["GeoUnitName"].ToString();
                            avObject.MenCount = (drReader["MenCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MenCount"]));
                            avObject.WomenCount = (drReader["WomenCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["WomenCount"]));
                            avObject.HouseCount = (drReader["HouseCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["HouseCount"]));
                            avObject.C1 = (drReader["C1"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["C1"]));
                            avObject.C2 = (drReader["C2"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["C2"]));
                            avObject.C3 = (drReader["C3"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["C3"]));
                            avObject.CashOnCoupon = (drReader["CashOnCoupon"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CashOnCoupon"]));
                            avObject.CashOnRcpt = (drReader["CashOnRcpt"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CashOnRcpt"]));
                            avObject.CashRcptCount = (drReader["CashRcptCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CashRcptCount"]));
                            avObject.ChqRcptCount = (drReader["ChqRcptCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ChqRcptCount"]));
                            avObject.ChqCount = (drReader["ChqCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ChqCount"]));
                            avObject.ChqAmount = (drReader["ChqAmount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ChqAmount"]));
                            avObject.Remark = drReader["Remark"].ToString();
                            avList.Add(avObject);
                        }
                        #endregion

                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return avList;
        }

        public static AbhiyaanVruttaByGeoUnit GetAbhiyaanVruttaByGeoUnitForApp(Int32 geoUnitID,
            Int32 abhiyaanID, String vruttaDateFrom, String vruttaDateTo)
        {
            AbhiyaanVruttaByGeoUnit avByGeoUnit = new AbhiyaanVruttaByGeoUnit();
            AbhiyaanVruttaBALwcf summary = new AbhiyaanVruttaBALwcf();
            Int32 menCount = 0, womenCount = 0;
            List<AbhiyaanVruttaBALwcf> detailList = new List<AbhiyaanVruttaBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetAbhiyaanVruttaByGeoUnitForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@iAbhiyaanID", abhiyaanID);
                    cmd.Parameters.AddWithValue("@iVruttaDateFrom", vruttaDateFrom);
                    cmd.Parameters.AddWithValue("@iVruttaDateTo", vruttaDateTo);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Participant Count
                        while (drReader.Read())
                        {
                            menCount = (drReader["MenCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["MenCount"]));
                            womenCount = (drReader["WomenCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["WomenCount"]));
                        }
                        avByGeoUnit.MenCount = menCount;
                        avByGeoUnit.WomenCount = womenCount;
                        #endregion

                        #region Summary
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            if (drReader["PraantID"] != DBNull.Value)
                            {
                                summary.AbhiyaanVruttaID = 0;
                                summary.PraantID = Convert.ToInt32(drReader["PraantID"]);
                                summary.AbhiyaanID = abhiyaanID;
                                summary.VruttaDate = null;
                                summary.VruttaDateStr = "";
                                summary.GeoUnitID = geoUnitID;
                                summary.GeoUnitName = drReader["GeoUnitName"].ToString();
                                //summary.MenCount = (drReader["MenCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MenCount"]));
                                //summary.WomenCount = (drReader["WomenCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["WomenCount"]));
                                summary.HouseCount = (drReader["HouseCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["HouseCount"]));
                                summary.C1 = (drReader["C1"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["C1"]));
                                summary.C2 = (drReader["C2"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["C2"]));
                                summary.C3 = (drReader["C3"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["C3"]));
                                summary.CashOnCoupon = (drReader["CashOnCoupon"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CashOnCoupon"]));
                                summary.CashOnRcpt = (drReader["CashOnRcpt"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CashOnRcpt"]));
                                summary.CashRcptCount = (drReader["CashRcptCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CashRcptCount"]));
                                summary.ChqRcptCount = (drReader["ChqRcptCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ChqRcptCount"]));
                                summary.ChqCount = (drReader["ChqCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ChqCount"]));
                                summary.ChqAmount = (drReader["ChqAmount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ChqAmount"]));
                            }
                        }
                        avByGeoUnit.AbhiyaanVruttaSummary = summary;
                        #endregion

                        #region Details List
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            AbhiyaanVruttaBALwcf avItem = new AbhiyaanVruttaBALwcf();
                            avItem.AbhiyaanVruttaID = 0;
                            avItem.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            avItem.AbhiyaanID = abhiyaanID;
                            avItem.VruttaDate = (drReader["VruttaDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["VruttaDate"]));
                            avItem.VruttaDateStr = (drReader["VruttaDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["VruttaDate"]).ToString("yyyy-MM-dd"));
                            avItem.GeoUnitID = geoUnitID;
                            avItem.GeoUnitName = drReader["GeoUnitName"].ToString();
                            avItem.MenCount = (drReader["MenCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MenCount"]));
                            avItem.WomenCount = (drReader["WomenCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["WomenCount"]));
                            avItem.HouseCount = (drReader["HouseCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["HouseCount"]));
                            avItem.C1 = (drReader["C1"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["C1"]));
                            avItem.C2 = (drReader["C2"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["C2"]));
                            avItem.C3 = (drReader["C3"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["C3"]));
                            avItem.CashOnCoupon = (drReader["CashOnCoupon"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CashOnCoupon"]));
                            avItem.CashOnRcpt = (drReader["CashOnRcpt"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CashOnRcpt"]));
                            avItem.CashRcptCount = (drReader["CashRcptCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CashRcptCount"]));
                            avItem.ChqRcptCount = (drReader["ChqRcptCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ChqRcptCount"]));
                            avItem.ChqCount = (drReader["ChqCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ChqCount"]));
                            avItem.ChqAmount = (drReader["ChqAmount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ChqAmount"]));
                            detailList.Add(avItem);
                        }
                        avByGeoUnit.AbhiyaanVruttaList = detailList;
                        #endregion

                        #region Men/Women Count when AbhiyaanVrutta is not available
                        avByGeoUnit.AttendanceMen = 0;
                        avByGeoUnit.AttendanceWomen = 0;
                        if (!vruttaDateFrom.Equals("") && vruttaDateFrom.Equals(vruttaDateTo))
                        {
                            Int32 attendanceMen = 0, attendanceWomen = 0;
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                if (drReader["PraantID"] != DBNull.Value)
                                {
                                    if (drReader["GenderCode"].ToString().Equals("Male"))
                                        attendanceMen++;
                                    if (drReader["GenderCode"].ToString().Equals("Female"))
                                        attendanceWomen++;
                                }
                            }
                            avByGeoUnit.AttendanceMen = attendanceMen;
                            avByGeoUnit.AttendanceWomen = attendanceWomen;
                        }
                        #endregion
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return avByGeoUnit;

        }

        public static AbhiyaanVruttaSmmaryDetailByGeoUnit GetAbhiyaanVruttaSummaryByGeoUnitForApp(
            Int32 geoUnitID, Int32 abhiyaanID)
        {
            AbhiyaanVruttaSmmaryDetailByGeoUnit summaryAndDetail = new AbhiyaanVruttaSmmaryDetailByGeoUnit();
            List<AbhiyaanVruttaSummaryByGeoUnit> avsList = new List<AbhiyaanVruttaSummaryByGeoUnit>();
            List<AbhiyaanVruttaDetailByGeoUnit> avdList = new List<AbhiyaanVruttaDetailByGeoUnit>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetAbhiyaanVruttaSummaryByGeoUnitForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@iAbhiyaanID", abhiyaanID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Level wise Total Count
                        while (drReader.Read())
                        {
                            if (drReader["PraantID"] != DBNull.Value && !drReader["LevelName"].ToString().Equals("Kshetra"))
                            {
                                AbhiyaanVruttaSummaryByGeoUnit summary = new AbhiyaanVruttaSummaryByGeoUnit();
                                summary.PraantID = Convert.ToInt32(drReader["PraantID"]);
                                if (drReader["LevelName"].ToString().Equals("Nagar"))
                                {
                                    summary.LevelName = "Nagar/Taalukaa";
                                }
                                else if (drReader["LevelName"].ToString().Equals("Bhaag"))
                                {
                                    summary.LevelName = "Bhaag/Jilhaa";
                                }
                                else
                                    summary.LevelName = drReader["LevelName"].ToString();
                                summary.TotalCount = (drReader["TotalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalCount"]));
                                //summary.RecordedCount = (drReader["RecordedCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["RecordedCount"]));
                                summary.DateWiseList = new List<DateWiseData>();
                                avsList.Add(summary);
                            }
                        }
                        #endregion

                        #region Date-wise count of Geo Units, where Abhiyaan is recorded
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            String dateStr = Convert.ToDateTime(drReader["VruttaDate"]).ToString("yyyy-MM-dd");
                            Int32 mahaanagarCount = Convert.ToInt32(drReader["RecordedMahaanagarCount"]);
                            Int32 vibhaagCount = Convert.ToInt32(drReader["RecordedVibhaagCount"]);
                            Int32 bhaagCount = Convert.ToInt32(drReader["RecordedBhaagCount"]);
                            Int32 shaharCount = Convert.ToInt32(drReader["RecordedShaharCount"]);
                            Int32 nagarCount = Convert.ToInt32(drReader["RecordedNagarCount"]);
                            Int32 mandalCount = Convert.ToInt32(drReader["RecordedMandalCount"]);
                            Int32 graamCount = Convert.ToInt32(drReader["RecordedGraamCount"]);
                            Int32 vastiCount = Convert.ToInt32(drReader["RecordedVastiCount"]);
                            foreach (AbhiyaanVruttaSummaryByGeoUnit obj in avsList)
                            {
                                DateWiseData dd = new DateWiseData();
                                dd.DateStr = dateStr;
                                if (obj.LevelName.Equals("Mahaanagar"))
                                {
                                    dd.DataValue = mahaanagarCount.ToString();
                                }
                                if (obj.LevelName.Equals("Vibhaag"))
                                {
                                    dd.DataValue = vibhaagCount.ToString();
                                }
                                if (obj.LevelName.Equals("Bhaag/Jilhaa"))
                                {
                                    dd.DataValue = bhaagCount.ToString();
                                }
                                else if (obj.LevelName.Equals("Shahar"))
                                {
                                    dd.DataValue = shaharCount.ToString();
                                }
                                else if (obj.LevelName.Equals("Nagar/Taalukaa"))
                                {
                                    dd.DataValue = nagarCount.ToString();
                                }
                                else if (obj.LevelName.Equals("Mandal"))
                                {
                                    dd.DataValue = mandalCount.ToString();
                                }
                                else if (obj.LevelName.Equals("Graam"))
                                {
                                    dd.DataValue = graamCount.ToString();
                                }
                                else if (obj.LevelName.Equals("Vasti"))
                                {
                                    dd.DataValue = vastiCount.ToString();
                                }
                                obj.DateWiseList.Add(dd);

                            }
                        }
                        #endregion

                        #region Total count of Geo Units, where Abhiyaan is recorded
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            if (drReader["PraantID"] != DBNull.Value)
                            {
                                Int32 mahaanagarCount = Convert.ToInt32(drReader["RecordedMahaanagarCount"]);
                                Int32 vibhaagCount = Convert.ToInt32(drReader["RecordedVibhaagCount"]);
                                Int32 bhaagCount = Convert.ToInt32(drReader["RecordedBhaagCount"]);
                                Int32 shaharCount = Convert.ToInt32(drReader["RecordedShaharCount"]);
                                Int32 nagarCount = Convert.ToInt32(drReader["RecordedNagarCount"]);
                                Int32 mandalCount = Convert.ToInt32(drReader["RecordedMandalCount"]);
                                Int32 graamCount = Convert.ToInt32(drReader["RecordedGraamCount"]);
                                Int32 vastiCount = Convert.ToInt32(drReader["RecordedVastiCount"]);
                                foreach (AbhiyaanVruttaSummaryByGeoUnit obj in avsList)
                                {
                                    int cnt = 0;
                                    if (obj.LevelName.Equals("Mahaanagar"))
                                    {
                                        cnt = mahaanagarCount;
                                    }
                                    if (obj.LevelName.Equals("Vibhaag"))
                                    {
                                        cnt = vibhaagCount;
                                    }
                                    if (obj.LevelName.Equals("Bhaag/Jilhaa"))
                                    {
                                        cnt = bhaagCount;
                                    }
                                    else if (obj.LevelName.Equals("Shahar"))
                                    {
                                        cnt = shaharCount;
                                    }
                                    else if (obj.LevelName.Equals("Nagar/Taalukaa"))
                                    {
                                        cnt = nagarCount;
                                    }
                                    else if (obj.LevelName.Equals("Mandal"))
                                    {
                                        cnt = mandalCount;
                                    }
                                    else if (obj.LevelName.Equals("Graam"))
                                    {
                                        cnt = graamCount;
                                    }
                                    else if (obj.LevelName.Equals("Vasti"))
                                    {
                                        cnt = vastiCount;
                                    }
                                    obj.RecordedCount = cnt;
                                }
                            }
                        }
                        #endregion
                        summaryAndDetail.VruttaSummaryList = avsList;

                        #region Detail Vrutta for next level children
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            if (drReader["PraantID"] != DBNull.Value)
                            {
                                AbhiyaanVruttaDetailByGeoUnit detailObj = new AbhiyaanVruttaDetailByGeoUnit();
                                detailObj.PraantID = Convert.ToInt32(drReader["PraantID"]);
                                detailObj.GeoUnitName = drReader["GeoUnitName"].ToString();
                                detailObj.HouseCount = (drReader["HouseCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["HouseCount"]));
                                detailObj.TotalAmount = (drReader["TotalAmount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalAmount"]));
                                detailObj.Jan15 = drReader["Jan15"].ToString();
                                detailObj.Jan16 = drReader["Jan16"].ToString();
                                detailObj.Jan17 = drReader["Jan17"].ToString();
                                detailObj.Jan18 = drReader["Jan18"].ToString();
                                detailObj.Jan19 = drReader["Jan19"].ToString();
                                detailObj.Jan20 = drReader["Jan20"].ToString();
                                detailObj.Jan21 = drReader["Jan21"].ToString();
                                detailObj.Jan22 = drReader["Jan22"].ToString();
                                detailObj.Jan23 = drReader["Jan23"].ToString();
                                detailObj.Jan24 = drReader["Jan24"].ToString();
                                detailObj.Jan25 = drReader["Jan25"].ToString();
                                detailObj.Jan26 = drReader["Jan26"].ToString();
                                detailObj.Jan27 = drReader["Jan27"].ToString();
                                detailObj.Jan28 = drReader["Jan28"].ToString();
                                detailObj.Jan29 = drReader["Jan29"].ToString();
                                detailObj.Jan30 = drReader["Jan30"].ToString();
                                detailObj.Jan31 = drReader["Jan31"].ToString();
                                detailObj.Feb01 = drReader["Feb01"].ToString();
                                detailObj.Feb02 = drReader["Feb02"].ToString();
                                detailObj.Feb03 = drReader["Feb03"].ToString();
                                detailObj.Feb04 = drReader["Feb04"].ToString();
                                detailObj.Feb05 = drReader["Feb05"].ToString();
                                detailObj.Feb06 = drReader["Feb06"].ToString();
                                detailObj.Feb07 = drReader["Feb07"].ToString();
                                detailObj.Feb08 = drReader["Feb08"].ToString();
                                detailObj.Feb09 = drReader["Feb09"].ToString();
                                detailObj.Feb10 = drReader["Feb10"].ToString();
                                detailObj.Feb11 = drReader["Feb11"].ToString();
                                detailObj.Feb12 = drReader["Feb12"].ToString();
                                detailObj.Feb13 = drReader["Feb13"].ToString();
                                detailObj.Feb14 = drReader["Feb14"].ToString();
                                detailObj.Feb15 = drReader["Feb15"].ToString();
                                detailObj.TotalMandalCount = (drReader["TotalMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalMandalCount"]));
                                detailObj.AbhiyaanMandalCount = (drReader["AbhiyaanMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AbhiyaanMandalCount"]));
                                detailObj.TotalGraamCount = (drReader["TotalGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalGraamCount"]));
                                detailObj.AbhiyaanGraamCount = (drReader["AbhiyaanGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AbhiyaanGraamCount"]));
                                detailObj.TotalVastiCount = (drReader["TotalVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalVastiCount"]));
                                detailObj.AbhiyaanVastiCount = (drReader["AbhiyaanVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AbhiyaanVastiCount"]));

                                avdList.Add(detailObj);
                            }
                        }
                        #endregion
                        summaryAndDetail.VruttaDetailList = avdList;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return summaryAndDetail;

        }

        public static List<VisheshVyaktiMasterBALwcf> GetVisheshVyaktisAppData(Int32 appUserID, Int32? bhaagID,
            Int32? shaharID, Int32? nagarID, Int32? mandalID, Int32? graamID, Int32? vastiID, Int32? categoryID,
            String searchCriteria)
        {
            List<VisheshVyaktiMasterBALwcf> lstVishesh = new List<VisheshVyaktiMasterBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetVisheshVyaktisAppData";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iBhaagID", bhaagID);
                    cmd.Parameters.AddWithValue("@iShaharID", shaharID);
                    cmd.Parameters.AddWithValue("@iNagarID", nagarID);
                    cmd.Parameters.AddWithValue("@iMandalID", mandalID);
                    cmd.Parameters.AddWithValue("@iGraamID", graamID);
                    cmd.Parameters.AddWithValue("@iVastiID", vastiID);
                    cmd.Parameters.AddWithValue("@iCategoryID", categoryID);
                    cmd.Parameters.AddWithValue("@iSearchCriteria", searchCriteria);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Vishesh Vyakti
                        while (drReader.Read())
                        {
                            VisheshVyaktiMasterBALwcf vvObject = new VisheshVyaktiMasterBALwcf();
                            vvObject.VisheshVyaktiID = Convert.ToInt32(drReader["VisheshVyaktiID"]);
                            vvObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            vvObject.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            vvObject.GeoUnitName = drReader["GeoUnitName"].ToString();
                            vvObject.VisheshVyaktiName = drReader["VisheshVyaktiName"].ToString();
                            vvObject.MobileNumber = drReader["MobileNumber"].ToString();
                            vvObject.VisheshVyaktiCategoryID = (drReader["VisheshVyaktiCategoryID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VisheshVyaktiCategoryID"]));
                            vvObject.VisheshVyaktiCategoryCode = drReader["VisheshVyaktiCategoryCode"].ToString();
                            vvObject.OtherCategoryCode = drReader["OtherCategoryCode"].ToString();
                            vvObject.Remark = drReader["Remark"].ToString();
                            vvObject.CreatedBy = (drReader["CreatedBy"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CreatedBy"]));
                            vvObject.CreatedByName = drReader["CreatedByName"].ToString();
                            vvObject.CreatedByMobileNumber = drReader["CreatedByMobileNumber"].ToString();
                            vvObject.CreatedDate = Convert.ToDateTime(drReader["CreatedDate"]).ToString("dd/MM/yyyy");
                            lstVishesh.Add(vvObject);
                        }
                        #endregion

                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }

            return lstVishesh;
        }

        public static VisheshVyaktiMasterBALwcf GetVisheshVyaktiDetailsForApp(Int32 visheshVyaktiID)
        {
            VisheshVyaktiMasterBALwcf visheshVyakti = new VisheshVyaktiMasterBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetVisheshVyaktiDetailsForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iVisheshVyaktiID", visheshVyaktiID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Vishesh Vyakti
                        while (drReader.Read())
                        {
                            visheshVyakti.VisheshVyaktiID = Convert.ToInt32(drReader["VisheshVyaktiID"]);
                            visheshVyakti.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            visheshVyakti.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            visheshVyakti.GeoUnitName = drReader["GeoUnitName"].ToString();
                            visheshVyakti.VisheshVyaktiName = drReader["VisheshVyaktiName"].ToString();
                            visheshVyakti.MobileNumber = drReader["MobileNumber"].ToString();
                            visheshVyakti.VisheshVyaktiCategoryID = (drReader["VisheshVyaktiCategoryID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VisheshVyaktiCategoryID"]));
                            visheshVyakti.VisheshVyaktiCategoryCode = drReader["VisheshVyaktiCategoryCode"].ToString();
                            visheshVyakti.OtherCategoryCode = drReader["OtherCategoryCode"].ToString();
                            visheshVyakti.Remark = drReader["Remark"].ToString();
                            visheshVyakti.CreatedBy = (drReader["CreatedBy"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CreatedBy"]));
                            visheshVyakti.CreatedByName = drReader["CreatedByName"].ToString();
                            visheshVyakti.CreatedByMobileNumber = drReader["CreatedByMobileNumber"].ToString();
                            visheshVyakti.CreatedDate = Convert.ToDateTime(drReader["CreatedDate"]).ToString("dd/MM/yyyy");
                        }
                        #endregion

                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }

            return visheshVyakti;
        }

        public static Int32 SaveVisheshVyaktiAppData(List<VisheshVyaktiMasterBALwcf> inputList, Int32 appUserID)
        {
            Int32 oVisheshVyaktiID = -1;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spSaveVisheshVyaktiAppData";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    foreach (VisheshVyaktiMasterBALwcf inputItem in inputList)
                    {
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@iVisheshVyaktiID", inputItem.VisheshVyaktiID);
                        cmd.Parameters.AddWithValue("@iPraantID", inputItem.PraantID);
                        cmd.Parameters.AddWithValue("@iGeoUnitID", inputItem.GeoUnitID);
                        cmd.Parameters.AddWithValue("@iVisheshVyaktiName", inputItem.VisheshVyaktiName);
                        cmd.Parameters.AddWithValue("@iMobileNumber", inputItem.MobileNumber);
                        cmd.Parameters.AddWithValue("@iVisheshVyaktiCategoryID", inputItem.VisheshVyaktiCategoryID);
                        cmd.Parameters.AddWithValue("@iOtherCategoryCode", inputItem.OtherCategoryCode);
                        cmd.Parameters.AddWithValue("@iRemark", inputItem.Remark);
                        cmd.Parameters.AddWithValue("@iAppUserID", appUserID);

                        cmd.Parameters.AddWithValue("@oVisheshVyaktiID", 0);
                        cmd.Parameters["@oVisheshVyaktiID"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        oVisheshVyaktiID = Convert.ToInt32(cmd.Parameters["@oVisheshVyaktiID"].Value.ToString());

                    }
                    return oVisheshVyaktiID;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static List<AbhiyaanParticipantBALwcf> GetAbhiyaanParticipantsForApp(Int32? geoUnitID,
            String searchCriteria, Int32? abhiyaanParticipantID)
        {
            List<AbhiyaanParticipantBALwcf> apList = new List<AbhiyaanParticipantBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetAbhiyaanParticipantsForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@iSearchCriteria", searchCriteria);
                    cmd.Parameters.AddWithValue("@iAbhiyaanParticipantID", abhiyaanParticipantID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Abhiyaan Participants
                        while (drReader.Read())
                        {
                            AbhiyaanParticipantBALwcf apObject = new AbhiyaanParticipantBALwcf();
                            apObject.AbhiyaanParticipantID = Convert.ToInt32(drReader["AbhiyaanParticipantID"]);
                            apObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            apObject.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            apObject.GeoUnitName = drReader["GeoUnitName"].ToString();
                            apObject.AbhiyaanID = (drReader["AbhiyaanID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AbhiyaanID"]));
                            apObject.ParticipantName = drReader["ParticipantName"].ToString();
                            apObject.MobileNumber = drReader["MobileNumber"].ToString();
                            apObject.GenderID = (drReader["GenderID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GenderID"]));
                            apObject.GenderCode = drReader["GenderCode"].ToString();
                            apList.Add(apObject);
                        }
                        #endregion

                        return apList;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static Int32 SaveAbhiyaanParticipantAppData(Int32 abhiyaanParticipantID, Int32? praantID,
            Int32? geoUnitID, Int32? abhiyaanID, String participantName, String mobileNumber, Int32? genderID,
            Int32? appUserID)
        {
            Int32 oParticipantID = -1;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spSaveAbhiyaanParticipantAppData";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAbhiyaanParticipantID", abhiyaanParticipantID);
                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@iAbhiyaanID", abhiyaanID);
                    cmd.Parameters.AddWithValue("@iParticipantName", participantName);
                    cmd.Parameters.AddWithValue("@iMobileNumber", mobileNumber);
                    cmd.Parameters.AddWithValue("@iGenderID", genderID);
                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);

                    cmd.Parameters.AddWithValue("@oAbhiyaanParticipantID", 0);
                    cmd.Parameters["@oAbhiyaanParticipantID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();

                    oParticipantID = Convert.ToInt32(cmd.Parameters["@oAbhiyaanParticipantID"].Value.ToString());

                    return oParticipantID;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static List<AbhiyaanAttendanceGridBALwcf> GetAbhiyaanAttendanceGridForApp(Int32 geoUnitID)
        {
            List<AbhiyaanAttendanceGridBALwcf> aagList = new List<AbhiyaanAttendanceGridBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetAbhiyaanAttendanceGridForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Abhiyaan Attendance
                        while (drReader.Read())
                        {
                            AbhiyaanAttendanceGridBALwcf aagObject = new AbhiyaanAttendanceGridBALwcf();
                            aagObject.AbhiyaanAttendanceID = (drReader["AbhiyaanAttendanceID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AbhiyaanAttendanceID"]));
                            aagObject.PraantID = (drReader["PraantID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraantID"]));
                            aagObject.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            aagObject.GeoUnitName = drReader["GeoUnitName"].ToString();
                            aagObject.AbhiyaanID = (drReader["AbhiyaanID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AbhiyaanID"]));
                            aagObject.AbhiyaanParticipantID = (drReader["AbhiyaanParticipantID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AbhiyaanParticipantID"]));
                            aagObject.ParticipantName = drReader["ParticipantName"].ToString();
                            aagObject.Jan15 = (drReader["15-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["15-Jan-2021"]));
                            aagObject.Jan16 = (drReader["16-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["16-Jan-2021"]));
                            aagObject.Jan17 = (drReader["17-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["17-Jan-2021"]));
                            aagObject.Jan18 = (drReader["18-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["18-Jan-2021"]));
                            aagObject.Jan19 = (drReader["19-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["19-Jan-2021"]));
                            aagObject.Jan20 = (drReader["20-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["20-Jan-2021"]));
                            aagObject.Jan21 = (drReader["21-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["21-Jan-2021"]));
                            aagObject.Jan22 = (drReader["22-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["22-Jan-2021"]));
                            aagObject.Jan23 = (drReader["23-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["23-Jan-2021"]));
                            aagObject.Jan24 = (drReader["24-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["24-Jan-2021"]));
                            aagObject.Jan25 = (drReader["25-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["25-Jan-2021"]));
                            aagObject.Jan26 = (drReader["26-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["26-Jan-2021"]));
                            aagObject.Jan27 = (drReader["27-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["27-Jan-2021"]));
                            aagObject.Jan28 = (drReader["28-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["28-Jan-2021"]));
                            aagObject.Jan29 = (drReader["29-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["29-Jan-2021"]));
                            aagObject.Jan30 = (drReader["30-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["30-Jan-2021"]));
                            aagObject.Jan31 = (drReader["31-Jan-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["31-Jan-2021"]));
                            aagObject.Feb01 = (drReader["01-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["01-Feb-2021"]));
                            aagObject.Feb02 = (drReader["02-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["02-Feb-2021"]));
                            aagObject.Feb03 = (drReader["03-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["03-Feb-2021"]));
                            aagObject.Feb04 = (drReader["04-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["04-Feb-2021"]));
                            aagObject.Feb05 = (drReader["05-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["05-Feb-2021"]));
                            aagObject.Feb06 = (drReader["06-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["06-Feb-2021"]));
                            aagObject.Feb07 = (drReader["07-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["07-Feb-2021"]));
                            aagObject.Feb08 = (drReader["08-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["08-Feb-2021"]));
                            aagObject.Feb09 = (drReader["09-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["09-Feb-2021"]));
                            aagObject.Feb10 = (drReader["10-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["10-Feb-2021"]));
                            aagObject.Feb11 = (drReader["11-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["11-Feb-2021"]));
                            aagObject.Feb12 = (drReader["12-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["12-Feb-2021"]));
                            aagObject.Feb13 = (drReader["13-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["13-Feb-2021"]));
                            aagObject.Feb14 = (drReader["14-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["14-Feb-2021"]));
                            aagObject.Feb15 = (drReader["15-Feb-2021"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["15-Feb-2021"]));
                            aagObject.TotalDays = (drReader["TotalDays"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalDays"]));
                            aagList.Add(aagObject);
                        }
                        #endregion

                        return aagList;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static List<AbhiyaanAttendanceBALwcf> GetAbhiyaanAttendanceForApp(Int32 geoUnitID, String workDateStr)
        {
            List<AbhiyaanAttendanceBALwcf> aaList = new List<AbhiyaanAttendanceBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetAbhiyaanAttendanceForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@iWorkDateStr", workDateStr);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Abhiyaan Attendance
                        while (drReader.Read())
                        {
                            AbhiyaanAttendanceBALwcf aaObject = new AbhiyaanAttendanceBALwcf();
                            aaObject.AbhiyaanAttendanceID = (drReader["AbhiyaanAttendanceID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AbhiyaanAttendanceID"]));
                            aaObject.PraantID = (drReader["PraantID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraantID"]));
                            aaObject.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            aaObject.GeoUnitName = drReader["GeoUnitName"].ToString();
                            aaObject.AbhiyaanID = (drReader["AbhiyaanID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AbhiyaanID"]));
                            aaObject.AbhiyaanParticipantID = (drReader["AbhiyaanParticipantID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AbhiyaanParticipantID"]));
                            aaObject.ParticipantName = drReader["ParticipantName"].ToString();
                            aaObject.WorkDate = (drReader["WorkDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["WorkDate"]));
                            aaObject.WorkDateStr = (drReader["WorkDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["WorkDate"]).ToString("yyyy-MM-dd"));
                            aaObject.IsPresent = (drReader["IsPresent"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsPresent"]));
                            aaList.Add(aaObject);
                        }
                        #endregion

                        return aaList;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static List<AbhiyaanAttendanceBALwcf> SaveAbhiyaanAttendanceAppData(List<AbhiyaanAttendanceBALwcf> inputList
            , Int32? appUserID)
        {
            List<AbhiyaanAttendanceBALwcf> oList = new List<AbhiyaanAttendanceBALwcf>();
            Int32 oAttendanceID = 0;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spSaveAbhiyaanAttendanceAppData";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    foreach (AbhiyaanAttendanceBALwcf inputItem in inputList)
                    {
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@iAbhiyaanAttendanceID", inputItem.AbhiyaanAttendanceID);
                        cmd.Parameters.AddWithValue("@iPraantID", inputItem.PraantID);
                        cmd.Parameters.AddWithValue("@iGeoUnitID", inputItem.GeoUnitID);
                        cmd.Parameters.AddWithValue("@iAbhiyaanID", inputItem.AbhiyaanID);
                        cmd.Parameters.AddWithValue("@iAbhiyaanParticipantID", inputItem.AbhiyaanParticipantID);
                        cmd.Parameters.AddWithValue("@iWorkDateStr", inputItem.WorkDateStr);  // dd-mm-yyyy expected
                        cmd.Parameters.AddWithValue("@iIsPresent", inputItem.IsPresent);
                        cmd.Parameters.AddWithValue("@iAppUserID", appUserID);

                        cmd.Parameters.AddWithValue("@oAbhiyaanAttendanceID", 0);
                        cmd.Parameters["@oAbhiyaanAttendanceID"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        oAttendanceID = Convert.ToInt32(cmd.Parameters["@oAbhiyaanAttendanceID"].Value.ToString());

                        AbhiyaanAttendanceBALwcf outputItem = new AbhiyaanAttendanceBALwcf();
                        outputItem.AbhiyaanAttendanceID = oAttendanceID;
                        outputItem.PraantID = inputItem.PraantID;
                        outputItem.AbhiyaanID = inputItem.AbhiyaanID;
                        outputItem.GeoUnitID = inputItem.GeoUnitID;
                        outputItem.AbhiyaanParticipantID = inputItem.AbhiyaanParticipantID;
                        outputItem.WorkDateStr = inputItem.WorkDateStr.Substring(6, 4) + "-" +
                            inputItem.WorkDateStr.Substring(3, 2) + "-" +
                            inputItem.WorkDateStr.Substring(0, 2);
                        outputItem.IsPresent = inputItem.IsPresent;
                        oList.Add(outputItem);
                    }

                    return oList;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static List<AbhiyaanVruttaGraphByGeoUnit> GetAbhiyaanVruttaGraphByGeoUnitForApp(Int32 geoUnitID,
            Int32 abhiyaanID)
        {
            List<AbhiyaanVruttaGraphByGeoUnit> avgList = new List<AbhiyaanVruttaGraphByGeoUnit>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetAbhiyaanVruttaGraphByGeoUnitForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@iAbhiyaanID", abhiyaanID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Level wise Total Count
                        while (drReader.Read())
                        {
                            if (drReader["PraantID"] != DBNull.Value)
                            {
                                AbhiyaanVruttaGraphByGeoUnit graphData = new AbhiyaanVruttaGraphByGeoUnit();
                                graphData.PraantID = Convert.ToInt32(drReader["PraantID"]);
                                graphData.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                                graphData.GeoUnitName = drReader["GeoUnitName"].ToString();
                                graphData.LevelName = drReader["LevelName"].ToString();
                                graphData.IsParent = (drReader["IsParent"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsParent"]));
                                graphData.VruttaDateStr = (drReader["VruttaDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["VruttaDate"]).ToString("yyyy-MM-dd"));
                                graphData.HouseCount = (drReader["HouseCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["HouseCount"]));
                                graphData.ParticipantCount = (drReader["ParticipantCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParticipantCount"]));
                                graphData.TotalAmount = (drReader["TotalAmount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalAmount"]));
                                avgList.Add(graphData);
                            }
                        }
                        #endregion

                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return avgList;
        }
        #endregion

        public static VersionCompatibilityReturnValue IsVersionCompatibleForApp(Int32? appUserID, Int32? devicetype, String versionNumber)
        {
            VersionCompatibilityReturnValue retValue = new VersionCompatibilityReturnValue();
            //Boolean isVersionCompatible = false;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spIsVersionCompatibleForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iVersionNumber", versionNumber);
                    cmd.Parameters.AddWithValue("@devicetype", devicetype);

                    cmd.Parameters.AddWithValue("@oIsVersionCompatible", false);
                    cmd.Parameters["@oIsVersionCompatible"].Direction = ParameterDirection.Output;
                    cmd.Parameters.AddWithValue("@oIsDataSyncRequired", false);
                    cmd.Parameters["@oIsDataSyncRequired"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    retValue.IsVersionCompatible = Convert.ToBoolean(cmd.Parameters["@oIsVersionCompatible"].Value);
                    retValue.IsDataSyncRequired = Convert.ToBoolean(cmd.Parameters["@oIsDataSyncRequired"].Value);

                    //isVersionCompatible = (retValue.Equals("1") ? true : false);

                }
            }
            catch (Exception e)
            {
                throw e;
            }

            //return isVersionCompatible;
            return retValue;
        }

        public static void ChangePasswordForApp(Int32 appUserID, Int32 praantID, String oldPassword
            , String newPassword)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spChangeAppPassword";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iPraantID", praantID);
                    cmd.Parameters.AddWithValue("@iOldPassword", oldPassword);
                    cmd.Parameters.AddWithValue("@iNewPassword", newPassword);

                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static ResetDataForApp ResetDataForApp(Int32 appUserID)
        {
            ResetDataForApp resetData = new ResetDataForApp();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spResetDataForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Geo Units
                        List<GeoUnitMasterBALwcf> guList = new List<GeoUnitMasterBALwcf>();
                        while (drReader.Read())
                        {
                            GeoUnitMasterBALwcf guObject = new GeoUnitMasterBALwcf();
                            guObject.GeoUnitID = Convert.ToInt32(drReader["GeoUnitID"]);
                            guObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            guObject.GeoUnitName = drReader["GeoUnitName"].ToString();
                            guObject.LevelID = (drReader["LevelID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["LevelID"]));
                            guObject.LevelName = drReader["LevelName"].ToString();
                            guObject.DisplaySequence = (drReader["DisplaySequence"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DisplaySequence"]));
                            guObject.ParentKshetraID = (drReader["ParentKshetraID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentKshetraID"]));
                            guObject.ParentPraantID = (drReader["ParentPraantID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentPraantID"]));
                            guObject.ParentMahaanagarID = (drReader["ParentMahaanagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentMahaanagarID"]));
                            guObject.ParentVibhaagID = (drReader["ParentVibhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentVibhaagID"]));
                            guObject.ParentBhaagID = (drReader["ParentBhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentBhaagID"]));
                            guObject.ParentNagarID = (drReader["ParentNagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentNagarID"]));
                            guObject.ParentShaharID = (drReader["ParentShaharID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentShaharID"]));
                            guObject.ParentMandalID = (drReader["ParentMandalID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentMandalID"]));
                            guObject.ParentGraamID = (drReader["ParentGraamID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentGraamID"]));
                            guObject.ParentVastiID = (drReader["ParentVastiID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ParentVastiID"]));
                            guObject.HasGraaminKshetra = (drReader["HasGraaminKshetra"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["HasGraaminKshetra"]));

                            guList.Add(guObject);
                        }
                        resetData.GeoUnitList = guList;
                        #endregion

                        #region Static Master
                        List<StaticMasterBALwcf> smList = new List<StaticMasterBALwcf>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            StaticMasterBALwcf smObject = new StaticMasterBALwcf();
                            smObject.StaticID = Convert.ToInt32(drReader["StaticID"]);
                            smObject.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            smObject.EntityType = drReader["EntityType"].ToString();
                            smObject.Code = drReader["Code"].ToString();
                            smObject.CodeForDisplay = drReader["CodeForDisplay"].ToString();
                            smObject.DisplaySequence = (drReader["DisplaySequence"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DisplaySequence"]));
                            smList.Add(smObject);
                        }
                        resetData.StaticMasterList = smList;
                        #endregion

                        return resetData;
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static ShaakhaaVruttaDataForApp RefreshShaakhaaVruttaForApp(Int32 appUserID, Int32? targetGeoUnitID)
        {
            ShaakhaaVruttaDataForApp shaakhaaVruttaData = new ShaakhaaVruttaDataForApp();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    ///cmd.CommandText = "spRefreshHomeScreenForApp";
                    cmd.CommandText = "spRefreshShaakhaaVruttaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iTargetGeoUnitID", targetGeoUnitID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Shaakhaa Vrutta Detail
                        List<ShaakhaaVruttaDetail> lstDetail = new List<ShaakhaaVruttaDetail>();
                        while (drReader.Read())
                        {
                            ShaakhaaVruttaDetail objDetail = new ShaakhaaVruttaDetail();
                            objDetail.ShaakhaaID = Convert.ToInt32(drReader["ShaakhaaID"]);
                            objDetail.GeoUnitName = drReader["GeoUnitName"].ToString();
                            objDetail.FrequencyID = (drReader["FrequencyID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["FrequencyID"]));
                            objDetail.FrequencyCode = drReader["FrequencyCode"].ToString();
                            objDetail.ConductingDaysCount = (drReader["ConductingDaysCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ConductingDaysCount"]));
                            lstDetail.Add(objDetail);
                        }
                        shaakhaaVruttaData.ListShaakhaaVruttaDetail = lstDetail;
                        #endregion

                        #region Shaakhaa Vrutta Summary
                        List<ShaakhaaVruttaSummary> lstSummary = new List<ShaakhaaVruttaSummary>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            ShaakhaaVruttaSummary objSummary = new ShaakhaaVruttaSummary();
                            objSummary.ShaakhaaEQ0 = (drReader["ShaakhaaEQ0"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaEQ0"]));
                            objSummary.Shaakhaa1To24 = (drReader["Shaakhaa1To24"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["Shaakhaa1To24"]));
                            objSummary.ShaakhaaGTE25 = (drReader["ShaakhaaGTE25"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaGTE25"]));
                            objSummary.ShaakhaaEQ30 = (drReader["ShaakhaaEQ30"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaEQ30"]));
                            objSummary.SaaptaahikEQ0 = (drReader["SaaptaahikEQ0"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikEQ0"]));
                            objSummary.Saaptaahik1To3 = (drReader["Saaptaahik1To3"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["Saaptaahik1To3"]));
                            objSummary.SaaptaahikGTE4 = (drReader["SaaptaahikGTE4"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikGTE4"]));
                            objSummary.MaasikEQ0 = (drReader["MaasikEQ0"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaasikEQ0"]));
                            objSummary.MaasikEQ1 = (drReader["MaasikEQ1"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaasikEQ1"]));
                            lstSummary.Add(objSummary);
                        }
                        shaakhaaVruttaData.ListShaakhaaVruttaSummary = lstSummary;
                        #endregion
                    }
                    return shaakhaaVruttaData;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static HomeScreenDataForApp RefreshHomeScreenForApp(Int32 appUserID, Int32? targetGeoUnitID)
        {
            HomeScreenDataForApp homeScreenData = new HomeScreenDataForApp();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spRefreshHomeScreenForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iTargetGeoUnitID", targetGeoUnitID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Swayamsevak/Kaaryakartaa Counts
                        while (drReader.Read())
                        {
                            homeScreenData.ShishuCount = (drReader["ShishuCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShishuCount"]));
                            homeScreenData.Notificationcount = drReader["Notificationcount"] != DBNull.Value ? Convert.ToInt32(drReader["Notificationcount"]) : 0;
                            homeScreenData.BaalCount = (drReader["BaalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BaalCount"]));
                            homeScreenData.TarunVidyaarthiCount = (drReader["TarunVidyaarthiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVidyaarthiCount"]));
                            homeScreenData.TarunVyavasaayeeCount = (drReader["TarunVyavasaayeeCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVyavasaayeeCount"]));
                            homeScreenData.ProudhaVyavasaayeeCount = (drReader["ProudhaVyavasaayeeCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ProudhaVyavasaayeeCount"]));
                            homeScreenData.UnknownAgeCount = (drReader["UnknownAgeCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["UnknownAgeCount"]));
                            homeScreenData.PratidnyitCount = (drReader["PratidnyitCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PratidnyitCount"]));
                            homeScreenData.TrutiyaVarshaShikshitCount = (drReader["TrutiyaVarshaShikshitCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaVarshaShikshitCount"]));
                            homeScreenData.DwitiyaVarshaShikshitCount = (drReader["DwitiyaVarshaShikshitCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaVarshaShikshitCount"]));
                            homeScreenData.PrathamVarshaShikshitCount = (drReader["PrathamVarshaShikshitCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamVarshaShikshitCount"]));
                            homeScreenData.PraathamikShikshitCount = (drReader["PraathamikShikshitCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraathamikShikshitCount"]));
                            homeScreenData.PrarambhikShikshitCount = (drReader["PrarambhikShikshitCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrarambhikShikshitCount"]));
                            homeScreenData.NoShikshanCount = (drReader["NoShikshanCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["NoShikshanCount"]));
                            homeScreenData.ShaakhaaKaaryakartaaCount = (drReader["ShaakhaaKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaKaaryakartaaCount"]));
                            homeScreenData.DailyShaakhaaKaaryakartaaCount = (drReader["DailyShaakhaaKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DailyShaakhaaKaaryakartaaCount"]));
                            homeScreenData.SaaptaahikMilanKaaryakartaaCount = (drReader["SaaptaahikMilanKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikMilanKaaryakartaaCount"]));
                            homeScreenData.MaasikMilanKaaryakartaaCount = (drReader["MaasikMilanKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaasikMilanKaaryakartaaCount"]));
                            homeScreenData.VastiKaaryakartaaCount = (drReader["VastiKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiKaaryakartaaCount"]));
                            homeScreenData.GraamKaaryakartaaCount = (drReader["GraamKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamKaaryakartaaCount"]));
                            homeScreenData.MandalKaaryakartaaCount = (drReader["MandalKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandalKaaryakartaaCount"]));
                            homeScreenData.NagarKaaryakartaaCount = (drReader["NagarKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["NagarKaaryakartaaCount"]));
                            homeScreenData.ShaharKaaryakartaaCount = (drReader["ShaharKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaharKaaryakartaaCount"]));
                            homeScreenData.BhaagKaaryakartaaCount = (drReader["BhaagKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BhaagKaaryakartaaCount"]));
                            homeScreenData.VibhaagKaaryakartaaCount = (drReader["VibhaagKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VibhaagKaaryakartaaCount"]));
                            homeScreenData.MahaanagarKaaryakartaaCount = (drReader["MahaanagarKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MahaanagarKaaryakartaaCount"]));
                            homeScreenData.PraantKaaryakartaaCount = (drReader["PraantKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraantKaaryakartaaCount"]));
                            homeScreenData.KshetraKaaryakartaaCount = (drReader["KshetraKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KshetraKaaryakartaaCount"]));
                            homeScreenData.AkhilBhaaratiyaKaaryakartaaCount = (drReader["AkhilBhaaratiyaKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AkhilBhaaratiyaKaaryakartaaCount"]));
                            homeScreenData.PravaaseeKaaryakartaaCount = (drReader["PravaaseeKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PravaaseeKaaryakartaaCount"]));
                            homeScreenData.TotalKaaryakartaaCount = (drReader["TotalKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalKaaryakartaaCount"]));
                            homeScreenData.GatividhiKaaryakartaaCount = (drReader["GatividhiKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GatividhiKaaryakartaaCount"]));
                            homeScreenData.AayaamKaaryakartaaCount = (drReader["AayaamKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AayaamKaaryakartaaCount"]));
                            homeScreenData.SanghaPreritSansthaaKaaryakartaaCount = (drReader["SanghaPreritSansthaaKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SanghaPreritSansthaaKaaryakartaaCount"]));
                            homeScreenData.SocialOrganizationKaaryakartaaCount = (drReader["SocialOrganizationKaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SocialOrganizationKaaryakartaaCount"]));
                            homeScreenData.TotalStudentCount = (drReader["TotalStudentCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalStudentCount"]));
                            homeScreenData.TotalVyavasaayeeCount = (drReader["TotalVyavasaayeeCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalVyavasaayeeCount"]));
                            homeScreenData.TotalSwayamsevakCount = (drReader["TotalSwayamsevakCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalSwayamsevakCount"]));

                        }
                        #endregion

                        #region Gatividhi Kaaryakartaa Count
                        List<KaaryakartaaCountByGatividhi> lstCountByGatividhi = new List<KaaryakartaaCountByGatividhi>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            KaaryakartaaCountByGatividhi objGatividhiCount = new KaaryakartaaCountByGatividhi();
                            objGatividhiCount.GatividhiID = Convert.ToInt32(drReader["GatividhiID"]);
                            objGatividhiCount.GatividhiName = drReader["GatividhiName"].ToString();
                            objGatividhiCount.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstCountByGatividhi.Add(objGatividhiCount);
                        }
                        homeScreenData.ListKaaryakartaaCountByGatividhi = lstCountByGatividhi;
                        #endregion

                        #region Aayaam Kaaryakartaa Count
                        List<KaaryakartaaCountByAayaam> lstCountByAayaam = new List<KaaryakartaaCountByAayaam>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            KaaryakartaaCountByAayaam objAayaamCount = new KaaryakartaaCountByAayaam();
                            objAayaamCount.AayaamID = Convert.ToInt32(drReader["AayaamID"]);
                            objAayaamCount.AayaamName = drReader["AayaamName"].ToString();
                            objAayaamCount.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstCountByAayaam.Add(objAayaamCount);
                        }
                        homeScreenData.ListKaaryakartaaCountByAayaam = lstCountByAayaam;
                        #endregion

                        #region Student Count
                        List<SwayamsevakCountByStudentCategory> lstStudentCount = new List<SwayamsevakCountByStudentCategory>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SwayamsevakCountByStudentCategory objStudentCategory = new SwayamsevakCountByStudentCategory();
                            objStudentCategory.StudentCategoryID = Convert.ToInt32(drReader["StudentCategoryID"]);
                            objStudentCategory.StudentCategoryName = drReader["StudentCategoryName"].ToString();
                            objStudentCategory.CountByStudentCategory = (drReader["CountByStudentCategory"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CountByStudentCategory"]));
                            lstStudentCount.Add(objStudentCategory);
                        }
                        homeScreenData.ListSwayamsevakCountByStudentCategory = lstStudentCount;
                        #endregion

                        #region Vyavasaayee Count
                        List<SwayamsevakCountByVyavasaayeeCategory> lstVyavasaayeeCount = new List<SwayamsevakCountByVyavasaayeeCategory>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SwayamsevakCountByVyavasaayeeCategory objVyavasaayeeCategory = new SwayamsevakCountByVyavasaayeeCategory();
                            objVyavasaayeeCategory.VyavasaayeeCategoryID = Convert.ToInt32(drReader["VyavasaayeeCategoryID"]);
                            objVyavasaayeeCategory.VyavasaayeeCategoryName = drReader["VyavasaayeeCategoryName"].ToString();
                            objVyavasaayeeCategory.CountByVyavasaayeeCategory = (drReader["CountByVyavasaayeeCategory"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CountByVyavasaayeeCategory"]));
                            lstVyavasaayeeCount.Add(objVyavasaayeeCategory);
                        }
                        homeScreenData.ListSwayamsevakCountByVyavasaayeeCategory = lstVyavasaayeeCount;
                        #endregion

                        #region Kaaryakartaa Count By Sangha Prerit Sansthaa 
                        List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation> lstSanghaPreritKaaryakartaa = new List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation objSanghaPreritKaaryakartaa = new SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation();
                            objSanghaPreritKaaryakartaa.AreaOfOperationID = Convert.ToInt32(drReader["AreaOfOperationID"]);
                            objSanghaPreritKaaryakartaa.AreaOfOperation = drReader["AreaOfOperation"].ToString();
                            objSanghaPreritKaaryakartaa.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstSanghaPreritKaaryakartaa.Add(objSanghaPreritKaaryakartaa);
                        }
                        homeScreenData.ListSanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation = lstSanghaPreritKaaryakartaa;
                        #endregion

                        #region Kaaryakartaa Count By Social Org
                        List<SocialOrganizationKaaryakartaaCountByAreaOfOperation> lstSocialOrgKaaryakartaa = new List<SocialOrganizationKaaryakartaaCountByAreaOfOperation>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SocialOrganizationKaaryakartaaCountByAreaOfOperation objSocialOrgKaaryakartaa = new SocialOrganizationKaaryakartaaCountByAreaOfOperation();
                            objSocialOrgKaaryakartaa.MainAreaOfOperationID = Convert.ToInt32(drReader["MainAreaOfOperationID"]);
                            objSocialOrgKaaryakartaa.AreaOfOperation = drReader["AreaOfOperation"].ToString();
                            objSocialOrgKaaryakartaa.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstSocialOrgKaaryakartaa.Add(objSocialOrgKaaryakartaa);
                        }
                        homeScreenData.ListSocialOrganizationKaaryakartaaCountByAreaOfOperation = lstSocialOrgKaaryakartaa;
                        #endregion

                        #region Shaakhaa Counts
                        Int32 maasikMilanCount = 0, sanghaMandaliCount = 0;
                        List<ShaakhaaCountByVayogat> svList = new List<ShaakhaaCountByVayogat>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            ShaakhaaCountByVayogat svObject = new ShaakhaaCountByVayogat();
                            svObject.VayogatID = Convert.ToInt32(drReader["VayogatID"]);
                            svObject.VayogatCode = drReader["VayogatCode"].ToString();
                            svObject.ShaakhaaCount = (drReader["ShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaCount"]));
                            svObject.SankalpitShaakhaaCount = (drReader["SankalpitShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpitShaakhaaCount"]));
                            svObject.SaaptaahikCount = (drReader["SaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikCount"]));
                            svObject.SankalpitSaaptaahikCount = (drReader["SankalpitSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpitSaaptaahikCount"]));
                            svObject.MaasikMilanCount = (drReader["MaasikMilanCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaasikMilanCount"]));
                            svObject.SanghaMandaliCount = (drReader["SanghaMandaliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SanghaMandaliCount"]));
                            svObject.SankalpitMaasikMilanCount = (drReader["SankalpitMaasikMilanCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpitMaasikMilanCount"]));
                            svObject.SankalpitSanghaMandaliCount = (drReader["SankalpitSanghaMandaliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpitSanghaMandaliCount"]));

                            maasikMilanCount = maasikMilanCount + (svObject.MaasikMilanCount == null ? 0 : (Int32)svObject.MaasikMilanCount);
                            sanghaMandaliCount = sanghaMandaliCount + (svObject.SanghaMandaliCount == null ? 0 : (Int32)svObject.SanghaMandaliCount);

                            svList.Add(svObject);
                        }
                        homeScreenData.ListShaakhaaCountByVayogat = svList;
                        homeScreenData.MaasikMilanCount = maasikMilanCount;
                        homeScreenData.SanghaMandaliCount = sanghaMandaliCount;
                        #endregion

                        #region Shaakhaa Vrutta Detail
                        List<ShaakhaaVruttaDetail> lstDetail = new List<ShaakhaaVruttaDetail>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            ShaakhaaVruttaDetail objDetail = new ShaakhaaVruttaDetail();
                            objDetail.ShaakhaaID = Convert.ToInt32(drReader["ShaakhaaID"]);
                            objDetail.GeoUnitName = drReader["GeoUnitName"].ToString();
                            objDetail.FrequencyID = (drReader["FrequencyID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["FrequencyID"]));
                            objDetail.FrequencyCode = drReader["FrequencyCode"].ToString();
                            objDetail.ConductingDaysCount = (drReader["ConductingDaysCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ConductingDaysCount"]));
                            lstDetail.Add(objDetail);
                        }
                        homeScreenData.ListShaakhaaVruttaDetail = lstDetail;
                        #endregion

                        #region Shaakhaa Vrutta Summary
                        ShaakhaaVruttaSummary svSummary = new ShaakhaaVruttaSummary();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            svSummary.ShaakhaaEQ0 = (drReader["ShaakhaaEQ0"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaEQ0"]));
                            svSummary.Shaakhaa1To24 = (drReader["Shaakhaa1To24"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["Shaakhaa1To24"]));
                            svSummary.ShaakhaaGTE25 = (drReader["ShaakhaaGTE25"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaGTE25"]));
                            svSummary.ShaakhaaEQ30 = (drReader["ShaakhaaEQ30"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaEQ30"]));
                            svSummary.SaaptaahikEQ0 = (drReader["SaaptaahikEQ0"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikEQ0"]));
                            svSummary.Saaptaahik1To3 = (drReader["Saaptaahik1To3"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["Saaptaahik1To3"]));
                            svSummary.SaaptaahikGTE4 = (drReader["SaaptaahikGTE4"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikGTE4"]));
                            svSummary.MaasikEQ0 = (drReader["MaasikEQ0"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaasikEQ0"]));
                            svSummary.MaasikEQ1 = (drReader["MaasikEQ1"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaasikEQ1"]));
                        }
                        homeScreenData.ShaakhaaVruttaSummaryData = svSummary;
                        #endregion

                        #region Yesterday Vrutta Detail
                        List<YesterdayVrutta> lstYesterday = new List<YesterdayVrutta>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            YesterdayVrutta objYesterday = new YesterdayVrutta();
                            objYesterday.GeoUnitID = Convert.ToInt32(drReader["GeoUnitID"]);
                            objYesterday.ShaakhaaID = Convert.ToInt32(drReader["ShaakhaaID"]);
                            objYesterday.GeoUnitName = drReader["GeoUnitName"].ToString();
                            objYesterday.FrequencyID = (drReader["FrequencyID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["FrequencyID"]));
                            objYesterday.FrequencyCode = drReader["FrequencyCode"].ToString();
                            objYesterday.VayogatID = (drReader["VayogatID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VayogatID"]));
                            objYesterday.VayogatCode = drReader["VayogatCode"].ToString();
                            objYesterday.ShishuCount = (drReader["ShishuCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShishuCount"]));
                            objYesterday.BaalVidyaarthiCount = (drReader["BaalVidyaarthiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BaalVidyaarthiCount"]));
                            objYesterday.TarunVidyaarthiCount = (drReader["TarunVidyaarthiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVidyaarthiCount"]));
                            objYesterday.TarunVyavasaayeeCount = (drReader["TarunVyavasaayeeCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVyavasaayeeCount"]));
                            objYesterday.ProudhaVyavasaayeeCount = (drReader["ProudhaVyavasaayeeCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ProudhaVyavasaayeeCount"]));
                            objYesterday.AbhyaagatCount = (drReader["AbhyaagatCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AbhyaagatCount"]));
                            lstYesterday.Add(objYesterday);
                        }
                        homeScreenData.ListYesterdayVrutta = lstYesterday;
                        #endregion

                        #region BhaugolikVistaarByGeo
                        BhaugolikVistaar bhVistaar = new BhaugolikVistaar();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            bhVistaar.TotalNagarCount = (drReader["TotalNagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalNagarCount"]));
                            bhVistaar.TotalNagarCountGraamin = (drReader["TotalNagarCountGraamin"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalNagarCountGraamin"]));
                            bhVistaar.TotalNagarCountShahari = (drReader["TotalNagarCountShahari"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalNagarCountShahari"]));
                            bhVistaar.TotalShaharCount = (drReader["TotalShaharCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalShaharCount"]));
                            bhVistaar.TotalMandalCount = (drReader["TotalMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalMandalCount"]));
                            bhVistaar.TotalGraamCount = (drReader["TotalGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalGraamCount"]));
                            bhVistaar.TotalVastiCount = (drReader["TotalVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalVastiCount"]));
                            bhVistaar.TotalShaakhaaCount = (drReader["TotalShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalShaakhaaCount"]));

                            bhVistaar.ShaakhaaYuktaNagarCount = (drReader["ShaakhaaYuktaNagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaYuktaNagarCount"]));
                            bhVistaar.SaaptaahikYuktaNagarCount = (drReader["SaaptaahikYuktaNagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikYuktaNagarCount"]));
                            bhVistaar.MandaliYuktaNagarCount = (drReader["MandaliYuktaNagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandaliYuktaNagarCount"]));
                            bhVistaar.GatividhiYuktaNagarCount = (drReader["GatividhiYuktaNagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GatividhiYuktaNagarCount"]));
                            bhVistaar.ShaakhaaYuktaNagarCountGraamin = (drReader["ShaakhaaYuktaNagarCountGraamin"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaYuktaNagarCountGraamin"]));
                            bhVistaar.SaaptaahikYuktaNagarCountGraamin = (drReader["SaaptaahikYuktaNagarCountGraamin"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikYuktaNagarCountGraamin"]));
                            bhVistaar.MandaliYuktaNagarCountGraamin = (drReader["MandaliYuktaNagarCountGraamin"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandaliYuktaNagarCountGraamin"]));
                            bhVistaar.GatividhiYuktaNagarCountGraamin = (drReader["GatividhiYuktaNagarCountGraamin"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GatividhiYuktaNagarCountGraamin"]));

                            bhVistaar.ShaakhaaYuktaNagarCountShahari = (drReader["ShaakhaaYuktaNagarCountShahari"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaYuktaNagarCountShahari"]));
                            bhVistaar.SaaptaahikYuktaNagarCountShahari = (drReader["SaaptaahikYuktaNagarCountShahari"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikYuktaNagarCountShahari"]));
                            bhVistaar.MandaliYuktaNagarCountShahari = (drReader["MandaliYuktaNagarCountShahari"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandaliYuktaNagarCountShahari"]));
                            bhVistaar.GatividhiYuktaNagarCountShahari = (drReader["GatividhiYuktaNagarCountShahari"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GatividhiYuktaNagarCountShahari"]));

                            bhVistaar.ShaakhaaYuktaShaharCount = (drReader["ShaakhaaYuktaShaharCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaYuktaShaharCount"]));
                            bhVistaar.SaaptaahikYuktaShaharCount = (drReader["SaaptaahikYuktaShaharCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikYuktaShaharCount"]));
                            bhVistaar.MandaliYuktaShaharCount = (drReader["MandaliYuktaShaharCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandaliYuktaShaharCount"]));
                            bhVistaar.GatividhiYuktaShaharCount = (drReader["GatividhiYuktaShaharCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GatividhiYuktaShaharCount"]));

                            bhVistaar.ShaakhaaYuktaMandalCount = (drReader["ShaakhaaYuktaMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaYuktaMandalCount"]));
                            bhVistaar.SaaptaahikYuktaMandalCount = (drReader["SaaptaahikYuktaMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikYuktaMandalCount"]));
                            bhVistaar.MandaliYuktaMandalCount = (drReader["MandaliYuktaMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandaliYuktaMandalCount"]));
                            bhVistaar.GatividhiYuktaMandalCount = (drReader["GatividhiYuktaMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GatividhiYuktaMandalCount"]));

                            bhVistaar.ShaakhaaYuktaGraamCount = (drReader["ShaakhaaYuktaGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaYuktaGraamCount"]));
                            bhVistaar.SaaptaahikYuktaGraamCount = (drReader["SaaptaahikYuktaGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikYuktaGraamCount"]));
                            bhVistaar.MandaliYuktaGraamCount = (drReader["MandaliYuktaGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandaliYuktaGraamCount"]));
                            bhVistaar.GatividhiYuktaGraamCount = (drReader["GatividhiYuktaGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GatividhiYuktaGraamCount"]));

                            bhVistaar.ShaakhaaYuktaVastiCount = (drReader["ShaakhaaYuktaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaYuktaVastiCount"]));
                            bhVistaar.SaaptaahikYuktaVastiCount = (drReader["SaaptaahikYuktaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikYuktaVastiCount"]));
                            bhVistaar.MandaliYuktaVastiCount = (drReader["MandaliYuktaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MandaliYuktaVastiCount"]));
                            bhVistaar.GatividhiYuktaVastiCount = (drReader["GatividhiYuktaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GatividhiYuktaVastiCount"]));
                        }
                        homeScreenData.BhaugolikVistaarData = bhVistaar;
                        #endregion

                        #region Yesterday Vrutta Praant
                        List<ShaakhaaCountByVayogat> svListPraant = new List<ShaakhaaCountByVayogat>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            ShaakhaaCountByVayogat svObject = new ShaakhaaCountByVayogat();
                            svObject.VayogatID = Convert.ToInt32(drReader["VayogatID"]);
                            svObject.VayogatCode = drReader["VayogatCode"].ToString();
                            svObject.ShaakhaaCount = (drReader["ShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaCount"]));
                            svObject.SaaptaahikCount = (drReader["SaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikCount"]));
                            svListPraant.Add(svObject);
                        }
                        homeScreenData.ListYesterdayPraantShaakhaaCountByVayogat = svListPraant;
                        #endregion

                        #region Sankalp Data
                        List<SankalpitShaakhaaBySankalpAadhaar> lstSankalpByAadhaar = new List<SankalpitShaakhaaBySankalpAadhaar>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SankalpitShaakhaaBySankalpAadhaar svObject = new SankalpitShaakhaaBySankalpAadhaar();
                            svObject.VayogatID = Convert.ToInt32(drReader["VayogatID"]);
                            svObject.VayogatCode = drReader["VayogatCode"].ToString();
                            svObject.SankalpAadhaar = drReader["SankalpAadhaar"].ToString();
                            svObject.SankalpitShaakhaaCount = (drReader["SankalpitShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpitShaakhaaCount"]));
                            svObject.SankalpitSaaptaahikCount = (drReader["SankalpitSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpitSaaptaahikCount"]));
                            svObject.SankalpitMasikMilankCount = (drReader["SankalpitMasikMilankCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpitMasikMilankCount"]));
                            svObject.SankalpitSanghaMandalikCount = (drReader["SankalpitSanghaMandalikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpitSanghaMandalikCount"]));
                            lstSankalpByAadhaar.Add(svObject);
                        }
                        homeScreenData.ListSankalpByAadhaar = lstSankalpByAadhaar;
                        #endregion

                        #region AppVersion
                        List<AppVersionBALwcf> appVersions = new List<AppVersionBALwcf>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            AppVersionBALwcf obj = new AppVersionBALwcf();
                            obj.VersionNumber = drReader["VersionNumber"].ToString();
                            obj.BuildNumber = drReader["BuildNumber"].ToString();
                            appVersions.Add(obj);
                        }
                        homeScreenData.AppVersion = appVersions;
                        #endregion

                        #region Yesterday Vrutta Summary
                        List<YesterdayVruttaSummary> lstYesterdaySummary = new List<YesterdayVruttaSummary>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            YesterdayVruttaSummary objYesterdaySummary = new YesterdayVruttaSummary();
                            objYesterdaySummary.GeoUnitID = Convert.ToInt32(drReader["GeoUnitID"]);
                            objYesterdaySummary.GeoUnitName = drReader["GeoUnitName"].ToString();
                            objYesterdaySummary.VayogatID = (drReader["VayogatID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VayogatID"]));
                            objYesterdaySummary.VayogatCode = drReader["VayogatCode"].ToString();
                            objYesterdaySummary.ShaakhaaCount = (drReader["ShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaCount"]));
                            objYesterdaySummary.SaaptaahikCount = (drReader["SaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikCount"]));
                            objYesterdaySummary.MilanMandaliCount = (drReader["MilanMandaliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MilanMandaliCount"]));
                            lstYesterdaySummary.Add(objYesterdaySummary);
                        }
                        homeScreenData.ListYesterdayVruttaSummary = lstYesterdaySummary;
                        #endregion
                    }
                    return homeScreenData;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static void ResetAppPassword(Int32 swayamsevakID)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spResetAppPassword";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iSwayamsevakID", swayamsevakID);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                throw e;
            }


        }

        #region Annual Baithak
        public static List<AnnualBaithakShaakhaaVruttaBALwcf> GetAnnualBaithakShaakhaaVruttaForApp(
            Int32? appUserID, Int32? shaharID, Int32? nagarID, Int32? baithakTypeID, Int32? geoUnitID, Int32? LocId, string type)
        {
            List<AnnualBaithakShaakhaaVruttaBALwcf> lstShaakhaaVrutta = new List<AnnualBaithakShaakhaaVruttaBALwcf>();
            AnnualBaithakShaakhaaVruttaBALwcf obj;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetAnnualBaithakShaakhaaVruttaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iShaharID", shaharID);
                    cmd.Parameters.AddWithValue("@iNagarID", nagarID);
                    cmd.Parameters.AddWithValue("@iBaithakTypeID", baithakTypeID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@locid", LocId);
                    cmd.Parameters.AddWithValue("@type", type);


                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            obj = new AnnualBaithakShaakhaaVruttaBALwcf();
                            obj.AnnualBaithakShaakhaaVruttaID = (drReader["AnnualBaithakShaakhaaVruttaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnnualBaithakShaakhaaVruttaID"]));
                            obj.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            obj.GeoUnitName = drReader["GeoUnitName"].ToString();
                            obj.AnnualBaithakTypeID = (drReader["AnnualBaithakTypeID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnnualBaithakTypeID"]));
                            obj.AnnualBaithakTypeCode = drReader["AnnualBaithakTypeCode"].ToString();
                            obj.FrequencyID = (drReader["FrequencyID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["FrequencyID"]));
                            obj.FrequencyCode = drReader["FrequencyCode"].ToString();
                            obj.VayogatID = (drReader["VayogatID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VayogatID"]));
                            obj.VayogatCode = drReader["VayogatCode"].ToString();
                            obj.ConductingDayCount = (drReader["ConductingDayCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ConductingDayCount"]));
                            obj.BaalAverage = (drReader["BaalAverage"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BaalAverage"]));
                            obj.TarunVidyaarthiAverage = (drReader["TarunVidyaarthiAverage"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVidyaarthiAverage"]));
                            obj.TarunVyavasaayeeAverage = (drReader["TarunVyavasaayeeAverage"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVyavasaayeeAverage"]));
                            obj.ProudhVyavasaayeeAverage = (drReader["ProudhVyavasaayeeAverage"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ProudhVyavasaayeeAverage"]));
                            obj.VaarshikotsavMonth = (drReader["VaarshikotsavMonth"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VaarshikotsavMonth"]));
                            obj.IsSewaVastiDefined = (drReader["IsSewaVastiDefined"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsSewaVastiDefined"]));
                            obj.SewaVastiSamparkCount = (drReader["SewaVastiSamparkCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaVastiSamparkCount"]));
                            obj.IsSewaKaaryakartaaDefined = (drReader["IsSewaKaaryakartaaDefined"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsSewaKaaryakartaaDefined"]));
                            obj.SewaUpakramCount = (drReader["SewaUpakramCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaUpakramCount"]));
                            obj.AnyaUpakramCount = (drReader["AnyaUpakramCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnyaUpakramCount"]));
                            obj.PraathamikCount = (drReader["PraathamikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraathamikCount"]));
                            obj.PraathamikSakriyaCount = (drReader["PraathamikSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraathamikSakriyaCount"]));
                            obj.PrathamGeneralCount = (drReader["PrathamGeneralCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamGeneralCount"]));
                            obj.PrathamGeneralSakriyaCount = (drReader["PrathamGeneralSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamGeneralSakriyaCount"]));
                            obj.PrathamSpecialCount = (drReader["PrathamSpecialCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamSpecialCount"]));
                            obj.PrathamSpecialSakriyaCount = (drReader["PrathamSpecialSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamSpecialSakriyaCount"]));
                            obj.DwitiyaGeneralCount = (drReader["DwitiyaGeneralCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaGeneralCount"]));
                            obj.DwitiyaGeneralSakriyaCount = (drReader["DwitiyaGeneralSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaGeneralSakriyaCount"]));
                            obj.DwitiyaSpecialCount = (drReader["DwitiyaSpecialCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaSpecialCount"]));
                            obj.DwitiyaSpecialSakriyaCount = (drReader["DwitiyaSpecialSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaSpecialSakriyaCount"]));
                            obj.TrutiyaGeneralCount = (drReader["TrutiyaGeneralCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaGeneralCount"]));
                            obj.TrutiyaGeneralSakriyaCount = (drReader["TrutiyaGeneralSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaGeneralSakriyaCount"]));
                            obj.TrutiyaSpecialCount = (drReader["TrutiyaSpecialCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaSpecialCount"]));
                            obj.TrutiyaSpecialSakriyaCount = (drReader["TrutiyaSpecialSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaSpecialSakriyaCount"]));
                            obj.IsShaakhaaToli = (drReader["IsShaakhaaToli"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsShaakhaaToli"]));
                            obj.IsShaakhaaPaalak = (drReader["IsShaakhaaPaalak"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsShaakhaaPaalak"]));
                            obj.IsSadhyaSuruAahe = (drReader["IsSadhyaSuruAahe"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["IsSadhyaSuruAahe"]));
                            obj.ShishuAverage = (drReader["ShishuAverage"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShishuAverage"]));
                            obj.ShaakhaaToliBaithakCount = (drReader["ShaakhaaToliBaithakCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaToliBaithakCount"]));
                            obj.PatSankhyaa = (drReader["PatSankhyaa"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PatSankhyaa"]));
                            obj.SanghaDaayitvawaanSwCount = (drReader["SanghaDaayitvawaanSwCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SanghaDaayitvawaanSwCount"]));
                            obj.PreritSansthaaSangathanDaayitvawaanSwCount = (drReader["PreritSansthaaSangathanDaayitvawaanSwCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PreritSansthaaSangathanDaayitvawaanSwCount"]));
                            obj.GatividhiDaayitvawaanSwCount = (drReader["GatividhiDaayitvawaanSwCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GatividhiDaayitvawaanSwCount"]));
                            obj.AayaamDaayitvawaanSwCount = (drReader["AayaamDaayitvawaanSwCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AayaamDaayitvawaanSwCount"]));
                            obj.SociallyActiveSwCount = (drReader["SociallyActiveSwCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SociallyActiveSwCount"]));
                            obj.ShishuAverage = (drReader["ShishuAverage"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShishuAverage"]));
                            obj.IsVaarshikNiyojanDone = (drReader["IsVaarshikNiyojanDone"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsVaarshikNiyojanDone"]));
                            obj.ShaakhaaToliBaithakCount = (drReader["ShaakhaaToliBaithakCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaToliBaithakCount"]));
                            obj.VaartaapatraCount = (drReader["VaartaapatraCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VaartaapatraCount"]));


                            obj.ParentPraantID = drReader["ParentPraantID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentPraantID"]) : 0;
                            obj.ParentMahaanagarID = drReader["ParentMahaanagarID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentMahaanagarID"]) : 0;
                            obj.ParentVibhaagID = drReader["ParentVibhaagID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentVibhaagID"]) : 0;
                            obj.ParentBhaagID = drReader["ParentBhaagID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentBhaagID"]) : 0;
                            obj.ParentNagarID = drReader["ParentNagarID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentNagarID"]) : 0;
                            obj.ParentShaharID = drReader["ParentShaharID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentShaharID"]) : 0;
                            obj.ParentMandalID = drReader["ParentMandalID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentMandalID"]) : 0;
                            obj.ParentGraamID = drReader["ParentGraamID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentGraamID"]) : 0;
                            obj.ParentVastiID = drReader["ParentVastiID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentVastiID"]) : 0;


                            obj.PrantName = drReader["PrantName"] != DBNull.Value ? drReader["PrantName"].ToString() : "";
                            obj.MahaanagarName = drReader["MahaanagarName"] != DBNull.Value ? drReader["MahaanagarName"].ToString() : "";
                            obj.VibhaagName = drReader["VibhaagName"] != DBNull.Value ? drReader["VibhaagName"].ToString() : "";
                            obj.BhaagName = drReader["BhaagName"] != DBNull.Value ? drReader["BhaagName"].ToString() : "";
                            obj.ShaharName = drReader["ShaharName"] != DBNull.Value ? drReader["ShaharName"].ToString() : "";
                            obj.NagarName = drReader["NagarName"] != DBNull.Value ? drReader["NagarName"].ToString() : "";
                            obj.MandalName = drReader["MandalName"] != DBNull.Value ? drReader["MandalName"].ToString() : "";
                            obj.GraamName = drReader["GraamName"] != DBNull.Value ? drReader["GraamName"].ToString() : "";
                            obj.VastiName = drReader["VastiName"] != DBNull.Value ? drReader["VastiName"].ToString() : "";
                            obj.SewaDivasKitiVela = drReader["SewaDivasKitiVela"] != DBNull.Value ? Convert.ToInt32(drReader["SewaDivasKitiVela"]) : 0;


                            lstShaakhaaVrutta.Add(obj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstShaakhaaVrutta;
        }
        public static Int32 SaveAnnualBaithakShaakhaaVruttaForApp(Int32? appUserID,
           Int32? annualBaithakShaakhaaVruttaID, Int32? geoUnitID, Int32? annualBaithakTypeID,
           Int32? conductingDayCount, Int32? baalAverage, Int32? tarunVidyaarthiAverage, Int32? tarunVyavasaayeeAverage,
           Int32? proudhVyavasaayeeAverage, Int32? vaarshikotsavMonth, Boolean? isSewaVastiDefined, Int32? sewaVastiSamparkCount,
           Boolean? isSewaKaaryakartaaDefined, Int32? sewaUpakramCount, Int32? anyaUpakramCount, Int32? praathamikCount,
           Int32? praathamikSakriyaCount, Int32? prathamGeneralCount, Int32? prathamGeneralSakriyaCount, Int32? prathamSpecialCount,
           Int32? prathamSpecialSakriyaCount, Int32? dwitiyaGeneralCount, Int32? dwitiyaGeneralSakriyaCount,
           Int32? dwitiyaSpecialCount, Int32? dwitiyaSpecialSakriyaCount, Int32? trutiyaGeneralCount, Int32? trutiyaGeneralSakriyaCount,
           Int32? trutiyaSpecialCount, Int32? trutiyaSpecialSakriyaCount, Boolean? isShaakhaaToli,
           Boolean? isShaakhaaPaalak, Int32? modifiedBy, Int32? ShishuAverage, Int32? ShaakhaaToliBaithakCount, Boolean? IsSadhyaSuruAahe,
              Int32? PatSankhyaa, Int32? SanghaDaayitvawaanSwCount,
                        Int32? PreritSansthaaSangathanDaayitvawaanSwCount, Int32? GatividhiDaayitvawaanSwCount,
                        Int32? AayaamDaayitvawaanSwCount, Int32? SociallyActiveSwCount,
                        Boolean? IsVaarshikNiyojanDone, Int32? VaartaapatraCount, Int32? SewaDivasKitiVela)
        {
            Int32 oAbShaakhaaVruttaID = (Int32)annualBaithakShaakhaaVruttaID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveAnnualBaithakShaakhaaVruttaForApp";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iAnnualBaithakShaakhaaVruttaID", annualBaithakShaakhaaVruttaID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@IAnnualBaithakTypeID", annualBaithakTypeID);
                    cmd.Parameters.AddWithValue("@iConductingDayCount", conductingDayCount);
                    cmd.Parameters.AddWithValue("@iBaalAverage", baalAverage);
                    cmd.Parameters.AddWithValue("@iTarunVidyaarthiAverage", tarunVidyaarthiAverage);
                    cmd.Parameters.AddWithValue("@iTarunVyavasaayeeAverage", tarunVyavasaayeeAverage);
                    cmd.Parameters.AddWithValue("@iProudhVyavasaayeeAverage", proudhVyavasaayeeAverage);
                    cmd.Parameters.AddWithValue("@iVaarshikotsavMonth", vaarshikotsavMonth);
                    cmd.Parameters.AddWithValue("@iIsSewaVastiDefined", isSewaVastiDefined);
                    cmd.Parameters.AddWithValue("@iSewaVastiSamparkCount", sewaVastiSamparkCount);
                    cmd.Parameters.AddWithValue("@iIsSewaKaaryakartaaDefined", isSewaKaaryakartaaDefined);
                    cmd.Parameters.AddWithValue("@iSewaUpakramCount", sewaUpakramCount);
                    cmd.Parameters.AddWithValue("@iAnyaUpakramCount", anyaUpakramCount);
                    cmd.Parameters.AddWithValue("@iPraathamikCount", praathamikCount);
                    cmd.Parameters.AddWithValue("@iPraathamikSakriyaCount", praathamikSakriyaCount);
                    cmd.Parameters.AddWithValue("@iPrathamGeneralCount", prathamGeneralCount);
                    cmd.Parameters.AddWithValue("@iPrathamGeneralSakriyaCount", prathamGeneralSakriyaCount);
                    cmd.Parameters.AddWithValue("@iPrathamSpecialCount", prathamSpecialCount);
                    cmd.Parameters.AddWithValue("@iPrathamSpecialSakriyaCount", prathamSpecialSakriyaCount);
                    cmd.Parameters.AddWithValue("@iDwitiyaGeneralCount", dwitiyaGeneralCount);
                    cmd.Parameters.AddWithValue("@iDwitiyaGeneralSakriyaCount", dwitiyaGeneralSakriyaCount);
                    cmd.Parameters.AddWithValue("@iDwitiyaSpecialCount", dwitiyaSpecialCount);
                    cmd.Parameters.AddWithValue("@iDwitiyaSpecialSakriyaCount", dwitiyaSpecialSakriyaCount);
                    cmd.Parameters.AddWithValue("@iTrutiyaGeneralCount", trutiyaGeneralCount);
                    cmd.Parameters.AddWithValue("@iTrutiyaGeneralSakriyaCount", trutiyaGeneralSakriyaCount);
                    cmd.Parameters.AddWithValue("@iTrutiyaSpecialCount", trutiyaSpecialCount);
                    cmd.Parameters.AddWithValue("@iTrutiyaSpecialSakriyaCount", trutiyaSpecialSakriyaCount);
                    cmd.Parameters.AddWithValue("@iIsShaakhaaToli", isShaakhaaToli);
                    cmd.Parameters.AddWithValue("@iIsShaakhaaPaalak", isShaakhaaPaalak);
                    cmd.Parameters.AddWithValue("@iPatSankhyaa", PatSankhyaa);
                    cmd.Parameters.AddWithValue("@iSanghaDaayitvawaanSwCount", SanghaDaayitvawaanSwCount);
                    cmd.Parameters.AddWithValue("@iPreritSansthaaSangathanDaayitvawaanSwCount", PreritSansthaaSangathanDaayitvawaanSwCount);

                    cmd.Parameters.AddWithValue("@iGatividhiDaayitvawaanSwCount", GatividhiDaayitvawaanSwCount);

                    cmd.Parameters.AddWithValue("@iAayaamDaayitvawaanSwCount", AayaamDaayitvawaanSwCount);

                    cmd.Parameters.AddWithValue("@iSociallyActiveSwCount", SociallyActiveSwCount);

                    cmd.Parameters.AddWithValue("@iIsVaarshikNiyojanDone", IsVaarshikNiyojanDone);

                    cmd.Parameters.AddWithValue("@iVaartaapatraCount", VaartaapatraCount);

                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);
                    cmd.Parameters.AddWithValue("@oAbShaakhaaVruttaID", 0);
                    cmd.Parameters.AddWithValue("@IsSadhyaSuruAahe", IsSadhyaSuruAahe);
                    cmd.Parameters.AddWithValue("@iShishuAverage", ShishuAverage);
                    cmd.Parameters.AddWithValue("@iShaakhaaToliBaithakCount", ShaakhaaToliBaithakCount);
                    cmd.Parameters.AddWithValue("@SewaDivasKitiVela", SewaDivasKitiVela);
                    cmd.Parameters["@oAbShaakhaaVruttaID"].Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();
                    oAbShaakhaaVruttaID = Convert.ToInt32(cmd.Parameters["@oAbShaakhaaVruttaID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oAbShaakhaaVruttaID;
        }

        public static List<AnnualBaithakShaakhaaViheenVruttaBALwcf> GetAnnualBaithakShaakhaaViheenVruttaForApp(
            Int32? appUserID, Int32? shaharID, Int32? nagarID, Int32? baithakTypeID, Int32? geoUnitID)
        {
            List<AnnualBaithakShaakhaaViheenVruttaBALwcf> lstShaakhaaViheenVrutta = new List<AnnualBaithakShaakhaaViheenVruttaBALwcf>();
            AnnualBaithakShaakhaaViheenVruttaBALwcf obj;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetAnnualBaithakShaakhaaViheenVruttaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iShaharID", shaharID);
                    cmd.Parameters.AddWithValue("@iNagarID", nagarID);
                    cmd.Parameters.AddWithValue("@iBaithakTypeID", baithakTypeID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            obj = new AnnualBaithakShaakhaaViheenVruttaBALwcf();
                            obj.AnnualBaithakShaakhaaViheenVruttaID = (drReader["AnnualBaithakShaakhaaViheenVruttaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnnualBaithakShaakhaaViheenVruttaID"]));
                            obj.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            obj.GeoUnitName = drReader["GeoUnitName"].ToString();
                            obj.AnnualBaithakTypeID = (drReader["AnnualBaithakTypeID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnnualBaithakTypeID"]));
                            obj.AnnualBaithakTypeCode = drReader["AnnualBaithakTypeCode"].ToString();
                            obj.IsShaakhaaInPast = (drReader["IsShaakhaaInPast"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsShaakhaaInPast"]));
                            obj.IsSaaptaahikInPast = (drReader["IsSaaptaahikInPast"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsSaaptaahikInPast"]));
                            obj.IsMandaliInPast = (drReader["IsMandaliInPast"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsMandaliInPast"]));
                            obj.PraathamikCount = (drReader["PraathamikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraathamikCount"]));
                            obj.PraathamikSakriyaCount = (drReader["PraathamikSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraathamikSakriyaCount"]));
                            obj.PrathamGeneralCount = (drReader["PrathamGeneralCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamGeneralCount"]));
                            obj.PrathamGeneralSakriyaCount = (drReader["PrathamGeneralSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamGeneralSakriyaCount"]));
                            obj.PrathamSpecialCount = (drReader["PrathamSpecialCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamSpecialCount"]));
                            obj.PrathamSpecialSakriyaCount = (drReader["PrathamSpecialSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamSpecialSakriyaCount"]));
                            obj.DwitiyaGeneralCount = (drReader["DwitiyaGeneralCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaGeneralCount"]));
                            obj.DwitiyaGeneralSakriyaCount = (drReader["DwitiyaGeneralSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaGeneralSakriyaCount"]));
                            obj.DwitiyaSpecialCount = (drReader["DwitiyaSpecialCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaSpecialCount"]));
                            obj.DwitiyaSpecialSakriyaCount = (drReader["DwitiyaSpecialSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaSpecialSakriyaCount"]));
                            obj.TrutiyaGeneralCount = (drReader["TrutiyaGeneralCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaGeneralCount"]));
                            obj.TrutiyaGeneralSakriyaCount = (drReader["TrutiyaGeneralSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaGeneralSakriyaCount"]));
                            obj.TrutiyaSpecialCount = (drReader["TrutiyaSpecialCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaSpecialCount"]));
                            obj.TrutiyaSpecialSakriyaCount = (drReader["TrutiyaSpecialSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaSpecialSakriyaCount"]));

                            lstShaakhaaViheenVrutta.Add(obj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstShaakhaaViheenVrutta;
        }
        public static Int32 SaveAnnualBaithakShaakhaaViheenVruttaForApp(Int32? appUserID,
            Int32? annualBaithakShaakhaaViheenVruttaID, Int32? praantID, Int32? geoUnitID, Int32? annualBaithakTypeID,
            Boolean? isShaakhaaInPast, Boolean? isSaaptaahikInPast, Boolean? isMandaliInPast, Int32? praathamikCount,
            Int32? praathamikSakriyaCount, Int32? prathamGeneralCount, Int32? prathamGeneralSakriyaCount,
            Int32? prathamSpecialCount, Int32? prathamSpecialSakriyaCount, Int32? dwitiyaGeneralCount,
            Int32? dwitiyaGeneralSakriyaCount, Int32? dwitiyaSpecialCount, Int32? dwitiyaSpecialSakriyaCount,
            Int32? trutiyaGeneralCount, Int32? trutiyaGeneralSakriyaCount, Int32? trutiyaSpecialCount,
            Int32? trutiyaSpecialSakriyaCount, Int32? modifiedBy)
        {
            Int32 oAbShaakhaaViheenVruttaID = (Int32)annualBaithakShaakhaaViheenVruttaID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveAnnualBaithakShaakhaaViheenVruttaForApp";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iAnnualBaithakShaakhaaViheenVruttaID", annualBaithakShaakhaaViheenVruttaID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@IAnnualBaithakTypeID", annualBaithakTypeID);
                    cmd.Parameters.AddWithValue("@iIsShaakhaaInPast", isShaakhaaInPast);
                    cmd.Parameters.AddWithValue("@iIsSaaptaahikInPast", isSaaptaahikInPast);
                    cmd.Parameters.AddWithValue("@iIsMandaliInPast", isMandaliInPast);
                    cmd.Parameters.AddWithValue("@iPraathamikCount", praathamikCount);
                    cmd.Parameters.AddWithValue("@iPraathamikSakriyaCount", praathamikSakriyaCount);
                    cmd.Parameters.AddWithValue("@iPrathamGeneralCount", prathamGeneralCount);
                    cmd.Parameters.AddWithValue("@iPrathamGeneralSakriyaCount", prathamGeneralSakriyaCount);
                    cmd.Parameters.AddWithValue("@iPrathamSpecialCount", prathamSpecialCount);
                    cmd.Parameters.AddWithValue("@iPrathamSpecialSakriyaCount", prathamSpecialSakriyaCount);
                    cmd.Parameters.AddWithValue("@iDwitiyaGeneralCount", dwitiyaGeneralCount);
                    cmd.Parameters.AddWithValue("@iDwitiyaGeneralSakriyaCount", dwitiyaGeneralSakriyaCount);
                    cmd.Parameters.AddWithValue("@iDwitiyaSpecialCount", dwitiyaSpecialCount);
                    cmd.Parameters.AddWithValue("@iDwitiyaSpecialSakriyaCount", dwitiyaSpecialSakriyaCount);
                    cmd.Parameters.AddWithValue("@iTrutiyaGeneralCount", trutiyaGeneralCount);
                    cmd.Parameters.AddWithValue("@iTrutiyaGeneralSakriyaCount", trutiyaGeneralSakriyaCount);
                    cmd.Parameters.AddWithValue("@iTrutiyaSpecialCount", trutiyaSpecialCount);
                    cmd.Parameters.AddWithValue("@iTrutiyaSpecialSakriyaCount", trutiyaSpecialSakriyaCount);

                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oAbShaakhaaViheenVruttaID", 0);
                    cmd.Parameters["@oAbShaakhaaViheenVruttaID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oAbShaakhaaViheenVruttaID = Convert.ToInt32(cmd.Parameters["@oAbShaakhaaViheenVruttaID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oAbShaakhaaViheenVruttaID;
        }
        public static List<AnnualBaithakMukhyaMaargVruttaBALwcf> GetAnnualBaithakMukhyaMaargVruttaForApp(
            Int32? appUserID, Int32? shaharID, Int32? nagarID, Int32? baithakTypeID, Int32? geoUnitID)
        {
            List<AnnualBaithakMukhyaMaargVruttaBALwcf> lstMukhyaMaargVrutta = new List<AnnualBaithakMukhyaMaargVruttaBALwcf>();
            AnnualBaithakMukhyaMaargVruttaBALwcf obj;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetAnnualBaithakMukhyaMaargVruttaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iShaharID", shaharID);
                    cmd.Parameters.AddWithValue("@iNagarID", nagarID);
                    cmd.Parameters.AddWithValue("@iBaithakTypeID", baithakTypeID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            obj = new AnnualBaithakMukhyaMaargVruttaBALwcf();
                            obj.AnnualBaithakMukhyaMaargVruttaID = (drReader["AnnualBaithakMukhyaMaargVruttaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnnualBaithakMukhyaMaargVruttaID"]));
                            obj.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            obj.GeoUnitName = drReader["GeoUnitName"].ToString();
                            obj.MukhyaMaargName = drReader["MukhyaMaargName"].ToString();
                            obj.AnnualBaithakTypeID = (drReader["AnnualBaithakTypeID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnnualBaithakTypeID"]));
                            obj.AnnualBaithakTypeCode = drReader["AnnualBaithakTypeCode"].ToString();
                            obj.ShaakhaaCount = (drReader["ShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaCount"]));
                            obj.SaaptaahikCount = (drReader["SaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikCount"]));
                            obj.MaasikCount = (drReader["MaasikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaasikCount"]));
                            obj.GraamPramukhName = drReader["GraamPramukhName"].ToString();

                            lstMukhyaMaargVrutta.Add(obj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstMukhyaMaargVrutta;
        }
        public static Int32 SaveAnnualBaithakMukhyaMaargVruttaForApp(Int32? appUserID,
           Int32? annualBaithakMukhyaMaargVruttaID, Int32? praantID, Int32? geoUnitID, Int32? annualBaithakTypeID,
           Int32? shaakhaaCount, Int32? saaptaahikCount, Int32? maasikCount, String graamPramukhName,
           Int32? modifiedBy)
        {
            Int32 oAbMukhyaMaargVruttaID = (Int32)annualBaithakMukhyaMaargVruttaID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveAnnualBaithakMukhyaMaargVruttaForApp";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iAnnualBaithakMukhyaMaargVruttaID", annualBaithakMukhyaMaargVruttaID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@IAnnualBaithakTypeID", annualBaithakTypeID);
                    cmd.Parameters.AddWithValue("@iShaakhaaCount", shaakhaaCount);
                    cmd.Parameters.AddWithValue("@iSaaptaahikCount", saaptaahikCount);
                    cmd.Parameters.AddWithValue("@iMaasikCount", maasikCount);
                    cmd.Parameters.AddWithValue("@igraamPramukhName", graamPramukhName);

                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oAbMukhyaMaargVruttaID", 0);
                    cmd.Parameters["@oAbMukhyaMaargVruttaID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oAbMukhyaMaargVruttaID = Convert.ToInt32(cmd.Parameters["@oAbMukhyaMaargVruttaID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oAbMukhyaMaargVruttaID;
        }

        public static List<AnnualBaithakGraamVikasVruttaBALwcf> GetAnnualBaithakGraamVikasVruttaForApp(
            Int32? appUserID, Int32? shaharID, Int32? nagarID, Int32? baithakTypeID, Int32? geoUnitID)
        {
            List<AnnualBaithakGraamVikasVruttaBALwcf> lstGraamVikasVrutta = new List<AnnualBaithakGraamVikasVruttaBALwcf>();
            AnnualBaithakGraamVikasVruttaBALwcf obj;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetAnnualBaithakGraamVikasVruttaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iShaharID", shaharID);
                    cmd.Parameters.AddWithValue("@iNagarID", nagarID);
                    cmd.Parameters.AddWithValue("@iBaithakTypeID", baithakTypeID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            obj = new AnnualBaithakGraamVikasVruttaBALwcf();
                            obj.AnnualBaithakGraamVikasVruttaID = (drReader["AnnualBaithakGraamVikasVruttaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnnualBaithakGraamVikasVruttaID"]));
                            obj.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            obj.GeoUnitName = drReader["GeoUnitName"].ToString();
                            obj.AnnualBaithakTypeID = (drReader["AnnualBaithakTypeID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnnualBaithakTypeID"]));
                            obj.AnnualBaithakTypeCode = drReader["AnnualBaithakTypeCode"].ToString();
                            obj.IsUdayGraam = (drReader["IsUdayGraam"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsUdayGraam"]));
                            obj.IsPrabhaatGraam = (drReader["IsPrabhaatGraam"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsPrabhaatGraam"]));

                            lstGraamVikasVrutta.Add(obj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstGraamVikasVrutta;
        }

        public static Int32 SaveAnnualBaithakGraamVikasVruttaForApp(Int32? appUserID,
            Int32? annualBaithakGraamVikasVruttaID, Int32? praantID, Int32? geoUnitID, Int32? annualBaithakTypeID,
            Boolean? isUdayGraam, Boolean? isPrabhaatGraam, Int32? modifiedBy)
        {
            Int32 oAbGraamVikasVruttaID = (Int32)annualBaithakGraamVikasVruttaID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveAnnualBaithakGraamVikasVruttaForApp";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iAnnualBaithakGraamVikasVruttaID", annualBaithakGraamVikasVruttaID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@IAnnualBaithakTypeID", annualBaithakTypeID);
                    cmd.Parameters.AddWithValue("@iIsUdayGraam", isUdayGraam);
                    cmd.Parameters.AddWithValue("@iIsPrabhaatGraam", isPrabhaatGraam);

                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oAbGraamVikasVruttaID", 0);
                    cmd.Parameters["@oAbGraamVikasVruttaID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oAbGraamVikasVruttaID = Convert.ToInt32(cmd.Parameters["@oAbGraamVikasVruttaID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oAbGraamVikasVruttaID;
        }

        public static AnnualBaithakNagarVruttaBALwcf GetAnnualBaithakNagarVruttaForApp(
            Int32? appUserID, Int32? nagarID, Int32? baithakTypeID)
        {
            AnnualBaithakNagarVruttaBALwcf obj = new AnnualBaithakNagarVruttaBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetAnnualBaithakNagarVruttaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iNagarID", nagarID);
                    cmd.Parameters.AddWithValue("@iBaithakTypeID", baithakTypeID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            obj = new AnnualBaithakNagarVruttaBALwcf();
                            obj.AnnualBaithakNagarVruttaID = (drReader["AnnualBaithakNagarVruttaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnnualBaithakNagarVruttaID"]));
                            obj.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            obj.GeoUnitName = drReader["GeoUnitName"].ToString();
                            obj.AnnualBaithakTypeID = (drReader["AnnualBaithakTypeID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnnualBaithakTypeID"]));
                            obj.AnnualBaithakTypeCode = drReader["AnnualBaithakTypeCode"].ToString();
                            obj.SewaVastiCount = (drReader["SewaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaVastiCount"]));
                            obj.ShaakhaaYuktaSewaVastiCount = (drReader["ShaakhaaYuktaSewaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaYuktaSewaVastiCount"]));
                            obj.SewaKaaryaYuktaSewaVastiCount = (drReader["SewaKaaryaYuktaSewaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaKaaryaYuktaSewaVastiCount"]));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return obj;
        }

        public static Int32 SaveAnnualBaithakNagarVruttaForApp(Int32? appUserID,
            Int32? annualBaithakNagarVruttaID, Int32? praantID, Int32? geoUnitID, Int32? annualBaithakTypeID,
            Int32? sewaVastiCount, Int32? shaakhaaYuktaSewaVastiCount, Int32? sewaKaaryaYuktaSewaVastiCount,
            Int32? modifiedBy)
        {
            Int32 oAbNagarVruttaID = (Int32)annualBaithakNagarVruttaID;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveAnnualBaithakNagarVruttaForApp";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iAnnualBaithakNagarVruttaID", annualBaithakNagarVruttaID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);
                    cmd.Parameters.AddWithValue("@IAnnualBaithakTypeID", annualBaithakTypeID);
                    cmd.Parameters.AddWithValue("@iSewaVastiCount", sewaVastiCount);
                    cmd.Parameters.AddWithValue("@iShaakhaaYuktaSewaVastiCount", shaakhaaYuktaSewaVastiCount);
                    cmd.Parameters.AddWithValue("@iSewaKaaryaYuktaSewaVastiCount", sewaKaaryaYuktaSewaVastiCount);

                    cmd.Parameters.AddWithValue("@iModifiedBy", modifiedBy);

                    cmd.Parameters.AddWithValue("@oAbNagarVruttaID", 0);
                    cmd.Parameters["@oAbNagarVruttaID"].Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();
                    oAbNagarVruttaID = Convert.ToInt32(cmd.Parameters["@oAbNagarVruttaID"].Value.ToString());
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return oAbNagarVruttaID;
        }

        public static AnnualBaithakEkatritVruttaBALwcf GetAnnualBaithakEkatritVruttaForApp(
            Int32? appUserID, Int32? baithakTypeID, int? GeoUnitID)
        {
            AnnualBaithakEkatritVruttaBALwcf obj = new AnnualBaithakEkatritVruttaBALwcf();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetAnnualBaithakEkatritVruttaForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iBaithakTypeID", baithakTypeID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", GeoUnitID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            obj = new AnnualBaithakEkatritVruttaBALwcf();
                            obj.SambhagSam = (drReader["SambhagSam"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SambhagSam"]));
                            obj.VibhaagSam = (drReader["VibhaagSam"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VibhaagSam"]));
                            obj.JilhaSam = (drReader["JilhaSam"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["JilhaSam"]));
                            obj.BhaagCount = (drReader["BhaagCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BhaagCount"]));
                            obj.NagarCount = (drReader["NagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["NagarCount"]));
                            obj.VastiCount = (drReader["VastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiCount"]));
                            obj.GraaminVibhaagCount = (drReader["GraaminVibhaagCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraaminVibhaagCount"]));
                            obj.GraaminJilhaCount = (drReader["GraaminJilhaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraaminJilhaCount"]));
                            obj.GraaminTaalukaaCount = (drReader["GraaminTaalukaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraaminTaalukaaCount"]));
                            obj.GraaminMandalCount = (drReader["GraaminMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraaminMandalCount"]));
                            obj.GraaminNagarCount = (drReader["GraaminNagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraaminNagarCount"]));
                            obj.GraaminVastiCount = (drReader["GraaminVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraaminVastiCount"]));
                            obj.MahaanagarShaakhaaYuktaNagarCount = (drReader["MahaanagarShaakhaaYuktaNagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MahaanagarShaakhaaYuktaNagarCount"]));
                            obj.MahaanagarSamparkYuktaNagarCount = (drReader["MahaanagarSamparkYuktaNagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MahaanagarSamparkYuktaNagarCount"]));
                            obj.MahaanagarShaakhaaYuktaVastiCount = (drReader["MahaanagarShaakhaaYuktaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MahaanagarShaakhaaYuktaVastiCount"]));
                            obj.MahaanagarSamparkYuktaVastiCount = (drReader["MahaanagarSamparkYuktaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MahaanagarSamparkYuktaVastiCount"]));
                            obj.AnyaNagarShaakhaaYuktaNagarCount = (drReader["AnyaNagarShaakhaaYuktaNagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnyaNagarShaakhaaYuktaNagarCount"]));
                            obj.AnyaNagarSamparkYuktaNagarCount = (drReader["AnyaNagarSamparkYuktaNagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnyaNagarSamparkYuktaNagarCount"]));
                            obj.AnyaNagarMinTwoShaakhaaCount = (drReader["AnyaNagarMinTwoShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnyaNagarMinTwoShaakhaaCount"]));
                            obj.AnyaNagarShaakhaaYuktaVastiCount = (drReader["AnyaNagarShaakhaaYuktaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnyaNagarShaakhaaYuktaVastiCount"]));
                            obj.AnyaNagarSamparkYuktaVastiCount = (drReader["AnyaNagarSamparkYuktaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnyaNagarSamparkYuktaVastiCount"]));
                            obj.ShaakhaaYuktaJilhaCount = (drReader["ShaakhaaYuktaJilhaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaYuktaJilhaCount"]));
                            obj.MinFiveShaakhaaJilhaKendraCount = (drReader["MinFiveShaakhaaJilhaKendraCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MinFiveShaakhaaJilhaKendraCount"]));
                            obj.ShaakhaaYuktaTaalukaaCount = (drReader["ShaakhaaYuktaTaalukaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaYuktaTaalukaaCount"]));
                            obj.ShaakhaaYuktaTaalukaaKendraCount = (drReader["ShaakhaaYuktaTaalukaaKendraCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaYuktaTaalukaaKendraCount"]));
                            obj.ShaakhaaYuktaMandalCount = (drReader["ShaakhaaYuktaMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaYuktaMandalCount"]));
                            obj.SaaptaahikYuktaMandalCount = (drReader["SaaptaahikYuktaMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikYuktaMandalCount"]));
                            obj.SamparkYuktaMandalCount = (drReader["SamparkYuktaMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SamparkYuktaMandalCount"]));
                            obj.SewaVastiCount = (drReader["SewaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaVastiCount"]));
                            obj.ShaakhaaYuktaSewaVastiCount = (drReader["ShaakhaaYuktaSewaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaYuktaSewaVastiCount"]));
                            obj.SewaKaaryaYuktaSewaVastiCount = (drReader["SewaKaaryaYuktaSewaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaKaaryaYuktaSewaVastiCount"]));
                            obj.SewaVastiSamparkShaakhaaCount = (drReader["SewaVastiSamparkShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaVastiSamparkShaakhaaCount"]));
                            obj.SewaUpakramShaakhaaCount = (drReader["SewaUpakramShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaUpakramShaakhaaCount"]));
                            obj.AnyaUpakramShaakhaaCount = (drReader["AnyaUpakramShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnyaUpakramShaakhaaCount"]));
                            obj.TotalUpakramShaakhaaCount = (drReader["TotalUpakramShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalUpakramShaakhaaCount"]));
                            obj.PraathamikPratinidhitShaakhaaCount = (drReader["PraathamikPratinidhitShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraathamikPratinidhitShaakhaaCount"]));
                            obj.PraathamikPratinidhitAnyaSthaanCount = (drReader["PraathamikPratinidhitAnyaSthaanCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraathamikPratinidhitAnyaSthaanCount"]));
                            obj.PraathamikPratinidhitTotalCount = (drReader["PraathamikPratinidhitTotalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraathamikPratinidhitTotalCount"]));
                            obj.PoornaJilhaKendraCount = (drReader["PoornaJilhaKendraCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PoornaJilhaKendraCount"]));
                            obj.PoornaJilhaCount = (drReader["PoornaJilhaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PoornaJilhaCount"]));
                            obj.PoornaTaalukaaCount = (drReader["PoornaTaalukaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PoornaTaalukaaCount"]));
                            obj.JilhaWithPoornaTaalukaaCount = (drReader["JilhaWithPoornaTaalukaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["JilhaWithPoornaTaalukaaCount"]));
                            obj.TotalTaalukaaCountOfJilhaWithPoornaTaalukaa = (drReader["TotalTaalukaaCountOfJilhaWithPoornaTaalukaa"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalTaalukaaCountOfJilhaWithPoornaTaalukaa"]));
                            obj.PoornaMandalCount = (drReader["PoornaMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PoornaMandalCount"]));
                            obj.TaalukaaWithPoornaMandalCount = (drReader["TaalukaaWithPoornaMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TaalukaaWithPoornaMandalCount"]));
                            obj.SankalpaPoornaJilhaKendraCount = (drReader["SankalpaPoornaJilhaKendraCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaPoornaJilhaKendraCount"]));
                            obj.SankalpaPoornaJilhaCount = (drReader["SankalpaPoornaJilhaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaPoornaJilhaCount"]));
                            obj.SankalpaPoornaTaalukaaCount = (drReader["SankalpaPoornaTaalukaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaPoornaTaalukaaCount"]));
                            obj.SankalpaJilhaWithPoornaTaalukaaCount = (drReader["SankalpaJilhaWithPoornaTaalukaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaJilhaWithPoornaTaalukaaCount"]));
                            obj.SankalpaTotalTaalukaaCountOfJilhaWithPoornaTaalukaa = (drReader["SankalpaTotalTaalukaaCountOfJilhaWithPoornaTaalukaa"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaTotalTaalukaaCountOfJilhaWithPoornaTaalukaa"]));
                            obj.SankalpaPoornaMandalCount = (drReader["SankalpaPoornaMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaPoornaMandalCount"]));
                            obj.SankalpaTaalukaaWithPoornaMandalCount = (drReader["SankalpaTaalukaaWithPoornaMandalCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaTaalukaaWithPoornaMandalCount"]));
                            obj.MukhyaMaargCount = (drReader["MukhyaMaargCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MukhyaMaargCount"]));
                            obj.MukhyaMaargGraamPramukhCount = (drReader["MukhyaMaargGraamPramukhCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MukhyaMaargGraamPramukhCount"]));
                            obj.MukhyaMaargGraamCount = (drReader["MukhyaMaargGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MukhyaMaargGraamCount"]));
                            obj.MukhyaMaargShaakhaaYuktaGraamCount = (drReader["MukhyaMaargShaakhaaYuktaGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MukhyaMaargShaakhaaYuktaGraamCount"]));
                            obj.MukhyaMaargSaaptaahikYuktaGraamCount = (drReader["MukhyaMaargSaaptaahikYuktaGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MukhyaMaargSaaptaahikYuktaGraamCount"]));
                            obj.MukhyaMaargKaaryaViheenGraamWithGraamPramukhCount = (drReader["MukhyaMaargKaaryaViheenGraamWithGraamPramukhCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MukhyaMaargKaaryaViheenGraamWithGraamPramukhCount"]));
                            obj.MukhyaMaargRemainingGraamCount = (drReader["MukhyaMaargRemainingGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MukhyaMaargRemainingGraamCount"]));
                            obj.MukhyaMaargPastShaakhaaGraamCount = (drReader["MukhyaMaargPastShaakhaaGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MukhyaMaargPastShaakhaaGraamCount"]));

                            obj.PrathamGeneralShikshaarthiCount = (drReader["PrathamGeneralShikshaarthiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamGeneralShikshaarthiCount"]));
                            obj.PrathamGeneralSthaanCount = (drReader["PrathamGeneralSthaanCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamGeneralSthaanCount"]));
                            obj.PrathamGeneralTaalukaaCount = (drReader["PrathamGeneralTaalukaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamGeneralTaalukaaCount"]));
                            obj.DwitiyaGeneralShikshaarthiCount = (drReader["DwitiyaGeneralShikshaarthiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaGeneralShikshaarthiCount"]));
                            obj.DwitiyaGeneralSthaanCount = (drReader["DwitiyaGeneralSthaanCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaGeneralSthaanCount"]));
                            obj.DwitiyaGeneralJilhaCount = (drReader["DwitiyaGeneralJilhaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaGeneralJilhaCount"]));
                            obj.TrutiyaGeneralShikshaarthiCount = (drReader["TrutiyaGeneralShikshaarthiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaGeneralShikshaarthiCount"]));
                            obj.TrutiyaGeneralSthaanCount = (drReader["TrutiyaGeneralSthaanCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaGeneralSthaanCount"]));
                            obj.TrutiyaGeneralVibhaagCount = (drReader["TrutiyaGeneralVibhaagCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaGeneralVibhaagCount"]));
                            obj.PrathamSpecialShikshaarthiCount = (drReader["PrathamSpecialShikshaarthiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamSpecialShikshaarthiCount"]));
                            obj.PrathamSpecialSthaanCount = (drReader["PrathamSpecialSthaanCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamSpecialSthaanCount"]));
                            obj.BaalSahaakhaaCount = (drReader["BaalSahaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BaalSahaakhaaCount"]));
                            obj.TarunVidyaarthiShaakhaaCount = (drReader["TarunVidyaarthiShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVidyaarthiShaakhaaCount"]));
                            obj.TarunVyavasaayeeShaakhaaCount = (drReader["TarunVyavasaayeeShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVyavasaayeeShaakhaaCount"]));
                            obj.ProudhShaakhaaCount = (drReader["ProudhShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ProudhShaakhaaCount"]));
                            obj.TotalShaakhaaCount = (drReader["TotalShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalShaakhaaCount"]));
                            obj.SankalpaBaalSahaakhaaCount = (drReader["SankalpaBaalSahaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaBaalSahaakhaaCount"]));
                            obj.SankalpaTarunVidyaarthiShaakhaaCount = (drReader["SankalpaTarunVidyaarthiShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaTarunVidyaarthiShaakhaaCount"]));
                            obj.SankalpaTarunVyavasaayeeShaakhaaCount = (drReader["SankalpaTarunVyavasaayeeShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaTarunVyavasaayeeShaakhaaCount"]));
                            obj.SankalpaProudhShaakhaaCount = (drReader["SankalpaProudhShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaProudhShaakhaaCount"]));
                            obj.SankalpaTotalShaakhaaCount = (drReader["SankalpaTotalShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaTotalShaakhaaCount"]));
                            obj.BaalAverageShaakhaa = (drReader["BaalAverageShaakhaa"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BaalAverageShaakhaa"]));
                            obj.TarunVidyaarthiAverageShaakhaa = (drReader["TarunVidyaarthiAverageShaakhaa"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVidyaarthiAverageShaakhaa"]));
                            obj.TarunVyavasaayeeAverageShaakhaa = (drReader["TarunVyavasaayeeAverageShaakhaa"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVyavasaayeeAverageShaakhaa"]));
                            obj.ProudhAverageShaakhaa = (drReader["ProudhAverageShaakhaa"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ProudhAverageShaakhaa"]));
                            obj.TotalAverageShaakhaa = (drReader["TotalAverageShaakhaa"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalAverageShaakhaa"]));
                            obj.ShishuAverageShaakhaa = (drReader["ShishuAverageShaakhaa"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShishuAverageShaakhaa"]));
                            obj.NagariyaBaalSaaptaahikCount = (drReader["NagariyaBaalSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["NagariyaBaalSaaptaahikCount"]));
                            obj.NagariyaTarunVidyaarthiSaaptaahikCount = (drReader["NagariyaTarunVidyaarthiSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["NagariyaTarunVidyaarthiSaaptaahikCount"]));
                            obj.NagariyaTarunVyavasaayeeSaaptaahikCount = (drReader["NagariyaTarunVyavasaayeeSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["NagariyaTarunVyavasaayeeSaaptaahikCount"]));
                            obj.NagariyaProudhSaaptaahikCount = (drReader["NagariyaProudhSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["NagariyaProudhSaaptaahikCount"]));
                            obj.NagariyaTotalSaaptaahikCount = (drReader["NagariyaTotalSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["NagariyaTotalSaaptaahikCount"]));
                           // obj.SankalpaNagariyaBaalSaaptaahikCount = (drReader["SankalpaNagariyaBaalSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaNagariyaBaalSaaptaahikCount"]));
                          //  obj.SankalpaNagariyaTarunVidyaarthiSaaptaahikCount = (drReader["SankalpaNagariyaTarunVidyaarthiSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaNagariyaTarunVidyaarthiSaaptaahikCount"]));
                           // obj.SankalpaNagariyaTarunVyavasaayeeSaaptaahikCount = (drReader["SankalpaNagariyaTarunVyavasaayeeSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaNagariyaTarunVyavasaayeeSaaptaahikCount"]));
                           // obj.SankalpaNagariyaProudhSaaptaahikCount = (drReader["SankalpaNagariyaProudhSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaNagariyaProudhSaaptaahikCount"]));
                          //  obj.SankalpaNagariyaTotalSaaptaahikCount = (drReader["SankalpaNagariyaTotalSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaNagariyaTotalSaaptaahikCount"]));
                            obj.GraaminBaalSaaptaahikCount = (drReader["GraaminBaalSaaptaahikCount"] == DBNull.Value ? 0 : (Int32?)Convert.ToInt32(drReader["GraaminBaalSaaptaahikCount"]));
                            obj.GraaminTarunVidyaarthiSaaptaahikCount = (drReader["GraaminTarunVidyaarthiSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraaminTarunVidyaarthiSaaptaahikCount"]));
                            obj.GraaminTarunVyavasaayeeSaaptaahikCount = (drReader["GraaminTarunVyavasaayeeSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraaminTarunVyavasaayeeSaaptaahikCount"]));
                            obj.GraaminProudhSaaptaahikCount = (drReader["GraaminProudhSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraaminProudhSaaptaahikCount"]));
                            obj.GraaminTotalSaaptaahikCount = (drReader["GraaminTotalSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraaminTotalSaaptaahikCount"]));
                            //obj.SankalpaGraaminBaalSaaptaahikCount = (drReader["SankalpaGraaminBaalSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaGraaminBaalSaaptaahikCount"]));
                            //obj.SankalpaGraaminTarunVidyaarthiSaaptaahikCount = (drReader["SankalpaGraaminTarunVidyaarthiSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaGraaminTarunVidyaarthiSaaptaahikCount"]));
                            //obj.SankalpaGraaminTarunVyavasaayeeSaaptaahikCount = (drReader["SankalpaGraaminTarunVyavasaayeeSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaGraaminTarunVyavasaayeeSaaptaahikCount"]));
                            //obj.SankalpaGraaminProudhSaaptaahikCount = (drReader["SankalpaGraaminProudhSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaGraaminProudhSaaptaahikCount"]));
                            //obj.SankalpaGraaminTotalSaaptaahikCount = (drReader["SankalpaGraaminTotalSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaGraaminTotalSaaptaahikCount"]));
                            obj.BaalAverageNagariyaSaaptaahik = (drReader["BaalAverageNagariyaSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BaalAverageNagariyaSaaptaahik"]));
                            obj.TarunVidyaarthiAverageNagariyaSaaptaahik = (drReader["TarunVidyaarthiAverageNagariyaSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVidyaarthiAverageNagariyaSaaptaahik"]));
                            obj.TarunVyavasaayeeAverageNagariyaSaaptaahik = (drReader["TarunVyavasaayeeAverageNagariyaSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVyavasaayeeAverageNagariyaSaaptaahik"]));
                            obj.ProudhAverageNagariyaSaaptaahik = (drReader["ProudhAverageNagariyaSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ProudhAverageNagariyaSaaptaahik"]));
                            obj.TotalAverageNagariyaSaaptaahik = (drReader["TotalAverageNagariyaSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalAverageNagariyaSaaptaahik"]));
                            obj.ShishuAverageNagariyaSaaptaahik = (drReader["ShishuAverageNagariyaSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShishuAverageNagariyaSaaptaahik"]));
                            obj.BaalAverageGraaminSaaptaahik = (drReader["BaalAverageGraaminSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BaalAverageGraaminSaaptaahik"]));
                            obj.TarunVidyaarthiAverageGraaminSaaptaahik = (drReader["TarunVidyaarthiAverageGraaminSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVidyaarthiAverageGraaminSaaptaahik"]));
                            obj.TarunVyavasaayeeAverageGraaminSaaptaahik = (drReader["TarunVyavasaayeeAverageGraaminSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVyavasaayeeAverageGraaminSaaptaahik"]));
                            obj.ProudhAverageGraaminSaaptaahik = (drReader["ProudhAverageGraaminSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ProudhAverageGraaminSaaptaahik"]));
                            obj.TotalAverageGraaminSaaptaahik = (drReader["TotalAverageGraaminSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalAverageGraaminSaaptaahik"]));
                            obj.ShishuAverageGraaminSaaptaahik = (drReader["ShishuAverageGraaminSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShishuAverageGraaminSaaptaahik"]));
                            obj.VidyaarthiMaasikCount = (drReader["VidyaarthiMaasikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VidyaarthiMaasikCount"]));
                            obj.VyavasaayeeMaasikCount = (drReader["VyavasaayeeMaasikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VyavasaayeeMaasikCount"]));
                            obj.TotalMaasikCount = (drReader["TotalMaasikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalMaasikCount"]));
                            obj.SankalpaVidyaarthiMaasikCount = (drReader["SankalpaVidyaarthiMaasikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaVidyaarthiMaasikCount"]));
                            obj.SankalpaVyavasaayeeMaasikCount = (drReader["SankalpaVyavasaayeeMaasikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaVyavasaayeeMaasikCount"]));
                            obj.SankalpaTotalMaasikCount = (drReader["SankalpaTotalMaasikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpaTotalMaasikCount"]));
                            obj.BaalShaakhaaToliYuktaCount = (drReader["BaalShaakhaaToliYuktaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BaalShaakhaaToliYuktaCount"]));
                            obj.TarunVidyaarthiShaakhaaToliYuktaCount = (drReader["TarunVidyaarthiShaakhaaToliYuktaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVidyaarthiShaakhaaToliYuktaCount"]));
                            obj.TarunVyavasaayeeShaakhaaToliYuktaCount = (drReader["TarunVyavasaayeeShaakhaaToliYuktaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVyavasaayeeShaakhaaToliYuktaCount"]));
                            obj.ProudhShaakhaaToliYuktaCount = (drReader["ProudhShaakhaaToliYuktaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ProudhShaakhaaToliYuktaCount"]));
                            obj.TotalShaakhaaToliYuktaCount = (drReader["TotalShaakhaaToliYuktaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalShaakhaaToliYuktaCount"]));
                            obj.BaalShaakhaaPaalakYuktaCount = (drReader["BaalShaakhaaPaalakYuktaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BaalShaakhaaPaalakYuktaCount"]));
                            obj.VaarshikotsavCount = (drReader["VaarshikotsavCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VaarshikotsavCount"]));
                            obj.SewaVastiIdentifiedShaakhaaCount = (drReader["SewaVastiIdentifiedShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaVastiIdentifiedShaakhaaCount"]));
                            obj.SewaPramukhIdentifiedShaakhaaCount = (drReader["SewaPramukhIdentifiedShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaPramukhIdentifiedShaakhaaCount"]));
                            obj.SewaUpakramCount = (drReader["SewaUpakramCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaUpakramCount"]));
                            obj.SewaVastiSampark4Times = (drReader["SewaVastiSampark4Times"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaVastiSampark4Times"]));
                            obj.SewaVastiSamparkThrice = (drReader["SewaVastiSamparkThrice"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaVastiSamparkThrice"]));
                            obj.SewaVastiSamparkTwice = (drReader["SewaVastiSamparkTwice"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaVastiSamparkTwice"]));
                            obj.SewaVastiSamparkOnes = (drReader["SewaVastiSamparkOnes"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaVastiSamparkOnes"]));
                            obj.MahaanagarMin2ShaakhaaYuktaNagarCount = (drReader["MahaanagarMin2ShaakhaaYuktaNagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MahaanagarMin2ShaakhaaYuktaNagarCount"]));
                            obj.AnyaNagarMin2ShaakhaaYuktaNagarCount = (drReader["AnyaNagarMin2ShaakhaaYuktaNagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnyaNagarMin2ShaakhaaYuktaNagarCount"]));
                            obj.MahaanagarMaasikYuktaNagarCount = (drReader["MahaanagarMaasikYuktaNagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MahaanagarMaasikYuktaNagarCount"]));
                            obj.MahaanagarMaasikYuktaVastiCount = (drReader["MahaanagarMaasikYuktaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MahaanagarMaasikYuktaVastiCount"]));
                            obj.AnyaNagarMaasikYuktaNagarCount = (drReader["AnyaNagarMaasikYuktaNagarCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnyaNagarMaasikYuktaNagarCount"]));
                            obj.AnyaNagarMaasikYuktaVastiCount = (drReader["AnyaNagarMaasikYuktaVastiCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnyaNagarMaasikYuktaVastiCount"]));
                            obj.GraaminMandaliYuktaGraamCount = (drReader["GraaminMandaliYuktaGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraaminMandaliYuktaGraamCount"]));


                            obj.GraamVikasCount = (drReader["GraamVikasCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamVikasCount"]));
                            obj.UdayGraamCount = (drReader["UdayGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["UdayGraamCount"]));
                            obj.PrabhaatGraamCount = (drReader["PrabhaatGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrabhaatGraamCount"]));


                            obj.VastiCountWithPastShaakhaa = (drReader["VastiCountWithPastShaakhaa"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiCountWithPastShaakhaa"]));
                            obj.VastiCountWithPastSaaptaahik = (drReader["VastiCountWithPastSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiCountWithPastSaaptaahik"]));
                            obj.GraamCountWithPastShaakhaa = (drReader["GraamCountWithPastShaakhaa"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamCountWithPastShaakhaa"]));
                            obj.GraamCountWithPastSaaptaahik = (drReader["GraamCountWithPastSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GraamCountWithPastSaaptaahik"]));

                            obj.ShaakhaaYuktaGraamCount = (drReader["ShaakhaaYuktaGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaYuktaGraamCount"]));
                            obj.TotalShaakhaaYuktaSthaanCount = (drReader["TotalShaakhaaYuktaSthaanCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalShaakhaaYuktaSthaanCount"]));

                            obj.BaalSamparkYuktaGraamCount = (drReader["BaalSamparkYuktaGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BaalSamparkYuktaGraamCount"]));
                            obj.MahaavidyaalayeenSamparkYuktaGraamCount = (drReader["MahaavidyaalayeenSamparkYuktaGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MahaavidyaalayeenSamparkYuktaGraamCount"]));
                            obj.VyavasaayeeSamparkYuktaGraamCount = (drReader["VastiCountWithPastSaaptaahik"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VastiCountWithPastSaaptaahik"]));
                            obj.ProudhaSamparkYuktaGraamCount = (drReader["ProudhaSamparkYuktaGraamCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ProudhaSamparkYuktaGraamCount"]));



                            obj.BalSaaptaahikMilanToliCount = (drReader["BalSaaptaahikMilanToliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BalSaaptaahikMilanToliCount"]));
                            obj.TarunSaaptaahikMilanToliCount = (drReader["TarunSaaptaahikMilanToliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunSaaptaahikMilanToliCount"]));
                            obj.TarunVyavasaayeeSaaptaahikMilanToliCount = (drReader["TarunVyavasaayeeSaaptaahikMilanToliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVyavasaayeeSaaptaahikMilanToliCount"]));
                            obj.ProudhSaaptaahikMilanToliCount = (drReader["ProudhSaaptaahikMilanToliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ProudhSaaptaahikMilanToliCount"]));
                            obj.TotalSaaptaahikMilanToliCount = (drReader["TotalSaaptaahikMilanToliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalSaaptaahikMilanToliCount"]));
                            obj.BalBaithakShaakaaCount = (drReader["BalBaithakShaakaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BalBaithakShaakaaCount"]));
                            obj.TarunBaithakShaakaaCount = (drReader["TarunBaithakShaakaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunBaithakShaakaaCount"]));
                            obj.TarunVyavasaayeeBaithakShaakaaCount = (drReader["TarunVyavasaayeeBaithakShaakaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVyavasaayeeBaithakShaakaaCount"]));
                            obj.ProudhBaithakShaakaaCount = (drReader["ProudhBaithakShaakaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ProudhBaithakShaakaaCount"]));
                            obj.TotalBaithakShaakhaaCount = (drReader["TotalBaithakShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalBaithakShaakhaaCount"]));
                            obj.BalBaithakSaaptaahikMilanToliCount = (drReader["BalBaithakSaaptaahikMilanToliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BalBaithakSaaptaahikMilanToliCount"]));
                            obj.TarunBaithakSaaptaahikMilanToliCount = (drReader["TarunBaithakSaaptaahikMilanToliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunBaithakSaaptaahikMilanToliCount"]));
                            obj.TarunVyavasaayeeBaithakSaaptaahikMilanToliCount = (drReader["TarunVyavasaayeeBaithakSaaptaahikMilanToliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVyavasaayeeBaithakSaaptaahikMilanToliCount"]));
                            obj.ProudhBaithakSaaptaahikMilanToliCount = (drReader["ProudhBaithakSaaptaahikMilanToliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ProudhBaithakSaaptaahikMilanToliCount"]));
                            obj.TotalProudhBaithakSaaptaahikMilanToliCount = (drReader["TotalProudhBaithakSaaptaahikMilanToliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TotalProudhBaithakSaaptaahikMilanToliCount"]));


                            obj.shakhapalakBaalShaakhaaToliYuktaCount = drReader["shakhapalakBaalShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["shakhapalakBaalShaakhaaToliYuktaCount"].ToString()) : 0;
                            obj.shakhapalakTarunVidyaarthiShaakhaaToliYuktaCount = drReader["shakhapalakTarunVidyaarthiShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["shakhapalakTarunVidyaarthiShaakhaaToliYuktaCount"].ToString()) : 0;
                            obj.shakhapalakTarunVyavasaayeeShaakhaaToliYuktaCount = drReader["shakhapalakTarunVyavasaayeeShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["shakhapalakTarunVyavasaayeeShaakhaaToliYuktaCount"].ToString()) : 0;
                            obj.shakhapalakProudhShaakhaaToliYuktaCount = drReader["shakhapalakProudhShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["shakhapalakProudhShaakhaaToliYuktaCount"].ToString()) : 0;
                            obj.shakhapalakTotalShaakhaaToliYuktaCount = drReader["shakhapalakTotalShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["shakhapalakTotalShaakhaaToliYuktaCount"].ToString()) : 0;

                            obj.issankalpitshakhapalakBaalShaakhaaToliYuktaCount = drReader["issankalpitshakhapalakBaalShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["issankalpitshakhapalakBaalShaakhaaToliYuktaCount"].ToString()) : 0;
                            obj.issankalpitshakhapalakTarunVidyaarthiShaakhaaToliYuktaCount = drReader["issankalpitshakhapalakTarunVidyaarthiShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["issankalpitshakhapalakTarunVidyaarthiShaakhaaToliYuktaCount"].ToString()) : 0;
                            obj.issankalpitshakhapalakTarunVyavasaayeeShaakhaaToliYuktaCount = drReader["issankalpitshakhapalakTarunVyavasaayeeShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["issankalpitshakhapalakTarunVyavasaayeeShaakhaaToliYuktaCount"].ToString()) : 0;
                            obj.issankalpitshakhapalakProudhShaakhaaToliYuktaCount = drReader["issankalpitshakhapalakProudhShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["issankalpitshakhapalakProudhShaakhaaToliYuktaCount"].ToString()) : 0;
                            obj.issankalpitshakhapalakTotalShaakhaaToliYuktaCount = drReader["issankalpitshakhapalakTotalShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["issankalpitshakhapalakTotalShaakhaaToliYuktaCount"].ToString()) : 0;

                            obj.varshikmahotsavBaalShaakhaaToliYuktaCount = drReader["varshikmahotsavBaalShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["varshikmahotsavBaalShaakhaaToliYuktaCount"].ToString()) : 0;
                            obj.varshikmahotsavTarunVidyaarthiShaakhaaToliYuktaCount = drReader["varshikmahotsavTarunVidyaarthiShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["varshikmahotsavTarunVidyaarthiShaakhaaToliYuktaCount"].ToString()) : 0;
                            obj.varshikmahotsavTarunVyavasaayeeShaakhaaToliYuktaCount = drReader["varshikmahotsavTarunVyavasaayeeShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["varshikmahotsavTarunVyavasaayeeShaakhaaToliYuktaCount"].ToString()) : 0;
                            obj.varshikmahotsavProudhShaakhaaToliYuktaCount = drReader["varshikmahotsavProudhShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["varshikmahotsavProudhShaakhaaToliYuktaCount"].ToString()) : 0;
                            obj.varshikmahotsavTotalShaakhaaToliYuktaCount = drReader["varshikmahotsavTotalShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["varshikmahotsavTotalShaakhaaToliYuktaCount"].ToString()) : 0;

                            obj.varshikmahotsavsankalpitBaalShaakhaaToliYuktaCount = drReader["varshikmahotsavsankalpitBaalShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["varshikmahotsavsankalpitBaalShaakhaaToliYuktaCount"].ToString()) : 0;
                            obj.varshikmahotsavsankalpitTarunVidyaarthiShaakhaaToliYuktaCount = drReader["varshikmahotsavsankalpitTarunVidyaarthiShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["varshikmahotsavsankalpitTarunVidyaarthiShaakhaaToliYuktaCount"]) : 0;
                            obj.varshikmahotsavsankalpitTarunVyavasaayeeShaakhaaToliYuktaCount = drReader["varshikmahotsavsankalpitTarunVyavasaayeeShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["varshikmahotsavsankalpitTarunVyavasaayeeShaakhaaToliYuktaCount"].ToString()) : 0;
                            obj.varshikmahotsavsankalpitProudhShaakhaaToliYuktaCount = drReader["varshikmahotsavsankalpitProudhShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["varshikmahotsavsankalpitProudhShaakhaaToliYuktaCount"]) : 0;
                            obj.varshikmahotsavsankalpitTotalShaakhaaToliYuktaCount = drReader["varshikmahotsavsankalpitTotalShaakhaaToliYuktaCount"] != DBNull.Value ? Convert.ToInt32(drReader["varshikmahotsavsankalpitTotalShaakhaaToliYuktaCount"].ToString()) : 0;



                            obj.JilhaWithPoornanagarCount = drReader["JilhaWithPoornanagarCount"] != DBNull.Value ? Convert.ToInt32(drReader["JilhaWithPoornanagarCount"].ToString()) : 0;
                            obj.SankalpaJilhaWithPoornanagarCount = drReader["SankalpaJilhaWithPoornanagarCount"] != DBNull.Value ? Convert.ToInt32(drReader["SankalpaJilhaWithPoornanagarCount"].ToString()) : 0;
                            obj.TotalnagarCountOfJilhaWithPoornanagar = drReader["TotalnagarCountOfJilhaWithPoornanagar"] != DBNull.Value ? Convert.ToInt32(drReader["TotalnagarCountOfJilhaWithPoornanagar"].ToString()) : 0;
                            obj.SankalpaTotalnagarCountOfJilhaWithPoornanagar = drReader["SankalpaTotalnagarCountOfJilhaWithPoornanagar"] != DBNull.Value ? Convert.ToInt32(drReader["SankalpaTotalnagarCountOfJilhaWithPoornanagar"].ToString()) : 0;
                            obj.PoornanagarCount = drReader["PoornanagarCount"] != DBNull.Value ? Convert.ToInt32(drReader["PoornanagarCount"].ToString()) : 0;
                            obj.SankalpaPoornanagarCount = drReader["SankalpaPoornanagarCount"] != DBNull.Value ? Convert.ToInt32(drReader["SankalpaPoornanagarCount"].ToString()) : 0;


                            obj.MaasikMilanVidyaarthiMaasikCount = drReader["MaasikMilanVidyaarthiMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["MaasikMilanVidyaarthiMaasikCount"].ToString()) : 0;
                            obj.MaasikMilanSankalpaVidyaarthiMaasikCount = drReader["MaasikMilanSankalpaVidyaarthiMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["MaasikMilanSankalpaVidyaarthiMaasikCount"].ToString()) : 0;
                            obj.MaasikMilanVyavasaayeeMaasikCount = drReader["MaasikMilanVyavasaayeeMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["MaasikMilanVyavasaayeeMaasikCount"].ToString()) : 0;
                            obj.MaasikMilanSankalpaVyavasaayeeMaasikCount = drReader["MaasikMilanSankalpaVyavasaayeeMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["MaasikMilanSankalpaVyavasaayeeMaasikCount"].ToString()) : 0;
                            obj.MaasikMilanTotalMaasikCount = drReader["MaasikMilanTotalMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["MaasikMilanTotalMaasikCount"].ToString()) : 0;
                            obj.MaasikMilanSankalpaTotalMaasikCount = drReader["MaasikMilanSankalpaTotalMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["MaasikMilanSankalpaTotalMaasikCount"].ToString()) : 0;
                            obj.SanghMandaliVidyaarthiMaasikCount = drReader["SanghMandaliVidyaarthiMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["SanghMandaliVidyaarthiMaasikCount"].ToString()) : 0;
                            obj.SanghMandaliSankalpaVidyaarthiMaasikCount = drReader["SanghMandaliSankalpaVidyaarthiMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["SanghMandaliSankalpaVidyaarthiMaasikCount"].ToString()) : 0;
                            obj.SanghMandaliVyavasaayeeMaasikCount = drReader["SanghMandaliVyavasaayeeMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["SanghMandaliVyavasaayeeMaasikCount"].ToString()) : 0;
                            obj.SanghMandaliSankalpaVyavasaayeeMaasikCount = drReader["SanghMandaliSankalpaVyavasaayeeMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["SanghMandaliSankalpaVyavasaayeeMaasikCount"].ToString()) : 0;
                            obj.SanghMandaliTotalMaasikCount = drReader["SanghMandaliTotalMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["SanghMandaliTotalMaasikCount"].ToString()) : 0;
                            obj.SanghMandaliSankalpaTotalMaasikCount = drReader["SanghMandaliSankalpaTotalMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["SanghMandaliSankalpaTotalMaasikCount"].ToString()) : 0;

                            obj.MandaliSthanVidyaarthiMaasikCount = drReader["MandaliSthanVidyaarthiMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandaliSthanVidyaarthiMaasikCount"].ToString()) : 0;
                            obj.MandaliSthanSankalpaVidyaarthiMaasikCount = drReader["MandaliSthanSankalpaVidyaarthiMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandaliSthanSankalpaVidyaarthiMaasikCount"].ToString()) : 0;
                            obj.MandaliSthanVyavasaayeeMaasikCount = drReader["MandaliSthanVyavasaayeeMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandaliSthanVyavasaayeeMaasikCount"].ToString()) : 0;
                            obj.MandaliSthanSankalpaVyavasaayeeMaasikCount = drReader["MandaliSthanSankalpaVyavasaayeeMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandaliSthanSankalpaVyavasaayeeMaasikCount"].ToString()) : 0;
                            obj.MandaliSthanTotalMaasikCount = drReader["MandaliSthanTotalMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandaliSthanTotalMaasikCount"].ToString()) : 0;
                            obj.MandaliSthanSankalpaTotalMaasikCount = drReader["MandaliSthanSankalpaTotalMaasikCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandaliSthanSankalpaTotalMaasikCount"].ToString()) : 0;


                            obj.SewaVastiSamparkToal = drReader["SewaVastiSamparkToal"] != DBNull.Value ? Convert.ToInt32(drReader["SewaVastiSamparkToal"].ToString()) : 0;
                            obj.SewaDivas4Times = drReader["SewaDivas4Times"] != DBNull.Value ? Convert.ToInt32(drReader["SewaDivas4Times"].ToString()) : 0;
                            obj.SewaDivasThrice = drReader["SewaDivasThrice"] != DBNull.Value ? Convert.ToInt32(drReader["SewaDivasThrice"].ToString()) : 0;
                            obj.SewaDivasTwice = drReader["SewaDivasTwice"] != DBNull.Value ? Convert.ToInt32(drReader["SewaDivasTwice"].ToString()) : 0;
                            obj.SewaDivasOnes = drReader["SewaDivasOnes"] != DBNull.Value ? Convert.ToInt32(drReader["SewaDivasOnes"].ToString()) : 0;
                            obj.SewaDivasTotal = drReader["SewaDivasTotal"] != DBNull.Value ? Convert.ToInt32(drReader["SewaDivasTotal"].ToString()) : 0;


                            drReader.NextResult();
                            while (drReader.Read())
                            {

                                obj.balShaakhaaEQ0 = drReader["balShaakhaaEQ0"] != DBNull.Value ? Convert.ToInt32(drReader["balShaakhaaEQ0"].ToString()) : 0;
                                obj.balShaakhaa1To24 = drReader["balShaakhaa1To24"] != DBNull.Value ? Convert.ToInt32(drReader["balShaakhaa1To24"]) : 0;
                                obj.balShaakhaaGTE25 = drReader["balShaakhaaGTE25"] != DBNull.Value ? Convert.ToInt32(drReader["balShaakhaaGTE25"].ToString()) : 0;
                                obj.balShaakhaaEQ30 = drReader["balShaakhaaEQ30"] != DBNull.Value ? Convert.ToInt32(drReader["balShaakhaaEQ30"]) : 0;
                                obj.balSaaptaahikEQ0 = drReader["balSaaptaahikEQ0"] != DBNull.Value ? Convert.ToInt32(drReader["balSaaptaahikEQ0"].ToString()) : 0;
                                obj.balSaaptaahik1To3 = drReader["balSaaptaahik1To3"] != DBNull.Value ? Convert.ToInt32(drReader["balSaaptaahik1To3"]) : 0;
                                obj.balSaaptaahikGTE4 = drReader["balSaaptaahikGTE4"] != DBNull.Value ? Convert.ToInt32(drReader["balSaaptaahikGTE4"].ToString()) : 0;
                                obj.balMaasikEQ0 = drReader["balMaasikEQ0"] != DBNull.Value ? Convert.ToInt32(drReader["balMaasikEQ0"]) : 0;
                                obj.balMaasikEQ1 = drReader["balMaasikEQ1"] != DBNull.Value ? Convert.ToInt32(drReader["balMaasikEQ1"]) : 0;

                            }

                            drReader.NextResult();
                            while (drReader.Read())
                            {

                                obj.TarunShaakhaaEQ0 = drReader["TarunShaakhaaEQ0"] != DBNull.Value ? Convert.ToInt32(drReader["TarunShaakhaaEQ0"].ToString()) : 0;
                                obj.TarunShaakhaa1To24 = drReader["TarunShaakhaa1To24"] != DBNull.Value ? Convert.ToInt32(drReader["TarunShaakhaa1To24"]) : 0;
                                obj.TarunShaakhaaGTE25 = drReader["TarunShaakhaaGTE25"] != DBNull.Value ? Convert.ToInt32(drReader["TarunShaakhaaGTE25"].ToString()) : 0;
                                obj.TarunShaakhaaEQ30 = drReader["TarunShaakhaaEQ30"] != DBNull.Value ? Convert.ToInt32(drReader["TarunShaakhaaEQ30"]) : 0;
                                obj.TarunSaaptaahikEQ0 = drReader["TarunSaaptaahikEQ0"] != DBNull.Value ? Convert.ToInt32(drReader["TarunSaaptaahikEQ0"].ToString()) : 0;
                                obj.TarunSaaptaahik1To3 = drReader["TarunSaaptaahik1To3"] != DBNull.Value ? Convert.ToInt32(drReader["TarunSaaptaahik1To3"]) : 0;
                                obj.TarunSaaptaahikGTE4 = drReader["TarunSaaptaahikGTE4"] != DBNull.Value ? Convert.ToInt32(drReader["TarunSaaptaahikGTE4"].ToString()) : 0;
                                obj.TarunMaasikEQ0 = drReader["TarunMaasikEQ0"] != DBNull.Value ? Convert.ToInt32(drReader["TarunMaasikEQ0"]) : 0;
                                obj.TarunMaasikEQ1 = drReader["TarunMaasikEQ1"] != DBNull.Value ? Convert.ToInt32(drReader["TarunMaasikEQ1"]) : 0;

                            }

                            drReader.NextResult();
                            while (drReader.Read())
                            {

                                obj.MahavidyaShaakhaaEQ0 = drReader["MahavidyaShaakhaaEQ0"] != DBNull.Value ? Convert.ToInt32(drReader["MahavidyaShaakhaaEQ0"].ToString()) : 0;
                                obj.MahavidyaShaakhaa1To24 = drReader["MahavidyaShaakhaa1To24"] != DBNull.Value ? Convert.ToInt32(drReader["MahavidyaShaakhaa1To24"]) : 0;
                                obj.MahavidyaShaakhaaGTE25 = drReader["MahavidyaShaakhaaGTE25"] != DBNull.Value ? Convert.ToInt32(drReader["MahavidyaShaakhaaGTE25"].ToString()) : 0;
                                obj.MahavidyaShaakhaaEQ30 = drReader["MahavidyaShaakhaaEQ30"] != DBNull.Value ? Convert.ToInt32(drReader["MahavidyaShaakhaaEQ30"]) : 0;
                                obj.MahavidyataahikEQ0 = drReader["MahavidyataahikEQ0"] != DBNull.Value ? Convert.ToInt32(drReader["MahavidyataahikEQ0"].ToString()) : 0;
                                obj.MahavidyaSaaptaahik1To3 = drReader["MahavidyaSaaptaahik1To3"] != DBNull.Value ? Convert.ToInt32(drReader["MahavidyaSaaptaahik1To3"]) : 0;
                                obj.MahavidyaSaaptaahikGTE4 = drReader["MahavidyaSaaptaahikGTE4"] != DBNull.Value ? Convert.ToInt32(drReader["MahavidyaSaaptaahikGTE4"].ToString()) : 0;
                                obj.MahavidyaMaasikEQ0 = drReader["MahavidyaMaasikEQ0"] != DBNull.Value ? Convert.ToInt32(drReader["MahavidyaMaasikEQ0"]) : 0;
                                obj.MahavidyaMaasikEQ1 = drReader["MahavidyaMaasikEQ1"] != DBNull.Value ? Convert.ToInt32(drReader["MahavidyaMaasikEQ1"]) : 0;

                            }

                            drReader.NextResult();
                            while (drReader.Read())
                            {

                                obj.ProudhShaakhaaEQ0 = drReader["ProudhShaakhaaEQ0"] != DBNull.Value ? Convert.ToInt32(drReader["ProudhShaakhaaEQ0"].ToString()) : 0;
                                obj.ProudhShaakhaa1To24 = drReader["ProudhShaakhaa1To24"] != DBNull.Value ? Convert.ToInt32(drReader["ProudhShaakhaa1To24"]) : 0;
                                obj.ProudhShaakhaaGTE25 = drReader["ProudhShaakhaaGTE25"] != DBNull.Value ? Convert.ToInt32(drReader["ProudhShaakhaaGTE25"].ToString()) : 0;
                                obj.ProudhShaakhaaEQ30 = drReader["ProudhShaakhaaEQ30"] != DBNull.Value ? Convert.ToInt32(drReader["ProudhShaakhaaEQ30"]) : 0;
                                obj.ProudhSaaptaahikEQ0 = drReader["ProudhtaahikEQ0"] != DBNull.Value ? Convert.ToInt32(drReader["ProudhtaahikEQ0"].ToString()) : 0;
                                obj.ProudhSaaptaahik1To3 = drReader["ProudhSaaptaahik1To3"] != DBNull.Value ? Convert.ToInt32(drReader["ProudhSaaptaahik1To3"]) : 0;
                                obj.ProudhSaaptaahikGTE4 = drReader["ProudhSaaptaahikGTE4"] != DBNull.Value ? Convert.ToInt32(drReader["ProudhSaaptaahikGTE4"].ToString()) : 0;
                                obj.ProudhMaasikEQ0 = drReader["ProudhMaasikEQ0"] != DBNull.Value ? Convert.ToInt32(drReader["ProudhMaasikEQ0"]) : 0;
                                obj.ProudhMaasikEQ1 = drReader["ProudhMaasikEQ1"] != DBNull.Value ? Convert.ToInt32(drReader["ProudhMaasikEQ1"]) : 0;

                            }

                            drReader.NextResult();
                            while (drReader.Read())
                            {

                                obj.TotatSankalpitShaakhaaCount = drReader["TotatSankalpitShaakhaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["TotatSankalpitShaakhaaCount"].ToString()) : 0;
                                obj.TotalSankalpitSaaptaahikCount = drReader["TotalSankalpitSaaptaahikCount"] != DBNull.Value ? Convert.ToInt32(drReader["TotalSankalpitSaaptaahikCount"]) : 0;
                                obj.TotalSankalpitMaasikMilanCount = drReader["TotalSankalpitMaasikMilanCount"] != DBNull.Value ? Convert.ToInt32(drReader["TotalSankalpitMaasikMilanCount"].ToString()) : 0;
                                obj.TotalSankalpitSanghaMandaliCount = drReader["TotalSankalpitSanghaMandaliCount"] != DBNull.Value ? Convert.ToInt32(drReader["TotalSankalpitSanghaMandaliCount"]) : 0;
                                obj.shakhaJilhaKendra = drReader["shakhaJilhaKendra"] != DBNull.Value ? Convert.ToInt32(drReader["shakhaJilhaKendra"]) : 0;


                            }

                            #region Shaakhaa Counts
                            Int32 BaalTotalSankalpitShaakhaCount = 0, BaalTotalSankalpitSaptahikMilanCount = 0, BaalTotalSankalpitMaasikMilanCount = 0, BaalTotalSankalpitSanghaMandaliCount = 0;
                            Int32 MahavidyalayinTotalSankalpitShaakhaCount = 0, MahavidyalayinTotalSankalpitSaptahikMilanCount = 0, MahavidyalayinTotalSankalpitMaasikMilanCount = 0, MahavidyalayinTotalSankalpitSanghaMandaliCount = 0;
                            Int32 TarunTotalSankalpitShaakhaCount = 0, TarunTotalSankalpitSaptahikMilanCount = 0, TarunTotalSankalpitMaasikMilanCount = 0, TarunTotalSankalpitSanghaMandaliCount = 0;
                            Int32 ProudhTotalSankalpitShaakhaCount = 0, ProudhTotalSankalpitSaptahikMilanCount = 0, ProudhTotalSankalpitMaasikMilanCount = 0, ProudhTotalSankalpitSanghaMandaliCount = 0;

                            //Int32 SankalpaNagariyaBaalSaaptaahikCount = 0, SankalpaNagariyaTarunVidyaarthiSaaptaahikCount = 0, SankalpaNagariyaTarunVyavasaayeeSaaptaahikCount = 0, SankalpaNagariyaProudhSaaptaahikCount = 0, SankalpaNagariyaTotalSaaptaahikCount = 0;
                            //Int32 SankalpaGraaminBaalSaaptaahikCount = 0, SankalpaGraaminTarunVidyaarthiSaaptaahikCount = 0, SankalpaGraaminTarunVyavasaayeeSaaptaahikCount = 0, SankalpaGraaminProudhSaaptaahikCount = 0, SankalpaGraaminTotalSaaptaahikCount = 0;

                            //Int32 AllVayogatTotalSankalpitShaakhaCount = 0, AllVayogatTotalSankalpitSaptahikMilanCount = 0, AllVayogatTotalSankalpitMaasikMilanCount = 0, AllVayogatTotalSankalpitSanghaMandaliCount = 0;
                            List<ShaakhaaCountByVayogat> svList = new List<ShaakhaaCountByVayogat>();
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                Int32 gramSaaptaahikCount = 0, gramSankalpitSaaptaahikCount=0, nagarSaaptaahikCount=0, nagarSankalpitSaaptaahikCount = 0;
                                ShaakhaaCountByVayogat svObject = new ShaakhaaCountByVayogat();
                                svObject.VayogatID = Convert.ToInt32(drReader["VayogatID"]);
                                svObject.VayogatCode = drReader["VayogatCode"].ToString();
                                svObject.ShaakhaaCount = (drReader["ShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaCount"]));
                                svObject.SankalpitShaakhaaCount = (drReader["SankalpitShaakhaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpitShaakhaaCount"]));
                                svObject.SaaptaahikCount = (drReader["SaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SaaptaahikCount"]));
                                svObject.SankalpitSaaptaahikCount = (drReader["SankalpitSaaptaahikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpitSaaptaahikCount"]));
                                svObject.MaasikMilanCount = (drReader["MaasikMilanCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["MaasikMilanCount"]));
                                svObject.SanghaMandaliCount = (drReader["SanghaMandaliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SanghaMandaliCount"]));
                                svObject.SankalpitMaasikMilanCount = (drReader["SankalpitMaasikMilanCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpitMaasikMilanCount"]));
                                svObject.SankalpitSanghaMandaliCount = (drReader["SankalpitSanghaMandaliCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SankalpitSanghaMandaliCount"]));

                                gramSaaptaahikCount = (drReader["gramSaaptaahikCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["gramSaaptaahikCount"]));
                                gramSankalpitSaaptaahikCount = (drReader["gramSankalpitSaaptaahikCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["gramSankalpitSaaptaahikCount"]));
                                nagarSaaptaahikCount = (drReader["nagarSaaptaahikCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["nagarSaaptaahikCount"]));
                                nagarSankalpitSaaptaahikCount = (drReader["nagarSankalpitSaaptaahikCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["nagarSankalpitSaaptaahikCount"]));

                                BaalTotalSankalpitShaakhaCount = BaalTotalSankalpitShaakhaCount + (svObject.ShaakhaaCount ?? 0) + (svObject.SankalpitShaakhaaCount ?? 0);
                                BaalTotalSankalpitSaptahikMilanCount = BaalTotalSankalpitSaptahikMilanCount + (svObject.SaaptaahikCount ?? 0) + (svObject.SankalpitSaaptaahikCount ?? 0);
                                BaalTotalSankalpitMaasikMilanCount = BaalTotalSankalpitMaasikMilanCount + (svObject.MaasikMilanCount ?? 0) + (svObject.SankalpitMaasikMilanCount ?? 0);
                                BaalTotalSankalpitSanghaMandaliCount = BaalTotalSankalpitSanghaMandaliCount + (svObject.SanghaMandaliCount ?? 0) + (svObject.SankalpitSanghaMandaliCount ?? 0);

                                if (svObject.VayogatID == 37)
                                {
                                    obj.AllVayogatTotalSankalpitShaakhaCount = obj.BaalTotalSankalpitShaakhaCount + obj.MahavidyalayinTotalSankalpitShaakhaCount + obj.TarunTotalSankalpitShaakhaCount + obj.ProudhTotalSankalpitShaakhaCount;
                                    obj.BaalTotalSankalpitShaakhaCount = BaalTotalSankalpitShaakhaCount;
                                    obj.BaalTotalSankalpitSaptahikMilanCount = BaalTotalSankalpitSaptahikMilanCount;
                                    obj.BaalTotalSankalpitMaasikMilanCount = BaalTotalSankalpitMaasikMilanCount;
                                    obj.BaalTotalSankalpitSanghaMandaliCount = BaalTotalSankalpitSanghaMandaliCount;

                                    obj.SankalpaNagariyaBaalSaaptaahikCount =   nagarSaaptaahikCount + nagarSankalpitSaaptaahikCount;
                                    obj.SankalpaGraaminBaalSaaptaahikCount = gramSaaptaahikCount + gramSankalpitSaaptaahikCount;

                                }

                                MahavidyalayinTotalSankalpitShaakhaCount = 0; MahavidyalayinTotalSankalpitSaptahikMilanCount = 0; MahavidyalayinTotalSankalpitMaasikMilanCount = 0; MahavidyalayinTotalSankalpitSanghaMandaliCount = 0;


                                MahavidyalayinTotalSankalpitShaakhaCount = MahavidyalayinTotalSankalpitShaakhaCount + (svObject.ShaakhaaCount ?? 0) + (svObject.SankalpitShaakhaaCount ?? 0);
                                MahavidyalayinTotalSankalpitSaptahikMilanCount = MahavidyalayinTotalSankalpitSaptahikMilanCount + (svObject.SaaptaahikCount ?? 0) + (svObject.SankalpitSaaptaahikCount ?? 0);
                                MahavidyalayinTotalSankalpitMaasikMilanCount = MahavidyalayinTotalSankalpitMaasikMilanCount + (svObject.MaasikMilanCount ?? 0) + (svObject.SankalpitMaasikMilanCount ?? 0);
                                MahavidyalayinTotalSankalpitSanghaMandaliCount = MahavidyalayinTotalSankalpitSanghaMandaliCount + (svObject.SanghaMandaliCount ?? 0) + (svObject.SankalpitSanghaMandaliCount ?? 0);

                                if (svObject.VayogatID == 38)
                                {
                                    obj.MahavidyalayinTotalSankalpitShaakhaCount = MahavidyalayinTotalSankalpitShaakhaCount;
                                    obj.MahavidyalayinTotalSankalpitSaptahikMilanCount = MahavidyalayinTotalSankalpitSaptahikMilanCount;
                                    obj.MahavidyalayinTotalSankalpitMaasikMilanCount = MahavidyalayinTotalSankalpitMaasikMilanCount;
                                    obj.MahavidyalayinTotalSankalpitSanghaMandaliCount = MahavidyalayinTotalSankalpitSanghaMandaliCount;

                                    obj.SankalpaNagariyaTarunVidyaarthiSaaptaahikCount = nagarSaaptaahikCount + nagarSankalpitSaaptaahikCount;
                                    obj.SankalpaGraaminTarunVidyaarthiSaaptaahikCount = gramSaaptaahikCount + gramSankalpitSaaptaahikCount;
                                }


                                TarunTotalSankalpitShaakhaCount = 0; TarunTotalSankalpitSaptahikMilanCount = 0; TarunTotalSankalpitMaasikMilanCount = 0; TarunTotalSankalpitSanghaMandaliCount = 0;

                                TarunTotalSankalpitShaakhaCount = TarunTotalSankalpitShaakhaCount + (svObject.ShaakhaaCount ?? 0) + (svObject.SankalpitShaakhaaCount ?? 0);
                                TarunTotalSankalpitSaptahikMilanCount = TarunTotalSankalpitSaptahikMilanCount + (svObject.SaaptaahikCount ?? 0) + (svObject.SankalpitSaaptaahikCount ?? 0);
                                TarunTotalSankalpitMaasikMilanCount = TarunTotalSankalpitMaasikMilanCount + (svObject.MaasikMilanCount ?? 0) + (svObject.SankalpitMaasikMilanCount ?? 0);
                                TarunTotalSankalpitSanghaMandaliCount = TarunTotalSankalpitSanghaMandaliCount + (svObject.SanghaMandaliCount ?? 0) + (svObject.SankalpitSanghaMandaliCount ?? 0);

                                if (svObject.VayogatID == 39)
                                {
                                    obj.TarunTotalSankalpitShaakhaCount = TarunTotalSankalpitShaakhaCount;
                                    obj.TarunTotalSankalpitSaptahikMilanCount = TarunTotalSankalpitSaptahikMilanCount;
                                    obj.TarunTotalSankalpitMaasikMilanCount = TarunTotalSankalpitMaasikMilanCount;
                                    obj.TarunTotalSankalpitSanghaMandaliCount = TarunTotalSankalpitSanghaMandaliCount;

                                    obj.SankalpaNagariyaTarunVyavasaayeeSaaptaahikCount = nagarSaaptaahikCount + nagarSankalpitSaaptaahikCount;
                                    obj.SankalpaGraaminTarunVyavasaayeeSaaptaahikCount = gramSaaptaahikCount + gramSankalpitSaaptaahikCount;
                                }

                                ProudhTotalSankalpitShaakhaCount = 0; ProudhTotalSankalpitSaptahikMilanCount = 0; ProudhTotalSankalpitMaasikMilanCount = 0; ProudhTotalSankalpitSanghaMandaliCount = 0;

                                ProudhTotalSankalpitShaakhaCount = ProudhTotalSankalpitShaakhaCount + (svObject.ShaakhaaCount ?? 0) + (svObject.SankalpitShaakhaaCount ?? 0);
                                ProudhTotalSankalpitSaptahikMilanCount = ProudhTotalSankalpitSaptahikMilanCount + (svObject.SaaptaahikCount ?? 0) + (svObject.SankalpitSaaptaahikCount ?? 0);
                                ProudhTotalSankalpitMaasikMilanCount = ProudhTotalSankalpitMaasikMilanCount + (svObject.MaasikMilanCount ?? 0) + (svObject.SankalpitMaasikMilanCount ?? 0);
                                ProudhTotalSankalpitSanghaMandaliCount = ProudhTotalSankalpitSanghaMandaliCount + (svObject.SanghaMandaliCount ?? 0) + (svObject.SankalpitSanghaMandaliCount ?? 0);

                                if (svObject.VayogatID == 40)
                                {
                                    obj.ProudhTotalSankalpitShaakhaCount = ProudhTotalSankalpitShaakhaCount;
                                    obj.ProudhTotalSankalpitSaptahikMilanCount = ProudhTotalSankalpitSaptahikMilanCount;
                                    obj.ProudhTotalSankalpitMaasikMilanCount = ProudhTotalSankalpitMaasikMilanCount;
                                    obj.ProudhTotalSankalpitSanghaMandaliCount = ProudhTotalSankalpitSanghaMandaliCount;

                                    obj.SankalpaNagariyaProudhSaaptaahikCount = nagarSaaptaahikCount + nagarSankalpitSaaptaahikCount;
                                    obj.SankalpaGraaminProudhSaaptaahikCount = gramSaaptaahikCount + gramSankalpitSaaptaahikCount;
                                }



                            }

                            #endregion
                            obj.SankalpaNagariyaTotalSaaptaahikCount = obj.SankalpaNagariyaBaalSaaptaahikCount + obj.SankalpaNagariyaTarunVidyaarthiSaaptaahikCount + obj.SankalpaNagariyaTarunVyavasaayeeSaaptaahikCount + obj.SankalpaNagariyaProudhSaaptaahikCount;
                            obj.SankalpaGraaminTotalSaaptaahikCount = obj.SankalpaGraaminBaalSaaptaahikCount + obj.SankalpaGraaminTarunVidyaarthiSaaptaahikCount + obj.SankalpaGraaminTarunVyavasaayeeSaaptaahikCount + obj.SankalpaGraaminProudhSaaptaahikCount;
                            obj.AllVayogatTotalSankalpitShaakhaCount = obj.BaalTotalSankalpitShaakhaCount + obj.MahavidyalayinTotalSankalpitShaakhaCount + obj.TarunTotalSankalpitShaakhaCount + obj.ProudhTotalSankalpitShaakhaCount;
                            obj.AllVayogatTotalSankalpitSaptahikMilanCount = obj.BaalTotalSankalpitSaptahikMilanCount + obj.MahavidyalayinTotalSankalpitSaptahikMilanCount + obj.TarunTotalSankalpitSaptahikMilanCount + obj.ProudhTotalSankalpitSaptahikMilanCount;
                            obj.AllVayogatTotalSankalpitMaasikMilanCount = obj.BaalTotalSankalpitMaasikMilanCount + obj.MahavidyalayinTotalSankalpitMaasikMilanCount + obj.TarunTotalSankalpitMaasikMilanCount + obj.ProudhTotalSankalpitMaasikMilanCount;
                            obj.AllVayogatTotalSankalpitSanghaMandaliCount = obj.BaalTotalSankalpitSanghaMandaliCount + obj.MahavidyalayinTotalSankalpitSanghaMandaliCount + obj.TarunTotalSankalpitSanghaMandaliCount + obj.ProudhTotalSankalpitSanghaMandaliCount;

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return obj;
        }
        #endregion

        public static List<HelpVideoBALwcf> GetHelpVideosForApp(Int32? appUserID)
        {
            List<HelpVideoBALwcf> lstHelpVideos = new List<HelpVideoBALwcf>();
            HelpVideoBALwcf obj;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetHelpVideosForApp";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            obj = new HelpVideoBALwcf();
                            obj.HelpVideoID = (drReader["HelpVideoID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["HelpVideoID"]));
                            obj.ResourceLabel = drReader["ResourceLabel"].ToString();
                            obj.ButtonLabel = drReader["ButtonLabel"].ToString();
                            obj.ResourceLink = drReader["ResourceLink"].ToString();

                            lstHelpVideos.Add(obj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstHelpVideos;
        }



        public static List<AbhiyaanMaster> getabhiyaan()
        {
            List<AbhiyaanMaster> swList = new List<AbhiyaanMaster>();
            String connectionString = CommonUtils.ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spgetabhiyaan";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;

                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                AbhiyaanMaster swObject = new AbhiyaanMaster();
                                swObject.AbhiyaanID = drReader["AbhiyaanID"] != DBNull.Value ? Convert.ToInt32(drReader["AbhiyaanID"]) : 0;
                                swObject.PraantID = drReader["PraantID"] != DBNull.Value ? (int?)drReader["PraantID"] : null;
                                swObject.AbhiyaanName = drReader["AbhiyaanName"] != DBNull.Value ? drReader["AbhiyaanName"].ToString() : null;
                                swObject.Remark = drReader["Remark"] != DBNull.Value ? drReader["Remark"].ToString() : null;

                                swList.Add(swObject);
                            }
                        }
                    }

                    return swList;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public static bool SaveAbhiyanSwayamsevak(SaveAbhiyanSwayamsevak sanghaShikshan)
        {

            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveAbhiyanSwayamsevak";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;
                    cmd.Parameters.AddWithValue("@AbhiyanSwayamsevakID", sanghaShikshan.AbhiyanSwayamsevakID);
                    cmd.Parameters.AddWithValue("@AbhiyanID", sanghaShikshan.AbhiyaanID);
                    cmd.Parameters.AddWithValue("@SwayamsevakID", sanghaShikshan.SwayamsevakID);
                    cmd.Parameters.AddWithValue("@LevelID", sanghaShikshan.LevelID);
                    cmd.Parameters.AddWithValue("@AbhiyaDaayitvaID", sanghaShikshan.AbhiyanDaayitvaID);
                    cmd.Parameters.AddWithValue("@bhaag_id", sanghaShikshan.bhaag_id);
                    cmd.Parameters.AddWithValue("@nagar_id", sanghaShikshan.nagar_id);
                    cmd.Parameters.AddWithValue("@vasti_id", sanghaShikshan.vasti_id);
                    cmd.Parameters.AddWithValue("@mandal_id", sanghaShikshan.mandal_id);
                    cmd.Parameters.AddWithValue("@gram_id", sanghaShikshan.gram_id);
                    cmd.Parameters.AddWithValue("@DaayitvaName", sanghaShikshan.DaayitvaName);
                    cmd.Parameters.AddWithValue("@ParticipantName", sanghaShikshan.full_name);
                    cmd.Parameters.AddWithValue("@ParticipantNumber", sanghaShikshan.MobileNo);
                    cmd.Parameters.AddWithValue("@SansthaType", sanghaShikshan.samajik_sanstha);
                    cmd.Parameters.AddWithValue("@SansthaName", sanghaShikshan.sanstha_name);
                    cmd.Parameters.AddWithValue("@Email", sanghaShikshan.Email);
                    cmd.Parameters.AddWithValue("@SansthaPadh", sanghaShikshan.SansthaPadh);
                    cmd.Parameters.AddWithValue("@LevelName", sanghaShikshan.LevelName);
                    cmd.Parameters.AddWithValue("@Mahangarid", sanghaShikshan.Mahangarid);
                    cmd.Parameters.AddWithValue("@Vibhagid", sanghaShikshan.Vibhagid);

                    int total = cmd.ExecuteNonQuery();
                    return true;

                }
            }

            catch (Exception e)
            {
                throw e;
                return false;
            }

        }

        public static List<AbhiyanSwayamsevak> getAbhiyanSwayamsevak(GetAbhiyanSwayamsevakRequest objRequest)
        {
            List<AbhiyanSwayamsevak> swList = new List<AbhiyanSwayamsevak>();
            String connectionString = CommonUtils.ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "GetAbhiyanSwayamsevak";
                        cmd.Parameters.AddWithValue("@Abhiyaanid", objRequest.Abhiyaanid);
                        cmd.Parameters.AddWithValue("@Userid", objRequest.Userid);
                        cmd.Parameters.AddWithValue("@geounitid", objRequest.geounitid);
                        cmd.Parameters.AddWithValue("@levelid", objRequest.levelid);
                        cmd.Parameters.AddWithValue("@Daayitva", objRequest.Daayitva);
                        cmd.Parameters.AddWithValue("@Mahanagar", objRequest.Mahanagar);
                        cmd.Parameters.AddWithValue("@Vibhag", objRequest.Vibhag);
                        cmd.Parameters.AddWithValue("@BhaagID", objRequest.BhaagID);
                        cmd.Parameters.AddWithValue("@NagarID", objRequest.NagarID);
                        cmd.Parameters.AddWithValue("@MandalID", objRequest.MandalID);
                        cmd.Parameters.AddWithValue("@VastiID", objRequest.VastiID);
                        cmd.Parameters.AddWithValue("@GramID", objRequest.GramID);
                        cmd.Parameters.AddWithValue("@MobileNo", objRequest.MobileNo);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;

                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {

                                AbhiyanSwayamsevak swObject = new AbhiyanSwayamsevak();
                                swObject.AbhiyanSwayamsevakID = drReader["AbhiyanSwayamsevakID"] != DBNull.Value ? Convert.ToInt32(drReader["AbhiyanSwayamsevakID"]) : 0;
                                swObject.AbhiyanID = drReader["AbhiyanID"] != DBNull.Value ? Convert.ToInt32(drReader["AbhiyanID"]) : 0;
                                swObject.SwayamsevakID = drReader["SwayamsevakID"] != DBNull.Value ? Convert.ToInt32(drReader["SwayamsevakID"]) : 0;
                                swObject.ParticipantName = drReader["ParticipantName"] != DBNull.Value ? drReader["ParticipantName"].ToString() : null;
                                swObject.ParticipantNumber = drReader["ParticipantNumber"] != DBNull.Value ? drReader["ParticipantNumber"].ToString() : null;
                                swObject.SansthaType = drReader["SansthaType"] != DBNull.Value ? drReader["SansthaType"].ToString() : null;
                                swObject.SansthaName = drReader["SansthaName"] != DBNull.Value ? drReader["SansthaName"].ToString() : null;
                                swObject.LevelID = drReader["LevelID"] != DBNull.Value ? Convert.ToInt32(drReader["LevelID"]) : 0;
                                swObject.AbhiyaDaayitvaID = drReader["AbhiyaDaayitvaID"] != DBNull.Value ? Convert.ToInt32(drReader["AbhiyaDaayitvaID"]) : 0;
                                swObject.bhaag_id = drReader["bhaag_id"] != DBNull.Value ? Convert.ToInt32(drReader["bhaag_id"]) : 0;
                                swObject.nagar_id = drReader["nagar_id"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_id"]) : 0;
                                swObject.vasti_id = drReader["vasti_id"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_id"]) : 0;
                                swObject.Email = drReader["Email"] != DBNull.Value ? drReader["Email"].ToString() : null;
                                swObject.SansthaPadh = drReader["SansthaPadh"] != DBNull.Value ? drReader["SansthaPadh"].ToString() : null;
                                //swObject.LevelName = drReader["LevelName"] != DBNull.Value ? drReader["LevelName"].ToString() : null;
                                swObject.DaayityaName = drReader["DaayityaName"] != DBNull.Value ? drReader["DaayityaName"].ToString() : null;

                                //------ New Added Fields
                                swObject.AppPassword = drReader["AppPassword"] != DBNull.Value ? drReader["AppPassword"].ToString() : null;
                                swObject.GeoUnitID = drReader["GeoUnitID"] != DBNull.Value ? drReader["GeoUnitID"].ToString() : null;
                                swObject.IsActive = drReader["IsActive"] != DBNull.Value ? Convert.ToInt32(drReader["IsActive"]) : 0;
                                swObject.PraantID = drReader["PraantID"] != DBNull.Value ? Convert.ToInt32(drReader["PraantID"]) : 0;
                                swObject.PreferredLanguageID = drReader["PreferredLanguageID"] != DBNull.Value ? Convert.ToInt32(drReader["PreferredLanguageID"]) : 0;
                                swObject.mandal_id = drReader["mandal_id"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_id"]) : 0;
                                swObject.gram_id = drReader["gram_id"] != DBNull.Value ? Convert.ToInt32(drReader["gram_id"]) : 0;

                                swObject.VibhaagId = drReader["VibhaagId"] != DBNull.Value ? Convert.ToInt32(drReader["VibhaagId"]) : 0;
                                swObject.MahanagarId = drReader["MahanagarId"] != DBNull.Value ? Convert.ToInt32(drReader["MahanagarId"]) : 0;

                                swObject.ParentPraantID = drReader["ParentPraantID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentPraantID"]) : 0;
                                swObject.ParentMahaanagarID = drReader["ParentMahaanagarID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentMahaanagarID"]) : 0;
                                swObject.ParentVibhaagID = drReader["ParentVibhaagID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentVibhaagID"]) : 0;
                                swObject.ParentBhaagID = drReader["ParentBhaagID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentBhaagID"]) : 0;
                                swObject.ParentNagarID = drReader["ParentNagarID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentNagarID"]) : 0;
                                swObject.ParentShaharID = drReader["ParentShaharID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentShaharID"]) : 0;
                                swObject.ParentMandalID = drReader["ParentMandalID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentMandalID"]) : 0;
                                swObject.ParentGraamID = drReader["ParentGraamID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentGraamID"]) : 0;
                                swObject.ParentVastiID = drReader["ParentVastiID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentVastiID"]) : 0;


                                swList.Add(swObject);
                            }
                        }
                    }

                    return swList;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static bool SaveUpdateAbhiyanGruhasampark(SaveUpdateAbhiyanGruhasamparkRequest objRequest)
        {

            String connectionString = CommonUtils.ConnectionString;
            try
            {
                DataTable dataTable = ConvertListToDataTable(objRequest.VisheshVyakti);

                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spSaveUpdateAbhiyanGruhasampark";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;
                    cmd.Parameters.AddWithValue("@AbhiyanID", objRequest.AbhiyanID);
                    cmd.Parameters.AddWithValue("@AbhiyanDate", objRequest.AbhiyanDate);
                    cmd.Parameters.AddWithValue("@GruhasamparkCount", objRequest.GruhasamparkCount);
                    cmd.Parameters.AddWithValue("@VastiID", objRequest.vasti_id);
                    cmd.Parameters.AddWithValue("@CreatedByID", objRequest.CreatedByID);
                    cmd.Parameters.AddWithValue("@GramID", objRequest.gram_id);

                    cmd.Parameters.AddWithValue("@SmallBaithak", objRequest.SmallBaithak);
                    cmd.Parameters.AddWithValue("@SmallBaithakCount", objRequest.SmallBaithakCount);
                    cmd.Parameters.AddWithValue("@SmallBaithakMenCount", objRequest.SmallBaithakMenCount);
                    cmd.Parameters.AddWithValue("@SmallBaithakWomenCount", objRequest.SmallBaithakWomenCount);

                    SqlParameter parameter = new SqlParameter("@dtVisheshVyakti", SqlDbType.Structured);
                    parameter.Value = dataTable;
                    cmd.Parameters.Add(parameter);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }

            catch (Exception e)
            {
                throw e;
                return false;
            }

        }


        public static AbhiyanGruhasamparkList GetAbhiyanGruhasamparkResponse(AbhiyanGruhasamparkRequest objRequest)
        {


            AbhiyanGruhasamparkList swObject = new AbhiyanGruhasamparkList();
            List<GetAbhiyanGruhasamparkkalchaaajchacount> count = new List<GetAbhiyanGruhasamparkkalchaaajchacount>();


            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "GetAbhiyanGruhasampark";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@CreatedByID", objRequest.CreatedByID);
                        cmd.Parameters.AddWithValue("@AbhiyaanID", objRequest.AbhiyaanID);
                        cmd.Parameters.AddWithValue("@Mahanagar", objRequest.Mahanagar);
                        cmd.Parameters.AddWithValue("@Vibhag", objRequest.Vibhag);
                        cmd.Parameters.AddWithValue("@BhaagID", objRequest.BhaagID);
                        cmd.Parameters.AddWithValue("@NagarID", objRequest.NagarID);
                        cmd.Parameters.AddWithValue("@MandalID", objRequest.MandalID);
                        cmd.Parameters.AddWithValue("@VastiID", objRequest.VastiID);
                        cmd.Parameters.AddWithValue("@GramID", objRequest.GramID);
                        cmd.Parameters.AddWithValue("@type", objRequest.type);
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {

                            while (drReader.Read())
                            {
                                swObject.PKalchaCount = drReader["PKalchaCount"] != DBNull.Value ? Convert.ToInt32(drReader["PKalchaCount"].ToString()) : 0;
                                swObject.PAajCount = drReader["PAajCount"] != DBNull.Value ? Convert.ToInt32(drReader["PAajCount"].ToString()) : 0;
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                swObject.PEkunCount = drReader["PEkunCount"] != DBNull.Value ? Convert.ToInt32(drReader["PEkunCount"]) : 0;
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                swObject.SMyKalchaCount = drReader["SMyKalchaCount"] != DBNull.Value ? Convert.ToInt32(drReader["SMyKalchaCount"].ToString()) : 0;
                                swObject.SMyaajchaCount = drReader["SMyaajchaCount"] != DBNull.Value ? Convert.ToInt32(drReader["SMyaajchaCount"].ToString()) : 0;

                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                swObject.STotalCount = drReader["STotalCount"] != DBNull.Value ? Convert.ToInt32(drReader["STotalCount"]) : 0;

                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {

                                swObject.AnyaKalchaCount = drReader["AnyaKalchaCount"] != DBNull.Value ? Convert.ToInt32(drReader["AnyaKalchaCount"].ToString()) : 0;

                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {

                                swObject.AnayaEkunCount = drReader["AnayaEkunCount"] != DBNull.Value ? Convert.ToInt32(drReader["AnayaEkunCount"]) : 0;

                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {

                                swObject.EkunNagar = drReader["EkunNagar"] != DBNull.Value ? Convert.ToInt32(drReader["EkunNagar"].ToString()) : 0;
                                swObject.EkunTaluka = drReader["EkunTaluka"] != DBNull.Value ? Convert.ToInt32(drReader["EkunTaluka"].ToString()) : 0;
                                swObject.AbhiyanNagarCount = drReader["AbhiyanNagarCount"] != DBNull.Value ? Convert.ToInt32(drReader["AbhiyanNagarCount"]) : 0;
                                swObject.AbhiyanTalukaCount = drReader["AbhiyanTalukaCount"] != DBNull.Value ? Convert.ToInt32(drReader["AbhiyanTalukaCount"]) : 0;
                                swObject.EkunVasti = drReader["EkunVasti"] != DBNull.Value ? Convert.ToInt32(drReader["EkunVasti"].ToString()) : 0;
                                swObject.AbhiyanVastiCount = drReader["AbhiyanVastiCount"] != DBNull.Value ? Convert.ToInt32(drReader["AbhiyanVastiCount"]) : 0;
                                swObject.EkunMandal = drReader["EkunMandal"] != DBNull.Value ? Convert.ToInt32(drReader["EkunMandal"].ToString()) : 0;
                                swObject.AbhiyanMandalCount = drReader["AbhiyanMandalCount"] != DBNull.Value ? Convert.ToInt32(drReader["AbhiyanMandalCount"]) : 0;
                                swObject.EkunGram = drReader["EkunGram"] != DBNull.Value ? Convert.ToInt32(drReader["EkunGram"].ToString()) : 0;
                                swObject.AbhiyanGramCount = drReader["AbhiyanGramCount"] != DBNull.Value ? Convert.ToInt32(drReader["AbhiyanGramCount"]) : 0;

                            }

                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                swObject.Dharmik = drReader["Dharmik"] != DBNull.Value ? Convert.ToInt32(drReader["Dharmik"].ToString()) : 0;
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                swObject.Samajik = drReader["Samajik"] != DBNull.Value ? Convert.ToInt32(drReader["Samajik"]) : 0;
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                swObject.Shaishanik = drReader["Shaishanik"] != DBNull.Value ? Convert.ToInt32(drReader["Shaishanik"]) : 0;
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                swObject.Sewa = drReader["Sewa"] != DBNull.Value ? Convert.ToInt32(drReader["Sewa"]) : 0;
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                swObject.Sanskrutik = drReader["Sanskrutik"] != DBNull.Value ? Convert.ToInt32(drReader["Sanskrutik"]) : 0;
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                swObject.Anya = drReader["Anya"] != DBNull.Value ? Convert.ToInt32(drReader["Anya"]) : 0;
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                swObject.AnukulDharmik = drReader["AnukulDharmik"] != DBNull.Value ? Convert.ToInt32(drReader["AnukulDharmik"]) : 0;
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                swObject.PratikulSamajik = drReader["PratikulSamajik"] != DBNull.Value ? Convert.ToInt32(drReader["PratikulSamajik"]) : 0;
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                swObject.TShaishanik = drReader["TShaishanik"] != DBNull.Value ? Convert.ToInt32(drReader["TShaishanik"]) : 0;
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                swObject.JSewa = drReader["JSewa"] != DBNull.Value ? Convert.ToInt32(drReader["JSewa"]) : 0;
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                swObject.JSSanskrutik = drReader["JSSanskrutik"] != DBNull.Value ? Convert.ToInt32(drReader["JSSanskrutik"]) : 0;
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {

                                GetAbhiyanGruhasamparkkalchaaajchacount Object = new GetAbhiyanGruhasamparkkalchaaajchacount();
                                Object.naav = drReader["naav"].ToString();
                                Object.aajchacount = drReader["aajchacount"] != DBNull.Value ? Convert.ToInt32(drReader["aajchacount"].ToString()) : 0;
                                Object.kalchacount = drReader["kalchacount"] != DBNull.Value ? Convert.ToInt32(drReader["kalchacount"].ToString()) : 0;
                                Object.total = drReader["total"] != DBNull.Value ? Convert.ToInt32(drReader["total"].ToString()) : 0;


                                Object.isKalchaChotaBaithak = drReader["isKalchaChotaBaithak"] != DBNull.Value ? Convert.ToInt32(drReader["isKalchaChotaBaithak"].ToString()) : 0;
                                Object.isaajchaChotaBaithak = drReader["isaajchaChotaBaithak"] != DBNull.Value ? Convert.ToInt32(drReader["isaajchaChotaBaithak"].ToString()) : 0;
                                Object.isTotalChotaBaithak = drReader["isTotalChotaBaithak"] != DBNull.Value ? Convert.ToInt32(drReader["isTotalChotaBaithak"].ToString()) : 0;
                                Object.kalchaChotaBaithakcount = drReader["kalchaChotaBaithakcount"] != DBNull.Value ? Convert.ToInt32(drReader["kalchaChotaBaithakcount"].ToString()) : 0;
                                Object.aajchaChotaBaithakcount = drReader["aajchaChotaBaithakcount"] != DBNull.Value ? Convert.ToInt32(drReader["aajchaChotaBaithakcount"].ToString()) : 0;

                                Object.kalchaChotaBaithakcountMale = drReader["kalchaChotaBaithakcountMale"] != DBNull.Value ? Convert.ToInt32(drReader["kalchaChotaBaithakcountMale"].ToString()) : 0;
                                Object.aajchaChotaBaithakcountMale = drReader["aajchaChotaBaithakcountMale"] != DBNull.Value ? Convert.ToInt32(drReader["aajchaChotaBaithakcountMale"].ToString()) : 0;
                                Object.kalchaChotaBaithakcountFemale = drReader["kalchaChotaBaithakcountFemale"] != DBNull.Value ? Convert.ToInt32(drReader["kalchaChotaBaithakcountFemale"].ToString()) : 0;
                                Object.aajchaChotaBaithakcountFemale = drReader["aajchaChotaBaithakcountFemale"] != DBNull.Value ? Convert.ToInt32(drReader["aajchaChotaBaithakcountFemale"].ToString()) : 0;
                                Object.totalChotaBaithak = drReader["totalChotaBaithak"] != DBNull.Value ? Convert.ToInt32(drReader["totalChotaBaithak"].ToString()) : 0;
                                Object.totalChotaBaithakMale = drReader["totalChotaBaithakMale"] != DBNull.Value ? Convert.ToInt32(drReader["totalChotaBaithakMale"].ToString()) : 0;
                                Object.totalChotaBaithakFemale = drReader["totalChotaBaithakFemale"] != DBNull.Value ? Convert.ToInt32(drReader["totalChotaBaithakFemale"].ToString()) : 0;

                                count.Add(Object);
                            }
                            swObject.abhiyaancount = count.ToList();
                        }
                    }

                    return swObject;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static List<GruhasamparkVisheshVyaktiList> GruhasamparkVisheshVyakti(GruhasamparkVisheshVyaktiRequest objRequest)
        {
            List<GruhasamparkVisheshVyaktiList> swList = new List<GruhasamparkVisheshVyaktiList>();
            String connectionString = CommonUtils.ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spGetVisheshVyakti";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@AbhiyaanID", objRequest.AbhiyaanID);
                        cmd.Parameters.AddWithValue("@SanstyaType", objRequest.SanstyaType).SqlDbType = SqlDbType.NVarChar;
                        cmd.Parameters.AddWithValue("@Vishesh", objRequest.Vishesh).SqlDbType = SqlDbType.NVarChar;
                        cmd.Parameters.AddWithValue("@Mahanagar", objRequest.Mahanagar);
                        cmd.Parameters.AddWithValue("@Vibhag", objRequest.Vibhag);
                        cmd.Parameters.AddWithValue("@BhaagID", objRequest.BhaagID);
                        cmd.Parameters.AddWithValue("@NagarID", objRequest.NagarID);
                        cmd.Parameters.AddWithValue("@MandalID", objRequest.MandalID);
                        cmd.Parameters.AddWithValue("@VastiID", objRequest.VastiID);
                        cmd.Parameters.AddWithValue("@GramID", objRequest.GramID);
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                GruhasamparkVisheshVyaktiList swObject = new GruhasamparkVisheshVyaktiList();
                                swObject.GruhasamparkVisheshID = drReader["GruhasamparkVisheshID"] != DBNull.Value ? Convert.ToInt32(drReader["GruhasamparkVisheshID"]) : 0;
                                swObject.GruhasamparkID = drReader["GruhasamparkID"] != DBNull.Value ? Convert.ToInt32(drReader["GruhasamparkID"]) : 0;
                                swObject.VisheshVyaktiName = drReader["VisheshVyaktiName"] != DBNull.Value ? drReader["VisheshVyaktiName"].ToString() : "";
                                swObject.MobileNumber = drReader["MobileNumber"] != DBNull.Value ? drReader["MobileNumber"].ToString() : "";
                                swObject.Email = drReader["Email"] != DBNull.Value ? drReader["Email"].ToString() : "";
                                swObject.SansthaType = drReader["SansthaType"] != DBNull.Value ? drReader["SansthaType"].ToString() : "";
                                swObject.SansthaName = drReader["SansthaName"] != DBNull.Value ? drReader["SansthaName"].ToString() : "";
                                swObject.VisheshNote = drReader["VisheshNote"] != DBNull.Value ? drReader["VisheshNote"].ToString() : "";
                                swObject.AnyaVishesh = drReader["AnyaVishesh"] != DBNull.Value ? drReader["AnyaVishesh"].ToString() : "";
                                swObject.SansthaPadh = drReader["SansthaPadh"] != DBNull.Value ? drReader["SansthaPadh"].ToString() : "";


                                swObject.ParentPraantID = drReader["ParentPraantID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentPraantID"]) : 0;
                                swObject.ParentMahaanagarID = drReader["ParentMahaanagarID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentMahaanagarID"]) : 0;
                                swObject.ParentVibhaagID = drReader["ParentVibhaagID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentVibhaagID"]) : 0;
                                swObject.ParentBhaagID = drReader["ParentBhaagID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentBhaagID"]) : 0;
                                swObject.ParentNagarID = drReader["ParentNagarID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentNagarID"]) : 0;
                                swObject.ParentShaharID = drReader["ParentShaharID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentShaharID"]) : 0;
                                swObject.ParentMandalID = drReader["ParentMandalID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentMandalID"]) : 0;
                                swObject.ParentGraamID = drReader["ParentGraamID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentGraamID"]) : 0;
                                swObject.ParentVastiID = drReader["ParentVastiID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentVastiID"]) : 0;

                                swList.Add(swObject);
                            }
                        }
                    }

                    return swList;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }





        public static DataTable ConvertListToDataTable<T>(List<T> list)
        {
            DataTable dataTable = new DataTable();

            // Get the properties of the type
            var properties = typeof(T).GetProperties();

            // Add columns to the DataTable
            foreach (var property in properties)
            {
                dataTable.Columns.Add(property.Name, property.PropertyType);
            }

            // Add rows to the DataTable
            foreach (var item in list)
            {
                DataRow row = dataTable.NewRow();

                foreach (var property in properties)
                {
                    row[property.Name] = property.GetValue(item);
                }

                dataTable.Rows.Add(row);
            }

            return dataTable;
        }

        public static bool sendmail(mail mail)
        {

            String connectionString = CommonUtils.ConnectionString;
            try
            {
                string returnmsg = "";
                string Folder = System.Web.HttpContext.Current.Server.MapPath("~/Images");

                byte[] imageBytes = Convert.FromBase64String(mail.file);
                string fileName = $"{Guid.NewGuid()}.{mail.ext}";
                string fullFilePath = Path.Combine(Folder, fileName);

                File.WriteAllBytes(fullFilePath, imageBytes);


                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spsendemail";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;
                    cmd.Parameters.AddWithValue("@userid", mail.userid);
                    cmd.Parameters.Add("@msg", SqlDbType.NVarChar).Value = mail.msg;
                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {

                            string SendTo = drReader["sendto"].ToString();
                            string emailbody = drReader["emailbody"].ToString();
                            string EmailSubject = drReader["emailsubject"].ToString();
                            string UserID = drReader["fromemail"].ToString();
                            string FromMailID = drReader["fromemail"].ToString();
                            string MailPassword = drReader["Password"].ToString();
                            string HostName = drReader["HostServer"].ToString();
                            string fromname = drReader["fromemail"].ToString();
                            var instance = new DALwcf();
                            instance.SendEMail(SendTo, EmailSubject, emailbody, fullFilePath, FromMailID, fromname, UserID, MailPassword, HostName, "", ref returnmsg);
                        }
                    }


                    int total = cmd.ExecuteNonQuery();
                    return true;

                }
            }

            catch (Exception e)
            {
                throw e;
                return false;
            }

        }

        public bool SendEMail(string MailTo, string Subject, string MsgText, string Attachments, string MailFrom, string FromName, string MsgUserId, string MailPwd, string HostName, string LinkedResource, ref string refMsg)
        {
            bool success = false;
            try
            {
                System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage(MailFrom, MailTo);
                message.Subject = Subject;
                message.From = new MailAddress(MailFrom, FromName);
                AlternateView htmlView = AlternateView.CreateAlternateViewFromString(MsgText, null, MediaTypeNames.Text.Html);
                message.IsBodyHtml = true;
                success = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = HostName;
                string[] Att = null;
                if (Attachments.Length > 0)
                {
                    Att = Attachments.Split(',');

                    foreach (string ma in Att)
                    {
                        System.Net.Mail.Attachment attachment = new System.Net.Mail.Attachment(ma);
                        message.Attachments.Add(attachment);
                    }
                }
                string[] LR = null;
                if (LinkedResource.Length > 0)
                {
                    LR = LinkedResource.Split(',');
                    int i = 0;
                    foreach (string ma in LR)
                    {
                        //Add Image
                        //LinkedResource theEmailImage = new LinkedResource(ma, MediaTypeNames.Image.Jpeg);
                        LinkedResource theEmailImage = new LinkedResource(ma);
                        theEmailImage.ContentId = "myImageID" + i;

                        //Add the Image to the Alternate view
                        htmlView.LinkedResources.Add(theEmailImage);


                        //Add view to the Email Message
                        message.AlternateViews.Add(htmlView);
                        i = i + 1;
                    }
                }
                message.AlternateViews.Add(htmlView);
                smtp.Port = Convert.ToInt32(587);
                smtp.UseDefaultCredentials = true;
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                NetworkCredential NetworkCred = new NetworkCredential(MsgUserId, MailPwd);
                smtp.Credentials = NetworkCred;

                smtp.Send(message);
                message.AlternateViews.Dispose();
                message.Attachments.Dispose();
                message.Dispose();
                refMsg = "Email send successfully to " + MailTo.ToString() + " at " + DateTime.Now;
                success = true;
                LogException(refMsg);

            }
            catch (Exception ex)
            {
                refMsg = ex.InnerException.Message;
                LogException(refMsg + DateTime.Now);
                success = false;
            }
            return success;
        }


        private void LogException(string message)
        {
            try
            {
                string errorLogFilePath = System.Web.HttpContext.Current.Server.MapPath("~/errorlog.txt");
                using (StreamWriter writer = new StreamWriter(errorLogFilePath, true))
                {
                    writer.WriteLine(DateTime.Now.ToString() + " - " + message);
                    writer.Flush();
                }
            }
            catch (Exception)
            {
                // Handle exception logging failure if needed
            }
        }

        public static chkdate checklogoutdate(chkdates obj)
        {
            chkdate swObject = new chkdate();
            String connectionString = CommonUtils.ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spchecklogoutdate";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@iSwayamsevakID", obj.swayamsevakid);
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                DateTime forceLogout = drReader["ForceLogout"] != DBNull.Value ? ((DateTime)drReader["ForceLogout"]).Date : DateTime.MinValue;

                                string formattedForceLogout = forceLogout.ToString("yyyy-MM-dd 00:00:00.000");
                                swObject.ForceLogout = formattedForceLogout;
                            }
                        }
                    }

                    return swObject;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public static saveabhiyaan Changesavamsevakcanedit(canedit objRequest)
        {
            String connectionString = CommonUtils.ConnectionString;
            saveabhiyaan objabhi = new saveabhiyaan();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spchangesavamsevakcanedit";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@userid", objRequest.userid);
                        cmd.Parameters.AddWithValue("@can_edit", objRequest.can_edit);
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                objabhi.Status = drReader["Status"] != DBNull.Value ? drReader["Status"].ToString() : "";
                                objabhi.Message = drReader["Message"] != DBNull.Value ? drReader["Message"].ToString() : "";
                            }
                        }
                    }

                    return objabhi;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public static List<getbaithakvarshiklist> getvarshikbhaithakvruttaforapp(getbhaithakvarshikvruttaRequest objRequest)
        {
            List<getbaithakvarshiklist> swList = new List<getbaithakvarshiklist>();
            String connectionString = CommonUtils.ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spGetEkatritAnnualBaithakEkatritVruttaForApp";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@iAppUserID", objRequest.AppUserID);
                        cmd.Parameters.AddWithValue("@type", objRequest.type);
                        cmd.Parameters.AddWithValue("@baithakid", objRequest.AnnualBaithakTypeID);
                        cmd.Parameters.AddWithValue("@locid", objRequest.locid);
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                getbaithakvarshiklist swObject = new getbaithakvarshiklist();
                                swObject.naav = drReader["naav"] != DBNull.Value ? drReader["naav"].ToString() : "";
                                swObject.prakar = drReader["prakar"] != DBNull.Value ? drReader["prakar"].ToString() : "";
                                swObject.vayogat = drReader["vayogat"] != DBNull.Value ? drReader["vayogat"].ToString() : "";
                                swObject.full = drReader["totalfull"] != DBNull.Value ? Convert.ToInt32(drReader["totalfull"]) : 0;
                                swObject.half = drReader["totalhalf"] != DBNull.Value ? Convert.ToInt32(drReader["totalhalf"]) : 0;
                                swObject.notstarted = drReader["totalempty"] != DBNull.Value ? Convert.ToInt32(drReader["totalempty"]) : 0;

                                swList.Add(swObject);
                            }
                        }
                    }

                    return swList;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static bool deleteabhiyangruhasampark(deleteAbhiyanRequest obj)
        {

            String connectionString = CommonUtils.ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spdeleteabhiyangruhasampark";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@abhiyangruhasamparkID", obj.abhiyangruhasamparkid);
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {

                            }
                        }
                    }

                    return true;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static bool updatevayktivishesh(GruhasamparkVisheshVyaktiupdateRequest objRequest)
        {

            String connectionString = CommonUtils.ConnectionString;
            try
            {

                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "spupdatevayktivishesh";
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;
                    cmd.Parameters.AddWithValue("@GruhasamparkVisheshID", objRequest.GruhasamparkVisheshID);
                    cmd.Parameters.AddWithValue("@GruhasamparkID", objRequest.GruhasamparkID);
                    cmd.Parameters.AddWithValue("@AnyaVishesh", objRequest.AnyaVishesh);
                    cmd.Parameters.AddWithValue("@Email", objRequest.Email);
                    cmd.Parameters.AddWithValue("@MobileNumber", objRequest.MobileNumber);
                    cmd.Parameters.AddWithValue("@SansthaName", objRequest.SansthaName);
                    cmd.Parameters.AddWithValue("@SansthaPadh", objRequest.SansthaPadh);
                    cmd.Parameters.AddWithValue("@SansthaType", objRequest.SansthaType);
                    cmd.Parameters.AddWithValue("@VisheshNote", objRequest.VisheshNote);
                    cmd.Parameters.AddWithValue("@VisheshVyaktiName", objRequest.VisheshVyaktiName);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }

            catch (Exception e)
            {
                throw e;
                return false;
            }

        }

        public static tulnatmakEkatritVruttaForAppResponse tulnatmakEkatritVruttaForApp(tulnatmakEkatritVruttaForAppRequest objRequest)
        {

            String connectionString = CommonUtils.ConnectionString;
            tulnatmakEkatritVruttaForAppResponse swObject = new tulnatmakEkatritVruttaForAppResponse();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "sptulnatmakEkatritVruttaForApp";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@iAppUserID", objRequest.iAppUserID);
                        cmd.Parameters.AddWithValue("@iGeoUnitID", objRequest.iGeoUnitID);
                        cmd.Parameters.AddWithValue("@iBaithakTypeID", objRequest.iBaithakTypeID1);
                        cmd.Parameters.AddWithValue("@iBaithakTypeID2", objRequest.iBaithakTypeID2);
                        cmd.Parameters.AddWithValue("@iBaithakTypeID3", objRequest.iBaithakTypeID3);
                        cmd.Parameters.AddWithValue("@tulnakmakbindu", objRequest.tulnakmakbindu);
                        cmd.Parameters.AddWithValue("@bhougolikkaryastitisub", objRequest.bhougolikkaryastitisub);
                        cmd.Parameters.AddWithValue("@mahanyekumanbassub", objRequest.mahanyekumanbassub);
                        cmd.Parameters.AddWithValue("@talukasub", objRequest.talukasub);
                        cmd.Parameters.AddWithValue("@stansub", objRequest.stansub);
                        cmd.Parameters.AddWithValue("@sewavruttasub", objRequest.sewavruttasub);
                        cmd.Parameters.AddWithValue("@purnasub", objRequest.purnasub);
                        cmd.Parameters.AddWithValue("@karyastitisub", objRequest.karyastitisub);
                        cmd.Parameters.AddWithValue("@toliyuktasub", objRequest.toliyuktasub);
                        cmd.Parameters.AddWithValue("@baithakkarnaryasub", objRequest.baithakkarnaryasub);
                        cmd.Parameters.AddWithValue("@vayogat", objRequest.vayogat);
                        cmd.Parameters.AddWithValue("@saptahikmilan", objRequest.saptahikmilan);
                        cmd.Parameters.AddWithValue("@palakyukta", objRequest.palakyukta);
                        cmd.Parameters.AddWithValue("@varshikotsavkarnarya", objRequest.varshikotsavkarnarya);
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {


                                swObject.baithak1a = drReader["b1a"] != DBNull.Value ? Convert.ToInt32(drReader["b1a"]) : 0;
                                swObject.baithak1b = drReader["b1b"] != DBNull.Value ? Convert.ToInt32(drReader["b1b"]) : 0;
                                swObject.baithak2a = drReader["b2a"] != DBNull.Value ? Convert.ToInt32(drReader["b2a"]) : 0;
                                swObject.baithak2b = drReader["b2b"] != DBNull.Value ? Convert.ToInt32(drReader["b2b"]) : 0;
                                swObject.baithak3a = drReader["b3a"] != DBNull.Value ? Convert.ToInt32(drReader["b3a"]) : 0;
                                swObject.baithak3b = drReader["b3b"] != DBNull.Value ? Convert.ToInt32(drReader["b3b"]) : 0;


                            }
                        }
                    }

                    return swObject;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static bool deleteabhiyanswayamsevak(deleteAbhiyanSwayamsevakIDRequest obj)
        {

            String connectionString = CommonUtils.ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spdeleteabhiyanswayamsevak";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@abhiyanswayamsevakid", obj.AbhiyanSwayamsevakID);
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {

                            }
                        }
                    }

                    return true;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public static sendotpforforgetpassResponse sendotpforforgetpass(sendotpforforgetpassRequest objRequest)
        {
            string refMsg = "";
            String connectionString = CommonUtils.ConnectionString;
            sendotpforforgetpassResponse objabhi = new sendotpforforgetpassResponse();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spsendotpforforgetpass";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@mobileno", objRequest.MobileNumber);
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                objabhi.Status = drReader["Status"] != DBNull.Value ? drReader["Status"].ToString() : "";
                                objabhi.SwayamsevakID = drReader["SwayamsevakID"] != DBNull.Value ? drReader["SwayamsevakID"].ToString() : "";
                                objabhi.mnumber = drReader["mnumber"] != DBNull.Value ? drReader["mnumber"].ToString() : "";
                                objabhi.Message = drReader["rtnMessage"] != DBNull.Value ? drReader["rtnMessage"].ToString() : "";
                                objabhi.Otp = drReader["Otp"] != DBNull.Value ? drReader["Otp"].ToString() : "";
                            }
                        }
                    }
                    if (objabhi.Status == "1")
                    {
                        SendSMS(objabhi.mnumber, objabhi.Otp, objabhi.Message, ref refMsg);
                    }


                    return objabhi;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static SaveMyProfileAppDataResponse saveSwayamsevakpassword(saveSwayamsevakpasswordRequest objRequest)
        {
            String connectionString = CommonUtils.ConnectionString;
            SaveMyProfileAppDataResponse objabhi = new SaveMyProfileAppDataResponse();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spsaveSwayamsevakpassword";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@SwayamsevakID", objRequest.SwayamsevakID);
                        cmd.Parameters.AddWithValue("@newpassword", SqlDbType.NVarChar).Value = objRequest.newpassword;
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                objabhi.Status = drReader["success"] != DBNull.Value ? drReader["success"].ToString() : "";
                                objabhi.Message = drReader["rtnMessage"] != DBNull.Value ? drReader["rtnMessage"].ToString() : "";
                            }
                        }
                    }

                    return objabhi;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public static bool SendSMS(string MobileNo, string Otp, string SMSMsg, ref string refMsg)
        {
            string URL = "";
            try
            {
                string url = "";

                string APIAddress = "http://msgblast.in/index.php/smsapi/httpapi/?";
                string UserName = "niyojak";
                string Password = "121212";
                string sender = "VOWELD";
                string tempid = "1607100000000340901";

                //&route=TA&msgtype=1&sms=Dear User,


                //Your authentication key

                url = url + APIAddress + "uname=" + UserName + "&password=" + Password + "&sender=" + sender + "&tempid=" + tempid + "&receiver=" + MobileNo + "&route=TA&msgtype=1&sms=" + SMSMsg;
                return NormalSMSProcess(url, ref refMsg);



                return true;

            }
            catch (Exception ex)
            {
                refMsg = ex.Message + "," + URL;
                return false;
            }
        }


        public static bool NormalSMSProcess(string url, ref string refMsg)
        {
            try
            {
                HttpWebRequest httpwebreq = (HttpWebRequest)WebRequest.Create(url);
                httpwebreq.Method = "GET"; // Use GET method
                HttpWebResponse webresponse = (HttpWebResponse)httpwebreq.GetResponse();
                using (StreamReader sreader = new StreamReader(webresponse.GetResponseStream()))
                {
                    refMsg = sreader.ReadToEnd(); // Capture the API response
                }
                webresponse.Close();
                return true; // Indicate success
            }
            catch (Exception ex)
            {
                refMsg = $"Error: {ex.Message}";
                return false; // Indicate failure
            }
        }


        public static List<AnnualBaithakShaakhaaVruttaBALwcf> GetAnnualBaithakShaakhaaVruttaForAppbyid(
           Int32? appUserID, Int32? AnnualBaithakShaakhaaVruttaID, Int32? baithakTypeID, Int32? geoUnitID)
        {
            List<AnnualBaithakShaakhaaVruttaBALwcf> lstShaakhaaVrutta = new List<AnnualBaithakShaakhaaVruttaBALwcf>();
            AnnualBaithakShaakhaaVruttaBALwcf obj;
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetAnnualBaithakShaakhaaVruttaForAppbyid";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@AnnualBaithakShaakhaaVruttaID", AnnualBaithakShaakhaaVruttaID);
                    cmd.Parameters.AddWithValue("@iBaithakTypeID", baithakTypeID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", geoUnitID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            obj = new AnnualBaithakShaakhaaVruttaBALwcf();
                            obj.AnnualBaithakShaakhaaVruttaID = (drReader["AnnualBaithakShaakhaaVruttaID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnnualBaithakShaakhaaVruttaID"]));
                            obj.GeoUnitID = (drReader["GeoUnitID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GeoUnitID"]));
                            obj.GeoUnitName = drReader["GeoUnitName"].ToString();
                            obj.AnnualBaithakTypeID = (drReader["AnnualBaithakTypeID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnnualBaithakTypeID"]));
                            obj.AnnualBaithakTypeCode = drReader["AnnualBaithakTypeCode"].ToString();
                            obj.FrequencyID = (drReader["FrequencyID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["FrequencyID"]));
                            obj.FrequencyCode = drReader["FrequencyCode"].ToString();
                            obj.VayogatID = (drReader["VayogatID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VayogatID"]));
                            obj.VayogatCode = drReader["VayogatCode"].ToString();
                            obj.ConductingDayCount = (drReader["ConductingDayCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ConductingDayCount"]));
                            obj.BaalAverage = (drReader["BaalAverage"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BaalAverage"]));
                            obj.TarunVidyaarthiAverage = (drReader["TarunVidyaarthiAverage"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVidyaarthiAverage"]));
                            obj.TarunVyavasaayeeAverage = (drReader["TarunVyavasaayeeAverage"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TarunVyavasaayeeAverage"]));
                            obj.ProudhVyavasaayeeAverage = (drReader["ProudhVyavasaayeeAverage"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ProudhVyavasaayeeAverage"]));
                            obj.VaarshikotsavMonth = (drReader["VaarshikotsavMonth"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VaarshikotsavMonth"]));
                            obj.IsSewaVastiDefined = (drReader["IsSewaVastiDefined"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsSewaVastiDefined"]));
                            obj.SewaVastiSamparkCount = (drReader["SewaVastiSamparkCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaVastiSamparkCount"]));
                            obj.IsSewaKaaryakartaaDefined = (drReader["IsSewaKaaryakartaaDefined"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsSewaKaaryakartaaDefined"]));
                            obj.SewaUpakramCount = (drReader["SewaUpakramCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SewaUpakramCount"]));
                            obj.AnyaUpakramCount = (drReader["AnyaUpakramCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AnyaUpakramCount"]));
                            obj.PraathamikCount = (drReader["PraathamikCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraathamikCount"]));
                            obj.PraathamikSakriyaCount = (drReader["PraathamikSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PraathamikSakriyaCount"]));
                            obj.PrathamGeneralCount = (drReader["PrathamGeneralCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamGeneralCount"]));
                            obj.PrathamGeneralSakriyaCount = (drReader["PrathamGeneralSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamGeneralSakriyaCount"]));
                            obj.PrathamSpecialCount = (drReader["PrathamSpecialCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamSpecialCount"]));
                            obj.PrathamSpecialSakriyaCount = (drReader["PrathamSpecialSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PrathamSpecialSakriyaCount"]));
                            obj.DwitiyaGeneralCount = (drReader["DwitiyaGeneralCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaGeneralCount"]));
                            obj.DwitiyaGeneralSakriyaCount = (drReader["DwitiyaGeneralSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaGeneralSakriyaCount"]));
                            obj.DwitiyaSpecialCount = (drReader["DwitiyaSpecialCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaSpecialCount"]));
                            obj.DwitiyaSpecialSakriyaCount = (drReader["DwitiyaSpecialSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["DwitiyaSpecialSakriyaCount"]));
                            obj.TrutiyaGeneralCount = (drReader["TrutiyaGeneralCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaGeneralCount"]));
                            obj.TrutiyaGeneralSakriyaCount = (drReader["TrutiyaGeneralSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaGeneralSakriyaCount"]));
                            obj.TrutiyaSpecialCount = (drReader["TrutiyaSpecialCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaSpecialCount"]));
                            obj.TrutiyaSpecialSakriyaCount = (drReader["TrutiyaSpecialSakriyaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["TrutiyaSpecialSakriyaCount"]));
                            obj.IsShaakhaaToli = (drReader["IsShaakhaaToli"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsShaakhaaToli"]));
                            obj.IsShaakhaaPaalak = (drReader["IsShaakhaaPaalak"] == DBNull.Value ? false : (Boolean?)Convert.ToBoolean(drReader["IsShaakhaaPaalak"]));
                            obj.IsSadhyaSuruAahe = (drReader["IsSadhyaSuruAahe"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["IsSadhyaSuruAahe"]));
                            obj.ShishuAverage = (drReader["ShishuAverage"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShishuAverage"]));
                            obj.ShaakhaaToliBaithakCount = (drReader["ShaakhaaToliBaithakCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaToliBaithakCount"]));
                            obj.PatSankhyaa = (drReader["PatSankhyaa"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PatSankhyaa"]));
                            obj.SanghaDaayitvawaanSwCount = (drReader["SanghaDaayitvawaanSwCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SanghaDaayitvawaanSwCount"]));
                            obj.PreritSansthaaSangathanDaayitvawaanSwCount = (drReader["PreritSansthaaSangathanDaayitvawaanSwCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["PreritSansthaaSangathanDaayitvawaanSwCount"]));
                            obj.GatividhiDaayitvawaanSwCount = (drReader["GatividhiDaayitvawaanSwCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GatividhiDaayitvawaanSwCount"]));
                            obj.AayaamDaayitvawaanSwCount = (drReader["AayaamDaayitvawaanSwCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["AayaamDaayitvawaanSwCount"]));
                            obj.SociallyActiveSwCount = (drReader["SociallyActiveSwCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["SociallyActiveSwCount"]));
                            obj.ShishuAverage = (drReader["ShishuAverage"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShishuAverage"]));
                            obj.IsVaarshikNiyojanDone = (drReader["IsVaarshikNiyojanDone"] == DBNull.Value ? null : (Boolean?)Convert.ToBoolean(drReader["IsVaarshikNiyojanDone"]));
                            obj.ShaakhaaToliBaithakCount = (drReader["ShaakhaaToliBaithakCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaakhaaToliBaithakCount"]));
                            obj.VaartaapatraCount = (drReader["VaartaapatraCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["VaartaapatraCount"]));


                            obj.ShaakhaaVruttaCount = drReader["ShaakhaaVruttaCount"] != DBNull.Value ? Convert.ToInt32(drReader["ShaakhaaVruttaCount"]) : 0;
                            obj.ParentPraantID = drReader["ParentPraantID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentPraantID"]) : 0;
                            obj.ParentMahaanagarID = drReader["ParentMahaanagarID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentMahaanagarID"]) : 0;
                            obj.ParentVibhaagID = drReader["ParentVibhaagID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentVibhaagID"]) : 0;
                            obj.ParentBhaagID = drReader["ParentBhaagID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentBhaagID"]) : 0;
                            obj.ParentNagarID = drReader["ParentNagarID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentNagarID"]) : 0;
                            obj.ParentShaharID = drReader["ParentShaharID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentShaharID"]) : 0;
                            obj.ParentMandalID = drReader["ParentMandalID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentMandalID"]) : 0;
                            obj.ParentGraamID = drReader["ParentGraamID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentGraamID"]) : 0;
                            obj.ParentVastiID = drReader["ParentVastiID"] != DBNull.Value ? Convert.ToInt32(drReader["ParentVastiID"]) : 0;


                            obj.PrantName = drReader["PrantName"] != DBNull.Value ? drReader["PrantName"].ToString() : "";
                            obj.MahaanagarName = drReader["MahaanagarName"] != DBNull.Value ? drReader["MahaanagarName"].ToString() : "";
                            obj.VibhaagName = drReader["VibhaagName"] != DBNull.Value ? drReader["VibhaagName"].ToString() : "";
                            obj.BhaagName = drReader["BhaagName"] != DBNull.Value ? drReader["BhaagName"].ToString() : "";
                            obj.ShaharName = drReader["ShaharName"] != DBNull.Value ? drReader["ShaharName"].ToString() : "";
                            obj.NagarName = drReader["NagarName"] != DBNull.Value ? drReader["NagarName"].ToString() : "";
                            obj.MandalName = drReader["MandalName"] != DBNull.Value ? drReader["MandalName"].ToString() : "";
                            obj.GraamName = drReader["GraamName"] != DBNull.Value ? drReader["GraamName"].ToString() : "";
                            obj.VastiName = drReader["VastiName"] != DBNull.Value ? drReader["VastiName"].ToString() : "";
                            obj.SewaDivasKitiVela = drReader["SewaDivasKitiVela"] != DBNull.Value ? Convert.ToInt32(drReader["SewaDivasKitiVela"]) : 0;


                            lstShaakhaaVrutta.Add(obj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstShaakhaaVrutta;
        }




        public static chkdate logoutappuser(chkdates obj)
        {
            chkdate swObject = new chkdate();
            String connectionString = CommonUtils.ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "splogoutappuser";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@iSwayamsevakID", obj.swayamsevakid);
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                 
                            }
                        }
                    }

                    return swObject;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public static Tuple<List<offlinenotificationlist>, int> getofflinenotificationlist(Int32? swayamsevakid)
        {
            List<offlinenotificationlist> lstShaakhaaVrutta = new List<offlinenotificationlist>();
            offlinenotificationlist obj;
            int noticount = 0;  // Initialize the notice count
            String connectionString = CommonUtils.ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spgetofflinenotificationlist";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", swayamsevakid);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        while (drReader.Read())
                        {
                            obj = new offlinenotificationlist();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.SwayamsevakID = drReader["SwayamsevakID"] != DBNull.Value ? Convert.ToInt32(drReader["SwayamsevakID"]) : 0;
                            obj.refid = drReader["refid"] != DBNull.Value ? drReader["refid"].ToString() : "";
                            obj.msgid = drReader["msgid"] != DBNull.Value ? Convert.ToInt32(drReader["msgid"]) : 0;
                            obj.isseen = drReader["isseen"] != DBNull.Value ? Convert.ToInt32(drReader["isseen"]) : 0;
                            obj.msgtitle = drReader["msgtitle"] != DBNull.Value ? drReader["msgtitle"].ToString() : "";
                            obj.msgtext = drReader["msgtext"] != DBNull.Value ? drReader["msgtext"].ToString() : "";
                            obj.activity = drReader["activity"] != DBNull.Value ? drReader["activity"].ToString() : "";
                            obj.CreatedDate = drReader["CreatedDate"] != DBNull.Value ? drReader["CreatedDate"].ToString() : "";
                            lstShaakhaaVrutta.Add(obj);
                        }

                        // Assuming the count of notifications is returned in the second result set
                        if (drReader.NextResult())
                        {
                            while (drReader.Read())
                            {
                                noticount = drReader["noticount"] != DBNull.Value ? Convert.ToInt32(drReader["noticount"]) : 0;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            // Return both the list and the notice count as a tuple
            return new Tuple<List<offlinenotificationlist>, int>(lstShaakhaaVrutta, noticount);
        }



        public static chkdate changenotificationstatus(chkdates obj)
        {
            chkdate swObject = new chkdate();
            String connectionString = CommonUtils.ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spchangenotificationstatus";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@notiid", obj.swayamsevakid);
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {

                            }
                        }
                    }

                    return swObject;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public static GetJoinRSSGridForAppTrans GetJoinRSSGridForAppById(Int32 JoinRSSID, Int32 appuserid)
        {
            GetJoinRSSGridForAppTrans transObj = new GetJoinRSSGridForAppTrans();
            List<JoinRSSBALwcf> lstJoinRSS = new List<JoinRSSBALwcf>();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spGetJoinRSSGridForAppbyid";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@JoinRSSID", JoinRSSID);
                    cmd.Parameters.AddWithValue("@iAppUserID", appuserid);
                     

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        // Join RSS details
                        while (drReader.Read())
                        {
                            JoinRSSBALwcf objJR = new JoinRSSBALwcf();
                            objJR.JoinRSSID = Convert.ToInt32(drReader["JoinRSSID"]);
                            objJR.PraantID = Convert.ToInt32(drReader["PraantID"]);
                            objJR.Name = drReader["Name"].ToString();
                            objJR.MobileNumber = drReader["MobileNumber"].ToString();
                            objJR.Email = drReader["Email"].ToString();
                            objJR.Address = drReader["Address"].ToString();
                            objJR.GenderID = (drReader["GenderID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["GenderID"]));
                            objJR.GenderCode = drReader["GenderCode"].ToString();
                            objJR.Age = drReader["Age"].ToString();
                            objJR.JoiningDate = (drReader["JoiningDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["JoiningDate"]));
                            objJR.JoiningDateStr = (drReader["JoiningDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["JoiningDate"]).ToString("dd-MM-yyyy"));
                            objJR.StatusID = (drReader["StatusID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["StatusID"]));
                            objJR.StatusCode = drReader["StatusCode"].ToString();
                            objJR.StatusDate = (drReader["StatusDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(drReader["StatusDate"]));
                            objJR.StatusDateStr = (drReader["StatusDate"] == DBNull.Value ? "" : Convert.ToDateTime(drReader["StatusDate"]).ToString("dd-MM-yyyy"));
                            objJR.StatusRemark = drReader["StatusRemark"].ToString();

                            objJR.CityName = drReader["CityName"].ToString();
                            objJR.DistrictName = drReader["DistrictName"].ToString();
                            objJR.StateName = drReader["StateName"].ToString();
                            objJR.Country = drReader["Country"].ToString();
                            objJR.Occupation = drReader["Occupation"].ToString();
                            objJR.Remark = drReader["Remark"].ToString();
                            //objJR.BhaagID = (drReader["BhaagID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["BhaagID"]));
                            //objJR.ShaharID = (drReader["ShaharID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["ShaharID"]));
                            //objJR.NagarID = (drReader["NagarID"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["NagarID"]));
                            objJR.JRSRemark = drReader["JRSRemark"].ToString();
                            objJR.BhaagName = drReader["BhaagName"].ToString();
                            objJR.ShaharName = drReader["ShaharName"].ToString();
                            objJR.NagarName = drReader["NagarName"].ToString();

                            lstJoinRSS.Add(objJR);
                        }
                        transObj.ListJoinRSS = lstJoinRSS;

                         
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return transObj;
        }


        public static List<spGetSankalitBaithakVruttaDeatilsNamescount> GetSankalitBaithakVruttaDeatilsNames(GetSankalitBaithakVruttaDeatilsNamesRequest objRequest)
        {
            List<spGetSankalitBaithakVruttaDeatilsNamescount> swList = new List<spGetSankalitBaithakVruttaDeatilsNamescount>();
            String connectionString = CommonUtils.ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spGetSankalitBaithakVruttaDeatilsNames";
                        cmd.Parameters.AddWithValue("@iAppUserID", objRequest.AppUserID);
                        cmd.Parameters.AddWithValue("@iBaithakTypeID", objRequest.AnnualBaithakTypeID);
                        cmd.Parameters.AddWithValue("@iGeoUni", objRequest.GeoUnitID);
                        cmd.Parameters.AddWithValue("@type", objRequest.type);
                        
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;

                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {

                                spGetSankalitBaithakVruttaDeatilsNamescount swObject = new spGetSankalitBaithakVruttaDeatilsNamescount();
                                swObject.nagar = drReader["nagar"] != DBNull.Value ? drReader["nagar"].ToString() : "";
                                swObject.bhaag = drReader["bhaag"] != DBNull.Value ? drReader["bhaag"].ToString() : "";
                                swObject.vibhag = drReader["vibhag"] != DBNull.Value ? drReader["vibhag"].ToString() : "";
                                swObject.qtype = drReader["qtype"] != DBNull.Value ? drReader["qtype"].ToString() : "";
                                swObject.title = drReader["title"] != DBNull.Value ? drReader["title"].ToString() : "";
                                swObject.mahanagar = drReader["mahanagar"] != DBNull.Value ? drReader["mahanagar"].ToString() : "";
                                swObject.vasti = drReader["vasti"] != DBNull.Value ? drReader["vasti"].ToString() : "";
                                swObject.gram = drReader["gram"] != DBNull.Value ? drReader["gram"].ToString() : "";
                                swObject.mandal = drReader["mandal"] != DBNull.Value ? drReader["mandal"].ToString() : "";
                                swObject.shakhaa = drReader["shakhaa"] != DBNull.Value ? drReader["shakhaa"].ToString() : "";
                                


                                swList.Add(swObject);
                            }
                        }
                    }

                    return swList;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public static GetgeounitNamebyidResponse GetgeounitNamebyid(GetgeounitNamebyidRequest objRequest)
        {
            string refMsg = "";
            String connectionString = CommonUtils.ConnectionString;
            GetgeounitNamebyidResponse objname = new GetgeounitNamebyidResponse();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spGetgeounitNamebyid";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@GeoUnitID", objRequest.GeoUnitID);
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                objname.GeoUnitID = drReader["GeoUnitID"] != DBNull.Value ? Convert.ToInt32(drReader["GeoUnitID"]) : 0;
                                objname.GeoUnitName = drReader["GeoUnitName"] != DBNull.Value ? drReader["GeoUnitName"].ToString() : "";
                                objname.GeoUnitNameHindi = drReader["GeoUnitNameHindi"] != DBNull.Value ? drReader["GeoUnitNameHindi"].ToString() : "";
                                objname.GeoUnitNameMarathi = drReader["GeoUnitNameMarathi"] != DBNull.Value ? drReader["GeoUnitNameMarathi"].ToString() : "";
                            }
                        }
                    }
                    


                    return objname;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public static void UpdategeounitNamebyid(UpdategeounitNamebyidRequest objRequest)
        {
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spUpdategeounitNamebyid";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@GeoUnitID", objRequest.GeoUnitID);
                        cmd.Parameters.AddWithValue("@GeoUnitName", objRequest.GeoUnitName);
                        cmd.Parameters.AddWithValue("@GeoUnitNameHindi", objRequest.GeoUnitNameHindi);
                        cmd.Parameters.AddWithValue("@GeoUnitNameMarathi", objRequest.GeoUnitNameMarathi);
                        cmd.Parameters.AddWithValue("@ParentBhaagID", objRequest.ParentBhaagID);
                        cmd.Parameters.AddWithValue("@ParentGraamID", objRequest.ParentGraamID);
                        cmd.Parameters.AddWithValue("@ParentMahaanagarID", objRequest.ParentMahaanagarID);
                        cmd.Parameters.AddWithValue("@ParentMandalID", objRequest.ParentMandalID);
                        cmd.Parameters.AddWithValue("@ParentNagarID", objRequest.ParentNagarID);
                        cmd.Parameters.AddWithValue("@ParentVastiID", objRequest.ParentVastiID);
                        cmd.Parameters.AddWithValue("@ParentVibhaagID", objRequest.ParentVibhaagID);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public static saveabhiyaan vastiSarvekshanstep1(VastisarvekshanRequeststep1 objRequest)
        {
            string refMsg = "";
            String connectionString = CommonUtils.ConnectionString;
            saveabhiyaan objname = new saveabhiyaan();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spvastiSarvekshanstep1";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@vastiid", objRequest.vastiid);
                        cmd.Parameters.AddWithValue("@maleCount", objRequest.maleCount);
                        cmd.Parameters.AddWithValue("@femaleCount", objRequest.femaleCount);
                        cmd.Parameters.Add("@Lokasankhya", SqlDbType.NVarChar).Value = objRequest.Lokasankhya ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@beforeShakhaSaptahikIsOnNowOff", SqlDbType.NVarChar).Value = objRequest.beforeShakhaSaptahikIsOnNowOff ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@VasticyacatuSima", SqlDbType.NVarChar).Value = objRequest.VasticyacatuSima ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@googlemap", SqlDbType.NVarChar).Value = objRequest.googlemap ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@Vastitasajaraanyakaryakaram", SqlDbType.NVarChar).Value = objRequest.Vastitasajaraanyakaryakaram ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@cuserid", SqlDbType.NVarChar).Value = objRequest.cuserid ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@isactive", SqlDbType.NVarChar).Value = objRequest.isactive?.ToString() ?? "1";  // Assuming it's a boolean/int, convert to string
                        cmd.Parameters.Add("@vastiShakhaPramukhName", SqlDbType.NVarChar).Value = objRequest.vastiShakhaPramukhName ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@vastiShakhaSamiti", SqlDbType.NVarChar).Value = objRequest.vastiShakhaSamiti ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@stepOneComplete", SqlDbType.NVarChar).Value = objRequest.stepOneComplete ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@isvasti", SqlDbType.NVarChar).Value = objRequest.isvasti ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@sarpanchaName", SqlDbType.NVarChar).Value = objRequest.sarpanchaName ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@sarpanchDoorbhash", SqlDbType.NVarChar).Value = objRequest.sarpanchDoorbhash ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@anyaVividhKshetracheKame", SqlDbType.NVarChar).Value = objRequest.anyaVividhKshetracheKame ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@isGavatilMumbaikar", SqlDbType.NVarChar).Value = objRequest.isGavatilMumbaikar ?? (object)DBNull.Value;



                        cmd.Parameters.AddWithValue("@VastisarKuthalyavarsi", CreateVastisarKuthalyavarsiTable(objRequest.VastisarKuthalyavarsi));
                        cmd.Parameters.AddWithValue("@VastisarJaagaranshreneesthiti", CreateVastisarJaagaranshreneesthitiTable(objRequest.VastisarJaagaranshreneesthiti));
                        cmd.Parameters.AddWithValue("@VastisarGatividhikaryasthiti", CreateVastisarGatividhikaryasthitiTable(objRequest.VastisarGatividhikaryasthiti));
                        cmd.Parameters.AddWithValue("@VastisarVasahatprakara", CreateVastisarVasahatprakaraTable(objRequest.VastisarVasahatprakara));
                        cmd.Parameters.AddWithValue("@VastisarVividhaprakara", CreateVastisarVividhaprakaraTable(objRequest.VastisarVividhaprakara));
                        cmd.Parameters.AddWithValue("@VastisarKonatyaprantache", CreateVastisarKonatyaprantacheTable(objRequest.VastisarKonatyaprantache));
                        cmd.Parameters.AddWithValue("@VastisarReligion", CreateVastisarReligionTable(objRequest.VastisarReligion));
                        cmd.Parameters.AddWithValue("@Vastisarupaasana", CreateVastisarupaasanaTable(objRequest.Vastisarupaasana));
                        cmd.Parameters.AddWithValue("@Vastisarsajjanshakti", CreateVastisarsajjanshaktiTable(objRequest.Vastisarsajjanshakti));
                        cmd.Parameters.AddWithValue("@VastisarAnyaprabhavilokam", CreateVastisarAnyaprabhavilokamTable(objRequest.VastisarAnyaprabhavilokam));
                        cmd.Parameters.AddWithValue("@VastisarVastitamahatvacesana", CreateVastisarVastitamahatvacesanaTable(objRequest.VastisarVastitamahatvacesana));
                        cmd.Parameters.AddWithValue("@VastisarVastitasajaraSamajikkaryakram", CreateVastisarVastitasajaraSamajikkaryakramTable(objRequest.VastisarVastitasajaraSamajikkaryakram));


                        cmd.Parameters.AddWithValue("@VastisarvadiGharLoksankhya", CreateVastisarvadiGharLoksankhyaTable(objRequest.VastisarvadiGharLoksankhya));
                        cmd.Parameters.AddWithValue("@VastisarSewaPrakalpa", CreateVastisarSewaPrakalpaTable(objRequest.VastisarSewaPrakalpa));
                        cmd.Parameters.AddWithValue("@VastisarvividhKshetaCheKam", CreateVastisarvividhKshetaCheKamTable(objRequest.VastisarvividhKshetaCheKam));
                        cmd.Parameters.AddWithValue("@VastisarvividhSampradhaySatsangKendra", CreateVastisarvividhSampradhaySatsangKendraTable(objRequest.VastisarvividhSampradhaySatsangKendra));
                        cmd.Parameters.AddWithValue("@VastisargavatilMumbaikar", CreateVastisargavatilMumbaikarTable(objRequest.VastisargavatilMumbaikar));




                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                objname.Message = drReader["Message"] != DBNull.Value ? drReader["Message"].ToString() : "";
                            }
                        }
                    }



                    return objname;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private static DataTable CreateVastisarKuthalyavarsiTable(List<VastisarKuthalyavarsi> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("id", typeof(int));
            table.Columns.Add("Shaakhaa", typeof(string));
            table.Columns.Add("Saptahik", typeof(string));
            table.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid, item.id, item.Shaakhaa, item.Saptahik, item.isactive);
            }

            return table;
        }
        private static DataTable CreateVastisarJaagaranshreneesthitiTable(List<VastisarJaagaranshreneesthiti> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("shreneeid", typeof(int));
            table.Columns.Add("niyamitacalanareupakrama", typeof(string));
            table.Columns.Add("Varanvaritaid", typeof(int));
            table.Columns.Add("otherVaranvarita", typeof(string));
            table.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid, item.shreneeid, item.niyamitacalanareupakrama, item.Varanvaritaid, item.otherVaranvarita, item.isactive);
            }

            return table;
        }
        private static DataTable CreateVastisarGatividhikaryasthitiTable(List<VastisarGatividhikaryasthiti> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("gatividhiid", typeof(int));
            table.Columns.Add("niyamitacalanareupakrama", typeof(string));
            table.Columns.Add("Varanvaritaid", typeof(int));
            table.Columns.Add("otherVaranvarita", typeof(string));
            table.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid, item.gatividhiid, item.niyamitacalanareupakrama, item.Varanvaritaid, item.otherVaranvarita, item.isactive);
            }

            return table;
        }
        private static DataTable CreateVastisarVasahatprakaraTable(List<VastisarVasahatprakara> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("prakarid", typeof(int));
            table.Columns.Add("bhavanachenav", typeof(string));
            table.Columns.Add("samparksthitiid", typeof(int));
            table.Columns.Add("samparksootr", typeof(string));
            table.Columns.Add("doorabhaash", typeof(string));
            table.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid, item.prakarid, item.bhavanachenav, item.samparksthitiid, item.samparksootr, item.doorabhaash, item.isactive);
            }

            return table;
        }
        private static DataTable CreateVastisarVividhaprakaraTable(List<VastisarVividhaprakara> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("bhaashaid", typeof(int));
            table.Columns.Add("Andaje", typeof(string));
            table.Columns.Add("otherbhaasha", typeof(string));
            table.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid, item.bhaashaid, item.Andaje,item.otherbhaasha, item.isactive);
            }

            return table;
        }
        private static DataTable CreateVastisarKonatyaprantacheTable(List<VastisarKonatyaprantache> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("praantid", typeof(int));
            table.Columns.Add("Andaje", typeof(string));
            table.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid, item.praantid, item.Andaje, item.isactive);
            }

            return table;
        }
        private static DataTable CreateVastisarReligionTable(List<VastisarReligion> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("Konatyarilijanaceid", typeof(int));
            table.Columns.Add("Andaje", typeof(string));
            table.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid, item.Konatyarilijanaceid, item.Andaje, item.isactive);
            }

            return table;
        }
        private static DataTable CreateVastisarupaasanaTable(List<Vastisarupaasana> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("upaasanasthalaid", typeof(int));
            table.Columns.Add("prakarid", typeof(int));
            table.Columns.Add("sankhya", typeof(string));
            table.Columns.Add("otherupaasanasthala", typeof(string));
            table.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid, item.upaasanasthalaid, item.prakarid, item.sankhya, item.otherupaasanasthala, item.isactive);
            }

            return table;
        }
        private static DataTable CreateVastisarsajjanshaktiTable(List<Vastisarsajjanshakti> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("name", typeof(string));
            table.Columns.Add("address", typeof(string));
            table.Columns.Add("doorabhaash", typeof(string));
            table.Columns.Add("shreneeid", typeof(int));
            table.Columns.Add("samparksthitiid", typeof(int));
            table.Columns.Add("prabhaavkshetrid", typeof(int));
            table.Columns.Add("Samparkasutranava", typeof(string));
            table.Columns.Add("sanstheCheNaav", typeof(string));
            table.Columns.Add("sansthechaKuthalaPadavar", typeof(string));
            table.Columns.Add("visheshId", typeof(int));
            table.Columns.Add("isactive", typeof(int));
            table.Columns.Add("samparkasutraMobileNumber", typeof(string));

            foreach (var item in list)
            {
                table.Rows.Add(
                                 item.pkid ?? 0,
                                 item.vastiid,
                                 item.name ?? string.Empty,
                                 item.address ?? string.Empty,
                                 item.doorabhaash ?? string.Empty,
                                 item.shreneeid,
                                 item.samparksthitiid,
                                 item.prabhaavkshetrid,
                                 item.Samparkasutranava ?? string.Empty,
                                 item.sanstheCheNaav ?? string.Empty,
                                 item.sansthechaKuthalaPadavar ?? string.Empty,
                                 item.visheshId,
                                 item.isactive,
                                 item.samparkasutraMobileNumber
                             );
            }

            return table;
        }
        private static DataTable CreateVastisarAnyaprabhavilokamTable(List<VastisarAnyaprabhavilokam> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("name", typeof(string));
            table.Columns.Add("address", typeof(string));
            table.Columns.Add("doorabhaash", typeof(string));
            table.Columns.Add("shreneeid", typeof(int));
            table.Columns.Add("upshreneeid", typeof(int));
            table.Columns.Add("upshreneeid2", typeof(int));
            table.Columns.Add("visheshid", typeof(int));
            table.Columns.Add("prabhaavkshetrid", typeof(int));
            table.Columns.Add("Anyavisesamahiti", typeof(string));
            table.Columns.Add("samparksthitiid", typeof(int));
            table.Columns.Add("Samparkasutranav", typeof(string));
            table.Columns.Add("otherupshrenee", typeof(string));
            table.Columns.Add("otherupshrenee2", typeof(string));
            table.Columns.Add("othervishesh", typeof(string));
            table.Columns.Add("isactive", typeof(int));
            table.Columns.Add("samparkaSutraDoorbhash", typeof(string));


            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid, item.name, item.address, item.doorabhaash, item.shreneeid, item.upshreneeid, item.upshreneeid2, item.visheshid, item.prabhaavkshetrid, item.Anyavisesamahiti, item.samparksthitiid, item.Samparkasutranav, item.otherupshrenee, item.otherupshrenee2, item.othervishesh, item.isactive,item.samparkaSutraDoorbhash);
            }

            return table;
        }
        private static DataTable CreateVastisarVastitamahatvacesanaTable(List<VastisarVastitamahatvacesana> list)
        {
            // Create a new DataTable
            var table = new DataTable();

            // Define the columns for the DataTable
            table.Columns.Add("pkid", typeof(int));  // Assuming pkid is of type int
            table.Columns.Add("vastiid", typeof(int));  // Assuming vastiid is of type int
            table.Columns.Add("id", typeof(int));  // Assuming id is of type int
            table.Columns.Add("ayojakasansthacinave", typeof(string));  // Assuming ayojakasansthacinave is a string
            table.Columns.Add("ayojakancinave", typeof(string));  // Assuming ayojakancinave is a string
            table.Columns.Add("aayojaksamparksootr", typeof(string));  // Assuming aayojaksamparksootr is a string
            table.Columns.Add("otherSajareSan", typeof(string));  // Assuming aayojaksamparksootr is a string
            table.Columns.Add("isactive", typeof(int));  // Assuming isactive is of type int

            // Add rows to the DataTable from the list
            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0,item.vastiid,item.id,item.ayojakasansthacinave,item.ayojakancinave,item.aayojaksamparksootr,item.otherSajareSan,item.isactive);
            }

            return table;
        }
        private static DataTable CreateVastisarVastitasajaraSamajikkaryakramTable(List<VastisarVastitasajaraSamajikkaryakram> list)
        {
            var dt = new DataTable();

            // Add columns to the DataTable based on the class properties
            dt.Columns.Add("pkid", typeof(int));
            dt.Columns.Add("vastiid", typeof(int));
            dt.Columns.Add("id", typeof(int));
            dt.Columns.Add("ayojakasansthacinave", typeof(string));
            dt.Columns.Add("ayojakancinave", typeof(string));
            dt.Columns.Add("aayojaksamparksootr", typeof(string));
            dt.Columns.Add("otherKaryakram", typeof(string));
            dt.Columns.Add("isactive", typeof(int));

            // Populate the DataTable with the values from the list
            foreach (var item in list)
            {
                dt.Rows.Add(
                    item.pkid ?? 0,
                    item.vastiid,
                    item.id,
                    item.ayojakasansthacinave,
                    item.ayojakancinave,
                    item.aayojaksamparksootr,
                    item.otherKaryakram,
                    item.isactive
                );
            }

            return dt;
        }

        private static DataTable CreateVastisarvadiGharLoksankhyaTable(List<VastisarvadiGharLoksankhya> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("pkid", typeof(int));
            dt.Columns.Add("vastiid", typeof(int));
            dt.Columns.Add("vadiCheNav", typeof(string));
            dt.Columns.Add("andajeGhar", typeof(string));
            dt.Columns.Add("andajeLoksankhya", typeof(string));
            dt.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                dt.Rows.Add(item.pkid ?? 0,item.vastiid ?? 0,item.vadiCheNav,item.andajeGhar,item.andajeLoksankhya,item.isactive ?? 1);
            }

            return dt;
        }
        private static DataTable CreateVastisarSewaPrakalpaTable(List<VastisarSewaPrakalpa> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("pkid", typeof(int));
            dt.Columns.Add("vastiid", typeof(int));
            dt.Columns.Add("sewaPrakalpaPrakaarId", typeof(int));
            dt.Columns.Add("sewaprakalpaChalvanariSansthaId", typeof(int));
            dt.Columns.Add("otherSewaPrakalpaPrakaar", typeof(string));
            dt.Columns.Add("otherSewaPrakalpaChalavinareShanstha", typeof(string));
            dt.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                dt.Rows.Add(item.pkid ?? 0,item.vastiid ?? 0,item.sewaPrakalpaPrakaarId ?? 0,item.sewaprakalpaChalvanariSansthaId ?? 0,item.otherSewaPrakalpaPrakaar,item.otherSewaPrakalpaChalavinareShanstha,
                    item.isactive ?? 1);
            }

            return dt;
        }
        private static DataTable CreateVastisarvividhKshetaCheKamTable(List<VastisarvividhKshetaCheKam> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("pkid", typeof(int));
            dt.Columns.Add("vastiid", typeof(int));
            dt.Columns.Add("kaam", typeof(string));
            dt.Columns.Add("chalavnariSansthaSanghatamn", typeof(string));
            dt.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                dt.Rows.Add(item.pkid ?? 0,item.vastiid ?? 0,item.kaam,item.chalavnariSansthaSanghatamn,item.isactive ?? 1);
            }

            return dt;
        }
        private static DataTable CreateVastisarvividhSampradhaySatsangKendraTable(List<VastisarvividhSampradhaySatsangKendra> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("pkid", typeof(int));
            dt.Columns.Add("vastiid", typeof(int));
            dt.Columns.Add("aadhyatmikKendraId", typeof(int));
            dt.Columns.Add("isOtherAdhyatmitKendra", typeof(string));
            dt.Columns.Add("gaavPramukhName", typeof(string));
            dt.Columns.Add("samparkSootra", typeof(string));
            dt.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                dt.Rows.Add(item.pkid ?? 0,item.vastiid ?? 0,item.aadhyatmikKendraId ?? 0,item.isOtherAdhyatmitKendra,item.gaavPramukhName,item.samparkSootra,item.isactive ?? 1
                );
            }

            return dt;
        }
        private static DataTable CreateVastisargavatilMumbaikarTable(List<VastisargavatilMumbaikar> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("pkid", typeof(int));
            dt.Columns.Add("vastiid", typeof(int));
            dt.Columns.Add("sthaan", typeof(string));
            dt.Columns.Add("pramukhachrNaav", typeof(string));
            dt.Columns.Add("doorbhash", typeof(string));
            dt.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                dt.Rows.Add(item.pkid ?? 0,item.vastiid ?? 0,item.sthaan,item.pramukhachrNaav, item.doorbhash, item.isactive ?? 1);
            }

            return dt;
        }




        public static Data getvastiSarvekshan(getVastisarvekshanRequest objRequest)
        {
            string refMsg = "";
            String connectionString = CommonUtils.ConnectionString;
            Data objname = new Data();

            List<VastisarKuthalyavarsi> objVastisarKuthalyavarsi = new List<VastisarKuthalyavarsi>();
            List<VastisarJaagaranshreneesthiti> objVastisarJaagaranshreneesthiti = new List<VastisarJaagaranshreneesthiti>();
            List<VastisarGatividhikaryasthiti> objVastisarGatividhikaryasthiti = new List<VastisarGatividhikaryasthiti>();
            List<VastisarVasahatprakara> objVastisarVasahatprakara = new List<VastisarVasahatprakara>();
            List<VastisarVividhaprakara> objVastisarVividhaprakara = new List<VastisarVividhaprakara>();
            List<VastisarKonatyaprantache> objVastisarKonatyaprantache = new List<VastisarKonatyaprantache>();
            List<VastisarReligion> objVastisarReligion = new List<VastisarReligion>();
            List<Vastisarupaasana> objVastisarupaasana = new List<Vastisarupaasana>();
            List<Vastisarsajjanshakti> objVastisarsajjanshakti = new List<Vastisarsajjanshakti>();
            List<VastisarAnyaprabhavilokam> objVastisarAnyaprabhavilokam = new List<VastisarAnyaprabhavilokam>();
            List<VastisarVastitamahatvacesana> objVastisarVastitamahatvacesana = new List<VastisarVastitamahatvacesana>();
            List<VastisarVastitasajaraSamajikkaryakram> objVastisarVastitasajara = new List<VastisarVastitasajaraSamajikkaryakram>();
            List<VastisarVastitilabalopasanakendra> objVastisarVastitilabalopasanakendra = new List<VastisarVastitilabalopasanakendra>();
            List<VastisarMothevyavasayikakendra> objVastisarMothevyavasayikakendra = new List<VastisarMothevyavasayikakendra>();
            List<VastisarNirmanadhinamothe> objVastisarNirmanadhinamothe = new List<VastisarNirmanadhinamothe>();
            List<VastisarMotherugnalaya> objVastisarMotherugnalaya = new List<VastisarMotherugnalaya>();
            List<Vastisarschooltapasila> objVastisarschooltapasila = new List<Vastisarschooltapasila>();
            List<Vastisarmaidan> objVastisarmaidan = new List<Vastisarmaidan>();
            List<VastisarJahirakaryakramasambandhi> objVastisarJahirakaryakramasambandhi = new List<VastisarJahirakaryakramasambandhi>();
            List<VastisarVastitilasamajika> objVastisarVastitilasamajika = new List<VastisarVastitilasamajika>();
            List<Vastisardhaarmiknetrtav> objVastisardhaarmiknetrtav = new List<Vastisardhaarmiknetrtav>();
            List<Vastisardurjanshakti> objVastisardurjanshakti = new List<Vastisardurjanshakti>();
            List<VastisarHinduvirayadi> objVastisarHinduvirayadi = new List<VastisarHinduvirayadi>();

            List<VastisarvadiGharLoksankhya> objVastisarvadiGharLoksankhya = new List<VastisarvadiGharLoksankhya>();
            List<VastisarSewaPrakalpa> objVastisarSewaPrakalpa = new List<VastisarSewaPrakalpa>();
            List<VastisarvividhKshetaCheKam> objVastisarvividhKshetaCheKam = new List<VastisarvividhKshetaCheKam>();
            List<VastisarvividhSampradhaySatsangKendra> objVastisarvividhSampradhaySatsangKendra = new List<VastisarvividhSampradhaySatsangKendra>();
            List<VastisargavatilMumbaikar> objVastisargavatilMumbaikar = new List<VastisargavatilMumbaikar>();

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string Folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "Vastisarvekshanforms");

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spgetvastiSarvekshan";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@vastiid", objRequest.vastiid);
                        cmd.Parameters.AddWithValue("@AppUserID", objRequest.AppUserID);
                        cmd.Parameters.AddWithValue("@isvasti", objRequest.isVasti);
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                objname.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                objname.beforeShakhaSaptahikIsOnNowOff = drReader["beforeShakhaSaptahikIsOnNowOff"] != DBNull.Value ? Convert.ToInt32(drReader["beforeShakhaSaptahikIsOnNowOff"]) : 2;
                                objname.VasticyacatuSima = drReader["VasticyacatuSima"] != DBNull.Value ? drReader["VasticyacatuSima"].ToString() : "";
                                objname.agnishamandal = drReader["agnishamandal"] != DBNull.Value ? Convert.ToInt32(drReader["agnishamandal"]) : 2;
                                objname.Policethane = drReader["Policethane"] != DBNull.Value ? Convert.ToInt32(drReader["Policethane"]) : 2;
                                objname.isGavatilMumbaikar = drReader["isGavatilMumbaikar"] != DBNull.Value ? Convert.ToInt32(drReader["isGavatilMumbaikar"]) : 2;
                                objname.anyaVividhKshetracheKame = drReader["anyaVividhKshetracheKame"] != DBNull.Value ? Convert.ToInt32(drReader["anyaVividhKshetracheKame"]) : 2;
                                objname.cuserid = drReader["cuserid"] != DBNull.Value ? Convert.ToInt32(drReader["cuserid"]) : 0;
                                objname.stepOneComplete = drReader["stepOneComplete"] != DBNull.Value ? Convert.ToBoolean(drReader["stepOneComplete"]) : false;
                                objname.stepTwoComplete = drReader["stepTwoComplete"] != DBNull.Value ? Convert.ToBoolean(drReader["stepTwoComplete"]) : false;
                                objname.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                
                                objname.Lokasankhya = drReader["Lokasankhya"] != DBNull.Value ? drReader["Lokasankhya"].ToString() : "";
                                objname.googlemap = drReader["googlemap"] != DBNull.Value ? drReader["googlemap"].ToString() : "";
                                objname.Vastitasajaraanyakaryakaram = drReader["Vastitasajaraanyakaryakaram"] != DBNull.Value ? drReader["Vastitasajaraanyakaryakaram"].ToString() : "";
                                objname.balopaasanakendr = drReader["balopaasanakendr"] != DBNull.Value ? drReader["balopaasanakendr"].ToString() : "";
                                objname.Vastitilasamajikaque = drReader["Vastitilasamajikaque"] != DBNull.Value ? drReader["Vastitilasamajikaque"].ToString() : "";
                                objname.anyadhaarmik = drReader["anyadhaarmik"] != DBNull.Value ? drReader["anyadhaarmik"].ToString() : "";
                                //objname.vastiShakhaType = drReader["vastiShakhaType"] != DBNull.Value ? drReader["vastiShakhaType"].ToString() : "";
                                //objname.vastiShakhaTypevalue = drReader["vastiShakhaTypevalue"] != DBNull.Value ? drReader["vastiShakhaTypevalue"].ToString() : "";
                                objname.vastiShakhaPramukhName = drReader["vastiShakhaPramukhNamemain"] != DBNull.Value ? drReader["vastiShakhaPramukhNamemain"].ToString() : "";
                                objname.vastiShakhaSamiti = drReader["vastiShakhaSamiti"] != DBNull.Value ? drReader["vastiShakhaSamiti"].ToString() : "2";
                                objname.sarpanchaName = drReader["sarpanchaName"] != DBNull.Value ? drReader["sarpanchaName"].ToString() : "";
                                objname.sarpanchDoorbhash = drReader["sarpanchDoorbhash"] != DBNull.Value ? drReader["sarpanchDoorbhash"].ToString() : "";
                                objname.step1pendingpoints = drReader["step1pendingpoints"] != DBNull.Value ? drReader["step1pendingpoints"].ToString() : "";
                                objname.step2pendingpoints = drReader["step2pendingpoints"] != DBNull.Value ? drReader["step2pendingpoints"].ToString() : "";
                                objname.step3pendingpoints = drReader["step3pendingpoints"] != DBNull.Value ? drReader["step3pendingpoints"].ToString() : "";

                                objname.maleCount = drReader["maleCount"] != DBNull.Value ? Convert.ToInt32(drReader["maleCount"]) : 0;
                                objname.femaleCount = drReader["femaleCount"] != DBNull.Value ? Convert.ToInt32(drReader["femaleCount"]) : 0;
                                objname.step1completepercentage = drReader["step1completepercentage"] != DBNull.Value ? Convert.ToInt32(drReader["step1completepercentage"]) : 0;
                                objname.step2completepercentage = drReader["step2completepercentage"] != DBNull.Value ? Convert.ToInt32(drReader["step2completepercentage"]) : 0;
                                objname.step3completepercentage = drReader["step3completepercentage"] != DBNull.Value ? Convert.ToInt32(drReader["step3completepercentage"]) : 0;
                                objname.isdurjanskhatti = drReader["isdurjanskhatti"] != DBNull.Value ? Convert.ToInt32(drReader["isdurjanskhatti"]) : 0;

                                if (!string.IsNullOrEmpty(objname.googlemap))
                                {
                                    string imagePath = Path.Combine(Folder, objname.googlemap);
                                    if (!System.IO.File.Exists(imagePath))
                                    {
                                        // If not exists, update imagename and add 'url' parameter
                                        objname.googlemap = "";

                                    }
                                }
                                else
                                {
                                    objname.googlemap = "";
                                }




                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarKuthalyavarsi obj = new VastisarKuthalyavarsi();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.isshaakhaa = drReader["isshaakhaa"] != DBNull.Value ? Convert.ToInt32(drReader["isshaakhaa"]) : 0;
                                obj.Shaakhaa = drReader["Shaakhaa"] != DBNull.Value ? drReader["Shaakhaa"].ToString() : "";
                                obj.Saptahik = drReader["Saptahik"] != DBNull.Value ? drReader["Saptahik"].ToString() : ""; 
                                obj.Prakar = drReader["Prakar"] != DBNull.Value ? drReader["Prakar"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";

                                objVastisarKuthalyavarsi.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarJaagaranshreneesthiti obj = new VastisarJaagaranshreneesthiti();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.shreneeid = drReader["shreneeid"] != DBNull.Value ? Convert.ToInt32(drReader["shreneeid"]) : 0;
                                obj.Varanvaritaid = drReader["Varanvaritaid"] != DBNull.Value ? Convert.ToInt32(drReader["Varanvaritaid"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.niyamitacalanareupakrama = drReader["niyamitacalanareupakrama"] != DBNull.Value ? drReader["niyamitacalanareupakrama"].ToString() : "";
                                obj.otherVaranvarita = drReader["otherVaranvarita"] != DBNull.Value ? drReader["otherVaranvarita"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";
                                objVastisarJaagaranshreneesthiti.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarGatividhikaryasthiti obj = new VastisarGatividhikaryasthiti();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.gatividhiid = drReader["gatividhiid"] != DBNull.Value ? Convert.ToInt32(drReader["gatividhiid"]) : 0;
                                obj.Varanvaritaid = drReader["Varanvaritaid"] != DBNull.Value ? Convert.ToInt32(drReader["Varanvaritaid"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.niyamitacalanareupakrama = drReader["niyamitacalanareupakrama"] != DBNull.Value ? drReader["niyamitacalanareupakrama"].ToString() : "";
                                obj.otherVaranvarita = drReader["otherVaranvarita"] != DBNull.Value ? drReader["otherVaranvarita"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";

                                objVastisarGatividhikaryasthiti.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarVasahatprakara obj = new VastisarVasahatprakara();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.prakarid = drReader["prakarid"] != DBNull.Value ? Convert.ToInt32(drReader["prakarid"]) : 0;
                                obj.samparksthitiid = drReader["samparksthitiid"] != DBNull.Value ? Convert.ToInt32(drReader["samparksthitiid"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.bhavanachenav = drReader["bhavanachenav"] != DBNull.Value ? drReader["bhavanachenav"].ToString() : "";
                                obj.samparksootr = drReader["samparksootr"] != DBNull.Value ? drReader["samparksootr"].ToString() : "";
                                obj.doorabhaash = drReader["doorabhaash"] != DBNull.Value ? drReader["doorabhaash"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";

                                objVastisarVasahatprakara.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarVividhaprakara obj = new VastisarVividhaprakara();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.bhaashaid = drReader["bhaashaid"] != DBNull.Value ? Convert.ToInt32(drReader["bhaashaid"]) : 0;                             
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.Andaje = drReader["Andaje"] != DBNull.Value ? drReader["Andaje"].ToString() : "";
                                obj.otherbhaasha = drReader["otherbhaasha"] != DBNull.Value ? drReader["otherbhaasha"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                objVastisarVividhaprakara.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarKonatyaprantache obj = new VastisarKonatyaprantache();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.praantid = drReader["praantid"] != DBNull.Value ? Convert.ToInt32(drReader["praantid"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.Andaje = drReader["Andaje"] != DBNull.Value ? drReader["Andaje"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";

                                objVastisarKonatyaprantache.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarReligion obj = new VastisarReligion();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.Konatyarilijanaceid = drReader["Konatyarilijanaceid"] != DBNull.Value ? Convert.ToInt32(drReader["Konatyarilijanaceid"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.Andaje = drReader["Andaje"] != DBNull.Value ? drReader["Andaje"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";

                                objVastisarReligion.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                Vastisarupaasana obj = new Vastisarupaasana();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.upaasanasthalaid = drReader["upaasanasthalaid"] != DBNull.Value ? Convert.ToInt32(drReader["upaasanasthalaid"]) : 0;
                                obj.prakarid = drReader["prakarid"] != DBNull.Value ? Convert.ToInt32(drReader["prakarid"]) : 0; 
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.sankhya = drReader["sankhya"] != DBNull.Value ? drReader["sankhya"].ToString() : "";
                                obj.otherupaasanasthala = drReader["otherupaasanasthala"] != DBNull.Value ? drReader["otherupaasanasthala"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";

                                objVastisarupaasana.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                Vastisarsajjanshakti obj = new Vastisarsajjanshakti();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.shreneeid = drReader["shreneeid"] != DBNull.Value ? Convert.ToInt32(drReader["shreneeid"]) : 0;
                                obj.visheshId = drReader["visheshId"] != DBNull.Value ? Convert.ToInt32(drReader["visheshId"]) : 0;
                                obj.samparksthitiid = drReader["samparksthitiid"] != DBNull.Value ? Convert.ToInt32(drReader["samparksthitiid"]) : 0;
                                obj.prabhaavkshetrid = drReader["prabhaavkshetrid"] != DBNull.Value ? Convert.ToInt32(drReader["prabhaavkshetrid"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                                obj.address = drReader["address"] != DBNull.Value ? drReader["address"].ToString() : "";
                                obj.doorabhaash = drReader["doorabhaash"] != DBNull.Value ? drReader["doorabhaash"].ToString() : "";
                                obj.Samparkasutranava = drReader["Samparkasutranava"] != DBNull.Value ? drReader["Samparkasutranava"].ToString() : "";
                                obj.sanstheCheNaav = drReader["sanstheCheNaav"] != DBNull.Value ? drReader["sanstheCheNaav"].ToString() : "";
                                obj.sansthechaKuthalaPadavar = drReader["sansthechaKuthalaPadavar"] != DBNull.Value ? drReader["sansthechaKuthalaPadavar"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";
                                obj.selectedDropdownValueName2 = drReader["selectedName2"] != DBNull.Value ? drReader["selectedName2"].ToString() : "";
                                obj.samparkasutraMobileNumber = drReader["samparkasutraMobileNumber"] != DBNull.Value ? drReader["samparkasutraMobileNumber"].ToString() : "";

                                objVastisarsajjanshakti.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarAnyaprabhavilokam obj = new VastisarAnyaprabhavilokam();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.shreneeid = drReader["shreneeid"] != DBNull.Value ? Convert.ToInt32(drReader["shreneeid"]) : 0;
                                obj.upshreneeid = drReader["upshreneeid"] != DBNull.Value ? Convert.ToInt32(drReader["upshreneeid"]) : 0;
                                obj.upshreneeid2 = drReader["upshreneeid2"] != DBNull.Value ? Convert.ToInt32(drReader["upshreneeid2"]) : 0;
                                obj.visheshid = drReader["visheshid"] != DBNull.Value ? Convert.ToInt32(drReader["visheshid"]) : 0;
                                obj.prabhaavkshetrid = drReader["prabhaavkshetrid"] != DBNull.Value ? Convert.ToInt32(drReader["prabhaavkshetrid"]) : 0;
                                obj.samparksthitiid = drReader["samparksthitiid"] != DBNull.Value ? Convert.ToInt32(drReader["samparksthitiid"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                                obj.address = drReader["address"] != DBNull.Value ? drReader["address"].ToString() : "";
                                obj.doorabhaash = drReader["doorabhaash"] != DBNull.Value ? drReader["doorabhaash"].ToString() : "";
                                obj.Anyavisesamahiti = drReader["Anyavisesamahiti"] != DBNull.Value ? drReader["Anyavisesamahiti"].ToString() : "";
                                obj.Samparkasutranav = drReader["Samparkasutranav"] != DBNull.Value ? drReader["Samparkasutranav"].ToString() : "";
                                obj.samparkaSutraDoorbhash = drReader["samparkaSutraDoorbhash"] != DBNull.Value ? drReader["samparkaSutraDoorbhash"].ToString() : "";
                                obj.otherupshrenee = drReader["otherupshrenee"] != DBNull.Value ? drReader["otherupshrenee"].ToString() : "";
                                obj.otherupshrenee2 = drReader["otherupshrenee2"] != DBNull.Value ? drReader["otherupshrenee2"].ToString() : "";
                                obj.othervishesh = drReader["othervishesh"] != DBNull.Value ? drReader["othervishesh"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";
                                obj.selectedDropdownValueName2 = drReader["selectedName2"] != DBNull.Value ? drReader["selectedName2"].ToString() : "";
                                obj.selectedDropdownValueName3 = drReader["selectedName3"] != DBNull.Value ? drReader["selectedName3"].ToString() : "";
                                obj.selectedDropdownValueName4 = drReader["selectedName4"] != DBNull.Value ? drReader["selectedName4"].ToString() : "";
                                obj.selectedDropdownValueName5 = drReader["selectedName5"] != DBNull.Value ? drReader["selectedName5"].ToString() : "";
                               

                                objVastisarAnyaprabhavilokam.Add(obj);

                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarVastitamahatvacesana obj = new VastisarVastitamahatvacesana();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.ayojakasansthacinave = drReader["ayojakasansthacinave"] != DBNull.Value ? drReader["ayojakasansthacinave"].ToString() : "";
                                obj.ayojakancinave = drReader["ayojakancinave"] != DBNull.Value ? drReader["ayojakancinave"].ToString() : "";
                                obj.aayojaksamparksootr = drReader["aayojaksamparksootr"] != DBNull.Value ? drReader["aayojaksamparksootr"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                obj.otherSajareSan = drReader["otherSajareSan"] != DBNull.Value ? drReader["otherSajareSan"].ToString() : "";
                                objVastisarVastitamahatvacesana.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarVastitasajaraSamajikkaryakram obj = new VastisarVastitasajaraSamajikkaryakram();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.ayojakasansthacinave = drReader["ayojakasansthacinave"] != DBNull.Value ? drReader["ayojakasansthacinave"].ToString() : "";
                                obj.ayojakancinave = drReader["ayojakancinave"] != DBNull.Value ? drReader["ayojakancinave"].ToString() : "";
                                obj.aayojaksamparksootr = drReader["aayojaksamparksootr"] != DBNull.Value ? drReader["aayojaksamparksootr"].ToString() : "";
                                obj.otherKaryakram = drReader["otherKaryakram"] != DBNull.Value ? drReader["otherKaryakram"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                objVastisarVastitasajara.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarVastitilabalopasanakendra obj = new VastisarVastitilabalopasanakendra();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.shreneeid = drReader["shreneeid"] != DBNull.Value ? Convert.ToInt32(drReader["shreneeid"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                                obj.konasathi = drReader["konasathi"] != DBNull.Value ? drReader["konasathi"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                obj.otherBalopasanaShreniName = drReader["otherBalopasanaShreniName"] != DBNull.Value ? drReader["otherBalopasanaShreniName"].ToString() : "";
                                objVastisarVastitilabalopasanakendra.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarMothevyavasayikakendra obj = new VastisarMothevyavasayikakendra();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                objVastisarMothevyavasayikakendra.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarNirmanadhinamothe obj = new VastisarNirmanadhinamothe();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                objVastisarNirmanadhinamothe.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarMotherugnalaya obj = new VastisarMotherugnalaya();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                objVastisarMotherugnalaya.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                Vastisarschooltapasila obj = new Vastisarschooltapasila();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.shaikshaniksansthaan = drReader["shaikshaniksansthaan"] != DBNull.Value ? Convert.ToInt32(drReader["shaikshaniksansthaan"]) : 0;
                                obj.prakaarid = drReader["prakaarid"] != DBNull.Value ? Convert.ToInt32(drReader["prakaarid"]) : 0;
                                obj.maadhyam = drReader["maadhyam"] != DBNull.Value ? Convert.ToInt32(drReader["maadhyam"]) : 0;
                                obj.chaalakprakaar = drReader["chaalakprakaar"] != DBNull.Value ? Convert.ToInt32(drReader["chaalakprakaar"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.milkat = drReader["milkat"] != DBNull.Value ? Convert.ToInt32(drReader["milkat"]) : 0;
                                obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";                               
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";
                                obj.selectedDropdownValueName2 = drReader["selectedName2"] != DBNull.Value ? drReader["selectedName2"].ToString() : "";
                                obj.selectedDropdownValueName3 = drReader["selectedName3"] != DBNull.Value ? drReader["selectedName3"].ToString() : "";
                                obj.selectedDropdownValueName4 = drReader["selectedName4"] != DBNull.Value ? drReader["selectedName4"].ToString() : "";

                                objVastisarschooltapasila.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                Vastisarmaidan obj = new Vastisarmaidan();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                objVastisarmaidan.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarJahirakaryakramasambandhi obj = new VastisarJahirakaryakramasambandhi();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.prakaarid = drReader["prakaarid"] != DBNull.Value ? Convert.ToInt32(drReader["prakaarid"]) : 0;
                                obj.prakaarid2 = drReader["prakaarid2"] != DBNull.Value ? Convert.ToInt32(drReader["prakaarid2"]) : 0;
                                obj.nivasasathiupalabdha = drReader["nivasasathiupalabdha"] != DBNull.Value ? Convert.ToInt32(drReader["nivasasathiupalabdha"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                                obj.shamta = drReader["shamta"] != DBNull.Value ? drReader["shamta"].ToString() : "";
                                obj.nivaaskshamata = drReader["nivaaskshamata"] != DBNull.Value ? drReader["nivaaskshamata"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";
                                obj.selectedDropdownValueName2 = drReader["selectedName2"] != DBNull.Value ? drReader["selectedName2"].ToString() : ""; 
                                objVastisarJahirakaryakramasambandhi.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarVastitilasamajika obj = new VastisarVastitilasamajika();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                obj.otherNetrutwa = drReader["otherNetrutwa"] != DBNull.Value ? drReader["otherNetrutwa"].ToString() : "";
                                objVastisarVastitilasamajika.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                Vastisardhaarmiknetrtav obj = new Vastisardhaarmiknetrtav();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";

                                objVastisardhaarmiknetrtav.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                Vastisardurjanshakti obj = new Vastisardurjanshakti();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.prakar = drReader["prakar"] != DBNull.Value ? Convert.ToInt32(drReader["prakar"]) : 0;
                                obj.shiksha = drReader["shiksha"] != DBNull.Value ? Convert.ToInt32(drReader["shiksha"]) : 0;
                                obj.Gunha = drReader["Gunha"] != DBNull.Value ? Convert.ToInt32(drReader["Gunha"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";
                                obj.selectedDropdownValueName2 = drReader["selectedName2"] != DBNull.Value ? drReader["selectedName2"].ToString() : ""; 
                                objVastisardurjanshakti.Add(obj);
                            }
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarHinduvirayadi obj = new VastisarHinduvirayadi();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                objVastisarHinduvirayadi.Add(obj);
                            }

                            //
                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarvadiGharLoksankhya obj = new VastisarvadiGharLoksankhya();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                    
                                obj.vadiCheNav = drReader["vadiCheNav"] != DBNull.Value ? drReader["vadiCheNav"].ToString() : "";
                                obj.andajeGhar = drReader["andajeGhar"] != DBNull.Value ? drReader["andajeGhar"].ToString() : "";
                                obj.andajeLoksankhya = drReader["andajeLoksankhya"] != DBNull.Value ? drReader["andajeLoksankhya"].ToString() : "";
                                objVastisarvadiGharLoksankhya.Add(obj);
                            }

                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarSewaPrakalpa obj = new VastisarSewaPrakalpa();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.sewaPrakalpaPrakaarId = drReader["sewaPrakalpaPrakaarId"] != DBNull.Value ? Convert.ToInt32(drReader["sewaPrakalpaPrakaarId"]) : 0;
                                obj.sewaprakalpaChalvanariSansthaId = drReader["sewaprakalpaChalvanariSansthaId"] != DBNull.Value ? Convert.ToInt32(drReader["sewaprakalpaChalvanariSansthaId"]) : 0;

                                obj.otherSewaPrakalpaPrakaar = drReader["otherSewaPrakalpaPrakaar"] != DBNull.Value ? drReader["otherSewaPrakalpaPrakaar"].ToString() : "";
                                obj.otherSewaPrakalpaChalavinareShanstha = drReader["otherSewaPrakalpaChalavinareShanstha"] != DBNull.Value ? drReader["otherSewaPrakalpaChalavinareShanstha"].ToString() : "";
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";
                                objVastisarSewaPrakalpa.Add(obj);
                            }

                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarvividhKshetaCheKam obj = new VastisarvividhKshetaCheKam();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;

                            
                                obj.kaam = drReader["kaam"] != DBNull.Value ? drReader["kaam"].ToString() : "";
                                obj.chalavnariSansthaSanghatamn = drReader["chalavnariSansthaSanghatamn"] != DBNull.Value ? drReader["chalavnariSansthaSanghatamn"].ToString() : "";
                                objVastisarvividhKshetaCheKam.Add(obj);
                            }

                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisarvividhSampradhaySatsangKendra obj = new VastisarvividhSampradhaySatsangKendra();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                                obj.aadhyatmikKendraId = drReader["aadhyatmikKendraId"] != DBNull.Value ? Convert.ToInt32(drReader["aadhyatmikKendraId"]) : 0;
                                obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                                obj.isOtherAdhyatmitKendra = drReader["isOtherAdhyatmitKendra"] != DBNull.Value ? drReader["isOtherAdhyatmitKendra"].ToString() : "";
                                obj.gaavPramukhName = drReader["gaavPramukhName"] != DBNull.Value ? drReader["gaavPramukhName"].ToString() : "";
                                obj.samparkSootra = drReader["samparkSootra"] != DBNull.Value ? drReader["samparkSootra"].ToString() : "";
                                objVastisarvividhSampradhaySatsangKendra.Add(obj);
                            }

                            drReader.NextResult();
                            while (drReader.Read())
                            {
                                VastisargavatilMumbaikar obj = new VastisargavatilMumbaikar();
                                obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                                obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                                obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;

                                obj.sthaan = drReader["sthaan"] != DBNull.Value ? drReader["sthaan"].ToString() : "";
                                obj.doorbhash = drReader["doorbhash"] != DBNull.Value ? drReader["doorbhash"].ToString() : "";
                                obj.pramukhachrNaav = drReader["pramukhachrNaav"] != DBNull.Value ? drReader["pramukhachrNaav"].ToString() : ""; 
                                objVastisargavatilMumbaikar.Add(obj);
                            }

                        }

                        objname.VastisarKuthalyavarsi = objVastisarKuthalyavarsi;
                        objname.VastisarJaagaranshreneesthiti = objVastisarJaagaranshreneesthiti;
                        objname.VastisarGatividhikaryasthiti = objVastisarGatividhikaryasthiti;
                        objname.VastisarVasahatprakara = objVastisarVasahatprakara;
                        objname.VastisarVividhaprakara = objVastisarVividhaprakara;
                        objname.VastisarKonatyaprantache = objVastisarKonatyaprantache;
                        objname.VastisarReligion = objVastisarReligion;
                        objname.Vastisarupaasana = objVastisarupaasana;
                        objname.Vastisarsajjanshakti = objVastisarsajjanshakti;
                        objname.VastisarAnyaprabhavilokam = objVastisarAnyaprabhavilokam;
                        objname.VastisarVastitamahatvacesana = objVastisarVastitamahatvacesana;
                        objname.VastisarVastitasajaraSamajikkaryakram = objVastisarVastitasajara;
                        objname.VastisarVastitilabalopasanakendra = objVastisarVastitilabalopasanakendra;
                        objname.VastisarMothevyavasayikakendra = objVastisarMothevyavasayikakendra;
                        objname.VastisarNirmanadhinamothe = objVastisarNirmanadhinamothe;
                        objname.VastisarMotherugnalaya = objVastisarMotherugnalaya;
                        objname.Vastisarschooltapasila = objVastisarschooltapasila;
                        objname.Vastisarmaidan = objVastisarmaidan;
                        objname.VastisarJahirakaryakramasambandhi = objVastisarJahirakaryakramasambandhi;
                        objname.VastisarVastitilasamajika = objVastisarVastitilasamajika;
                        objname.Vastisardhaarmiknetrtav = objVastisardhaarmiknetrtav;
                        objname.Vastisardurjanshakti = objVastisardurjanshakti;
                        objname.VastisarHinduvirayadi = objVastisarHinduvirayadi;

                        objname.VastisarvadiGharLoksankhya = objVastisarvadiGharLoksankhya;
                        objname.VastisarSewaPrakalpa = objVastisarSewaPrakalpa;
                        objname.VastisarvividhKshetaCheKam = objVastisarvividhKshetaCheKam;
                        objname.VastisarvividhSampradhaySatsangKendra = objVastisarvividhSampradhaySatsangKendra;
                        objname.VastisargavatilMumbaikar = objVastisargavatilMumbaikar;
                    }



                    return objname;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public static List<Vastisarvekshanmasterdata> Vastisarvekshanmasterdata(DeleteSwayamsevakDataForAppRequest objRequest)
        {
            List<Vastisarvekshanmasterdata> swList = new List<Vastisarvekshanmasterdata>();
            String connectionString = CommonUtils.ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spVastisarvekshanmasterdata";
                        cmd.Parameters.AddWithValue("@SwayamsevakID", objRequest.SwayamsevakID);

                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;

                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {

                                Vastisarvekshanmasterdata swObject = new Vastisarvekshanmasterdata();
                                swObject.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                                swObject.typename = drReader["typename"] != DBNull.Value ? drReader["typename"].ToString() : "";
                                swObject.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";
                                swObject.parentid = drReader["parentid"] != DBNull.Value ? Convert.ToInt32(drReader["parentid"]) : 0;
                                swObject.isother = drReader["isother"] != DBNull.Value ? Convert.ToInt32(drReader["isother"]) : 0;



                                swList.Add(swObject);
                            }
                        }
                    }

                    return swList;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static saveabhiyaan vastiSarvekshanstep2(VastisarvekshanRequeststep2 objRequest)
        {
            string refMsg = "";
            String connectionString = CommonUtils.ConnectionString;
            saveabhiyaan objname = new saveabhiyaan();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spvastiSarvekshanstep2";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.Add("@balopaasanakendr", SqlDbType.NVarChar).Value = objRequest.balopaasanakendr ?? (object)DBNull.Value;
                        cmd.Parameters.AddWithValue("@agnishamandal", objRequest.agnishamandal);
                        cmd.Parameters.AddWithValue("@Policethane", objRequest.Policethane);
                        cmd.Parameters.AddWithValue("@vastiid", objRequest.vastiid);
                        cmd.Parameters.AddWithValue("@cuserid", objRequest.cuserid);
                        cmd.Parameters.AddWithValue("@stepTwoComplete", objRequest.stepTwoComplete);
                        cmd.Parameters.AddWithValue("@VastisarVastitilabalopasanakendra", CreateVastisarVastitilabalopasanakendraTable(objRequest.VastisarVastitilabalopasanakendra));
                        cmd.Parameters.AddWithValue("@VastisarMothevyavasayikakendra", CreateVastisarMothevyavasayikakendraTable(objRequest.VastisarMothevyavasayikakendra));
                        cmd.Parameters.AddWithValue("@VastisarNirmanadhinamothe", CreateVastisarNirmanadhinamotheTable(objRequest.VastisarNirmanadhinamothe));
                        cmd.Parameters.AddWithValue("@VastisarMotherugnalaya", CreateVastisarMotherugnalayaTable(objRequest.VastisarMotherugnalaya));
                        cmd.Parameters.AddWithValue("@Vastisarschooltapasila", CreateVastisarschooltapasilaTable(objRequest.Vastisarschooltapasila));
                        cmd.Parameters.AddWithValue("@Vastisarmaidan", CreateVastisarmaidanTable(objRequest.Vastisarmaidan));
                        cmd.Parameters.AddWithValue("@VastisarJahirakaryakramasambandhi", CreateVastisarJahirakaryakramasambandhiTable(objRequest.VastisarJahirakaryakramasambandhi));
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                objname.Message = drReader["Message"] != DBNull.Value ? drReader["Message"].ToString() : "";
                            }
                        }
                    }

                    return objname;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private static DataTable CreateVastisarVastitilabalopasanakendraTable(List<VastisarVastitilabalopasanakendra> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("shreneeid", typeof(int));
            table.Columns.Add("name", typeof(string));
            table.Columns.Add("konasathi", typeof(string));
            table.Columns.Add("isactive", typeof(int));
            table.Columns.Add("otherBalopasanaShreniName", typeof(string));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid ?? 0, item.shreneeid ?? 0, item.name, item.konasathi, item.isactive ?? 1,item.otherBalopasanaShreniName);
            }

            return table;
        }
        private static DataTable CreateVastisarMothevyavasayikakendraTable(List<VastisarMothevyavasayikakendra> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("id", typeof(int));
            table.Columns.Add("name", typeof(string));
            table.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid ?? 0, item.id ?? 0, item.name, item.isactive ?? 1);
            }

            return table;
        }
        private static DataTable CreateVastisarNirmanadhinamotheTable(List<VastisarNirmanadhinamothe> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("id", typeof(int));
            table.Columns.Add("name", typeof(string));
            table.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid ?? 0, item.id ?? 0, item.name, item.isactive ?? 1);
            }

            return table;
        }
        private static DataTable CreateVastisarMotherugnalayaTable(List<VastisarMotherugnalaya> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("id", typeof(int));
            table.Columns.Add("name", typeof(string));
            table.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid ?? 0, item.id ?? 0, item.name, item.isactive ?? 1);
            }

            return table;
        }
        private static DataTable CreateVastisarschooltapasilaTable(List<Vastisarschooltapasila> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("shaikshaniksansthaan", typeof(int));
            table.Columns.Add("prakaarid", typeof(int));
            table.Columns.Add("maadhyam", typeof(int));
            table.Columns.Add("chaalakprakaar", typeof(int));
            table.Columns.Add("name", typeof(string));
            table.Columns.Add("milkat", typeof(int));
            table.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid ?? 0, item.shaikshaniksansthaan ?? 0, item.prakaarid ?? 0,
                    item.maadhyam ?? 0, item.chaalakprakaar ?? 0, item.name, item.milkat, item.isactive ?? 1);
            }

            return table;
        }
        private static DataTable CreateVastisarmaidanTable(List<Vastisarmaidan> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("id", typeof(int));
            table.Columns.Add("name", typeof(string));
            table.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid ?? 0, item.id ?? 0, item.name, item.isactive ?? 1);
            }

            return table;
        }
        private static DataTable CreateVastisarJahirakaryakramasambandhiTable(List<VastisarJahirakaryakramasambandhi> list)
        {
            var table = new DataTable();
            table.Columns.Add("pkid", typeof(int));
            table.Columns.Add("vastiid", typeof(int));
            table.Columns.Add("prakaarid", typeof(int));
            table.Columns.Add("name", typeof(string));
            table.Columns.Add("shamta", typeof(string));
            table.Columns.Add("prakaarid2", typeof(int));
            table.Columns.Add("nivasasathiupalabdha", typeof(int));
            table.Columns.Add("nivaaskshamata", typeof(string));
            table.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                table.Rows.Add(item.pkid ?? 0, item.vastiid ?? 0, item.prakaarid ?? 0, item.name, item.shamta,
                    item.prakaarid2 ?? 0, item.nivasasathiupalabdha ?? 0, item.nivaaskshamata, item.isactive ?? 1);
            }

            return table;
        }

        public static saveabhiyaan vastiSarvekshanstep3(VastisarvekshanRequeststep3 objRequest)
        {
            string refMsg = "";
            String connectionString = CommonUtils.ConnectionString;
            saveabhiyaan objname = new saveabhiyaan();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spvastiSarvekshanstep3";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.Add("@Vastitilasamajikaque", SqlDbType.NVarChar).Value = objRequest.Vastitilasamajikaque ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@anyadhaarmik", SqlDbType.NVarChar).Value = objRequest.anyadhaarmik ?? (object)DBNull.Value;
                        cmd.Parameters.AddWithValue("@vastiid", objRequest.vastiid);
                        cmd.Parameters.AddWithValue("@cuserid", objRequest.cuserid);
                        cmd.Parameters.AddWithValue("@isdurjanskhatti", objRequest.isdurjanskhatti);
                        cmd.Parameters.AddWithValue("@VastisarVastitilasamajika", CreateVastisarVastitilasamajikaTable(objRequest.VastisarVastitilasamajika));
                        cmd.Parameters.AddWithValue("@Vastisardhaarmiknetrtav", CreateVastisardhaarmiknetrtavTable(objRequest.Vastisardhaarmiknetrtav));
                        cmd.Parameters.AddWithValue("@Vastisardurjanshakti", CreateVastisardurjanshaktiTable(objRequest.Vastisardurjanshakti));
                        cmd.Parameters.AddWithValue("@VastisarHinduvirayadi", CreateVastisarHinduvirayadiTable(objRequest.VastisarHinduvirayadi));
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                objname.Message = drReader["Message"] != DBNull.Value ? drReader["Message"].ToString() : "";
                            }
                        }
                    }

                    return objname;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private static DataTable CreateVastisarVastitilasamajikaTable(List<VastisarVastitilasamajika> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("pkid", typeof(int));
            dt.Columns.Add("vastiid", typeof(int));
            dt.Columns.Add("id", typeof(int));
            dt.Columns.Add("name", typeof(string));
            dt.Columns.Add("isactive", typeof(int));
            dt.Columns.Add("otherNetrutwa", typeof(string));

            foreach (var item in list)
            {
                dt.Rows.Add(item.pkid, item.vastiid, item.id, item.name, item.isactive,item.otherNetrutwa);
            }

            return dt;
        }

        private static DataTable CreateVastisardhaarmiknetrtavTable(List<Vastisardhaarmiknetrtav> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("pkid", typeof(int));
            dt.Columns.Add("vastiid", typeof(int));
            dt.Columns.Add("id", typeof(int));
            dt.Columns.Add("name", typeof(string));
            dt.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                dt.Rows.Add(item.pkid, item.vastiid, item.id, item.name, item.isactive);
            }

            return dt;
        }

        private static DataTable CreateVastisardurjanshaktiTable(List<Vastisardurjanshakti> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("pkid", typeof(int));
            dt.Columns.Add("vastiid", typeof(int));
            dt.Columns.Add("prakar", typeof(int));
            dt.Columns.Add("shiksha", typeof(int));
            dt.Columns.Add("Gunha", typeof(int));
            dt.Columns.Add("name", typeof(string));
            dt.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                dt.Rows.Add(item.pkid, item.vastiid, item.prakar, item.shiksha, item.Gunha, item.name, item.isactive);
            }

            return dt;
        }

        private static DataTable CreateVastisarHinduvirayadiTable(List<VastisarHinduvirayadi> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("pkid", typeof(int));
            dt.Columns.Add("vastiid", typeof(int));
            dt.Columns.Add("id", typeof(int));
            dt.Columns.Add("name", typeof(string));
            dt.Columns.Add("isactive", typeof(int));

            foreach (var item in list)
            {
                dt.Rows.Add(item.pkid, item.vastiid, item.id, item.name, item.isactive);
            }

            return dt;
        }



        public static saveabhiyaan SendCustomNotification(SendCustomNotificationRequest objRequest)
        {
            string refMsg = "";
            String connectionString = CommonUtils.ConnectionString;
            saveabhiyaan objname = new saveabhiyaan();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "spSendCustomNotification";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@appuserid", objRequest.AppUserID);
                        cmd.Parameters.AddWithValue("@CustomMessage", objRequest.CustomMessage);
                        cmd.Parameters.AddWithValue("@type", objRequest.type);
                        cmd.Parameters.AddWithValue("@iGeoUnitID", objRequest.GeoUnitID);
                        cmd.Parameters.AddWithValue("@DayitvaIDs", objRequest.DayitvaIDs);
                        cmd.Parameters.AddWithValue("@SanghapreritSansthaIds", objRequest.SanghapreritSansthaIds);
                        cmd.Parameters.AddWithValue("@sendToBelowLevel", objRequest.sendToBelowLevel);
                        
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                objname.Message = drReader["Message"] != DBNull.Value ? drReader["Message"].ToString() : "";
                            }
                        }
                    }

                    return objname;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }



        public static vastiimg getvastinameforimg(int vastiid)
        {
            string refMsg = "";
            String connectionString = CommonUtils.ConnectionString;
            vastiimg objname = new vastiimg();

             

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = "getvastinameforimg";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@vastiid", vastiid); 
                        using (IDataReader drReader = cmd.ExecuteReader())
                        {
                            while (drReader.Read())
                            {
                                objname.vname = drReader["vname"] != DBNull.Value ? drReader["vname"].ToString() : "";
                                objname.dname = drReader["dname"] != DBNull.Value ? drReader["dname"].ToString() : "";

                            }
                             

                        }

                        
                    }



                    return objname;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public static VastisarvekshanReport VastisarvekshanReport(Int32 appUserID, Int32? targetGeoUnitID)
        {
            VastisarvekshanReport ObjVastisarvekshanReport = new VastisarvekshanReport();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                string Folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "Vastisarvekshanforms");
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spVastisarvekshanReport";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iTargetGeoUnitID", targetGeoUnitID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {
                        #region Swayamsevak/Kaaryakartaa Counts
                        while (drReader.Read())
                        {
                            ObjVastisarvekshanReport.ShishuCount = drReader["ShishuCount"] != DBNull.Value ? Convert.ToInt32(drReader["ShishuCount"]) : 0;
                            ObjVastisarvekshanReport.BaalCount = drReader["BaalCount"] != DBNull.Value ? Convert.ToInt32(drReader["BaalCount"]) : 0;
                            ObjVastisarvekshanReport.TarunVidyaarthiCount = drReader["TarunVidyaarthiCount"] != DBNull.Value ? Convert.ToInt32(drReader["TarunVidyaarthiCount"]) : 0;
                            ObjVastisarvekshanReport.TarunVyavasaayeeCount = drReader["TarunVyavasaayeeCount"] != DBNull.Value ? Convert.ToInt32(drReader["TarunVyavasaayeeCount"]) : 0;
                            ObjVastisarvekshanReport.ProudhaVyavasaayeeCount = drReader["ProudhaVyavasaayeeCount"] != DBNull.Value ? Convert.ToInt32(drReader["ProudhaVyavasaayeeCount"]) : 0;
                            ObjVastisarvekshanReport.UnknownAgeCount = drReader["UnknownAgeCount"] != DBNull.Value ? Convert.ToInt32(drReader["UnknownAgeCount"]) : 0;
                            ObjVastisarvekshanReport.PratidnyitCount = drReader["PratidnyitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PratidnyitCount"]) : 0;
                            ObjVastisarvekshanReport.TrutiyaVarshaShikshitCount = drReader["TrutiyaVarshaShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["TrutiyaVarshaShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.DwitiyaVarshaShikshitCount = drReader["DwitiyaVarshaShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["DwitiyaVarshaShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.PrathamVarshaShikshitCount = drReader["PrathamVarshaShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PrathamVarshaShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.PraathamikShikshitCount = drReader["PraathamikShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PraathamikShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.PrarambhikShikshitCount = drReader["PrarambhikShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PrarambhikShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.NoShikshanCount = drReader["NoShikshanCount"] != DBNull.Value ? Convert.ToInt32(drReader["NoShikshanCount"]) : 0;
                            ObjVastisarvekshanReport.DailyShaakhaaKaaryakartaaCount = drReader["DailyShaakhaaKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["DailyShaakhaaKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.SaaptaahikMilanKaaryakartaaCount = drReader["SaaptaahikMilanKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["SaaptaahikMilanKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.MaasikMilanKaaryakartaaCount = drReader["MaasikMilanKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["MaasikMilanKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.VastiKaaryakartaaCount = drReader["VastiKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["VastiKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.GraamKaaryakartaaCount = drReader["GraamKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["GraamKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.MandalKaaryakartaaCount = drReader["MandalKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandalKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.NagarKaaryakartaaCount = drReader["NagarKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["NagarKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.ShaharKaaryakartaaCount = drReader["ShaharKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["ShaharKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.BhaagKaaryakartaaCount = drReader["BhaagKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["BhaagKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.VibhaagKaaryakartaaCount = drReader["VibhaagKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["VibhaagKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.MahaanagarKaaryakartaaCount = drReader["MahaanagarKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["MahaanagarKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.PraantKaaryakartaaCount = drReader["PraantKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["PraantKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.KshetraKaaryakartaaCount = drReader["KshetraKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["KshetraKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.AkhilBhaaratiyaKaaryakartaaCount = drReader["AkhilBhaaratiyaKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["AkhilBhaaratiyaKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.PravaaseeKaaryakartaaCount = drReader["PravaaseeKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["PravaaseeKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.TotalKaaryakartaaCount = drReader["TotalKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["TotalKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.TotalSwayamsevakCount = drReader["TotalSwayamsevakCount"] != DBNull.Value ? Convert.ToInt32(drReader["TotalSwayamsevakCount"]) : 0;
                            ObjVastisarvekshanReport.vastiPramukhName = drReader["vastiPramukhName"] != DBNull.Value ? drReader["vastiPramukhName"].ToString() : "";
                            ObjVastisarvekshanReport.vastichiLoksankhyaCount = drReader["vastichiLoksankhyaCount"] != DBNull.Value ? drReader["vastichiLoksankhyaCount"].ToString() : "";
                            ObjVastisarvekshanReport.vastiBhougolikSima = drReader["vastiBhougolikSima"] != DBNull.Value ? drReader["vastiBhougolikSima"].ToString() : "";
                            ObjVastisarvekshanReport.vastichaNakasha = drReader["vastichaNakasha"] != DBNull.Value ? drReader["vastichaNakasha"].ToString() : "";
                            ObjVastisarvekshanReport.vastiSamitiSadhyasyaCount = drReader["vastiSamitiSadhyasyaCount"] != DBNull.Value ? Convert.ToInt32(drReader["vastiSamitiSadhyasyaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiSewaVastiCount = drReader["vastiSewaVastiCount"] != DBNull.Value ? Convert.ToInt32(drReader["vastiSewaVastiCount"]) : 0;
                            ObjVastisarvekshanReport.vastiFireBrigade = drReader["vastiFireBrigade"] != DBNull.Value ? Convert.ToInt32(drReader["vastiFireBrigade"]) : 2;
                            ObjVastisarvekshanReport.vastiPoliceStation = drReader["vastiPoliceStation"] != DBNull.Value ? Convert.ToInt32(drReader["vastiPoliceStation"]) : 2;

                            ObjVastisarvekshanReport.GatividhiKaaryakartaaCount = drReader["GatividhiKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["GatividhiKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.AayaamKaaryakartaaCount = drReader["AayaamKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["AayaamKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.SanghaPreritSansthaaKaaryakartaaCount = drReader["SanghaPreritSansthaaKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["SanghaPreritSansthaaKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.SocialOrganizationKaaryakartaaCount = drReader["SocialOrganizationKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["SocialOrganizationKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.sarpanchaName = drReader["sarpanchaName"] != DBNull.Value ? drReader["sarpanchaName"].ToString() : "";
                            ObjVastisarvekshanReport.sarpanchDoorbhash = drReader["sarpanchDoorbhash"] != DBNull.Value ? drReader["sarpanchDoorbhash"].ToString() : "";

                            if (!string.IsNullOrEmpty(ObjVastisarvekshanReport.vastichaNakasha))
                            {
                                string imagePath = Path.Combine(Folder, ObjVastisarvekshanReport.vastichaNakasha);
                                if (!System.IO.File.Exists(imagePath))
                                {
                                    // If not exists, update imagename and add 'url' parameter
                                    ObjVastisarvekshanReport.vastichaNakasha = "";

                                }
                            }
                            else
                            {
                                ObjVastisarvekshanReport.vastichaNakasha = "";
                            }

                        }
                        #endregion
                        #region Shaakhaa Counts

                        List<ShaakhaaCountByVayogatforvastisarvekshan> svList = new List<ShaakhaaCountByVayogatforvastisarvekshan>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            ShaakhaaCountByVayogatforvastisarvekshan svObject = new ShaakhaaCountByVayogatforvastisarvekshan();
                            svObject.VayogatID = drReader["VayogatID"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["VayogatID"]);
                            svObject.VayogatCode = drReader["VayogatCode"] != DBNull.Value ? drReader["VayogatCode"].ToString() : "";
                            svObject.ShaakhaaCount = drReader["ShaakhaaCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["ShaakhaaCount"]);
                            svObject.SankalpitShaakhaaCount = drReader["SankalpitShaakhaaCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["SankalpitShaakhaaCount"]);
                            svObject.SaaptaahikCount = drReader["SaaptaahikCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["SaaptaahikCount"]);
                            svObject.SankalpitSaaptaahikCount = drReader["SankalpitSaaptaahikCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["SankalpitSaaptaahikCount"]);
                            svObject.MaasikMilanCount = drReader["MaasikMilanCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["MaasikMilanCount"]);
                            svObject.SankalpitMaasikMilanCount = drReader["SankalpitMaasikMilanCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["SankalpitMaasikMilanCount"]);
                            svObject.PurviShaakhaa = drReader["PurviShaakhaa"] != DBNull.Value ? drReader["PurviShaakhaa"].ToString() : "";
                            svObject.PurviSaptahik = drReader["PurviSaptahik"] != DBNull.Value ? drReader["PurviSaptahik"].ToString() : "";


                            svList.Add(svObject);
                        }
                        ObjVastisarvekshanReport.sanghaKaryaStithiData = svList;
                        #endregion

                        List<VastisarVasahatprakara> svLista = new List<VastisarVasahatprakara>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            VastisarVasahatprakara obj = new VastisarVasahatprakara();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.prakarid = drReader["prakarid"] != DBNull.Value ? Convert.ToInt32(drReader["prakarid"]) : 0;
                            obj.samparksthitiid = drReader["samparksthitiid"] != DBNull.Value ? Convert.ToInt32(drReader["samparksthitiid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.bhavanachenav = drReader["bhavanachenav"] != DBNull.Value ? drReader["bhavanachenav"].ToString() : "";
                            obj.samparksootr = drReader["samparksootr"] != DBNull.Value ? drReader["samparksootr"].ToString() : "";
                            obj.doorabhaash = drReader["doorabhaash"] != DBNull.Value ? drReader["doorabhaash"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";

                            svLista.Add(obj);
                        }
                        ObjVastisarvekshanReport.vastiVasahatPrakar = svLista;

                        drReader.NextResult();
                        List<VastisarVividhaprakara> svListab = new List<VastisarVividhaprakara>();
                        while (drReader.Read())
                        {
                            VastisarVividhaprakara obj = new VastisarVividhaprakara();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.bhaashaid = drReader["bhaashaid"] != DBNull.Value ? Convert.ToInt32(drReader["bhaashaid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.Andaje = drReader["Andaje"] != DBNull.Value ? drReader["Andaje"].ToString() : "";
                            obj.otherbhaasha = drReader["otherbhaasha"] != DBNull.Value ? drReader["otherbhaasha"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            svListab.Add(obj);
                        }
                        ObjVastisarvekshanReport.vastiVividhBhashaBolnare = svListab;

                        drReader.NextResult();
                        List<VastisarKonatyaprantache> svListc = new List<VastisarKonatyaprantache>();
                        while (drReader.Read())
                        {
                            VastisarKonatyaprantache obj = new VastisarKonatyaprantache();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.praantid = drReader["praantid"] != DBNull.Value ? Convert.ToInt32(drReader["praantid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.Andaje = drReader["Andaje"] != DBNull.Value ? drReader["Andaje"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";

                            svListc.Add(obj);
                        }
                        ObjVastisarvekshanReport.vastiKontyaPraantache = svListc;

                        drReader.NextResult();
                        List<VastisarReligion> svListd = new List<VastisarReligion>();
                        while (drReader.Read())
                        {
                            VastisarReligion obj = new VastisarReligion();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.Konatyarilijanaceid = drReader["Konatyarilijanaceid"] != DBNull.Value ? Convert.ToInt32(drReader["Konatyarilijanaceid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.Andaje = drReader["Andaje"] != DBNull.Value ? drReader["Andaje"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";

                            svListd.Add(obj);
                        }
                        ObjVastisarvekshanReport.vastiKontyaReligion = svListd;

                        drReader.NextResult();
                        List<Vastisarupaasana> svListe = new List<Vastisarupaasana>();
                        while (drReader.Read())
                        {
                            Vastisarupaasana obj = new Vastisarupaasana();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.upaasanasthalaid = drReader["upaasanasthalaid"] != DBNull.Value ? Convert.ToInt32(drReader["upaasanasthalaid"]) : 0;
                            obj.prakarid = drReader["prakarid"] != DBNull.Value ? Convert.ToInt32(drReader["prakarid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.sankhya = drReader["sankhya"] != DBNull.Value ? drReader["sankhya"].ToString() : "";
                            obj.otherupaasanasthala = drReader["otherupaasanasthala"] != DBNull.Value ? drReader["otherupaasanasthala"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";

                            svListe.Add(obj);
                        }
                        ObjVastisarvekshanReport.vastiUpasanaSthalInfo = svListe;

                        drReader.NextResult();
                        List<Vastisarsajjanshakti> svListf = new List<Vastisarsajjanshakti>();
                        while (drReader.Read())
                        {
                            Vastisarsajjanshakti obj = new Vastisarsajjanshakti();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.shreneeid = drReader["shreneeid"] != DBNull.Value ? Convert.ToInt32(drReader["shreneeid"]) : 0;
                            obj.visheshId = drReader["visheshId"] != DBNull.Value ? Convert.ToInt32(drReader["visheshId"]) : 0;
                            obj.samparksthitiid = drReader["samparksthitiid"] != DBNull.Value ? Convert.ToInt32(drReader["samparksthitiid"]) : 0;
                            obj.prabhaavkshetrid = drReader["prabhaavkshetrid"] != DBNull.Value ? Convert.ToInt32(drReader["prabhaavkshetrid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                            obj.address = drReader["address"] != DBNull.Value ? drReader["address"].ToString() : "";
                            obj.doorabhaash = drReader["doorabhaash"] != DBNull.Value ? drReader["doorabhaash"].ToString() : "";
                            obj.Samparkasutranava = drReader["Samparkasutranava"] != DBNull.Value ? drReader["Samparkasutranava"].ToString() : "";
                            obj.sanstheCheNaav = drReader["sanstheCheNaav"] != DBNull.Value ? drReader["sanstheCheNaav"].ToString() : "";
                            obj.sansthechaKuthalaPadavar = drReader["sansthechaKuthalaPadavar"] != DBNull.Value ? drReader["sansthechaKuthalaPadavar"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";
                            obj.selectedDropdownValueName2 = drReader["selectedName2"] != DBNull.Value ? drReader["selectedName2"].ToString() : "";

                            svListf.Add(obj);
                        }
                        ObjVastisarvekshanReport.vastiSajjanShaktiData = svListf;

                        drReader.NextResult();
                        List<VastisarAnyaprabhavilokam> svListg = new List<VastisarAnyaprabhavilokam>();
                        while (drReader.Read())
                        {
                            VastisarAnyaprabhavilokam obj = new VastisarAnyaprabhavilokam();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.shreneeid = drReader["shreneeid"] != DBNull.Value ? Convert.ToInt32(drReader["shreneeid"]) : 0;
                            obj.upshreneeid = drReader["upshreneeid"] != DBNull.Value ? Convert.ToInt32(drReader["upshreneeid"]) : 0;
                            obj.upshreneeid2 = drReader["upshreneeid2"] != DBNull.Value ? Convert.ToInt32(drReader["upshreneeid2"]) : 0;
                            obj.visheshid = drReader["visheshid"] != DBNull.Value ? Convert.ToInt32(drReader["visheshid"]) : 0;
                            obj.prabhaavkshetrid = drReader["prabhaavkshetrid"] != DBNull.Value ? Convert.ToInt32(drReader["prabhaavkshetrid"]) : 0;
                            obj.samparksthitiid = drReader["samparksthitiid"] != DBNull.Value ? Convert.ToInt32(drReader["samparksthitiid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                            obj.address = drReader["address"] != DBNull.Value ? drReader["address"].ToString() : "";
                            obj.doorabhaash = drReader["doorabhaash"] != DBNull.Value ? drReader["doorabhaash"].ToString() : "";
                            obj.Anyavisesamahiti = drReader["Anyavisesamahiti"] != DBNull.Value ? drReader["Anyavisesamahiti"].ToString() : "";
                            obj.Samparkasutranav = drReader["Samparkasutranav"] != DBNull.Value ? drReader["Samparkasutranav"].ToString() : "";
                            obj.otherupshrenee = drReader["otherupshrenee"] != DBNull.Value ? drReader["otherupshrenee"].ToString() : "";
                            obj.otherupshrenee2 = drReader["otherupshrenee2"] != DBNull.Value ? drReader["otherupshrenee2"].ToString() : "";
                            obj.othervishesh = drReader["othervishesh"] != DBNull.Value ? drReader["othervishesh"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";
                            obj.selectedDropdownValueName2 = drReader["selectedName2"] != DBNull.Value ? drReader["selectedName2"].ToString() : "";
                            obj.selectedDropdownValueName3 = drReader["selectedName3"] != DBNull.Value ? drReader["selectedName3"].ToString() : "";
                            obj.selectedDropdownValueName4 = drReader["selectedName4"] != DBNull.Value ? drReader["selectedName4"].ToString() : "";
                            obj.selectedDropdownValueName5 = drReader["selectedName5"] != DBNull.Value ? drReader["selectedName5"].ToString() : "";


                            svListg.Add(obj);

                        }
                        ObjVastisarvekshanReport.vastiAnyaPrabhaviLok = svListg;

                        drReader.NextResult();
                        List<VastisarVastitamahatvacesana> svListh = new List<VastisarVastitamahatvacesana>();
                        while (drReader.Read())
                        {
                            VastisarVastitamahatvacesana obj = new VastisarVastitamahatvacesana();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.ayojakasansthacinave = drReader["ayojakasansthacinave"] != DBNull.Value ? drReader["ayojakasansthacinave"].ToString() : "";
                            obj.ayojakancinave = drReader["ayojakancinave"] != DBNull.Value ? drReader["ayojakancinave"].ToString() : "";
                            obj.aayojaksamparksootr = drReader["aayojaksamparksootr"] != DBNull.Value ? drReader["aayojaksamparksootr"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            obj.otherSajareSan = drReader["otherSajareSan"] != DBNull.Value ? drReader["otherSajareSan"].ToString() : "";
                            svListh.Add(obj);
                        }
                        ObjVastisarvekshanReport.vastitSajareHonareSan = svListh;

                        drReader.NextResult();
                        List<VastisarVastitasajaraSamajikkaryakram> svListi = new List<VastisarVastitasajaraSamajikkaryakram>();
                        while (drReader.Read())
                        {
                            VastisarVastitasajaraSamajikkaryakram obj = new VastisarVastitasajaraSamajikkaryakram();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.ayojakasansthacinave = drReader["ayojakasansthacinave"] != DBNull.Value ? drReader["ayojakasansthacinave"].ToString() : "";
                            obj.ayojakancinave = drReader["ayojakancinave"] != DBNull.Value ? drReader["ayojakancinave"].ToString() : "";
                            obj.aayojaksamparksootr = drReader["aayojaksamparksootr"] != DBNull.Value ? drReader["aayojaksamparksootr"].ToString() : "";
                            obj.otherKaryakram = drReader["otherKaryakram"] != DBNull.Value ? drReader["otherKaryakram"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            svListi.Add(obj);
                        }
                        ObjVastisarvekshanReport.vastiSamajikKaryakram = svListi;

                        drReader.NextResult();
                        List<VastisarGatividhikaryasthiti> svListj = new List<VastisarGatividhikaryasthiti>();
                        while (drReader.Read())
                        {
                            VastisarGatividhikaryasthiti obj = new VastisarGatividhikaryasthiti();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.gatividhiid = drReader["gatividhiid"] != DBNull.Value ? Convert.ToInt32(drReader["gatividhiid"]) : 0;
                            obj.Varanvaritaid = drReader["Varanvaritaid"] != DBNull.Value ? Convert.ToInt32(drReader["Varanvaritaid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.niyamitacalanareupakrama = drReader["niyamitacalanareupakrama"] != DBNull.Value ? drReader["niyamitacalanareupakrama"].ToString() : "";
                            obj.otherVaranvarita = drReader["otherVaranvarita"] != DBNull.Value ? drReader["otherVaranvarita"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";

                            svListj.Add(obj);
                        }
                        ObjVastisarvekshanReport.vastiGatividhiUpkram = svListj;

                        drReader.NextResult();
                        List<VastisarJaagaranshreneesthiti> svListk = new List<VastisarJaagaranshreneesthiti>();
                        while (drReader.Read())
                        {
                            VastisarJaagaranshreneesthiti obj = new VastisarJaagaranshreneesthiti();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.shreneeid = drReader["shreneeid"] != DBNull.Value ? Convert.ToInt32(drReader["shreneeid"]) : 0;
                            obj.Varanvaritaid = drReader["Varanvaritaid"] != DBNull.Value ? Convert.ToInt32(drReader["Varanvaritaid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.niyamitacalanareupakrama = drReader["niyamitacalanareupakrama"] != DBNull.Value ? drReader["niyamitacalanareupakrama"].ToString() : "";
                            obj.otherVaranvarita = drReader["otherVaranvarita"] != DBNull.Value ? drReader["otherVaranvarita"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";
                            svListk.Add(obj);
                        }
                        ObjVastisarvekshanReport.vastiJagranshreniInfo = svListk;


                        drReader.NextResult();
                        List<VastisarVastitilabalopasanakendra> svListl = new List<VastisarVastitilabalopasanakendra>();
                        while (drReader.Read())
                        {
                            VastisarVastitilabalopasanakendra obj = new VastisarVastitilabalopasanakendra();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.shreneeid = drReader["shreneeid"] != DBNull.Value ? Convert.ToInt32(drReader["shreneeid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                            obj.konasathi = drReader["konasathi"] != DBNull.Value ? drReader["konasathi"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            obj.otherBalopasanaShreniName = drReader["otherBalopasanaShreniName"] != DBNull.Value ? drReader["otherBalopasanaShreniName"].ToString() : "";
                            svListl.Add(obj);
                        }
                        ObjVastisarvekshanReport.vastiBalopasanaCenterInfo = svListl;


                        drReader.NextResult();
                        List<VastisarMothevyavasayikakendra> svListm = new List<VastisarMothevyavasayikakendra>();
                        while (drReader.Read())
                        {
                            VastisarMothevyavasayikakendra obj = new VastisarMothevyavasayikakendra();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            svListm.Add(obj);
                        }
                        ObjVastisarvekshanReport.vastiMotheVyasayikCenterInfo = svListm;


                        drReader.NextResult();
                        List<VastisarNirmanadhinamothe> svListn = new List<VastisarNirmanadhinamothe>();
                        while (drReader.Read())
                        {
                            VastisarNirmanadhinamothe obj = new VastisarNirmanadhinamothe();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            svListn.Add(obj);
                        }
                        ObjVastisarvekshanReport.vastiMotheHospitalInfo = svListn;


                        drReader.NextResult();
                        List<Vastisarschooltapasila> svListo = new List<Vastisarschooltapasila>();
                        while (drReader.Read())
                        {
                            Vastisarschooltapasila obj = new Vastisarschooltapasila();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.shaikshaniksansthaan = drReader["shaikshaniksansthaan"] != DBNull.Value ? Convert.ToInt32(drReader["shaikshaniksansthaan"]) : 0;
                            obj.prakaarid = drReader["prakaarid"] != DBNull.Value ? Convert.ToInt32(drReader["prakaarid"]) : 0;
                            obj.maadhyam = drReader["maadhyam"] != DBNull.Value ? Convert.ToInt32(drReader["maadhyam"]) : 0;
                            obj.chaalakprakaar = drReader["chaalakprakaar"] != DBNull.Value ? Convert.ToInt32(drReader["chaalakprakaar"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.milkat = drReader["milkat"] != DBNull.Value ? Convert.ToInt32(drReader["milkat"]) : 0;
                            obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";
                            obj.selectedDropdownValueName2 = drReader["selectedName2"] != DBNull.Value ? drReader["selectedName2"].ToString() : "";
                            obj.selectedDropdownValueName3 = drReader["selectedName3"] != DBNull.Value ? drReader["selectedName3"].ToString() : "";
                            obj.selectedDropdownValueName4 = drReader["selectedName4"] != DBNull.Value ? drReader["selectedName4"].ToString() : "";

                            svListo.Add(obj);
                        }

                        ObjVastisarvekshanReport.vastiShaikshanikSansthaData = svListo;

                        drReader.NextResult();
                        List<Vastisarmaidan> svListp = new List<Vastisarmaidan>();

                        while (drReader.Read())
                        {
                            Vastisarmaidan obj = new Vastisarmaidan();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            svListp.Add(obj);
                        }

                        ObjVastisarvekshanReport.vastiMaidanListData = svListp;

                        drReader.NextResult();
                        List<VastisarJahirakaryakramasambandhi> svListq = new List<VastisarJahirakaryakramasambandhi>();
                        while (drReader.Read())
                        {
                            VastisarJahirakaryakramasambandhi obj = new VastisarJahirakaryakramasambandhi();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.prakaarid = drReader["prakaarid"] != DBNull.Value ? Convert.ToInt32(drReader["prakaarid"]) : 0;
                            obj.prakaarid2 = drReader["prakaarid2"] != DBNull.Value ? Convert.ToInt32(drReader["prakaarid2"]) : 0;
                            obj.nivasasathiupalabdha = drReader["nivasasathiupalabdha"] != DBNull.Value ? Convert.ToInt32(drReader["nivasasathiupalabdha"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                            obj.shamta = drReader["shamta"] != DBNull.Value ? drReader["shamta"].ToString() : "";
                            obj.nivaaskshamata = drReader["nivaaskshamata"] != DBNull.Value ? drReader["nivaaskshamata"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";
                            obj.selectedDropdownValueName2 = drReader["selectedName2"] != DBNull.Value ? drReader["selectedName2"].ToString() : "";
                            svListq.Add(obj);
                        }

                        ObjVastisarvekshanReport.vastiKaryakramcheThikanData = svListq;

                        drReader.NextResult();
                        List<VastisarVastitilasamajika> svListr = new List<VastisarVastitilasamajika>();

                        while (drReader.Read())
                        {
                            VastisarVastitilasamajika obj = new VastisarVastitilasamajika();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            obj.otherNetrutwa = drReader["otherNetrutwa"] != DBNull.Value ? drReader["otherNetrutwa"].ToString() : "";
                            svListr.Add(obj);
                        }

                        ObjVastisarvekshanReport.vastiSamajikGarajaData = svListr;

                        drReader.NextResult();
                        List<Vastisardhaarmiknetrtav> svLists = new List<Vastisardhaarmiknetrtav>();

                        while (drReader.Read())
                        {
                            Vastisardhaarmiknetrtav obj = new Vastisardhaarmiknetrtav();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";

                            svLists.Add(obj);
                        }

                        ObjVastisarvekshanReport.vastiDharmiknetData = svLists;

                        drReader.NextResult();
                        List<Vastisardurjanshakti> svListt = new List<Vastisardurjanshakti>();

                        while (drReader.Read())
                        {
                            Vastisardurjanshakti obj = new Vastisardurjanshakti();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.prakar = drReader["prakar"] != DBNull.Value ? Convert.ToInt32(drReader["prakar"]) : 0;
                            obj.shiksha = drReader["shiksha"] != DBNull.Value ? Convert.ToInt32(drReader["shiksha"]) : 0;
                            obj.Gunha = drReader["Gunha"] != DBNull.Value ? Convert.ToInt32(drReader["Gunha"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";
                            obj.selectedDropdownValueName2 = drReader["selectedName2"] != DBNull.Value ? drReader["selectedName2"].ToString() : "";
                            svListt.Add(obj);
                        }

                        ObjVastisarvekshanReport.vastiDurjanShaktiData = svListt;

                        drReader.NextResult();
                        List<VastisarHinduvirayadi> svListu = new List<VastisarHinduvirayadi>();

                        while (drReader.Read())
                        {
                            VastisarHinduvirayadi obj = new VastisarHinduvirayadi();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.id = drReader["id"] != DBNull.Value ? Convert.ToInt32(drReader["id"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            svListu.Add(obj);
                        }

                        ObjVastisarvekshanReport.vastiHinduVeerListData = svListu;
                        
                        #region Gatividhi Kaaryakartaa Count
                        List<KaaryakartaaCountByGatividhi> lstCountByGatividhi = new List<KaaryakartaaCountByGatividhi>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            KaaryakartaaCountByGatividhi objGatividhiCount = new KaaryakartaaCountByGatividhi();
                            objGatividhiCount.GatividhiID = Convert.ToInt32(drReader["GatividhiID"]);
                            objGatividhiCount.GatividhiName = drReader["GatividhiName"].ToString();
                            objGatividhiCount.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstCountByGatividhi.Add(objGatividhiCount);
                        }
                        ObjVastisarvekshanReport.ListKaaryakartaaCountByGatividhi = lstCountByGatividhi;
                        #endregion

                        #region Aayaam Kaaryakartaa Count
                        List<KaaryakartaaCountByAayaam> lstCountByAayaam = new List<KaaryakartaaCountByAayaam>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            KaaryakartaaCountByAayaam objAayaamCount = new KaaryakartaaCountByAayaam();
                            objAayaamCount.AayaamID = Convert.ToInt32(drReader["AayaamID"]);
                            objAayaamCount.AayaamName = drReader["AayaamName"].ToString();
                            objAayaamCount.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstCountByAayaam.Add(objAayaamCount);
                        }
                        ObjVastisarvekshanReport.ListKaaryakartaaCountByAayaam = lstCountByAayaam;
                        #endregion

                        #region Kaaryakartaa Count By Sangha Prerit Sansthaa 
                        List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation> lstSanghaPreritKaaryakartaa = new List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation objSanghaPreritKaaryakartaa = new SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation();
                            objSanghaPreritKaaryakartaa.AreaOfOperationID = Convert.ToInt32(drReader["AreaOfOperationID"]);
                            objSanghaPreritKaaryakartaa.AreaOfOperation = drReader["AreaOfOperation"].ToString();
                            objSanghaPreritKaaryakartaa.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstSanghaPreritKaaryakartaa.Add(objSanghaPreritKaaryakartaa);
                        }
                        ObjVastisarvekshanReport.ListSanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation = lstSanghaPreritKaaryakartaa;
                        #endregion

                        #region Kaaryakartaa Count By Social Org
                        List<SocialOrganizationKaaryakartaaCountByAreaOfOperation> lstSocialOrgKaaryakartaa = new List<SocialOrganizationKaaryakartaaCountByAreaOfOperation>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SocialOrganizationKaaryakartaaCountByAreaOfOperation objSocialOrgKaaryakartaa = new SocialOrganizationKaaryakartaaCountByAreaOfOperation();
                            objSocialOrgKaaryakartaa.MainAreaOfOperationID = Convert.ToInt32(drReader["MainAreaOfOperationID"]);
                            objSocialOrgKaaryakartaa.AreaOfOperation = drReader["AreaOfOperation"].ToString();
                            objSocialOrgKaaryakartaa.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstSocialOrgKaaryakartaa.Add(objSocialOrgKaaryakartaa);
                        }
                        ObjVastisarvekshanReport.ListSocialOrganizationKaaryakartaaCountByAreaOfOperation = lstSocialOrgKaaryakartaa;
                        #endregion

                        #region Student Count
                        List<SwayamsevakCountByStudentCategory> lstStudentCount = new List<SwayamsevakCountByStudentCategory>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SwayamsevakCountByStudentCategory objStudentCategory = new SwayamsevakCountByStudentCategory();
                            objStudentCategory.StudentCategoryID = Convert.ToInt32(drReader["StudentCategoryID"]);
                            objStudentCategory.StudentCategoryName = drReader["StudentCategoryName"].ToString();
                            objStudentCategory.CountByStudentCategory = (drReader["CountByStudentCategory"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CountByStudentCategory"]));
                            lstStudentCount.Add(objStudentCategory);
                        }
                        ObjVastisarvekshanReport.ListSwayamsevakCountByStudentCategory = lstStudentCount;
                        #endregion

                        #region Vyavasaayee Count
                        List<SwayamsevakCountByVyavasaayeeCategory> lstVyavasaayeeCount = new List<SwayamsevakCountByVyavasaayeeCategory>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SwayamsevakCountByVyavasaayeeCategory objVyavasaayeeCategory = new SwayamsevakCountByVyavasaayeeCategory();
                            objVyavasaayeeCategory.VyavasaayeeCategoryID = Convert.ToInt32(drReader["VyavasaayeeCategoryID"]);
                            objVyavasaayeeCategory.VyavasaayeeCategoryName = drReader["VyavasaayeeCategoryName"].ToString();
                            objVyavasaayeeCategory.CountByVyavasaayeeCategory = (drReader["CountByVyavasaayeeCategory"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CountByVyavasaayeeCategory"]));
                            lstVyavasaayeeCount.Add(objVyavasaayeeCategory);
                        }
                        ObjVastisarvekshanReport.ListSwayamsevakCountByVyavasaayeeCategory = lstVyavasaayeeCount;
                        #endregion

                        List<VastisarvadiGharLoksankhya> objVastisarvadiGharLoksankhya = new List<VastisarvadiGharLoksankhya>();
                        
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            VastisarvadiGharLoksankhya obj = new VastisarvadiGharLoksankhya();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;

                            obj.vadiCheNav = drReader["vadiCheNav"] != DBNull.Value ? drReader["vadiCheNav"].ToString() : "";
                            obj.andajeGhar = drReader["andajeGhar"] != DBNull.Value ? drReader["andajeGhar"].ToString() : "";
                            obj.andajeLoksankhya = drReader["andajeLoksankhya"] != DBNull.Value ? drReader["andajeLoksankhya"].ToString() : "";
                            objVastisarvadiGharLoksankhya.Add(obj);
                        }

                        ObjVastisarvekshanReport.VastisarvadiGharLoksankhya = objVastisarvadiGharLoksankhya;
                       

                        List<VastisarSewaPrakalpa> objVastisarSewaPrakalpa = new List<VastisarSewaPrakalpa>();
                       
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            VastisarSewaPrakalpa obj = new VastisarSewaPrakalpa();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.sewaPrakalpaPrakaarId = drReader["sewaPrakalpaPrakaarId"] != DBNull.Value ? Convert.ToInt32(drReader["sewaPrakalpaPrakaarId"]) : 0;
                            obj.sewaprakalpaChalvanariSansthaId = drReader["sewaprakalpaChalvanariSansthaId"] != DBNull.Value ? Convert.ToInt32(drReader["sewaprakalpaChalvanariSansthaId"]) : 0;

                            obj.otherSewaPrakalpaPrakaar = drReader["otherSewaPrakalpaPrakaar"] != DBNull.Value ? drReader["otherSewaPrakalpaPrakaar"].ToString() : "";
                            obj.otherSewaPrakalpaChalavinareShanstha = drReader["otherSewaPrakalpaChalavinareShanstha"] != DBNull.Value ? drReader["otherSewaPrakalpaChalavinareShanstha"].ToString() : "";
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            obj.selectedDropdownValueName1 = drReader["selectedName1"] != DBNull.Value ? drReader["selectedName1"].ToString() : "";
                            objVastisarSewaPrakalpa.Add(obj);
                        }
                        ObjVastisarvekshanReport.VastisarSewaPrakalpa = objVastisarSewaPrakalpa;
                        

                        List<VastisarvividhKshetaCheKam> objVastisarvividhKshetaCheKam = new List<VastisarvividhKshetaCheKam>();
                       
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            VastisarvividhKshetaCheKam obj = new VastisarvividhKshetaCheKam();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;


                            obj.kaam = drReader["kaam"] != DBNull.Value ? drReader["kaam"].ToString() : "";
                            obj.chalavnariSansthaSanghatamn = drReader["chalavnariSansthaSanghatamn"] != DBNull.Value ? drReader["chalavnariSansthaSanghatamn"].ToString() : "";
                            objVastisarvividhKshetaCheKam.Add(obj);
                        }
                        ObjVastisarvekshanReport.VastisarvividhKshetaCheKam = objVastisarvividhKshetaCheKam;
                       

                        List<VastisarvividhSampradhaySatsangKendra> objVastisarvividhSampradhaySatsangKendra = new List<VastisarvividhSampradhaySatsangKendra>();
                       
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            VastisarvividhSampradhaySatsangKendra obj = new VastisarvividhSampradhaySatsangKendra();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;
                            obj.aadhyatmikKendraId = drReader["aadhyatmikKendraId"] != DBNull.Value ? Convert.ToInt32(drReader["aadhyatmikKendraId"]) : 0;
                            obj.selectedDropdownValueName = drReader["selectedName"] != DBNull.Value ? drReader["selectedName"].ToString() : "";
                            obj.isOtherAdhyatmitKendra = drReader["isOtherAdhyatmitKendra"] != DBNull.Value ? drReader["isOtherAdhyatmitKendra"].ToString() : "";
                            obj.gaavPramukhName = drReader["gaavPramukhName"] != DBNull.Value ? drReader["gaavPramukhName"].ToString() : "";
                            obj.samparkSootra = drReader["samparkSootra"] != DBNull.Value ? drReader["samparkSootra"].ToString() : "";
                            objVastisarvividhSampradhaySatsangKendra.Add(obj);
                        }
                        ObjVastisarvekshanReport.VastisarvividhSampradhaySatsangKendra = objVastisarvividhSampradhaySatsangKendra;                        
                        List<VastisargavatilMumbaikar> objVastisargavatilMumbaikar = new List<VastisargavatilMumbaikar>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            VastisargavatilMumbaikar obj = new VastisargavatilMumbaikar();
                            obj.pkid = drReader["pkid"] != DBNull.Value ? Convert.ToInt32(drReader["pkid"]) : 0;
                            obj.vastiid = drReader["vastiid"] != DBNull.Value ? Convert.ToInt32(drReader["vastiid"]) : 0;
                            obj.isactive = drReader["isactive"] != DBNull.Value ? Convert.ToInt32(drReader["isactive"]) : 0;

                            obj.sthaan = drReader["sthaan"] != DBNull.Value ? drReader["sthaan"].ToString() : "";
                            obj.doorbhash = drReader["doorbhash"] != DBNull.Value ? drReader["doorbhash"].ToString() : "";
                            obj.pramukhachrNaav = drReader["pramukhachrNaav"] != DBNull.Value ? drReader["pramukhachrNaav"].ToString() : "";
                            objVastisargavatilMumbaikar.Add(obj);
                        }
                        ObjVastisarvekshanReport.VastisargavatilMumbaikar = objVastisargavatilMumbaikar;


                    }
                    return ObjVastisarvekshanReport;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public static NagarVastisarvekshanReportResponse NagarVastisarvekshanReport(Int32 appUserID, Int32? targetGeoUnitID,string type)
        {
            NagarVastisarvekshanReportResponse ObjVastisarvekshanReport = new NagarVastisarvekshanReportResponse();
            vastiloksankhya objcount = new vastiloksankhya();
            String connectionString = CommonUtils.ConnectionString;
            try
            { 
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spNagarVastisarvekshanReport";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", targetGeoUnitID);
                    cmd.Parameters.AddWithValue("@type", type);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {

                        List<NagarVastisarvekshanReportwithname> objnamemain = new List<NagarVastisarvekshanReportwithname>();
                        while (drReader.Read())
                        {
                            NagarVastisarvekshanReportwithname objname = new NagarVastisarvekshanReportwithname();
                            objname.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                            objname.geounitid = drReader["geounitid"] != DBNull.Value ? Convert.ToInt32(drReader["geounitid"]) : 0;
                            objname.nagarcount = drReader["nagarcount"] != DBNull.Value ? Convert.ToInt32(drReader["nagarcount"]) : 0;
                            objname.vasticount = drReader["vasticount"] != DBNull.Value ? Convert.ToInt32(drReader["vasticount"]) : 0;
                            objname.nagar_step1_complete_count = drReader["nagar_step1_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step1_complete_count"]) : 0;
                            objname.vasti_step1_complete_count = drReader["vasti_step1_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step1_complete_count"]) : 0;
                            objname.nagar_step2_complete_count = drReader["nagar_step2_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step2_complete_count"]) : 0;
                            objname.vasti_step2_complete_count = drReader["vasti_step2_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step2_complete_count"]) : 0;
                            objname.nagar_step3_complete_count = drReader["nagar_step3_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step3_complete_count"]) : 0;
                            objname.vasti_step3_complete_count = drReader["vasti_step3_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step3_complete_count"]) : 0;
                            objname.nagar_step_started_count = drReader["nagar_step_started_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step_started_count"]) : 0;
                            objname.vasti_step_started_count = drReader["vasti_step_started_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step_started_count"]) : 0;
                            objname.nagar_all_steps_complete_count = drReader["nagar_all_steps_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_all_steps_complete_count"]) : 0;
                            objname.vasti_all_steps_complete_count = drReader["vasti_all_steps_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_all_steps_complete_count"]) : 0;
                            objname.nagar_steps_notstarted_count = drReader["nagar_steps_notstarted_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_steps_notstarted_count"]) : 0;
                            objname.vasti_steps_notstarted_count = drReader["vasti_steps_notstarted_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_steps_notstarted_count"]) : 0;

                            objnamemain.Add(objname);
                        }
                        ObjVastisarvekshanReport.NagarVastisarvekshanReportwithname = objnamemain;

                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            objcount.LessThan8000 = drReader["LessThan8000"] != DBNull.Value ? Convert.ToInt32(drReader["LessThan8000"]) : 0;
                            objcount.Between8000And12000 = drReader["Between8000And12000"] != DBNull.Value ? Convert.ToInt32(drReader["Between8000And12000"]) : 0;
                            objcount.MoreThan12000 = drReader["MoreThan12000"] != DBNull.Value ? Convert.ToInt32(drReader["MoreThan12000"]) : 0;
                            objcount.agnishamandal = drReader["agnishamandal"] != DBNull.Value ? Convert.ToInt32(drReader["agnishamandal"]) : 0;
                            objcount.Policethane = drReader["Policethane"] != DBNull.Value ? Convert.ToInt32(drReader["Policethane"]) : 0;
                            objcount.vastiSamitiAheCount = drReader["vastiSamitiAheCount"] != DBNull.Value ? Convert.ToInt32(drReader["vastiSamitiAheCount"]) : 0;
                            objcount.vastiPramukhCount = drReader["vastiPramukhCount"] != DBNull.Value ? Convert.ToInt32(drReader["vastiPramukhCount"]) : 0;
                            objcount.purviShakhaHotiCount = drReader["purviShakhaHotiCount"] != DBNull.Value ? Convert.ToInt32(drReader["purviShakhaHotiCount"]) : 0;
                            objcount.purviSptahikMilanHoteCount = drReader["purviSptahikMilanHoteCount"] != DBNull.Value ? Convert.ToInt32(drReader["purviSptahikMilanHoteCount"]) : 0;
                        }
                        ObjVastisarvekshanReport.vastiloksankhya = objcount;

                        drReader.NextResult();
                        List<valueCount> objbhaasacount = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objbhaasacount.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.bhaasacount = objbhaasacount;

                        drReader.NextResult();
                        List<valueCount> objvasahatprakar = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objvasahatprakar.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.vasahatprakar = objvasahatprakar;

                        drReader.NextResult();
                        List<valueCount> objprantshiti = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objprantshiti.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.prantshiti = objprantshiti;

                        ///
                        drReader.NextResult();
                        List<upasanaSthal> objupasanaSthal = new List<upasanaSthal>();
                        while (drReader.Read())
                        {
                            upasanaSthal objupasana = new upasanaSthal();
                            objupasana.vasticnt = drReader["vasticnt"] != DBNull.Value ? Convert.ToInt32(drReader["vasticnt"]) : 0;
                            objupasana.tot = drReader["tot"] != DBNull.Value ? Convert.ToInt32(drReader["tot"]) : 0;
                            objupasana.upaasanasthal = drReader["upaasanasthal"] != DBNull.Value ? drReader["upaasanasthal"].ToString() : "";
                            objupasana.prakar = drReader["prakar"] != DBNull.Value ? drReader["prakar"].ToString() : "";

                            objupasanaSthal.Add(objupasana);
                        }
                        ObjVastisarvekshanReport.upasanaSthal = objupasanaSthal;

                        drReader.NextResult();
                        List<sajjanShakkati> objsajjanShakkati = new List<sajjanShakkati>();
                        while (drReader.Read())
                        {
                            sajjanShakkati objupasana = new sajjanShakkati();
                            objupasana.vasticnt = drReader["vasticnt"] != DBNull.Value ? Convert.ToInt32(drReader["vasticnt"]) : 0;
                            objupasana.sajjanshakkati = drReader["sajjanshakkati"] != DBNull.Value ? drReader["sajjanshakkati"].ToString() : "";
                            objupasana.samparkashiti = drReader["samparkashiti"] != DBNull.Value ? drReader["samparkashiti"].ToString() : "";
                            objupasana.prabhavishetra = drReader["prabhavishetra"] != DBNull.Value ? drReader["prabhavishetra"].ToString() : "";

                            objsajjanShakkati.Add(objupasana);
                        }
                        ObjVastisarvekshanReport.sajjanshakkati = objsajjanShakkati;

                        drReader.NextResult();
                        List<valueCount> objtype = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objtype.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.mahatvacesana = objtype;

                        drReader.NextResult();
                        List<valueCount> objtype1 = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objtype1.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.samajikkaryakram = objtype1;


                        drReader.NextResult();
                        List<valueCount> objtype2 = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objtype2.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.balopasanakendra = objtype2;

                        drReader.NextResult();
                        List<valueCount> objtype3 = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objtype3.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.Mothevyavasayikakendra = objtype3;


                        drReader.NextResult();
                        List<valueCount> objtype4 = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objtype4.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.Motherugnalaya = objtype4;

                        drReader.NextResult();
                        List<valueCount> objtype5 = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objtype5.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.schooltapasilaforschool = objtype5;

                        drReader.NextResult();
                        List<valueCount> objtype6 = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objtype6.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.schooltapasilaformedium = objtype6;

                        drReader.NextResult();
                        List<valueCount> objtype7 = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objtype7.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.schooltapasilaforclg = objtype7;


                        drReader.NextResult();
                        List<valueCount> objtype8 = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.nivasasathiupalabdha = drReader["nivasasathiupalabdha"] != DBNull.Value ? Convert.ToInt32(drReader["nivasasathiupalabdha"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objtype8.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.Jahirakaryakramasambandhi = objtype8;

                        drReader.NextResult();
                        List<valueCount> objtype9 = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objtype9.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.dhaarmiknetrtav = objtype9;

                        drReader.NextResult();
                        List<valueCount> objtype10 = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objtype10.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.Vastitilasamajika = objtype10;

                        drReader.NextResult();
                        List<valueCount> objtype11 = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objtype11.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.durjanshakti = objtype11;

                        drReader.NextResult();
                        List<valueCount> objtype12 = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;

                            objtype12.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.Hinduvirayadi = objtype12;

                        drReader.NextResult();
                        List<valueCount> objtype13 = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;


                            objtype13.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.maidan = objtype13;



                        #region Shaakhaa Counts

                        List<ShaakhaaCountByVayogatforvastisarvekshan> svList = new List<ShaakhaaCountByVayogatforvastisarvekshan>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            ShaakhaaCountByVayogatforvastisarvekshan svObject = new ShaakhaaCountByVayogatforvastisarvekshan();
                            svObject.VayogatID = drReader["VayogatID"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["VayogatID"]);
                            svObject.VayogatCode = drReader["VayogatCode"] != DBNull.Value ? drReader["VayogatCode"].ToString() : "";
                            svObject.ShaakhaaCount = drReader["ShaakhaaCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["ShaakhaaCount"]);
                            svObject.SankalpitShaakhaaCount = drReader["SankalpitShaakhaaCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["SankalpitShaakhaaCount"]);
                            svObject.SaaptaahikCount = drReader["SaaptaahikCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["SaaptaahikCount"]);
                            svObject.SankalpitSaaptaahikCount = drReader["SankalpitSaaptaahikCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["SankalpitSaaptaahikCount"]);
                            svObject.MaasikMilanCount = drReader["MaasikMilanCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["MaasikMilanCount"]);
                            svObject.SankalpitMaasikMilanCount = drReader["SankalpitMaasikMilanCount"] == DBNull.Value ? 0 : Convert.ToInt32(drReader["SankalpitMaasikMilanCount"]);
                            svObject.PurviShaakhaa = drReader["PurviShaakhaa"] != DBNull.Value ? drReader["PurviShaakhaa"].ToString() : "";
                            svObject.PurviSaptahik = drReader["PurviSaptahik"] != DBNull.Value ? drReader["PurviSaptahik"].ToString() : "";


                            svList.Add(svObject);
                        }
                        ObjVastisarvekshanReport.sanghaKaryaStithiData = svList;
                        #endregion


                        #region Gatividhi Kaaryakartaa Count
                        List<KaaryakartaaCountByGatividhi> lstCountByGatividhi = new List<KaaryakartaaCountByGatividhi>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            KaaryakartaaCountByGatividhi objGatividhiCount = new KaaryakartaaCountByGatividhi();
                            objGatividhiCount.GatividhiID = Convert.ToInt32(drReader["GatividhiID"]);
                            objGatividhiCount.GatividhiName = drReader["GatividhiName"].ToString();
                            objGatividhiCount.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstCountByGatividhi.Add(objGatividhiCount);
                        }
                        ObjVastisarvekshanReport.ListKaaryakartaaCountByGatividhi = lstCountByGatividhi;
                        #endregion

                        #region Aayaam Kaaryakartaa Count
                        List<KaaryakartaaCountByAayaam> lstCountByAayaam = new List<KaaryakartaaCountByAayaam>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            KaaryakartaaCountByAayaam objAayaamCount = new KaaryakartaaCountByAayaam();
                            objAayaamCount.AayaamID = Convert.ToInt32(drReader["AayaamID"]);
                            objAayaamCount.AayaamName = drReader["AayaamName"].ToString();
                            objAayaamCount.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstCountByAayaam.Add(objAayaamCount);
                        }
                        ObjVastisarvekshanReport.ListKaaryakartaaCountByAayaam = lstCountByAayaam;
                        #endregion

                        #region Kaaryakartaa Count By Sangha Prerit Sansthaa 
                        List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation> lstSanghaPreritKaaryakartaa = new List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation objSanghaPreritKaaryakartaa = new SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation();
                            objSanghaPreritKaaryakartaa.AreaOfOperationID = Convert.ToInt32(drReader["AreaOfOperationID"]);
                            objSanghaPreritKaaryakartaa.AreaOfOperation = drReader["AreaOfOperation"].ToString();
                            objSanghaPreritKaaryakartaa.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstSanghaPreritKaaryakartaa.Add(objSanghaPreritKaaryakartaa);
                        }
                        ObjVastisarvekshanReport.ListSanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation = lstSanghaPreritKaaryakartaa;
                        #endregion

                        #region Kaaryakartaa Count By Social Org
                        List<SocialOrganizationKaaryakartaaCountByAreaOfOperation> lstSocialOrgKaaryakartaa = new List<SocialOrganizationKaaryakartaaCountByAreaOfOperation>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SocialOrganizationKaaryakartaaCountByAreaOfOperation objSocialOrgKaaryakartaa = new SocialOrganizationKaaryakartaaCountByAreaOfOperation();
                            objSocialOrgKaaryakartaa.MainAreaOfOperationID = Convert.ToInt32(drReader["MainAreaOfOperationID"]);
                            objSocialOrgKaaryakartaa.AreaOfOperation = drReader["AreaOfOperation"].ToString();
                            objSocialOrgKaaryakartaa.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstSocialOrgKaaryakartaa.Add(objSocialOrgKaaryakartaa);
                        }
                        ObjVastisarvekshanReport.ListSocialOrganizationKaaryakartaaCountByAreaOfOperation = lstSocialOrgKaaryakartaa;
                        #endregion

                        #region Student Count
                        List<SwayamsevakCountByStudentCategory> lstStudentCount = new List<SwayamsevakCountByStudentCategory>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SwayamsevakCountByStudentCategory objStudentCategory = new SwayamsevakCountByStudentCategory();
                            objStudentCategory.StudentCategoryID = Convert.ToInt32(drReader["StudentCategoryID"]);
                            objStudentCategory.StudentCategoryName = drReader["StudentCategoryName"].ToString();
                            objStudentCategory.CountByStudentCategory = (drReader["CountByStudentCategory"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CountByStudentCategory"]));
                            lstStudentCount.Add(objStudentCategory);
                        }
                        ObjVastisarvekshanReport.ListSwayamsevakCountByStudentCategory = lstStudentCount;
                        #endregion

                        #region Vyavasaayee Count
                        List<SwayamsevakCountByVyavasaayeeCategory> lstVyavasaayeeCount = new List<SwayamsevakCountByVyavasaayeeCategory>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SwayamsevakCountByVyavasaayeeCategory objVyavasaayeeCategory = new SwayamsevakCountByVyavasaayeeCategory();
                            objVyavasaayeeCategory.VyavasaayeeCategoryID = Convert.ToInt32(drReader["VyavasaayeeCategoryID"]);
                            objVyavasaayeeCategory.VyavasaayeeCategoryName = drReader["VyavasaayeeCategoryName"].ToString();
                            objVyavasaayeeCategory.CountByVyavasaayeeCategory = (drReader["CountByVyavasaayeeCategory"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CountByVyavasaayeeCategory"]));
                            lstVyavasaayeeCount.Add(objVyavasaayeeCategory);
                        }
                        ObjVastisarvekshanReport.ListSwayamsevakCountByVyavasaayeeCategory = lstVyavasaayeeCount;
                        #endregion

                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            NagarVastisarvekshanReportwithname objname = new NagarVastisarvekshanReportwithname();
                            objname.nagarcount = drReader["nagarcount"] != DBNull.Value ? Convert.ToInt32(drReader["nagarcount"]) : 0;
                            objname.vasticount = drReader["vasticount"] != DBNull.Value ? Convert.ToInt32(drReader["vasticount"]) : 0;
                            objname.nagar_step1_complete_count = drReader["nagar_step1_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step1_complete_count"]) : 0;
                            objname.vasti_step1_complete_count = drReader["vasti_step1_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step1_complete_count"]) : 0;
                            objname.nagar_step2_complete_count = drReader["nagar_step2_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step2_complete_count"]) : 0;
                            objname.vasti_step2_complete_count = drReader["vasti_step2_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step2_complete_count"]) : 0;
                            objname.nagar_step3_complete_count = drReader["nagar_step3_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step3_complete_count"]) : 0;
                            objname.vasti_step3_complete_count = drReader["vasti_step3_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step3_complete_count"]) : 0;
                            objname.nagar_step_started_count = drReader["nagar_step_started_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step_started_count"]) : 0;
                            objname.vasti_step_started_count = drReader["vasti_step_started_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step_started_count"]) : 0;
                            objname.nagar_all_steps_complete_count = drReader["nagar_all_steps_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_all_steps_complete_count"]) : 0;
                            objname.vasti_all_steps_complete_count = drReader["vasti_all_steps_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_all_steps_complete_count"]) : 0;
                            objname.nagar_steps_notstarted_count = drReader["nagar_steps_notstarted_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_steps_notstarted_count"]) : 0;
                            objname.vasti_steps_notstarted_count = drReader["vasti_steps_notstarted_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_steps_notstarted_count"]) : 0;
                            objname.vasti_step_total = drReader["vasti_step_total"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step_total"]) : 0;
                            objname.nagar_step_total = drReader["nagar_step_total"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step_total"]) : 0;

                            objname.vasti_step1_complete_names = drReader["vasti_step1_complete_names"] != DBNull.Value ? drReader["vasti_step1_complete_names"].ToString() : "";
                            objname.vasti_step2_complete_names = drReader["vasti_step2_complete_names"] != DBNull.Value ? drReader["vasti_step2_complete_names"].ToString() : "";
                            objname.vasti_step3_complete_names = drReader["vasti_step3_complete_names"] != DBNull.Value ? drReader["vasti_step3_complete_names"].ToString() : "";
                            objname.vasti_step_started_names = drReader["vasti_step_started_names"] != DBNull.Value ? drReader["vasti_step_started_names"].ToString() : "";
                            objname.vasti_all_steps_complete_names = drReader["vasti_all_steps_complete_names"] != DBNull.Value ? drReader["vasti_all_steps_complete_names"].ToString() : "";
                            objname.vasti_steps_notstarted_names = drReader["vasti_steps_notstarted_names"] != DBNull.Value ? drReader["vasti_steps_notstarted_names"].ToString() : "";

                            ObjVastisarvekshanReport.NagarVastisarvekshanReportwithselectedlevel = objname;
                        }
                        List<valueCount> objreligion = new List<valueCount>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            valueCount objreli = new valueCount();
                            objreli.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objreli.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objreli.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";
                            objreligion.Add(objreli);
                        }
                        ObjVastisarvekshanReport.religion = objreligion;

                        List<shreney> objgat = new List<shreney>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            shreney objreli = new shreney();
                            objreli.vastiCount = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                           objreli.maintype = drReader["maintype"] != DBNull.Value ? drReader["maintype"].ToString() : "";
                           objreli.subtype = drReader["subtype"] != DBNull.Value ? drReader["subtype"].ToString() : "";
                            objgat.Add(objreli);
                        }
                        ObjVastisarvekshanReport.Gatividhi = objgat;

                        List<shreney> objjag = new List<shreney>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            shreney objreli = new shreney();
                            objreli.vastiCount = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objreli.maintype = drReader["maintype"] != DBNull.Value ? drReader["maintype"].ToString() : "";
                            objreli.subtype = drReader["subtype"] != DBNull.Value ? drReader["subtype"].ToString() : "";
                            objjag.Add(objreli);
                        }
                        ObjVastisarvekshanReport.jagran = objjag;

                        List<shreney> obvasahatsamparkashiti = new List<shreney>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            shreney objreli = new shreney();
                            objreli.vastiCount = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objreli.maintype = drReader["maintype"] != DBNull.Value ? drReader["maintype"].ToString() : "";
                            objreli.subtype = drReader["subtype"] != DBNull.Value ? drReader["subtype"].ToString() : "";
                            obvasahatsamparkashiti.Add(objreli);
                        }
                        ObjVastisarvekshanReport.vasahatsamparkashiti = obvasahatsamparkashiti;
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            vastiloksankhya obj = new vastiloksankhya();
                            ObjVastisarvekshanReport.vastiloksankhya.ShishuCount = drReader["ShishuCount"] != DBNull.Value ? Convert.ToInt32(drReader["ShishuCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.BaalCount = drReader["BaalCount"] != DBNull.Value ? Convert.ToInt32(drReader["BaalCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.TarunVidyaarthiCount = drReader["TarunVidyaarthiCount"] != DBNull.Value ? Convert.ToInt32(drReader["TarunVidyaarthiCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.TarunVyavasaayeeCount = drReader["TarunVyavasaayeeCount"] != DBNull.Value ? Convert.ToInt32(drReader["TarunVyavasaayeeCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.ProudhaVyavasaayeeCount = drReader["ProudhaVyavasaayeeCount"] != DBNull.Value ? Convert.ToInt32(drReader["ProudhaVyavasaayeeCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.UnknownAgeCount = drReader["UnknownAgeCount"] != DBNull.Value ? Convert.ToInt32(drReader["UnknownAgeCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.PratidnyitCount = drReader["PratidnyitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PratidnyitCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.TrutiyaVarshaShikshitCount = drReader["TrutiyaVarshaShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["TrutiyaVarshaShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.DwitiyaVarshaShikshitCount = drReader["DwitiyaVarshaShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["DwitiyaVarshaShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.PrathamVarshaShikshitCount = drReader["PrathamVarshaShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PrathamVarshaShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.PraathamikShikshitCount = drReader["PraathamikShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PraathamikShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.PrarambhikShikshitCount = drReader["PrarambhikShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PrarambhikShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.NoShikshanCount = drReader["NoShikshanCount"] != DBNull.Value ? Convert.ToInt32(drReader["NoShikshanCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.DailyShaakhaaKaaryakartaaCount = drReader["DailyShaakhaaKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["DailyShaakhaaKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.SaaptaahikMilanKaaryakartaaCount = drReader["SaaptaahikMilanKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["SaaptaahikMilanKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.MaasikMilanKaaryakartaaCount = drReader["MaasikMilanKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["MaasikMilanKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.VastiKaaryakartaaCount = drReader["VastiKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["VastiKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.GraamKaaryakartaaCount = drReader["GraamKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["GraamKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.MandalKaaryakartaaCount = drReader["MandalKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandalKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.NagarKaaryakartaaCount = drReader["NagarKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["NagarKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.ShaharKaaryakartaaCount = drReader["ShaharKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["ShaharKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.BhaagKaaryakartaaCount = drReader["BhaagKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["BhaagKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.VibhaagKaaryakartaaCount = drReader["VibhaagKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["VibhaagKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.MahaanagarKaaryakartaaCount = drReader["MahaanagarKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["MahaanagarKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.PraantKaaryakartaaCount = drReader["PraantKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["PraantKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.KshetraKaaryakartaaCount = drReader["KshetraKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["KshetraKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.AkhilBhaaratiyaKaaryakartaaCount = drReader["AkhilBhaaratiyaKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["AkhilBhaaratiyaKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.PravaaseeKaaryakartaaCount = drReader["PravaaseeKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["PravaaseeKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.TotalKaaryakartaaCount = drReader["TotalKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["TotalKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.TotalSwayamsevakCount = drReader["TotalSwayamsevakCount"] != DBNull.Value ? Convert.ToInt32(drReader["TotalSwayamsevakCount"]) : 0;
                            
                            ObjVastisarvekshanReport.vastiloksankhya.GatividhiKaaryakartaaCount = drReader["GatividhiKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["GatividhiKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.AayaamKaaryakartaaCount = drReader["AayaamKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["AayaamKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.SanghaPreritSansthaaKaaryakartaaCount = drReader["SanghaPreritSansthaaKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["SanghaPreritSansthaaKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.vastiloksankhya.SocialOrganizationKaaryakartaaCount = drReader["SocialOrganizationKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["SocialOrganizationKaaryakartaaCount"]) : 0;
                         

                        }




                        drReader.NextResult();
                        List<valueCount> objpurviShakhaHoti = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objpurviShakhaHoti.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.purviShakhaHoti = objpurviShakhaHoti;


                        drReader.NextResult();
                        List<valueCount> objpurviSptahikMilanHote = new List<valueCount>();
                        while (drReader.Read())
                        {
                            valueCount objcnt = new valueCount();
                            objcnt.Count = drReader["cnt"] != DBNull.Value ? Convert.ToInt32(drReader["cnt"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objpurviSptahikMilanHote.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.purviSptahikMilanHote = objpurviSptahikMilanHote;

                        drReader.NextResult();
                        List<sajjanShakkati> objanyaprabhavilok = new List<sajjanShakkati>();
                        while (drReader.Read())
                        {
                            sajjanShakkati objupasana = new sajjanShakkati();
                            objupasana.vasticnt = drReader["vasticnt"] != DBNull.Value ? Convert.ToInt32(drReader["vasticnt"]) : 0;
                            objupasana.sajjanshakkati = drReader["sajjanshakkati"] != DBNull.Value ? drReader["sajjanshakkati"].ToString() : "";
                            objupasana.samparkashiti = drReader["samparkashiti"] != DBNull.Value ? drReader["samparkashiti"].ToString() : "";
                            objupasana.prabhavishetra = drReader["prabhavishetra"] != DBNull.Value ? drReader["prabhavishetra"].ToString() : "";

                            objanyaprabhavilok.Add(objupasana);
                        }
                        ObjVastisarvekshanReport.anyaprabhavilok = objanyaprabhavilok;

                    }
                    return ObjVastisarvekshanReport;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static NagarVastisarvekshanReportformandalResponse NagarVastisarvekshanReportformandal(Int32 appUserID, Int32? targetGeoUnitID, string type)
        {
            NagarVastisarvekshanReportformandalResponse ObjVastisarvekshanReport = new NagarVastisarvekshanReportformandalResponse();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spNagarVastisarvekshanReportformandal";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", targetGeoUnitID);
                    cmd.Parameters.AddWithValue("@type", type);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {

                        List<NagarVastisarvekshanReportwithname> objnamemain = new List<NagarVastisarvekshanReportwithname>();
                        while (drReader.Read())
                        {
                            NagarVastisarvekshanReportwithname objname = new NagarVastisarvekshanReportwithname();
                            objname.name = drReader["name"] != DBNull.Value ? drReader["name"].ToString() : "";
                            objname.geounitid = drReader["geounitid"] != DBNull.Value ? Convert.ToInt32(drReader["geounitid"]) : 0;
                            objname.nagarcount = drReader["nagarcount"] != DBNull.Value ? Convert.ToInt32(drReader["nagarcount"]) : 0;
                            objname.vasticount = drReader["vasticount"] != DBNull.Value ? Convert.ToInt32(drReader["vasticount"]) : 0;
                            objname.nagar_step1_complete_count = drReader["nagar_step1_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step1_complete_count"]) : 0;
                            objname.vasti_step1_complete_count = drReader["vasti_step1_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step1_complete_count"]) : 0;
                            objname.nagar_step2_complete_count = drReader["nagar_step2_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step2_complete_count"]) : 0;
                            objname.vasti_step2_complete_count = drReader["vasti_step2_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step2_complete_count"]) : 0;
                            objname.nagar_step3_complete_count = drReader["nagar_step3_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step3_complete_count"]) : 0;
                            objname.vasti_step3_complete_count = drReader["vasti_step3_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step3_complete_count"]) : 0;
                            objname.nagar_step_started_count = drReader["nagar_step_started_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step_started_count"]) : 0;
                            objname.vasti_step_started_count = drReader["vasti_step_started_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step_started_count"]) : 0;
                            objname.nagar_all_steps_complete_count = drReader["nagar_all_steps_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_all_steps_complete_count"]) : 0;
                            objname.vasti_all_steps_complete_count = drReader["vasti_all_steps_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_all_steps_complete_count"]) : 0;
                            objname.nagar_steps_notstarted_count = drReader["nagar_steps_notstarted_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_steps_notstarted_count"]) : 0;
                            objname.vasti_steps_notstarted_count = drReader["vasti_steps_notstarted_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_steps_notstarted_count"]) : 0;


                            objname.mandalcount = drReader["mandalcount"] != DBNull.Value ? Convert.ToInt32(drReader["mandalcount"]) : 0;
                            objname.mandal_step1_complete_count = drReader["mandal_step1_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_step1_complete_count"]) : 0;
                            objname.mandal_step3_complete_count = drReader["mandal_step3_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_step3_complete_count"]) : 0;
                            objname.mandal_step_started_count = drReader["mandal_step_started_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_step_started_count"]) : 0;
                            objname.mandalStepStartedCount = drReader["mandal_step_started_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_step_started_count"]) : 0;
                            objname.mandal_all_steps_complete_count = drReader["mandal_all_steps_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_all_steps_complete_count"]) : 0;
                            objname.mandalAllStepsCompleteCount = drReader["mandal_all_steps_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_all_steps_complete_count"]) : 0;
                            objname.mandal_steps_notstarted_count = drReader["mandal_steps_notstarted_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_steps_notstarted_count"]) : 0;
                            objname.mandalStepsNotstartedCount = drReader["mandal_steps_notstarted_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_steps_notstarted_count"]) : 0;

                            objnamemain.Add(objname);
                        }
                        ObjVastisarvekshanReport.talukamandalsarvekshanReportwithname = objnamemain;

                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            NagarVastisarvekshanReportwithname objname = new NagarVastisarvekshanReportwithname();
                            objname.nagarcount = drReader["nagarcount"] != DBNull.Value ? Convert.ToInt32(drReader["nagarcount"]) : 0;
                            objname.vasticount = drReader["vasticount"] != DBNull.Value ? Convert.ToInt32(drReader["vasticount"]) : 0;
                            objname.nagar_step1_complete_count = drReader["nagar_step1_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step1_complete_count"]) : 0;
                            objname.vasti_step1_complete_count = drReader["vasti_step1_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step1_complete_count"]) : 0;
                            objname.nagar_step2_complete_count = drReader["nagar_step2_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step2_complete_count"]) : 0;
                            objname.vasti_step2_complete_count = drReader["vasti_step2_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step2_complete_count"]) : 0;
                            objname.nagar_step3_complete_count = drReader["nagar_step3_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step3_complete_count"]) : 0;
                            objname.vasti_step3_complete_count = drReader["vasti_step3_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step3_complete_count"]) : 0;
                            objname.nagar_step_started_count = drReader["nagar_step_started_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_step_started_count"]) : 0;
                            objname.vasti_step_started_count = drReader["vasti_step_started_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_step_started_count"]) : 0;
                            objname.nagar_all_steps_complete_count = drReader["nagar_all_steps_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_all_steps_complete_count"]) : 0;
                            objname.vasti_all_steps_complete_count = drReader["vasti_all_steps_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_all_steps_complete_count"]) : 0;
                            objname.nagar_steps_notstarted_count = drReader["nagar_steps_notstarted_count"] != DBNull.Value ? Convert.ToInt32(drReader["nagar_steps_notstarted_count"]) : 0;
                            objname.vasti_steps_notstarted_count = drReader["vasti_steps_notstarted_count"] != DBNull.Value ? Convert.ToInt32(drReader["vasti_steps_notstarted_count"]) : 0;

                            objname.vasti_step1_complete_names = drReader["vasti_step1_complete_names"] != DBNull.Value ? drReader["vasti_step1_complete_names"].ToString() : "";
                            objname.vasti_step2_complete_names = drReader["vasti_step2_complete_names"] != DBNull.Value ? drReader["vasti_step2_complete_names"].ToString() : "";
                            objname.vasti_step3_complete_names = drReader["vasti_step3_complete_names"] != DBNull.Value ? drReader["vasti_step3_complete_names"].ToString() : "";
                            objname.vasti_step_started_names = drReader["vasti_step_started_names"] != DBNull.Value ? drReader["vasti_step_started_names"].ToString() : "";
                            objname.vasti_all_steps_complete_names = drReader["vasti_all_steps_complete_names"] != DBNull.Value ? drReader["vasti_all_steps_complete_names"].ToString() : "";
                            objname.vasti_steps_notstarted_names = drReader["vasti_steps_notstarted_names"] != DBNull.Value ? drReader["vasti_steps_notstarted_names"].ToString() : "";


                            objname.mandalcount = drReader["mandalcount"] != DBNull.Value ? Convert.ToInt32(drReader["mandalcount"]) : 0;
                            objname.mandal_step1_complete_count = drReader["mandal_step1_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_step1_complete_count"]) : 0;
                            objname.mandal_step3_complete_count = drReader["mandal_step3_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_step3_complete_count"]) : 0;
                            objname.mandal_step_started_count = drReader["mandal_step_started_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_step_started_count"]) : 0;
                            objname.mandal_all_steps_complete_count = drReader["mandal_all_steps_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_all_steps_complete_count"]) : 0;
                            objname.mandal_steps_notstarted_count = drReader["mandal_steps_notstarted_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_steps_notstarted_count"]) : 0;

                            ObjVastisarvekshanReport.talukamandalsarvekshanReportwithselectedlevel = objname;
                        }

                        drReader.NextResult();
                        
                        while (drReader.Read())
                        {
                            valueCountformandal objcnt = new valueCountformandal();
                            objcnt.GramCount = drReader["GramCount"] != DBNull.Value ? Convert.ToInt32(drReader["GramCount"]) : 0;
                            objcnt.MandalCount = drReader["MandalCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandalCount"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;

                            ObjVastisarvekshanReport.talukamandalHinduvirayadi = objcnt;
                        }

                        drReader.NextResult();

                        List<valueCountformandal> objlista = new List<valueCountformandal>();
                        while (drReader.Read())
                        {
                            valueCountformandal objcnt = new valueCountformandal();
                            objcnt.GramCount = drReader["GramCount"] != DBNull.Value ? Convert.ToInt32(drReader["GramCount"]) : 0;
                            objcnt.MandalCount = drReader["MandalCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandalCount"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";
                            objlista.Add(objcnt);
                        }
                            ObjVastisarvekshanReport.talukamandalmahatvacesana = objlista;

                        drReader.NextResult();

                        List<valueCountformandal> objlistb = new List<valueCountformandal>();
                        while (drReader.Read())
                        {
                            valueCountformandal objcnt = new valueCountformandal();
                            objcnt.GramCount = drReader["GramCount"] != DBNull.Value ? Convert.ToInt32(drReader["GramCount"]) : 0;
                            objcnt.MandalCount = drReader["MandalCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandalCount"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";
                            objlistb.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.talukamandalSamajikkaryakram = objlistb;

                        drReader.NextResult();

                        List<valueCountformandal> objlistc = new List<valueCountformandal>();
                        while (drReader.Read())
                        {
                            valueCountformandal objcnt = new valueCountformandal();
                            objcnt.GramCount = drReader["GramCount"] != DBNull.Value ? Convert.ToInt32(drReader["GramCount"]) : 0;
                            objcnt.MandalCount = drReader["MandalCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandalCount"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";
                            objlistc.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.talukamandalupaasana = objlistc;

                        drReader.NextResult();

                        List<valueCountformandal> objlistd = new List<valueCountformandal>();
                        while (drReader.Read())
                        {
                            valueCountformandal objcnt = new valueCountformandal();
                            objcnt.GramCount = drReader["GramCount"] != DBNull.Value ? Convert.ToInt32(drReader["GramCount"]) : 0;
                            objcnt.MandalCount = drReader["MandalCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandalCount"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";
                            objlistd.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.talukamandalReligion = objlistd;


                        drReader.NextResult();

                        while (drReader.Read())
                        {
                            valueCountformandal objcnt = new valueCountformandal();
                            objcnt.GramCount = drReader["GramCount"] != DBNull.Value ? Convert.ToInt32(drReader["GramCount"]) : 0;
                            objcnt.MandalCount = drReader["MandalCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandalCount"]) : 0;

                            ObjVastisarvekshanReport.talukamandalMumbaikar = objcnt;
                        }

                        drReader.NextResult();
                        List<sajjanShakkati> objsajjanShakkati = new List<sajjanShakkati>();
                        while (drReader.Read())
                        {
                            sajjanShakkati objupasana = new sajjanShakkati();
                            objupasana.vasticnt = drReader["vasticnt"] != DBNull.Value ? Convert.ToInt32(drReader["vasticnt"]) : 0;
                            objupasana.sajjanshakkati = drReader["sajjanshakkati"] != DBNull.Value ? drReader["sajjanshakkati"].ToString() : "";
                            objupasana.samparkashiti = drReader["samparkashiti"] != DBNull.Value ? drReader["samparkashiti"].ToString() : "";
                            objupasana.prabhavishetra = drReader["prabhavishetra"] != DBNull.Value ? drReader["prabhavishetra"].ToString() : "";

                            objsajjanShakkati.Add(objupasana);
                        }
                        ObjVastisarvekshanReport.talukamandalsajjanshakkati = objsajjanShakkati;

                        #region Gatividhi Kaaryakartaa Count
                        List<KaaryakartaaCountByGatividhi> lstCountByGatividhi = new List<KaaryakartaaCountByGatividhi>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            KaaryakartaaCountByGatividhi objGatividhiCount = new KaaryakartaaCountByGatividhi();
                            objGatividhiCount.GatividhiID = Convert.ToInt32(drReader["GatividhiID"]);
                            objGatividhiCount.GatividhiName = drReader["GatividhiName"].ToString();
                            objGatividhiCount.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstCountByGatividhi.Add(objGatividhiCount);
                        }
                        ObjVastisarvekshanReport.talukamandalListKaaryakartaaCountByGatividhi = lstCountByGatividhi;
                        #endregion

                        #region Aayaam Kaaryakartaa Count
                        List<KaaryakartaaCountByAayaam> lstCountByAayaam = new List<KaaryakartaaCountByAayaam>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            KaaryakartaaCountByAayaam objAayaamCount = new KaaryakartaaCountByAayaam();
                            objAayaamCount.AayaamID = Convert.ToInt32(drReader["AayaamID"]);
                            objAayaamCount.AayaamName = drReader["AayaamName"].ToString();
                            objAayaamCount.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstCountByAayaam.Add(objAayaamCount);
                        }
                        ObjVastisarvekshanReport.talukamandalListKaaryakartaaCountByAayaam = lstCountByAayaam;
                        #endregion

                        #region Kaaryakartaa Count By Sangha Prerit Sansthaa 
                        List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation> lstSanghaPreritKaaryakartaa = new List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation objSanghaPreritKaaryakartaa = new SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation();
                            objSanghaPreritKaaryakartaa.AreaOfOperationID = Convert.ToInt32(drReader["AreaOfOperationID"]);
                            objSanghaPreritKaaryakartaa.AreaOfOperation = drReader["AreaOfOperation"].ToString();
                            objSanghaPreritKaaryakartaa.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstSanghaPreritKaaryakartaa.Add(objSanghaPreritKaaryakartaa);
                        }
                        ObjVastisarvekshanReport.talukamandalListSanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation = lstSanghaPreritKaaryakartaa;
                        #endregion

                        #region Kaaryakartaa Count By Social Org
                        List<SocialOrganizationKaaryakartaaCountByAreaOfOperation> lstSocialOrgKaaryakartaa = new List<SocialOrganizationKaaryakartaaCountByAreaOfOperation>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SocialOrganizationKaaryakartaaCountByAreaOfOperation objSocialOrgKaaryakartaa = new SocialOrganizationKaaryakartaaCountByAreaOfOperation();
                            objSocialOrgKaaryakartaa.MainAreaOfOperationID = Convert.ToInt32(drReader["MainAreaOfOperationID"]);
                            objSocialOrgKaaryakartaa.AreaOfOperation = drReader["AreaOfOperation"].ToString();
                            objSocialOrgKaaryakartaa.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstSocialOrgKaaryakartaa.Add(objSocialOrgKaaryakartaa);
                        }
                        ObjVastisarvekshanReport.talukamandalListSocialOrganizationKaaryakartaaCountByAreaOfOperation = lstSocialOrgKaaryakartaa;
                        #endregion

                        #region Student Count
                        List<SwayamsevakCountByStudentCategory> lstStudentCount = new List<SwayamsevakCountByStudentCategory>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SwayamsevakCountByStudentCategory objStudentCategory = new SwayamsevakCountByStudentCategory();
                            objStudentCategory.StudentCategoryID = Convert.ToInt32(drReader["StudentCategoryID"]);
                            objStudentCategory.StudentCategoryName = drReader["StudentCategoryName"].ToString();
                            objStudentCategory.CountByStudentCategory = (drReader["CountByStudentCategory"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CountByStudentCategory"]));
                            lstStudentCount.Add(objStudentCategory);
                        }
                        ObjVastisarvekshanReport.talukamandalListSwayamsevakCountByStudentCategory = lstStudentCount;
                        #endregion

                        #region Vyavasaayee Count
                        List<SwayamsevakCountByVyavasaayeeCategory> lstVyavasaayeeCount = new List<SwayamsevakCountByVyavasaayeeCategory>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SwayamsevakCountByVyavasaayeeCategory objVyavasaayeeCategory = new SwayamsevakCountByVyavasaayeeCategory();
                            objVyavasaayeeCategory.VyavasaayeeCategoryID = Convert.ToInt32(drReader["VyavasaayeeCategoryID"]);
                            objVyavasaayeeCategory.VyavasaayeeCategoryName = drReader["VyavasaayeeCategoryName"].ToString();
                            objVyavasaayeeCategory.CountByVyavasaayeeCategory = (drReader["CountByVyavasaayeeCategory"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CountByVyavasaayeeCategory"]));
                            lstVyavasaayeeCount.Add(objVyavasaayeeCategory);
                        }
                        ObjVastisarvekshanReport.talukamandalListSwayamsevakCountByVyavasaayeeCategory = lstVyavasaayeeCount;
                        #endregion


                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            ObjVastisarvekshanReport.loksankhyaformandal = new loksankhyaformandal();

                            int yash = drReader["ShishuCount"] != DBNull.Value ? Convert.ToInt32(drReader["ShishuCount"]) : 0;

                            ObjVastisarvekshanReport.loksankhyaformandal.mandalCount = drReader["mandalCount"] != DBNull.Value ? Convert.ToInt32(drReader["mandalCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.gramCount = drReader["gramCount"] != DBNull.Value ? Convert.ToInt32(drReader["gramCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.ShishuCount = drReader["ShishuCount"] != DBNull.Value ? Convert.ToInt32(drReader["ShishuCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.BaalCount = drReader["BaalCount"] != DBNull.Value ? Convert.ToInt32(drReader["BaalCount"]) : 0;

                            ObjVastisarvekshanReport.loksankhyaformandal.TotalKaaryakartaaCount = drReader["TotalKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["TotalKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.TotalKaaryakartaaCount = drReader["TotalKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["TotalKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.PratidnyitCount = drReader["PratidnyitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PratidnyitCount"]) : 0;

                            
                            ObjVastisarvekshanReport.loksankhyaformandal.TarunVidyaarthiCount = drReader["TarunVidyaarthiCount"] != DBNull.Value ? Convert.ToInt32(drReader["TarunVidyaarthiCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.TarunVyavasaayeeCount = drReader["TarunVyavasaayeeCount"] != DBNull.Value ? Convert.ToInt32(drReader["TarunVyavasaayeeCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.ProudhaVyavasaayeeCount = drReader["ProudhaVyavasaayeeCount"] != DBNull.Value ? Convert.ToInt32(drReader["ProudhaVyavasaayeeCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.UnknownAgeCount = drReader["UnknownAgeCount"] != DBNull.Value ? Convert.ToInt32(drReader["UnknownAgeCount"]) : 0;

                            ObjVastisarvekshanReport.loksankhyaformandal.PrarambhikShikshitCount = drReader["PrarambhikShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PrarambhikShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.PraathamikShikshitCount = drReader["PraathamikShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PraathamikShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.PrathamVarshaShikshitCount = drReader["PrathamVarshaShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PrathamVarshaShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.DwitiyaVarshaShikshitCount = drReader["DwitiyaVarshaShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["DwitiyaVarshaShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.TrutiyaVarshaShikshitCount = drReader["TrutiyaVarshaShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["TrutiyaVarshaShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.NoShikshanCount = drReader["NoShikshanCount"] != DBNull.Value ? Convert.ToInt32(drReader["NoShikshanCount"]) : 0;

                            ObjVastisarvekshanReport.loksankhyaformandal.DailyShaakhaaKaaryakartaaCount = drReader["DailyShaakhaaKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["DailyShaakhaaKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.SaaptaahikMilanKaaryakartaaCount = drReader["SaaptaahikMilanKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["SaaptaahikMilanKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.MaasikMilanKaaryakartaaCount = drReader["MaasikMilanKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["MaasikMilanKaaryakartaaCount"]) : 0;

                            ObjVastisarvekshanReport.loksankhyaformandal.VastiKaaryakartaaCount = drReader["VastiKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["VastiKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.GraamKaaryakartaaCount = drReader["GraamKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["GraamKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.MandalKaaryakartaaCount = drReader["MandalKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandalKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.NagarKaaryakartaaCount = drReader["NagarKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["NagarKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.ShaharKaaryakartaaCount = drReader["ShaharKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["ShaharKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.BhaagKaaryakartaaCount = drReader["BhaagKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["BhaagKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.VibhaagKaaryakartaaCount = drReader["VibhaagKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["VibhaagKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.MahaanagarKaaryakartaaCount = drReader["MahaanagarKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["MahaanagarKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.PraantKaaryakartaaCount = drReader["PraantKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["PraantKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.KshetraKaaryakartaaCount = drReader["KshetraKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["KshetraKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.AkhilBhaaratiyaKaaryakartaaCount = drReader["AkhilBhaaratiyaKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["AkhilBhaaratiyaKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.PravaaseeKaaryakartaaCount = drReader["PravaaseeKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["PravaaseeKaaryakartaaCount"]) : 0;

                            ObjVastisarvekshanReport.loksankhyaformandal.GatividhiKaaryakartaaCount = drReader["GatividhiKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["GatividhiKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.AayaamKaaryakartaaCount = drReader["AayaamKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["AayaamKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.SanghaPreritSansthaaKaaryakartaaCount = drReader["SanghaPreritSansthaaKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["SanghaPreritSansthaaKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.SocialOrganizationKaaryakartaaCount = drReader["SocialOrganizationKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["SocialOrganizationKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.totalSwayamsevakCount = drReader["totalSwayamsevakCount"] != DBNull.Value ? Convert.ToInt32(drReader["totalSwayamsevakCount"]) : 0;



                        }


                        #region Durjanskhatti Count
                        List<mainsubtypemodel> Durjanskhatti = new List<mainsubtypemodel>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            mainsubtypemodel objcnt = new mainsubtypemodel();
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.maintype = drReader["maintype"] != DBNull.Value ? drReader["maintype"].ToString() : "";
                            objcnt.subtype = drReader["subtype"] != DBNull.Value ? drReader["subtype"].ToString() : "";
                            Durjanskhatti.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.talukamandaldurjanshakkati = Durjanskhatti;
                        #endregion

                        drReader.NextResult();                      
                        while (drReader.Read())
                        {
                            valueCountformandal objcnt = new valueCountformandal();
                            objcnt.GramCount = drReader["GramCount"] != DBNull.Value ? Convert.ToInt32(drReader["GramCount"]) : 0;
                            objcnt.MandalCount = drReader["MandalCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandalCount"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.karyasankhya = drReader["karyasankhya"] != DBNull.Value ? Convert.ToInt32(drReader["karyasankhya"]) : 0;


                            ObjVastisarvekshanReport.talukamandalvividhKshetaCheKam = objcnt;
                        }

                        drReader.NextResult();

                        List<valueCountformandal> objlistf = new List<valueCountformandal>();
                        while (drReader.Read())
                        {
                            valueCountformandal objcnt = new valueCountformandal();
                            objcnt.GramCount = drReader["GramCount"] != DBNull.Value ? Convert.ToInt32(drReader["GramCount"]) : 0;
                            objcnt.MandalCount = drReader["MandalCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandalCount"]) : 0;
                           
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";
                            objlistf.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.talukamandalvividhSampradhaySatsangKendra = objlistf;

                        #region SewaPrakalpa Count
                        List<mainsubtypemodel> SewaPrakalpa = new List<mainsubtypemodel>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            mainsubtypemodel objcnt = new mainsubtypemodel();
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.GramCount = drReader["GramCount"] != DBNull.Value ? Convert.ToInt32(drReader["GramCount"]) : 0;
                            objcnt.maintype = drReader["maintype"] != DBNull.Value ? drReader["maintype"].ToString() : "";
                            objcnt.subtype = drReader["subtype"] != DBNull.Value ? drReader["subtype"].ToString() : "";
                            SewaPrakalpa.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.talukamandalSewaPrakalpa = SewaPrakalpa;
                        #endregion

                    }
                    return ObjVastisarvekshanReport;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static mandalVastisarvekshanReportResponse mandalVastisarvekshanReport(Int32 appUserID, Int32? targetGeoUnitID)
        {
            mandalVastisarvekshanReportResponse ObjVastisarvekshanReport = new mandalVastisarvekshanReportResponse();
            mandalresponse objcount = new mandalresponse();
            String connectionString = CommonUtils.ConnectionString;
            try
            {
                //using (MySqlConnection con = new MySqlConnection(connectionString))
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    //MySqlCommand cmd = new MySqlCommand();
                    SqlCommand cmd = new SqlCommand();

                    cmd.CommandText = "spmandalVastisarvekshanReport";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@iAppUserID", appUserID);
                    cmd.Parameters.AddWithValue("@iGeoUnitID", targetGeoUnitID);

                    using (IDataReader drReader = cmd.ExecuteReader())
                    {

                        
                        while (drReader.Read())
                        {
                            mandalVastisarvekshanReportwithname objname = new mandalVastisarvekshanReportwithname();
                            objname.mandalcount = drReader["mandalcount"] != DBNull.Value ? Convert.ToInt32(drReader["mandalcount"]) : 0;
                            objname.gramcount = drReader["gramcount"] != DBNull.Value ? Convert.ToInt32(drReader["gramcount"]) : 0;
                            objname.mandal_step1_complete_count = drReader["mandal_step1_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_step1_complete_count"]) : 0;
                            objname.gram_step1_complete_count = drReader["gram_step1_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["gram_step1_complete_count"]) : 0;
                            objname.mandal_step2_complete_count = drReader["mandal_step2_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_step2_complete_count"]) : 0;
                            objname.gram_step2_complete_count = drReader["gram_step2_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["gram_step2_complete_count"]) : 0;
                            objname.mandal_step3_complete_count = drReader["mandal_step3_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_step3_complete_count"]) : 0;
                            objname.gram_step3_complete_count = drReader["gram_step3_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["gram_step3_complete_count"]) : 0;
                            objname.mandal_step_started_count = drReader["mandal_step_started_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_step_started_count"]) : 0;
                            objname.gram_step_started_count = drReader["gram_step_started_count"] != DBNull.Value ? Convert.ToInt32(drReader["gram_step_started_count"]) : 0;
                            objname.mandal_all_steps_complete_count = drReader["mandal_all_steps_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_all_steps_complete_count"]) : 0;
                            objname.gram_all_steps_complete_count = drReader["gram_all_steps_complete_count"] != DBNull.Value ? Convert.ToInt32(drReader["gram_all_steps_complete_count"]) : 0;
                            objname.mandal_steps_notstarted_count = drReader["mandal_steps_notstarted_count"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_steps_notstarted_count"]) : 0;
                            objname.gram_steps_notstarted_count = drReader["gram_steps_notstarted_count"] != DBNull.Value ? Convert.ToInt32(drReader["gram_steps_notstarted_count"]) : 0;
                            objname.gram_step_total = drReader["gram_step_total"] != DBNull.Value ? Convert.ToInt32(drReader["gram_step_total"]) : 0;
                            objname.mandal_step_total = drReader["mandal_step_total"] != DBNull.Value ? Convert.ToInt32(drReader["mandal_step_total"]) : 0;
                            objname.gram_step1_complete_names = drReader["gram_step1_complete_names"] != DBNull.Value ? drReader["gram_step1_complete_names"].ToString() : "";
                            objname.gram_step2_complete_names = drReader["gram_step2_complete_names"] != DBNull.Value ? drReader["gram_step2_complete_names"].ToString() : "";
                            objname.gram_step3_complete_names = drReader["gram_step3_complete_names"] != DBNull.Value ? drReader["gram_step3_complete_names"].ToString() : "";
                            objname.gram_step_started_names = drReader["gram_step_started_names"] != DBNull.Value ? drReader["gram_step_started_names"].ToString() : "";
                            objname.gram_all_steps_complete_names = drReader["gram_all_steps_complete_names"] != DBNull.Value ? drReader["gram_all_steps_complete_names"].ToString() : "";
                            objname.gram_steps_notstarted_names = drReader["gram_steps_notstarted_names"] != DBNull.Value ? drReader["gram_steps_notstarted_names"].ToString() : "";

                            ObjVastisarvekshanReport.mandalVastisarvekshanReportwithname = objname;
                        }
                       

                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            objcount.greaterthen4000 = drReader["greaterthen4000"] != DBNull.Value ? Convert.ToInt32(drReader["greaterthen4000"]) : 0;
                            objcount.Between2000And4000 = drReader["Between2000And4000"] != DBNull.Value ? Convert.ToInt32(drReader["Between2000And4000"]) : 0;
                            objcount.Between1000And2000 = drReader["Between1000And2000"] != DBNull.Value ? Convert.ToInt32(drReader["Between1000And2000"]) : 0;
                            objcount.Between5000And10000 = drReader["Between5000And10000"] != DBNull.Value ? Convert.ToInt32(drReader["Between5000And10000"]) : 0;
                            objcount.Between3000And5000 = drReader["Between3000And5000"] != DBNull.Value ? Convert.ToInt32(drReader["Between3000And5000"]) : 0;
                            objcount.Between1000And3000 = drReader["Between1000And3000"] != DBNull.Value ? Convert.ToInt32(drReader["Between1000And3000"]) : 0;
                            objcount.LessThan1000 = drReader["LessThan1000"] != DBNull.Value ? Convert.ToInt32(drReader["LessThan1000"]) : 0;

                            objcount.maleCountgreaterthen4000 = drReader["maleCountgreaterthen4000"] != DBNull.Value ? Convert.ToInt32(drReader["maleCountgreaterthen4000"]) : 0;
                            objcount.maleCountBetween2000And4000 = drReader["maleCountBetween2000And4000"] != DBNull.Value ? Convert.ToInt32(drReader["maleCountBetween2000And4000"]) : 0;
                            objcount.maleCountBetween1000And2000 = drReader["maleCountBetween1000And2000"] != DBNull.Value ? Convert.ToInt32(drReader["maleCountBetween1000And2000"]) : 0;
                            objcount.maleCountBetween5000And10000 = drReader["maleCountBetween5000And10000"] != DBNull.Value ? Convert.ToInt32(drReader["maleCountBetween5000And10000"]) : 0;
                            objcount.maleCountBetween3000And5000 = drReader["maleCountBetween3000And5000"] != DBNull.Value ? Convert.ToInt32(drReader["maleCountBetween3000And5000"]) : 0;
                            objcount.maleCountBetween1000And3000 = drReader["maleCountBetween1000And3000"] != DBNull.Value ? Convert.ToInt32(drReader["maleCountBetween1000And3000"]) : 0;
                            objcount.maleCountLessThan1000 = drReader["maleCountLessThan1000"] != DBNull.Value ? Convert.ToInt32(drReader["maleCountLessThan1000"]) : 0;

                            objcount.mandalname = drReader["mandalname"] != DBNull.Value ? drReader["mandalname"].ToString() : "";
                            objcount.nagarname = drReader["nagarname"] != DBNull.Value ? drReader["nagarname"].ToString() : "";
                            objcount.bhagname = drReader["bhagname"] != DBNull.Value ? drReader["bhagname"].ToString() : "";
                            objcount.vibhagname = drReader["vibhagname"] != DBNull.Value ? drReader["vibhagname"].ToString() : "";

                        }
                        ObjVastisarvekshanReport.mandaldata = objcount;

                        drReader.NextResult();
                        List<valueCountforgram> obja = new List<valueCountforgram>();
                        while (drReader.Read())
                        {
                            valueCountforgram objcnt = new valueCountforgram();
                            objcnt.gramCount = drReader["gramCount"] != DBNull.Value ? Convert.ToInt32(drReader["gramCount"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                          //  objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            obja.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.Hinduvirayadi = obja;

                        drReader.NextResult();
                        List<valueCountforgram> objb = new List<valueCountforgram>();
                        while (drReader.Read())
                        {
                            valueCountforgram objcnt = new valueCountforgram();
                            objcnt.gramCount = drReader["gramCount"] != DBNull.Value ? Convert.ToInt32(drReader["gramCount"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            //  objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objb.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.mahatvacesana = objb;

                        drReader.NextResult();
                        List<valueCountforgram> objc = new List<valueCountforgram>();
                        while (drReader.Read())
                        {
                            valueCountforgram objcnt = new valueCountforgram();
                            objcnt.gramCount = drReader["gramCount"] != DBNull.Value ? Convert.ToInt32(drReader["gramCount"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            objc.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.samajikkaryakram = objc;


                        drReader.NextResult();
                        List<sajjanShakkati> objanyaprabhavilok = new List<sajjanShakkati>();
                        while (drReader.Read())
                        {
                            sajjanShakkati objupasana = new sajjanShakkati();
                            objupasana.vasticnt = drReader["vasticnt"] != DBNull.Value ? Convert.ToInt32(drReader["vasticnt"]) : 0;
                            objupasana.sajjanshakkati = drReader["sajjanshakkati"] != DBNull.Value ? drReader["sajjanshakkati"].ToString() : "";
                            objupasana.samparkashiti = drReader["samparkashiti"] != DBNull.Value ? drReader["samparkashiti"].ToString() : "";
                            objupasana.prabhavishetra = drReader["prabhavishetra"] != DBNull.Value ? drReader["prabhavishetra"].ToString() : "";

                            objanyaprabhavilok.Add(objupasana);
                        }
                        ObjVastisarvekshanReport.anyaprabhavilok = objanyaprabhavilok;

                        drReader.NextResult();
                        List<sajjanShakkati> objsajjanShakkati = new List<sajjanShakkati>();
                        while (drReader.Read())
                        {
                            sajjanShakkati objupasana = new sajjanShakkati();
                            objupasana.vasticnt = drReader["vasticnt"] != DBNull.Value ? Convert.ToInt32(drReader["vasticnt"]) : 0;
                            objupasana.sajjanshakkati = drReader["sajjanshakkati"] != DBNull.Value ? drReader["sajjanshakkati"].ToString() : "";
                            objupasana.samparkashiti = drReader["samparkashiti"] != DBNull.Value ? drReader["samparkashiti"].ToString() : "";
                            objupasana.prabhavishetra = drReader["prabhavishetra"] != DBNull.Value ? drReader["prabhavishetra"].ToString() : "";

                            objsajjanShakkati.Add(objupasana);
                        }
                        ObjVastisarvekshanReport.sajjanshakkati = objsajjanShakkati;


                        drReader.NextResult();
                        List<valueCountforgram> objd = new List<valueCountforgram>();
                        while (drReader.Read())
                        {
                            valueCountforgram objcnt = new valueCountforgram();
                            objcnt.gramCount = drReader["gramCount"] != DBNull.Value ? Convert.ToInt32(drReader["gramCount"]) : 0;
                            //objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";
                            objcnt.subvalue = drReader["subvalue"] != DBNull.Value ? drReader["subvalue"].ToString() : "";

                            objd.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.durjanshakti = objd;


                        drReader.NextResult();
                        List<valueCountforgram> obje = new List<valueCountforgram>();
                        while (drReader.Read())
                        {
                            valueCountforgram objcnt = new valueCountforgram();
                            objcnt.gramCount = drReader["gramCount"] != DBNull.Value ? Convert.ToInt32(drReader["gramCount"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";
                            //objcnt.subvalue = drReader["subvalue"] != DBNull.Value ? drReader["subvalue"].ToString() : "";

                            obje.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.upaasana = obje;

                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            ObjVastisarvekshanReport.mandaldata.mumbaikarCount = drReader["mumbaikarCount"] != DBNull.Value ? Convert.ToInt32(drReader["mumbaikarCount"]) : 0;
                        }

                        drReader.NextResult();
                        List<valueCountforgram> objf = new List<valueCountforgram>();
                        while (drReader.Read())
                        {
                            valueCountforgram objcnt = new valueCountforgram();
                            objcnt.gramCount = drReader["gramCount"] != DBNull.Value ? Convert.ToInt32(drReader["gramCount"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";
                            objcnt.subvalue = drReader["subvalue"] != DBNull.Value ? drReader["subvalue"].ToString() : "";

                            objf.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.sewaPrakalpa = objf;

                        drReader.NextResult();
                        List<valueCountforgram> objg = new List<valueCountforgram>();
                        while (drReader.Read())
                        {
                            valueCountforgram objcnt = new valueCountforgram();
                            objcnt.gramCount = drReader["gramCount"] != DBNull.Value ? Convert.ToInt32(drReader["gramCount"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";
                            //objcnt.subvalue = drReader["subvalue"] != DBNull.Value ? drReader["subvalue"].ToString() : "";

                            objg.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.vividhKshetaCheKam = objg;


                        drReader.NextResult();
                        List<valueCountforgram> objh = new List<valueCountforgram>();
                        while (drReader.Read())
                        {
                            valueCountforgram objcnt = new valueCountforgram();
                            objcnt.gramCount = drReader["gramCount"] != DBNull.Value ? Convert.ToInt32(drReader["gramCount"]) : 0;
                            //objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                            objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";
                            //objcnt.subvalue = drReader["subvalue"] != DBNull.Value ? drReader["subvalue"].ToString() : "";

                            objh.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.vividhSampradhaySatsang = objh;

  
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            ObjVastisarvekshanReport.loksankhyaformandal = new loksankhyaformandal();

                            ObjVastisarvekshanReport.loksankhyaformandal.ShishuCount = drReader["ShishuCount"] != DBNull.Value ? Convert.ToInt32(drReader["ShishuCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.BaalCount = drReader["BaalCount"] != DBNull.Value ? Convert.ToInt32(drReader["BaalCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.TarunVidyaarthiCount = drReader["TarunVidyaarthiCount"] != DBNull.Value ? Convert.ToInt32(drReader["TarunVidyaarthiCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.TarunVyavasaayeeCount = drReader["TarunVyavasaayeeCount"] != DBNull.Value ? Convert.ToInt32(drReader["TarunVyavasaayeeCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.ProudhaVyavasaayeeCount = drReader["ProudhaVyavasaayeeCount"] != DBNull.Value ? Convert.ToInt32(drReader["ProudhaVyavasaayeeCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.UnknownAgeCount = drReader["UnknownAgeCount"] != DBNull.Value ? Convert.ToInt32(drReader["UnknownAgeCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.PratidnyitCount = drReader["PratidnyitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PratidnyitCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.TrutiyaVarshaShikshitCount = drReader["TrutiyaVarshaShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["TrutiyaVarshaShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.DwitiyaVarshaShikshitCount = drReader["DwitiyaVarshaShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["DwitiyaVarshaShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.PrathamVarshaShikshitCount = drReader["PrathamVarshaShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PrathamVarshaShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.PraathamikShikshitCount = drReader["PraathamikShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PraathamikShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.PrarambhikShikshitCount = drReader["PrarambhikShikshitCount"] != DBNull.Value ? Convert.ToInt32(drReader["PrarambhikShikshitCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.NoShikshanCount = drReader["NoShikshanCount"] != DBNull.Value ? Convert.ToInt32(drReader["NoShikshanCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.DailyShaakhaaKaaryakartaaCount = drReader["DailyShaakhaaKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["DailyShaakhaaKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.SaaptaahikMilanKaaryakartaaCount = drReader["SaaptaahikMilanKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["SaaptaahikMilanKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.MaasikMilanKaaryakartaaCount = drReader["MaasikMilanKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["MaasikMilanKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.VastiKaaryakartaaCount = drReader["VastiKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["VastiKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.GraamKaaryakartaaCount = drReader["GraamKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["GraamKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.MandalKaaryakartaaCount = drReader["MandalKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["MandalKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.NagarKaaryakartaaCount = drReader["NagarKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["NagarKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.ShaharKaaryakartaaCount = drReader["ShaharKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["ShaharKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.BhaagKaaryakartaaCount = drReader["BhaagKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["BhaagKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.VibhaagKaaryakartaaCount = drReader["VibhaagKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["VibhaagKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.MahaanagarKaaryakartaaCount = drReader["MahaanagarKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["MahaanagarKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.PraantKaaryakartaaCount = drReader["PraantKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["PraantKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.KshetraKaaryakartaaCount = drReader["KshetraKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["KshetraKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.AkhilBhaaratiyaKaaryakartaaCount = drReader["AkhilBhaaratiyaKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["AkhilBhaaratiyaKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.PravaaseeKaaryakartaaCount = drReader["PravaaseeKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["PravaaseeKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.TotalKaaryakartaaCount = drReader["TotalKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["TotalKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.totalSwayamsevakCount = drReader["TotalSwayamsevakCount"] != DBNull.Value ? Convert.ToInt32(drReader["TotalSwayamsevakCount"]) : 0;

                            ObjVastisarvekshanReport.loksankhyaformandal.GatividhiKaaryakartaaCount = drReader["GatividhiKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["GatividhiKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.AayaamKaaryakartaaCount = drReader["AayaamKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["AayaamKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.SanghaPreritSansthaaKaaryakartaaCount = drReader["SanghaPreritSansthaaKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["SanghaPreritSansthaaKaaryakartaaCount"]) : 0;
                            ObjVastisarvekshanReport.loksankhyaformandal.SocialOrganizationKaaryakartaaCount = drReader["SocialOrganizationKaaryakartaaCount"] != DBNull.Value ? Convert.ToInt32(drReader["SocialOrganizationKaaryakartaaCount"]) : 0;


                        }

                        drReader.NextResult();
                        List<valueCountforgram> obji = new List<valueCountforgram>();
                        while (drReader.Read())
                        {
                            valueCountforgram objcnt = new valueCountforgram();
                            objcnt.gramCount = drReader["gramCount"] != DBNull.Value ? Convert.ToInt32(drReader["gramCount"]) : 0;
                            objcnt.sankhya = drReader["sankhya"] != DBNull.Value ? Convert.ToInt32(drReader["sankhya"]) : 0;
                             objcnt.value = drReader["value"] != DBNull.Value ? drReader["value"].ToString() : "";

                            obji.Add(objcnt);
                        }
                        ObjVastisarvekshanReport.Religion = obji;


                        drReader.NextResult();
                        #region Gatividhi Kaaryakartaa Count
                        List<KaaryakartaaCountByGatividhi> lstCountByGatividhi = new List<KaaryakartaaCountByGatividhi>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            KaaryakartaaCountByGatividhi objGatividhiCount = new KaaryakartaaCountByGatividhi();
                            objGatividhiCount.GatividhiID = Convert.ToInt32(drReader["GatividhiID"]);
                            objGatividhiCount.GatividhiName = drReader["GatividhiName"].ToString();
                            objGatividhiCount.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstCountByGatividhi.Add(objGatividhiCount);
                        }
                        ObjVastisarvekshanReport.KaaryakartaaCountByGatividhi = lstCountByGatividhi;
                        #endregion

                        #region Aayaam Kaaryakartaa Count
                        List<KaaryakartaaCountByAayaam> lstCountByAayaam = new List<KaaryakartaaCountByAayaam>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            KaaryakartaaCountByAayaam objAayaamCount = new KaaryakartaaCountByAayaam();
                            objAayaamCount.AayaamID = Convert.ToInt32(drReader["AayaamID"]);
                            objAayaamCount.AayaamName = drReader["AayaamName"].ToString();
                            objAayaamCount.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstCountByAayaam.Add(objAayaamCount);
                        }
                        ObjVastisarvekshanReport.KaaryakartaaCountByAayaam = lstCountByAayaam;
                        #endregion

                        #region Kaaryakartaa Count By Sangha Prerit Sansthaa 
                        List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation> lstSanghaPreritKaaryakartaa = new List<SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation objSanghaPreritKaaryakartaa = new SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation();
                            objSanghaPreritKaaryakartaa.AreaOfOperationID = Convert.ToInt32(drReader["AreaOfOperationID"]);
                            objSanghaPreritKaaryakartaa.AreaOfOperation = drReader["AreaOfOperation"].ToString();
                            objSanghaPreritKaaryakartaa.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstSanghaPreritKaaryakartaa.Add(objSanghaPreritKaaryakartaa);
                        }
                        ObjVastisarvekshanReport.SanghaPreritSansthaaKaaryakartaaCountByAreaOfOperation = lstSanghaPreritKaaryakartaa;
                        #endregion

                        #region Kaaryakartaa Count By Social Org
                        List<SocialOrganizationKaaryakartaaCountByAreaOfOperation> lstSocialOrgKaaryakartaa = new List<SocialOrganizationKaaryakartaaCountByAreaOfOperation>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SocialOrganizationKaaryakartaaCountByAreaOfOperation objSocialOrgKaaryakartaa = new SocialOrganizationKaaryakartaaCountByAreaOfOperation();
                            objSocialOrgKaaryakartaa.MainAreaOfOperationID = Convert.ToInt32(drReader["MainAreaOfOperationID"]);
                            objSocialOrgKaaryakartaa.AreaOfOperation = drReader["AreaOfOperation"].ToString();
                            objSocialOrgKaaryakartaa.KaaryakartaaCount = (drReader["KaaryakartaaCount"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["KaaryakartaaCount"]));
                            lstSocialOrgKaaryakartaa.Add(objSocialOrgKaaryakartaa);
                        }
                        ObjVastisarvekshanReport.SocialOrganizationKaaryakartaaCountByAreaOfOperation = lstSocialOrgKaaryakartaa;
                        #endregion

                        #region Student Count
                        List<SwayamsevakCountByStudentCategory> lstStudentCount = new List<SwayamsevakCountByStudentCategory>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SwayamsevakCountByStudentCategory objStudentCategory = new SwayamsevakCountByStudentCategory();
                            objStudentCategory.StudentCategoryID = Convert.ToInt32(drReader["StudentCategoryID"]);
                            objStudentCategory.StudentCategoryName = drReader["StudentCategoryName"].ToString();
                            objStudentCategory.CountByStudentCategory = (drReader["CountByStudentCategory"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CountByStudentCategory"]));
                            lstStudentCount.Add(objStudentCategory);
                        }
                        ObjVastisarvekshanReport.SwayamsevakCountByStudentCategory = lstStudentCount;
                        #endregion

                        #region Vyavasaayee Count
                        List<SwayamsevakCountByVyavasaayeeCategory> lstVyavasaayeeCount = new List<SwayamsevakCountByVyavasaayeeCategory>();
                        drReader.NextResult();
                        while (drReader.Read())
                        {
                            SwayamsevakCountByVyavasaayeeCategory objVyavasaayeeCategory = new SwayamsevakCountByVyavasaayeeCategory();
                            objVyavasaayeeCategory.VyavasaayeeCategoryID = Convert.ToInt32(drReader["VyavasaayeeCategoryID"]);
                            objVyavasaayeeCategory.VyavasaayeeCategoryName = drReader["VyavasaayeeCategoryName"].ToString();
                            objVyavasaayeeCategory.CountByVyavasaayeeCategory = (drReader["CountByVyavasaayeeCategory"] == DBNull.Value ? null : (Int32?)Convert.ToInt32(drReader["CountByVyavasaayeeCategory"]));
                            lstVyavasaayeeCount.Add(objVyavasaayeeCategory);
                        }
                        ObjVastisarvekshanReport.SwayamsevakCountByVyavasaayeeCategory = lstVyavasaayeeCount;
                        #endregion



                    }
                    return ObjVastisarvekshanReport;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }

}