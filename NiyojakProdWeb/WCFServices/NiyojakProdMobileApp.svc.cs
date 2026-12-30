using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Net;
using System.IO;
using System.Text;
using System.Data;
using NiyojakProdWeb.WCFServices;
using System.Web; 

namespace NiyojakProdWeb
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "NiyojakProdMobileApp" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select NiyojakProdMobileApp.svc or NiyojakProdMobileApp.svc.cs at the Solution Explorer and start debugging.
    public class NiyojakProdMobileApp : INiyojakProdMobileApp
    {

        public static string GenerateRandomAlphanumeric(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Random rand = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[rand.Next(s.Length)]).ToArray());
        }

        protected void SetResponseHttpStatus(HttpStatusCode statusCode, string Description)
        {
            var context = WebOperationContext.Current;
            context.OutgoingResponse.StatusDescription = Description;
            context.OutgoingResponse.StatusCode = statusCode;
        }

        protected void LogRequest(String svcName, String objType, Type classType, String userID, Object obj)
        {
            System.Xml.Serialization.XmlSerializer xmlWriter = new System.Xml.Serialization.XmlSerializer(classType);
            FileStream logFile = File.OpenWrite("C:/NiyojakProdPublish/logs/" + userID + ".xml");
            byte[] bytes = Encoding.ASCII.GetBytes(svcName);
            logFile.Write(bytes, 0, bytes.Length);
            xmlWriter.Serialize(logFile, obj);
            logFile.Close();
        }
        public String FirstThing()
        {
            String connectionString = CommonUtils.ConnectionString;
            return "First things first ->" + connectionString;
        }

        public String health()
        {
            return "First things first -> health";
        }


        public ValidateAppUserResponse ValidateAppUser(ValidateAppUserRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            ValidateAppUserResponse respObj = new ValidateAppUserResponse();
            try
            {
                LogInData logInData = DALwcf.ValidateAppUser(reqObj.MobileNumber, reqObj.Password, reqObj.LastSyncTimeStamp, reqObj.otplogin, reqObj.token);

                respObj.LogInData = logInData;
                respObj.IsValidUser = true;
                respObj.Message = "User Validated - " + reqObj.MobileNumber;
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.LogInData = null;
                respObj.IsValidUser = false;
                respObj.Message = "Invalid User " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetSwayamsevaksForAppGridResponse GetSwayamsevaksForAppGrid(GetSwayamsevaksForAppGridRequest reqNewObj)
        {
            //GetSwayamsevaksForAppGridRequest reqObj = new GetSwayamsevaksForAppGridRequest();
            //reqObj.AppUserID = reqNewObj.AppUserID;
            //reqObj.SearchCriteria = reqNewObj.SearchCriteria;
            //reqObj.GeoUnitID = reqNewObj.GeoUnitID;
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            GetSwayamsevaksForAppGridResponse respObj = new GetSwayamsevaksForAppGridResponse();
            try
            {
                List<SwayamsevakForAppGridBALwcf> swList = DALwcf.GetSwayamsevaksForAppGrid(reqNewObj);

                respObj.SwayamsevakList = swList;
                respObj.Message = "Swayamsevak List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SwayamsevakList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }

        public DeleteSwayamsevakDataForAppResponse DeleteSwayamsevakDataForApp(DeleteSwayamsevakDataForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteSwayamsevakDataForAppResponse respObj = new DeleteSwayamsevakDataForAppResponse();
            try
            {
                DALwcf.DeleteSwayamsevakDataForApp(reqObj.SwayamsevakID);

                respObj.Message = "Swayamsevak Record Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SwayamsevakExportForAppResponsepagination SwayamsevakExportForApp(SwayamsevakExportForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SwayamsevakExportForAppResponsepagination respObj = new SwayamsevakExportForAppResponsepagination();
            try
            {
                List<SwayamsevakFullDetailBALwcfforexcel> swList = DALwcf.SwayamsevakExportForApp(reqObj);

                respObj.SwayamsevakList = swList;
                respObj.Message = "Swayamsevak List Returned ";
                respObj.Status = "Success";
                respObj.noofpage = swList[0].noofpage.noofpages.ToString();
            }
            catch (Exception e)
            {
                respObj.SwayamsevakList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
                respObj.noofpage = "1";
            }

            return respObj;

        }

        public GetSwayamsevakDetailsForAppResponse GetSwayamsevakDetailsForApp(GetSwayamsevakDetailsForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSwayamsevakDetailsForAppResponse respObj = new GetSwayamsevakDetailsForAppResponse();
            try
            {
                SwayamsevakFullDetailBALwcf swFull = DALwcf.GetSwayamsevakDetailsForApp(reqObj.AppUserID, reqObj.SwayamsevakID);

                respObj.FullDetail = swFull;
                respObj.Message = "Swayamsevak Full Data Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.FullDetail = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }

        #region Sankalp
        public GetSankalpAndKaaryaSthitiForAppResponse GetSankalpAndKaaryaSthitiForApp(GetSankalpAndKaaryaSthitiForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSankalpAndKaaryaSthitiForAppResponse respObj = new GetSankalpAndKaaryaSthitiForAppResponse();
            try
            {
                SankalpAndKaaryaSthiti skObject = DALwcf.GetSankalpAndKaaryaSthitiForApp(reqObj.AppUserID, reqObj.GeoUnitID, reqObj.SankalpYear, reqObj.KaaryaSthitiMonth);

                respObj.SankalpInfo = skObject.SankalpInfo;
                respObj.KaaryaSthitiInfo = skObject.KaaryaSthitiInfo;
                respObj.Message = "Sankalp and Kaaryasthiti Data Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SankalpInfo = null;
                respObj.KaaryaSthitiInfo = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetSankalpForAppResponse GetSankalpForApp(GetSankalpForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSankalpForAppResponse respObj = new GetSankalpForAppResponse();
            try
            {
                SankalpMasterBALwcf sankalp = DALwcf.GetSankalpMasterForApp(reqObj.AppUserID, reqObj.GeoUnitID, reqObj.SankalpYear);

                respObj.SankalpInfo = sankalp;
                respObj.Message = "Sankalp Data Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SankalpInfo = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetKaaryaSthitiForAppResponse GetKaaryaSthitiForApp(GetKaaryaSthitiForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetKaaryaSthitiForAppResponse respObj = new GetKaaryaSthitiForAppResponse();
            try
            {
                KaaryaSthitiBALwcf kSthiti = DALwcf.GetKaaryaSthitiForApp(reqObj.AppUserID, reqObj.GeoUnitID, reqObj.KaaryaSthitiYear, reqObj.KaaryaSthitiMonth);

                respObj.KaaryaSthitiInfo = kSthiti;
                respObj.Message = "Kaaryasthiti Data Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.KaaryaSthitiInfo = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveSankalpForAppResponse SaveSankalpForApp(SaveSankalpForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSankalpForAppResponse respObj = new SaveSankalpForAppResponse();
            try
            {
                Int32 osID = DALwcf.SaveSankalpForApp(reqObj.SankalpInfo, reqObj.ModifiedBy);

                respObj.OutputSankalpID = osID;
                respObj.Message = "Sankalp Info Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputSankalpID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }
        #endregion

        #region Get Swayamsevak methods in App
        public GetSwayamsevakBasicInfoResponse GetSwayamsevakBasicInfoForApp(SwayamsevakRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSwayamsevakBasicInfoResponse respObj = new GetSwayamsevakBasicInfoResponse();
            try
            {
                SwayamsevakBasicInfoBALwcf swBasic = DALwcf.GetSwayamsevakBasicInfoForApp(reqObj.SwayamsevakID);

                respObj.SwayamsevakBasicInfo = swBasic;
                respObj.Message = "Swayamsevak Basic Info Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SwayamsevakBasicInfo = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";

                DALwcf.LogExceptionToDB("SGetSwayamsevakBasicInfoForApp", e, $"SwayamsevakID={reqObj}");

            }

            return respObj;

        }

        public GetSwayamsevakOtherInfoResponse GetSwayamsevakOtherInfoForApp(GetSwayamsevakOtherInfoRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSwayamsevakOtherInfoResponse respObj = new GetSwayamsevakOtherInfoResponse();
            try
            {
                SwayamsevakOtherInfoBALwcf swOther = DALwcf.GetSwayamsevakOtherInfoForApp(reqObj.AppUserID,
                        reqObj.SwayamsevakID);

                respObj.SwayamsevakOtherInfo = swOther;
                respObj.Message = "Swayamsevak Other Info Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SwayamsevakOtherInfo = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }

        public GetSwayamsevakSanghaShikshanShaaririkVishayResponse GetSwayamsevakSanghaShikshanShaaririkVishayForApp(SwayamsevakRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSwayamsevakSanghaShikshanShaaririkVishayResponse respObj = new GetSwayamsevakSanghaShikshanShaaririkVishayResponse();
            try
            {
                SwayamsevakSanghaShikshanShaaririkVishay swSanghaShikshanShaaririk = DALwcf.GetSwayamsevakSanghaShikshanShaaririkVishay(reqObj.SwayamsevakID);

                respObj.SanghaShikshanShaaririk = swSanghaShikshanShaaririk;
                respObj.Message = "Swayamsevak Sangha Shikshan And Shaaririk Vishay Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SanghaShikshanShaaririk = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }

        //public GetSwayamsevakSanghaShikshanResponse GetSwayamsevakSanghaShikshanForApp(SwayamsevakRequest reqObj)
        //{
        //	SetResponseHttpStatus(HttpStatusCode.OK, "Success");

        //	GetSwayamsevakSanghaShikshanResponse respObj = new GetSwayamsevakSanghaShikshanResponse();
        //	try
        //	{
        //		SwayamsevakSanghaShikshanBALwcf swShikshan = DALwcf.GetSwayamsevakSanghaShikshanForApp(reqObj.SwayamsevakID);

        //		respObj.SwayamsevakSanghaShikshan = swShikshan;
        //		respObj.Message = "Swayamsevak Sangha Shikshan Returned ";
        //		respObj.Status = "Success";
        //	}
        //	catch (Exception e)
        //	{
        //		respObj.SwayamsevakSanghaShikshan = null;
        //		respObj.Message = "Operation failed - " + e.Message;
        //		respObj.Status = "Success";
        //	}

        //	return respObj;

        //}

        public GetSwayamsevakOccupationResponse GetSwayamsevakOccupationForApp(SwayamsevakRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSwayamsevakOccupationResponse respObj = new GetSwayamsevakOccupationResponse();
            try
            {
                SwayamsevakOccupationBALwcf swOccupation = DALwcf.GetSwayamsevakOccupationForApp(reqObj.SwayamsevakID);

                respObj.SwayamsevakOccupation = swOccupation;
                respObj.Message = "Swayamsevak Occupation Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SwayamsevakOccupation = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }

        public GetSwayamsevakDaayitvaPageDataResponse GetSwayamsevakDaayitvaPageData(GetSwayamsevakDaayitvaPageDataRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSwayamsevakDaayitvaPageDataResponse respObj = new GetSwayamsevakDaayitvaPageDataResponse();
            try
            {
                SwayamsevakDaayitvaPageData pageData = DALwcf.GetSwayamsevakDaayitvaPageData(reqObj.AppUserID, reqObj.SwayamsevakID);

                respObj.PageData = pageData;
                respObj.Message = "Swayamsevak Daayitva Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.PageData = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetSwayamsevakDaayitvaDetailForAppResponse GetSwayamsevakDaayitvaDetailForApp(GetSwayamsevakDaayitvaDetailForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSwayamsevakDaayitvaDetailForAppResponse respObj = new GetSwayamsevakDaayitvaDetailForAppResponse();
            try
            {
                respObj.SwayamsevakDaayitva = null;
                respObj.SwayamsevakOtherDaayitva = null;

                if (reqObj.DaayitvaForCode.Equals("SanghaPreritSansthaa") ||
                        reqObj.DaayitvaForCode.Equals("OtherSocialOrganization"))
                {
                    List<SwayamsevakOtherDaayitvaBALwcf> lstOtherDaayitva = DALwcf.GetSwayamsevakOtherDaayitvaForApp(reqObj.AppUserID, reqObj.SwayamsevakID, reqObj.SwayamsevakOtherDaayitvaID);
                    if (lstOtherDaayitva.Count > 0)
                    {
                        respObj.SwayamsevakOtherDaayitva = lstOtherDaayitva[0];
                    }
                }
                if (reqObj.DaayitvaForCode.Equals("Sangha") ||
                        reqObj.DaayitvaForCode.Equals("Gatividhi") ||
                        reqObj.DaayitvaForCode.Equals("Aayaam"))
                {
                    List<SwayamsevakDaayitvaBALwcf> lstDaayitva = DALwcf.GetSwayamsevakDaayitvaForApp(reqObj.AppUserID, reqObj.SwayamsevakID, reqObj.SwayamsevakDaayitvaID);
                    if (lstDaayitva.Count > 0)
                    {
                        respObj.SwayamsevakDaayitva = lstDaayitva[0];
                    }
                }

                respObj.Message = "Swayamsevak Daayitva / Other Daayitva Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SwayamsevakDaayitva = null;
                respObj.SwayamsevakOtherDaayitva = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetSwayamsevakDaayitvaResponse GetSwayamsevakDaayitvaForApp(GetSwayamsevakDaayitvaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSwayamsevakDaayitvaResponse respObj = new GetSwayamsevakDaayitvaResponse();
            try
            {
                List<SwayamsevakDaayitvaBALwcf> lstDaayitva = DALwcf.GetSwayamsevakDaayitvaForApp(reqObj.AppUserID, reqObj.SwayamsevakID, null);

                respObj.SwayamsevakDaayitvaList = lstDaayitva;
                respObj.Message = "Swayamsevak Daayitva List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SwayamsevakDaayitvaList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }

        public GetSwayamsevakGhoshResponse GetSwayamsevakGhoshForApp(SwayamsevakRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSwayamsevakGhoshResponse respObj = new GetSwayamsevakGhoshResponse();
            try
            {
                List<SwayamsevakGhoshVishayBALwcf> lstGhosh = DALwcf.GetSwayamsevakGhoshForApp(reqObj.SwayamsevakID);

                respObj.ListSwayamsevakGhosh = lstGhosh;
                respObj.Message = "Swayamsevak Ghosh Vishay Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ListSwayamsevakGhosh = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }

        public GetSwayamsevakShaaririkGhoshResponse GetSwayamsevakShaaririkGhoshForApp(SwayamsevakRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSwayamsevakShaaririkGhoshResponse respObj = new GetSwayamsevakShaaririkGhoshResponse();
            try
            {
                SwayamsevakShaaririkGhoshBALwcf swShaaririkGhosh = DALwcf.GetSwayamsevakShaaririkGhoshForApp(reqObj.SwayamsevakID);

                respObj.SwayamsevakShaaririkGhosh = swShaaririkGhosh;
                respObj.Message = "Swayamsevak Shaaririk and Ghosh Vishay Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SwayamsevakShaaririkGhosh = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }

        public GetSwayamsevakSoochisResponse GetSwayamsevakSoochisForApp(SwayamsevakRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSwayamsevakSoochisResponse respObj = new GetSwayamsevakSoochisResponse();
            try
            {
                SwayamsevakSoochis soochis = DALwcf.GetSwayamsevakSoochisForApp(reqObj.SwayamsevakID);

                respObj.SwayamsevakSoochis = soochis;
                respObj.Message = "Swayamsevak Soochis Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SwayamsevakSoochis = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }
        #endregion

        #region Save Swayamsevak methods in App
        public SaveSwayamsevakAppPagesResponse SaveSwayamsevakBasicInfoForApp(SaveSwayamsevakBasicInfoRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            //LogRequest("SaveSwayamsevakBasicInfoForApp", "Request", typeof(SaveSwayamsevakBasicInfoRequest), "User185", reqObj);

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            //using (StreamWriter writer = new StreamWriter("C:/NiyojakProdPublish/logs/SaveSwayamsevakBasicInfoForApp.txt"))
            //{
            //System.Xml.Serialization.XmlSerializer xmlWriter = new System.Xml.Serialization.XmlSerializer(typeof(SaveSwayamsevakBasicInfoRequest));
            //System.IO.FileStream file = System.IO.File.Create("C:/NiyojakProdPublish/logs/SaveSwayamsevakBasicInfoForApp.xml");
            //xmlWriter.Serialize(file, reqObj);
            //file.Close();
            //writer.WriteLine("Swayamsevak - " + reqObj.BasicInfo.FullName + "," + reqObj.BasicInfo.MobileNumber +
            //	"," + reqObj.BasicInfo.LinkedGeoUnitID + "," + reqObj.BasicInfo.Email + 
            //	"," + reqObj.BasicInfo.CanUseApp + "," + reqObj.BasicInfo.PreferredLanguageID +
            //	"," + reqObj.BasicInfo.SwayamsevakID);
            //writer.WriteLine("Modified By - " + reqObj.ModifiedBy);
            try
            {
                Int32 swID = DALwcf.SaveSwayamsevakBasicInfo(reqObj.BasicInfo, reqObj.ModifiedBy);

                respObj.OutputSwayamsevakID = swID;
                respObj.Message = "Swayamsevak Basic Info Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                //writer.WriteLine("Error - " + e.Message);
                respObj.OutputSwayamsevakID = (e.Message.Contains("Mobile Number Must Be Unique") ? -12 : -11);
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            //}

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse SaveSwayamsevakOtherInfoForApp(SaveSwayamsevakOtherInfoRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                Int32 swID = DALwcf.SaveSwayamsevakOtherInfo(reqObj.OtherInfo, reqObj.ModifiedBy);

                respObj.OutputSwayamsevakID = swID;
                respObj.Message = "Swayamsevak Other Info Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputSwayamsevakID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse SaveSwayamsevakSanghaShikshanShaaririkVishayForApp(SaveSwayamsevakSanghaShikshanShaaririkVishayRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                Int32 swID = DALwcf.SaveSwayamsevakSanghaShikshanShaaririkVishay(reqObj.SanghaShikshan,
                        reqObj.ListShaaririkVishay, reqObj.ModifiedBy);

                respObj.OutputSwayamsevakID = swID;
                respObj.Message = "Swayamsevak Sangha Shikshan And Shaaririk Vishay Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputSwayamsevakID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse SaveSwayamsevakSanghaShikshanForApp(SaveSwayamsevakSanghaShikshanRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                Int32 swID = DALwcf.SaveSwayamsevakSanghaShikshan(reqObj.SanghaShikshan, reqObj.ModifiedBy);

                respObj.OutputSwayamsevakID = swID;
                respObj.Message = "Swayamsevak Sangha Shikshan Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputSwayamsevakID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse SaveSwayamsevakOccupationForApp(SaveSwayamsevakOccupationRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                Int32 swID = DALwcf.SaveSwayamsevakOccupation(reqObj.Occupation, reqObj.ModifiedBy);

                respObj.OutputSwayamsevakID = swID;
                respObj.Message = "Swayamsevak Occupation Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputSwayamsevakID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse SaveSwayamsevakDaayitvaPageData(SaveSwayamsevakDaayitvaPageDataRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                Int32 swID = DALwcf.SaveSwayamsevakDaayitvaPageData(reqObj.PageData, reqObj.ModifiedBy);

                respObj.OutputSwayamsevakID = swID;
                respObj.Message = "Swayamsevak Daayitva Page Data Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputSwayamsevakID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse SaveSwayamsevakDaayitvaForApp(SaveSwayamsevakDaayitvaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                Int32 swID = DALwcf.SaveSwayamsevakDaayitva(reqObj.SwayamsevakID, reqObj.DaayitvaForID, reqObj.LevelID,
                        reqObj.GeoUnitID, reqObj.DaayitvaID, reqObj.StartYear, reqObj.EndYear, reqObj.GatividhiID,
                        reqObj.AayaamID, reqObj.SanghaPreritSansthaaID, reqObj.SocialOrganizationName, reqObj.OtherDesignation,
                        reqObj.OtherRemark, reqObj.IsCurrent, reqObj.AreaOfOperationIDs, reqObj.MainAreaOfOperationID, reqObj.Daayitvashreeni, reqObj.DaayitvaVayogat,reqObj.ModifiedBy,reqObj.anyamahiti);

                respObj.OutputSwayamsevakID = swID;
                respObj.Message = "Swayamsevak Daayitva / Other Daayitva Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputSwayamsevakID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse DeleteSwayamsevakDaayitvaForApp(DeleteSwayamsevakDaayitvaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                Int32 swID = DALwcf.DeleteSwayamsevakDaayitva(reqObj.SwayamsevakDaayitvaID, reqObj.SwayamsevakOtherDaayitvaID);

                respObj.OutputSwayamsevakID = swID;
                respObj.Message = "Swayamsevak Daayitva / Other Daayitva Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputSwayamsevakID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse SaveSwayamsevakGhoshForApp(SaveSwayamsevakGhoshRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                Int32 swID = DALwcf.SaveSwayamsevakGhosh(reqObj.ListGhoshVishay, reqObj.ModifiedBy);

                respObj.OutputSwayamsevakID = swID;
                respObj.Message = "Swayamsevak Ghosh Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputSwayamsevakID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse SaveSwayamsevakShaaririkGhoshForApp(SaveSwayamsevakShaaririkGhoshRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                Int32 swID = DALwcf.SaveSwayamsevakShaaririkGhosh(reqObj.ShaaririkGhosh.ListShaaririkVishay,
                        reqObj.ShaaririkGhosh.ListGhoshVishay, reqObj.ModifiedBy);

                respObj.OutputSwayamsevakID = swID;
                respObj.Message = "Swayamsevak Shaaririk and Ghosh Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputSwayamsevakID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }
        #endregion

        #region Static / Master data
        public GetSanghaPreritSansthaaResponse GetSanghaPreritSansthaaForApp(GetSanghaPreritSansthaaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSanghaPreritSansthaaResponse respObj = new GetSanghaPreritSansthaaResponse();
            try
            {
                List<SanghaPreritSansthaaBALwcf> spsList = DALwcf.GetSanghaPreritSansthaaListForApp(reqObj.AppUserID,
                        reqObj.PraantID, reqObj.SanghaPreritSansthaaID, reqObj.SanghaPreritSansthaaName);

                respObj.SanghaPreritSansthaaList = spsList;
                respObj.Message = "Sangha Prerit Sansthaa List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SanghaPreritSansthaaList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetEducationUniversitysForAppResponse GetEducationUniversitysForApp(GetEducationUniversitysForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetEducationUniversitysForAppResponse respObj = new GetEducationUniversitysForAppResponse();
            try
            {
                List<EducationUniversityBALwcf> univList = DALwcf.GetEducationUniversitysForApp(reqObj.PraantID,
                        reqObj.EducationUniversityID, reqObj.UniversityName, reqObj.IsForDistanceLearning);

                respObj.EducationUniversityList = univList;
                respObj.Message = "University List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.EducationUniversityList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetEducationInstitutionsForAppResponse GetEducationInstitutionsForApp(GetEducationInstitutionsForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetEducationInstitutionsForAppResponse respObj = new GetEducationInstitutionsForAppResponse();
            try
            {
                List<EducationInstitutionBALwcf> instList = DALwcf.GetEducationInstitutionsForApp(reqObj.PraantID,
                        reqObj.EducationUniversityID, reqObj.EducationInstitutionID, reqObj.InstitutionName);

                respObj.EducationInstitutionList = instList;
                respObj.Message = "Education Institution List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.EducationInstitutionList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetEducationProgramsForAppResponse GetEducationProgramsForApp(GetEducationProgramsForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetEducationProgramsForAppResponse respObj = new GetEducationProgramsForAppResponse();
            try
            {
                List<EducationProgramBALwcf> programList = DALwcf.GetEducationProgramsForApp(reqObj.PraantID,
                        reqObj.EducationUniversityID, reqObj.EducationProgramID, reqObj.ProgramName);

                respObj.EducationProgramList = programList;
                respObj.Message = "Education Program List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.EducationProgramList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetEducationCoursesForAppResponse GetEducationCoursesForApp(GetEducationCoursesForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetEducationCoursesForAppResponse respObj = new GetEducationCoursesForAppResponse();
            try
            {
                List<EducationCourseBALwcf> courseList = DALwcf.GetEducationCoursesForApp(reqObj.PraantID,
                        reqObj.EducationUniversityID, reqObj.EducationCourseID, reqObj.CourseName);

                respObj.EducationCourseList = courseList;
                respObj.Message = "Education Course List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.EducationCourseList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetDistrictsForAppResponse GetDistrictsForApp(GetDistrictsForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetDistrictsForAppResponse respObj = new GetDistrictsForAppResponse();
            try
            {
                List<DistrictMasterBALwcf> districtList = DALwcf.GetDistrictsForApp(reqObj.PraantID,
                        reqObj.AppUserID, reqObj.StateID, reqObj.DistrictID);

                respObj.DistrictList = districtList;
                respObj.Message = "District List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.DistrictList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetGeoUnitMasterForAppResponse GetGeoUnitMasterForApp(GetGeoUnitMasterForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetGeoUnitMasterForAppResponse respObj = new GetGeoUnitMasterForAppResponse();
            try
            {
                List<GeoUnitMasterBALwcf> geoUnitList = DALwcf.GetGeoUnitMasterForApp(reqObj.AppUserID, reqObj.GeoUnitID,
                        reqObj.PraantID, reqObj.GeoUnitName, reqObj.LevelID, reqObj.ParentMahaanagarID, reqObj.ParentVibhaagID,
                        reqObj.ParentBhaagID, reqObj.ParentShaharID, reqObj.ParentNagarID, reqObj.ParentMandalID,
                        reqObj.ParentGraamID, reqObj.ParentVastiID);

                respObj.GeoUnitMasterList = geoUnitList;
                respObj.Message = "Geo Units List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.GeoUnitMasterList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }
        #endregion

        public SaveMyProfileAppDataResponse SaveMyProfileAppData(SaveMyProfileAppDataRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveMyProfileAppDataResponse respObj = new SaveMyProfileAppDataResponse();
            try
            {
                DALwcf.SaveMyProfileAppData(reqObj.SwayamsevakID, reqObj.FieldName,
                        reqObj.FieldValue);

                respObj.Message = "My Profile Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        #region Join RSS
        public GetJoinRSSGridByStatusResponse GetJoinRSSGridByStatus(GetJoinRSSGridByStatusRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetJoinRSSGridByStatusResponse respObj = new GetJoinRSSGridByStatusResponse();
            try
            {
                List<JoinRSSByStatus> jrList = DALwcf.GetJoinRSSGridByStatus(reqObj.AppUserID);

                respObj.ListJoinRSSByStatus = jrList;
                respObj.Message = "Join RSS List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ListJoinRSSByStatus = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetJoinRSSGridForAppResponse GetJoinRSSGridForApp(GetJoinRSSGridForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetJoinRSSGridForAppResponse respObj = new GetJoinRSSGridForAppResponse();
            try
            {
                GetJoinRSSGridForAppTrans transObj = DALwcf.GetJoinRSSGridForApp(reqObj.AppUserID, reqObj.SearchCriteria,
                        reqObj.GeoUnitID, reqObj.StatusID, reqObj.JoiningDateFrom, reqObj.JoiningDateTo, reqObj.fromage, reqObj.toage, reqObj.isgender, reqObj.type);

                respObj.ListJoinRSS = transObj.ListJoinRSS;
                respObj.ListJoinRSSByStatus = transObj.ListJoinRSSByStatus;
                respObj.ListJoinRSSByStatustypewise = transObj.ListJoinRSSByStatustypewise;
                respObj.Message = "Join RSS List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ListJoinRSS = null;
                respObj.ListJoinRSSByStatus = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetJoinRSSDataForAppResponse GetJoinRSSDataForApp(GetJoinRSSDataForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetJoinRSSDataForAppResponse respObj = new GetJoinRSSDataForAppResponse();
            try
            {
                JoinRSSBALwcf jrData = DALwcf.GetJoinRSSDataForApp(reqObj.AppUserID, reqObj.JoinRSSID);

                respObj.JoinRSSData = jrData;
                respObj.Message = "Join RSS Data Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.JoinRSSData = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveJoinRSSForAppResponse SaveJoinRSSForApp(SaveJoinRSSForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveJoinRSSForAppResponse respObj = new SaveJoinRSSForAppResponse();
            try
            {
                Int32 oJoinRSSID = DALwcf.SaveJoinRSSForApp(reqObj.JoinRSSData, reqObj.ModifiedBy);

                respObj.OutputJoinRSSID = oJoinRSSID;
                respObj.Message = "Join RSS Record Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }
        #endregion

        #region Sewa Vasti
        public GetSewaVastiForAppResponse GetSewaVastiForApp(GetSewaVastiForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSewaVastiForAppResponse respObj = new GetSewaVastiForAppResponse();
            try
            {
                List<SewaVastiMasterBALwcf> svList = DALwcf.GetSewaVastiForApp(reqObj.AppUserID, reqObj.BhaagID,
                        reqObj.ShaharID, reqObj.NagarID, reqObj.SewaVastiID, reqObj.MahanagarID, reqObj.VibhaagID,
                        reqObj.MandalID, reqObj.GraamID, reqObj.VastiID);

                respObj.SewaVastiList = svList;
                respObj.Message = "Sewa Vasti List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SewaVastiList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveSewaVastiForAppResponse SaveSewaVastiForApp(SaveSewaVastiForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSewaVastiForAppResponse respObj = new SaveSewaVastiForAppResponse();
            try
            {
                Int32 oSewaVastiID = DALwcf.SaveSewaVastiForApp(reqObj.SewaVastiID, reqObj.PraantID,
                        reqObj.BhaagID, reqObj.ShaharID, reqObj.NagarID, reqObj.SewaVastiName,
                        reqObj.Population, reqObj.NecessarySewaTypeIDs, reqObj.Remark, reqObj.ModifiedBy, reqObj.geounitid, reqObj.type);

                respObj.SewaVastiID = oSewaVastiID;
                respObj.Message = "Sewa Vasti Record Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public DeleteSewaVastiForAppResponse DeleteSewaVastiForApp(DeleteSewaVastiForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteSewaVastiForAppResponse respObj = new DeleteSewaVastiForAppResponse();
            try
            {
                DALwcf.DeleteSewaVastiForApp(reqObj.SewaVastiID);

                respObj.Message = "Sewa Vasti Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }
        #endregion

        #region Nidhi Sanklan Vrutta
        public GetNidhiSankalanParticipantVisheshVyaktiForAppResponse GetNidhiSankalanParticipantVisheshVyaktiForApp(GetNidhiSankalanParticipantVisheshVyaktiForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetNidhiSankalanParticipantVisheshVyaktiForAppResponse respObj = new GetNidhiSankalanParticipantVisheshVyaktiForAppResponse();
            try
            {
                List<NidhiSankalanParticipantVisheshVyakti> pvList = DALwcf.GetNidhiSankalanParticipantVisheshVyaktiForApp(reqObj.GeoUnitID,
                        reqObj.ParticipantOrVisheshVyakti, reqObj.SearchString);

                respObj.ListParticipantVisheshVyakti = pvList;
                respObj.Message = "Participant Or Vishesh Vyakti List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ListParticipantVisheshVyakti = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }
        #endregion

        #region Shaakhaa Pages
        public GetShaakhaasForAppGridResponse GetShaakhaasForAppGrid(GetShaakhaasForAppGridRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetShaakhaasForAppGridResponse respObj = new GetShaakhaasForAppGridResponse();
            try
            {
                List<ShaakhaaMasterBALwcf> skList = DALwcf.GetShaakhaasForAppGrid(reqObj.AppUserID, reqObj.GeoUnitID,
                        reqObj.FrequencyID, reqObj.VayogatID, reqObj.ShaakhaaName);

                respObj.ShaakhaaList = skList;
                respObj.Message = "Shaakhaa List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ShaakhaaList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }

        public GetShaakhaaDetailsForAppResponse GetShaakhaaDetailsForApp(GetShaakhaaDetailsForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetShaakhaaDetailsForAppResponse respObj = new GetShaakhaaDetailsForAppResponse();
            try
            {
                ShaakhaaMasterBALwcf shaakhaaObject = DALwcf.GetShaakhaaDetailsForApp(reqObj.ShaakhaaID);

                respObj.ShaakhaaItem = shaakhaaObject;
                respObj.Message = "Shaakhaa Details Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ShaakhaaItem = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetShaakhaaToliSadasyaForAppResponse GetShaakhaaToliSadasyaForApp(GetShaakhaaToliSadasyaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetShaakhaaToliSadasyaForAppResponse respObj = new GetShaakhaaToliSadasyaForAppResponse();
            try
            {
                List<ShaakhaaToliSadasya> listSadasya = DALwcf.GetShaakhaaToliSadasyaForApp(reqObj.ShaakhaaID,reqObj.AppUserID);

                respObj.ListToliSadasya = listSadasya;
                respObj.Message = "Shaakhaa Toli Data Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ListToliSadasya = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetShaakhaaPatForAppResponse GetShaakhaaPatForApp(GetShaakhaaPatForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetShaakhaaPatForAppResponse respObj = new GetShaakhaaPatForAppResponse();
            try
            {
                List<SwayamsevakBasicInfoBALwcf> shaakhaaPat = DALwcf.GetShaakhaaPatForApp(reqObj.ShaakhaaID,reqObj.AppUserID??0);

                respObj.ShaakhaaPat = shaakhaaPat;
                respObj.Message = "Shaakhaa Pat Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ShaakhaaPat = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveShaakhaaAppDataResponse SaveShaakhaaAppData(SaveShaakhaaAppDataRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveShaakhaaAppDataResponse respObj = new SaveShaakhaaAppDataResponse();
            try
            {
                Int32 oShaakhaakID = DALwcf.SaveShaakhaaAppData(reqObj.PraantID, reqObj.ParentBhaagID, reqObj.ParentShaharID,
                        reqObj.ParentNagarID, reqObj.ParentMandalID, reqObj.ParentGraamID, reqObj.ParentVastiID, reqObj.ShaakhaaID,
                        reqObj.ShaakhaaName, reqObj.ShaakhaaNameDevNaagari, reqObj.FrequencyID, reqObj.DaysOfWeek, reqObj.DayOfMonth,
                        reqObj.VayogatID, reqObj.Location, reqObj.StartTimeStr, reqObj.EndTimeStr, reqObj.Remark,
                        reqObj.IsSankalpit, reqObj.SankalpAadhaar, reqObj.SankalpAadhaarSwayamsevakID,
                        reqObj.SankalpAadhaarShaakhaaID, reqObj.SankalpCompletionMonth,
                        reqObj.SankalpCompletionYear, reqObj.HasToli, reqObj.HasPaalak, reqObj.OtherOptionalVishay,
                        reqObj.OptionalShaaririkVishayID, reqObj.ModifiedBy

                        //, reqObj.Sankalp1Aadhaar, reqObj.Sankalp1AadhaarSwayamsevakID,
                        //reqObj.Sankalp1AadhaarShaakhaaID, reqObj.Sankalp1CompletionMonth,
                        //reqObj.Sankalp1CompletionYear
                        //, reqObj.Sankalp2Aadhaar, reqObj.Sankalp2AadhaarSwayamsevakID,
                        //reqObj.Sankalp2AadhaarShaakhaaID, reqObj.Sankalp2CompletionMonth,
                        //reqObj.Sankalp2CompletionYear
                        //, reqObj.Sankalp3Aadhaar, reqObj.Sankalp3AadhaarSwayamsevakID,
                        //reqObj.Sankalp3AadhaarShaakhaaID, reqObj.Sankalp3CompletionMonth,
                        //reqObj.Sankalp3CompletionYear
                        );

                respObj.OutputShaakhaaID = oShaakhaakID;
                respObj.Message = "Shaakhaa Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputShaakhaaID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }

        public SaveShaakhaaCoordinatesForAppResponse SaveShaakhaaCoordinatesForApp(SaveShaakhaaCoordinatesForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveShaakhaaCoordinatesForAppResponse respObj = new SaveShaakhaaCoordinatesForAppResponse();
            try
            {
                DALwcf.SaveShaakhaaCoordinatesForApp(reqObj.PraantID, reqObj.ShaakhaaID,
                        reqObj.ShaakhaaLatitude, reqObj.ShaakhaaLongitude, reqObj.ModifiedBy);

                respObj.Message = "Shaakhaa Coordinates Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetShaakhaaVruttaListForAppResponse GetShaakhaaVruttaListForApp(GetShaakhaaVruttaListForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetShaakhaaVruttaListForAppResponse respObj = new GetShaakhaaVruttaListForAppResponse();
            try
            {
                List<ShaakhaaVruttaBALwcf> svList = DALwcf.GetShaakhaaVruttaListForApp(reqObj.ShaakhaaID, reqObj.ShaakhaaVruttaID);

                respObj.ShaakhaaVruttaList = svList;
                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ShaakhaaVruttaList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveShaakhaaVruttaForAppResponse SaveShaakhaaVruttaForApp(SaveShaakhaaVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveShaakhaaVruttaForAppResponse respObj = new SaveShaakhaaVruttaForAppResponse();
            try
            {
                Int32 oShaakhaakVruttaID = DALwcf.SaveShaakhaaVruttaForApp(reqObj.ShaakhaaVruttaID, reqObj.PraantID,
                        reqObj.ShaakhaaID, reqObj.VruttaDateStr, reqObj.ShishuCount, reqObj.BaalVidyaarthiCount,
                        reqObj.TarunVidyaarthiCount, reqObj.TarunVyavasaayeeCount, reqObj.ProudhaVyavasaayeeCount,
                        reqObj.AbhyaagatCount, reqObj.IsDoneDeepBreathing, reqObj.IsDoneDandaPrahaar,
                        reqObj.IsDoneSooryaNamaskaar, reqObj.IsDoneSanchalanAbhyaas, reqObj.IsDoneSaanghikGeet,
                        reqObj.IsDoneAmrutaVachan, reqObj.IsDoneSubhaashit, reqObj.IsOptionalShaaririk,
                        reqObj.IsOptionalOther, reqObj.Remark, reqObj.ModifiedBy, reqObj.NewShishuCount, reqObj.NewBaalVidyaarthiCount,
                        reqObj.NewTarunVidyaarthiCount, reqObj.NewTarunVyavasaayeeCount, reqObj.NewProudhaVyavasaayeeCount, reqObj.PravasiKaryakartaCount,
                        reqObj.AnyaPravasiKaryakartaCount, reqObj.matruskatiCount, reqObj.newmatruskatiCount, reqObj.BoudhikDaysId, reqObj.AnyaBoudhikDays, reqObj.SewaDaysId,
                        reqObj.IsDoneUrdhvapad, reqObj.IsDoneBoodhKatha, reqObj.IsDoneBoudhikDays, reqObj.IsDoneSewaDays
                        );

                respObj.OutputShaakhaaVruttaID = oShaakhaakVruttaID;
                respObj.Message = "Shaakhaa Vrutta Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputShaakhaaVruttaID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public DeleteShaakhaaVruttaForAppResponse DeleteShaakhaaVruttaForApp(DeleteShaakhaaVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteShaakhaaVruttaForAppResponse respObj = new DeleteShaakhaaVruttaForAppResponse();
            try
            {
                DALwcf.DeleteShaakhaaVruttaForApp(reqObj.ShaakhaaVruttaID, reqObj.ModifiedBy);

                respObj.Message = "Shaakhaa Vrutta Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public DeleteShaakhaaForAppResponse DeleteShaakhaaForApp(DeleteShaakhaaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteShaakhaaForAppResponse respObj = new DeleteShaakhaaForAppResponse();
            try
            {
                DALwcf.DeleteShaakhaaForApp(reqObj.ShaakhaaID, reqObj.ModifiedBy);

                respObj.Message = "Shaakhaa Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetShaakhaaSewaVastiLinksForAppResponse GetShaakhaaSewaVastiLinksForApp(GetShaakhaaSewaVastiLinksForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetShaakhaaSewaVastiLinksForAppResponse respObj = new GetShaakhaaSewaVastiLinksForAppResponse();
            try
            {
                List<ShaakhaaSewaVastiLinkBALwcf> lstShaakhaa = DALwcf.GetShaakhaaSewaVastiLinksForApp(reqObj.ShaakhaaID);

                respObj.ShaakhaaSewaVastiLinkList = lstShaakhaa;
                respObj.Message = "Shaakhaa Sewa Vasti Links Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ShaakhaaSewaVastiLinkList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveShaakhaaSewaVastiLinkForAppResponse SaveShaakhaaSewaVastiLinkForApp(SaveShaakhaaSewaVastiLinkForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveShaakhaaSewaVastiLinkForAppResponse respObj = new SaveShaakhaaSewaVastiLinkForAppResponse();
            try
            {
                Int32 oShaakhaaID = DALwcf.SaveShaakhaaSewaVastiLinkForApp(reqObj.ShaakhaaSewaVastiLinkList,
                        reqObj.ModifiedBy);

                respObj.OutputShaakhaaID = oShaakhaaID;
                respObj.Message = "Shaakhaa Sewa Vasti Link Saved Successfully";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputShaakhaaID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }
        #endregion

        #region Soochi Pages
        public GetSoochisForAppGridResponse GetSoochisForAppGrid(GetSoochisForAppGridRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSoochisForAppGridResponse respObj = new GetSoochisForAppGridResponse();
            try
            {
                List<SoochiMasterBALwcf> soochiList = DALwcf.GetSoochisForAppGrid(reqObj.AppUserID, reqObj.SearchCriteria,
                        reqObj.IncludeOwned, reqObj.IncludeShared);

                respObj.SoochiList = soochiList;
                respObj.Message = "Soochi List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SoochiList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }

        public GetSoochiDetailsForAppResponse GetSoochiDetailsForApp(GetSoochiDetailsForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSoochiDetailsForAppResponse respObj = new GetSoochiDetailsForAppResponse();
            try
            {
                SoochiMasterBALwcf soochiObject = DALwcf.GetSoochiDetailsForApp(reqObj.SoochiID,reqObj.AppUserID);

                respObj.SoochiItem = soochiObject;
                respObj.Message = "Soochi Details Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SoochiItem = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;


        }

        public GetSoochiMembersForAppResponse GetSoochiMembersForApp(GetSoochiMembersForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSoochiMembersForAppResponse respObj = new GetSoochiMembersForAppResponse();
            try
            {
                List<SoochiMemberBALwcf> membersList = DALwcf.GetSoochiMembersForApp(reqObj.SoochiID, reqObj.AppUserID);

                respObj.MembersList = membersList;
                respObj.Message = "Soochi Members List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.MembersList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetSoochiSharingsForAppResponse GetSoochiSharingsForApp(GetSoochiSharingsForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSoochiSharingsForAppResponse respObj = new GetSoochiSharingsForAppResponse();
            try
            {
                List<SoochiSharingBALwcf> sharingsList = DALwcf.GetSoochiSharingsForApp(reqObj.SoochiID);

                respObj.SharingsList = sharingsList;
                respObj.Message = "Soochi Sharing List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SharingsList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveSoochiAppDataResponse SaveSoochiAppData(SaveSoochiAppDataRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSoochiAppDataResponse respObj = new SaveSoochiAppDataResponse();
            try
            {
                Int32 oSoochiID = DALwcf.SaveSoochiAppData(reqObj.SoochiID, reqObj.PraantID, reqObj.OwnerSwayamsevakID,
                        reqObj.SoochiName, reqObj.Remark, reqObj.StatusID, reqObj.ModifiedBy,reqObj.ispublish);

                respObj.OutputSoochiID = oSoochiID;
                respObj.Message = "Soochi Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputSoochiID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }

        public DeleteSoochiMemberAppDataResponse DeleteSoochiMemberAppData(DeleteSoochiMemberAppDataRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteSoochiMemberAppDataResponse respObj = new DeleteSoochiMemberAppDataResponse();
            try
            {
                DALwcf.DeleteSoochiMemberAppData(reqObj.SoochiID, reqObj.SoochiMemberID, reqObj.ModifiedBy);

                respObj.Message = "Soochi Member Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public DeleteSoochiSharingAppDataResponse DeleteSoochiSharingAppData(DeleteSoochiSharingAppDataRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteSoochiSharingAppDataResponse respObj = new DeleteSoochiSharingAppDataResponse();
            try
            {
                DALwcf.DeleteSoochiSharingAppData(reqObj.SoochiID, reqObj.SoochiSharingID, reqObj.ModifiedBy);

                respObj.Message = "Soochi Sharing Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public DeleteSoochiForAppResponse DeleteSoochiForApp(DeleteSoochiForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteSoochiForAppResponse respObj = new DeleteSoochiForAppResponse();
            try
            {
                DALwcf.DeleteSoochiForApp(reqObj.SoochiID, reqObj.ModifiedBy);

                respObj.Message = "Soochi Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetSoochiMemberSwayamsevaksForAppResponse GetSoochiMemberSwayamsevaksForApp(GetSoochiMemberSwayamsevaksForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSoochiMemberSwayamsevaksForAppResponse respObj = new GetSoochiMemberSwayamsevaksForAppResponse();
            try
            {
                List<SwayamsevakForAppGridBALwcf> swList = DALwcf.GetSwayamsevaksByHierarchyForApp(reqObj.AppUserID,
                        reqObj.SearchPattern, false, true);

                respObj.SwayamsevakList = swList;
                respObj.Message = "Swayamsevak List Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SwayamsevakList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetSoochiSharingSwayamsevaksForAppResponse GetSoochiSharingSwayamsevaksForApp(GetSoochiSharingSwayamsevaksForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSoochiSharingSwayamsevaksForAppResponse respObj = new GetSoochiSharingSwayamsevaksForAppResponse();
            try
            {
                List<SwayamsevakForAppGridBALwcf> swList = DALwcf.GetSwayamsevaksByHierarchyForApp(reqObj.AppUserID,
                        reqObj.SearchPattern, true, false);

                respObj.SwayamsevakList = swList;
                respObj.Message = "Swayamsevak List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SwayamsevakList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveSoochiMemberAppDataResponse SaveSoochiMemberAppData(SaveSoochiMemberAppDataRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSoochiMemberAppDataResponse respObj = new SaveSoochiMemberAppDataResponse();
            try
            {
                Int32 oSoochiMemberID = DALwcf.SaveSoochiMemberAppData(reqObj.SoochiMemberID, reqObj.PraantID,
                        reqObj.SoochiID, reqObj.SwayamsevakID, reqObj.SourceSoochiID, reqObj.ModifiedBy);

                respObj.OutputSoochiMemberID = oSoochiMemberID;
                respObj.Message = "Soochi Member Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputSoochiMemberID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveSoochiSharingAppDataResponse SaveSoochiSharingAppData(SaveSoochiSharingAppDataRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSoochiSharingAppDataResponse respObj = new SaveSoochiSharingAppDataResponse();
            try
            {
                Int32 oSoochiSharingID = DALwcf.SaveSoochiSharingAppData(reqObj.SoochiSharingID, reqObj.PraantID,
                        reqObj.SoochiID, reqObj.SwayamsevakID, reqObj.CanEdit, reqObj.SourceSoochiID,
                        reqObj.ModifiedBy);

                respObj.OutputSoochiSharingID = oSoochiSharingID;
                respObj.Message = "Soochi Sharing Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputSoochiSharingID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }
        #endregion

        #region Events
        public GetEventListForAppResponse GetEventListForApp(GetEventListForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetEventListForAppResponse respObj = new GetEventListForAppResponse();
            try
            {
                respObj = DALwcf.GetEventListForApp(reqObj.EventID, reqObj.AppUserID,
                        reqObj.EventName, reqObj.FromDateStr, reqObj.ToDateStr, reqObj.isfuture, reqObj.isanya, reqObj.geounitid, reqObj.eventtype);

                //respObj.ListEventMaster = emList;
                respObj.Message = "Event List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ListEventMaster = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveEventDataForAppResponse SaveEventDataForApp(SaveEventDataForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveEventDataForAppResponse respObj = new SaveEventDataForAppResponse();
            try
            {
                Int32 oEventID = DALwcf.SaveEventDataForApp(reqObj.EventID, reqObj.PraantID, reqObj.EventName,
                        reqObj.OwnerSwayamsevakID, reqObj.EventTypeID, reqObj.GeoUnitID,
                        reqObj.FromDateStr, reqObj.ToDateStr,
                        reqObj.FromTimeStr, reqObj.ToTimeStr, reqObj.Venue, reqObj.PreparationDetail,
                        reqObj.Description, reqObj.ModifiedBy, reqObj.lat, reqObj.lng);

                respObj.OutputEventID = oEventID;
                respObj.Message = "Event Master Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputEventID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetSwayamsevakCalendarForAppResponse GetSwayamsevakCalendarForApp(GetSwayamsevakCalendarForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSwayamsevakCalendarForAppResponse respObj = new GetSwayamsevakCalendarForAppResponse();
            try
            {
                List<SwayamsevakCalendarBALwcf> scList = DALwcf.GetSwayamsevakCalendarForApp(reqObj.SwayamsevakCalendarID,
                        reqObj.SwayamsevakID, reqObj.CalendarMonth, reqObj.CalendarYear);

                respObj.ListSwayamsevakCalendar = scList;
                respObj.Message = "Swayamsevak Calendar List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ListSwayamsevakCalendar = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetEventApekshitListForAppResponse GetEventApekshitListForApp(GetEventApekshitListForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetEventApekshitListForAppResponse respObj = new GetEventApekshitListForAppResponse();
            try
            {
                List<EventApekshitSwayamsevakBALwcf> eaList = DALwcf.GetEventApekshitListForApp(reqObj.EventID,
                        reqObj.SwayamsevakID, reqObj.ApekshitOrSharing, reqObj.appuserId);

                respObj.ListEventApekshitSwayamsevak = eaList;
                respObj.Message = "Event Apekshit/Sharing List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ListEventApekshitSwayamsevak = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveEventApekshitSwayamsevakForAppResponse SaveEventApekshitSwayamsevakForApp(SaveEventApekshitSwayamsevakForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveEventApekshitSwayamsevakForAppResponse respObj = new SaveEventApekshitSwayamsevakForAppResponse();
            try
            {
                respObj = DALwcf.SaveEventApekshitSwayamsevakForApp(reqObj.PraantID, reqObj.EventID,
                        reqObj.SwayamsevakID, reqObj.SoochiID, reqObj.ApekshitOrSharing, reqObj.ModifiedBy, reqObj.IsUpasthit);

                //  respObj.OutputEventID = oEventID;
                //  respObj.Statuscode = oEventID;
                respObj.Message = "Event Apekshit/Sharing Swayamsevak Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputEventID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public DeleteEventApekshitSwayamsevakForAppResponse DeleteEventApekshitSwayamsevakForApp(DeleteEventApekshitSwayamsevakForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteEventApekshitSwayamsevakForAppResponse respObj = new DeleteEventApekshitSwayamsevakForAppResponse();
            try
            {
                DALwcf.DeleteEventApekshitSwayamsevakForApp(reqObj.EventID, reqObj.SwayamsevakID, reqObj.ApekshitOrSharing, reqObj.ModifiedBy);

                respObj.Message = "Event Apekshit/Sharing Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public ChangeEventOwnerForAppResponse ChangeEventOwnerForApp(ChangeEventOwnerForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            ChangeEventOwnerForAppResponse respObj = new ChangeEventOwnerForAppResponse();
            try
            {
                DALwcf.ChangeEventOwnerForApp(reqObj.EventID, reqObj.NewOwnerSwayamsevakID, reqObj.ModifiedBy);

                respObj.Message = "Event Owner Changed Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public EventrvruttaResp GetEventVruttaListForApp(GetEventVruttaListForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            EventrvruttaResp respObj = new EventrvruttaResp();
            try
            {
                respObj = DALwcf.GetEventVruttaListForApp(reqObj.EventID,reqObj.AppUserID);
                 
                respObj.Message = "Event Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveEventVruttaForAppResponse SaveEventVruttaForApp(SaveEventVruttaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveEventVruttaForAppResponse respObj = new SaveEventVruttaForAppResponse();
            try
            {

                string savedFileName = "";
                string uploadsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "Event");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                if (!string.IsNullOrEmpty(reqObj.base64))
                {
                    string base64Data = reqObj.base64;
                    string extension = ".dat"; // Safe fallback default if no prefix is found

                    // Check for the Data URL prefix (e.g., "data:video/mp4;base64,")
                    if (base64Data.Contains(","))
                    {
                        // 1. Extract the mime type part (e.g., "video/mp4")
                        string header = base64Data.Substring(0, base64Data.IndexOf(","));

                        // 2. Clean the string to isolate the mime type
                        if (header.Contains("/") && header.Contains(";"))
                        {
                            int startIdx = header.IndexOf("/") + 1;
                            int endIdx = header.IndexOf(";");

                            if (endIdx > startIdx)
                            {
                                // Extracts "mp4", "png", "pdf", etc.
                                string detectedType = header.Substring(startIdx, endIdx - startIdx);
                                extension = "." + detectedType;
                            }
                        }

                        // 3. Strip the prefix to get pure Base64 data
                        base64Data = base64Data.Substring(base64Data.IndexOf(",") + 1);
                    }

                    byte[] fileBytes = Convert.FromBase64String(base64Data);

                    // Generate unique name with the dynamically detected extension
                    savedFileName = Guid.NewGuid().ToString("N") + extension;

                    string filePath = Path.Combine(uploadsFolder, savedFileName);

                    File.WriteAllBytes(filePath, fileBytes);

                    // Store this path in DB
                    reqObj.filepath = "Files/Event/" + savedFileName;
                }

                DALwcf.SaveEventVruttaForApp(reqObj);

                respObj.Message = "Event Vrutta Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public DeleteEventVruttaForAppResponse DeleteEventVruttaForApp(DeleteEventVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteEventVruttaForAppResponse respObj = new DeleteEventVruttaForAppResponse();
            try
            {
                DALwcf.DeleteEventVruttaForApp(reqObj.EventVruttaID, reqObj.ModifiedBy);

                respObj.Message = "Event Vrutta Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public DeleteEventVruttaForAppResponse DeleteEvent(DeleteEventForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteEventVruttaForAppResponse respObj = new DeleteEventVruttaForAppResponse();
            try
            {
                DALwcf.DeleteEvent(reqObj.EventID, reqObj.ModifiedBy);

                respObj.Message = "Event Vrutta Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public DeleteEventVruttaForAppResponse sendeventnotitoswayamsevak(sendeventnotitoswayamsevakRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteEventVruttaForAppResponse respObj = new DeleteEventVruttaForAppResponse();
            try
            {
                DALwcf.sendeventnotitoswayamsevak(reqObj.modifiedBy, reqObj.eventID,reqObj.text, reqObj.swayamsevakids);
                 
                respObj.Message = "Notification Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            { 
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public checkeventstatusResponse checkeventstatus(checkeventstatusRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            checkeventstatusResponse respObj = new checkeventstatusResponse();
            try
            {
                respObj = DALwcf.checkeventstatus(reqObj);
                respObj.isfuture = respObj.isfuture;
                respObj.Message = "Notification Sent Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public DeleteEventVruttaForAppResponse deleteeventvruttamedia(DeleteEventfilesrAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteEventVruttaForAppResponse respObj = new DeleteEventVruttaForAppResponse();
            try
            {
                DALwcf.deleteeventvruttamedia(reqObj.EventID, reqObj.MediaPkId);

                respObj.Message = "Event Vrutta Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }


        public SaveEventVruttaForAppResponse SaveEventFiles(SaveEventVruttaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveEventVruttaForAppResponse respObj = new SaveEventVruttaForAppResponse();
            try
            {

                string savedFileName = "";
                string uploadsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "Event");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                if (!string.IsNullOrEmpty(reqObj.base64))
                {
                    string base64Data = reqObj.base64;
                    string extension = ".dat"; // Safe fallback default if no prefix is found

                    // Check for the Data URL prefix (e.g., "data:video/mp4;base64,")
                    if (base64Data.Contains(","))
                    {
                        // 1. Extract the mime type part (e.g., "video/mp4")
                        string header = base64Data.Substring(0, base64Data.IndexOf(","));

                        // 2. Clean the string to isolate the mime type
                        if (header.Contains("/") && header.Contains(";"))
                        {
                            int startIdx = header.IndexOf("/") + 1;
                            int endIdx = header.IndexOf(";");

                            if (endIdx > startIdx)
                            {
                                // Extracts "mp4", "png", "pdf", etc.
                                string detectedType = header.Substring(startIdx, endIdx - startIdx);
                                extension = "." + detectedType;
                            }
                        }

                        // 3. Strip the prefix to get pure Base64 data
                        base64Data = base64Data.Substring(base64Data.IndexOf(",") + 1);
                    }

                    byte[] fileBytes = Convert.FromBase64String(base64Data);

                    // Generate unique name with the dynamically detected extension
                    savedFileName = Guid.NewGuid().ToString("N") + extension;

                    string filePath = Path.Combine(uploadsFolder, savedFileName);

                    File.WriteAllBytes(filePath, fileBytes);

                    // Store this path in DB
                    reqObj.filepath = "Files/Event/" + savedFileName;
                }

                DALwcf.SaveEventFiles(reqObj);

                respObj.Message = "Event Vrutta Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }


        public DeleteEventVruttaForAppResponse deleteeventmedia(DeleteEventfilesrAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteEventVruttaForAppResponse respObj = new DeleteEventVruttaForAppResponse();
            try
            {
                DALwcf.deleteeventmedia(reqObj.EventID, reqObj.MediaPkId);

                respObj.Message = "Event Vrutta Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }


        public getupastitreportResponse getupastitreport(upastitreportRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getupastitreportResponse respObj = new getupastitreportResponse();
            try
            {
                respObj=DALwcf.getupastitreport(reqObj);

                respObj.Message = "Event  Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        #endregion

        #region Swayamsevak Transfer
        public GetSwayamsevakTransferForAppGridResponse GetSwayamsevakTransferForAppGrid(GetSwayamsevakTransferForAppGridRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSwayamsevakTransferForAppGridResponse respObj = new GetSwayamsevakTransferForAppGridResponse();
            try
            {
                List<SwayamsevakTransferBALwcf> swTransferList = DALwcf.GetSwayamsevakTransferForAppGrid(reqObj.AppUserID,
                        reqObj.SourceBhaagID, reqObj.DestinationBhaagID, reqObj.SearchString, reqObj.FromDateStr,
                        reqObj.ToDateStr);

                respObj.SwayamsevakTransferList = swTransferList;
                respObj.Message = "Swayamsevak Transfer List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SwayamsevakTransferList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetSwayamsevakTransferDetailsForAppResponse GetSwayamsevakTransferDetailsForApp(GetSwayamsevakTransferDetailsForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetSwayamsevakTransferDetailsForAppResponse respObj = new GetSwayamsevakTransferDetailsForAppResponse();
            try
            {
                SwayamsevakTransferBALwcf swTransfer = DALwcf.GetSwayamsevakTransferDetailsForApp(reqObj.AppUserID,
                        reqObj.SwayamsevakTransferID, reqObj.SwayamsevakID);

                respObj.SwayamsevakTransferItem = swTransfer;
                respObj.Message = "Swayamsevak Transfer Record Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SwayamsevakTransferItem = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public DeleteSwayamsevakTransferForAppResponse DeleteSwayamsevakTransferForApp(DeleteSwayamsevakTransferForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteSwayamsevakTransferForAppResponse respObj = new DeleteSwayamsevakTransferForAppResponse();
            try
            {
                DALwcf.DeleteSwayamsevakTransferForApp(reqObj.SwayamsevakTransferID);

                respObj.Message = "Swayamsevak Transfer Deleted Successfully";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveSwayamsevakTransferForAppResponse SaveSwayamsevakTransferForApp(SaveSwayamsevakTransferForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakTransferForAppResponse respObj = new SaveSwayamsevakTransferForAppResponse();
            try
            {
                Int32 oTransferID = DALwcf.SaveSwayamsevakTransferForApp(reqObj.SwayamsevakTransferID, reqObj.SwayamsevakID,
                        reqObj.SourceBhaagID, reqObj.SourceLinkedGeoUnitID, reqObj.DestinationBhaagID, reqObj.DestinationLinkedGeoUnitID,
                        reqObj.StatusID, reqObj.Remark, reqObj.ModifiedBy);

                respObj.OutputSwayamsevakTransferID = oTransferID;
                respObj.Message = "Swayamsevak Transfer Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputSwayamsevakTransferID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }
        #endregion

        #region Abhiyaan
        public SaveAbhiyaanVruttaAppDataResponse SaveAbhiyaanVruttaAppData(SaveAbhiyaanVruttaAppDataRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveAbhiyaanVruttaAppDataResponse respObj = new SaveAbhiyaanVruttaAppDataResponse();
            try
            {
                List<AbhiyaanVruttaBALwcf> outputList = DALwcf.SaveAbhiyaanVruttaAppData(reqObj.AbhiyaanVruttaList);
                respObj.AbhiyaanVruttaList = outputList;
                respObj.Message = "Abhiyaan Vrutta Data Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.AbhiyaanVruttaList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetAbhiyaanVruttaForAppResponse GetAbhiyaanVruttaForApp(GetAbhiyaanVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetAbhiyaanVruttaForAppResponse respObj = new GetAbhiyaanVruttaForAppResponse();
            try
            {
                List<AbhiyaanVruttaBALwcf> awList = DALwcf.GetAbhiyaanVruttaForApp(reqObj.AppUserID,
                        reqObj.AbhiyaanID, reqObj.VruttaDateFrom, reqObj.VruttaDateTo, reqObj.LastAbhiyaanVruttaID);

                respObj.AbhiyaanVruttaList = awList;
                respObj.Message = "Abhiyaan Vrutta List Returned " + reqObj.LastAbhiyaanVruttaID;
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.AbhiyaanVruttaList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetAbhiyaanVruttaByGeoUnitForAppResponse GetAbhiyaanVruttaByGeoUnitForApp(GetAbhiyaanVruttaByGeoUnitForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetAbhiyaanVruttaByGeoUnitForAppResponse respObj = new GetAbhiyaanVruttaByGeoUnitForAppResponse();
            try
            {
                AbhiyaanVruttaByGeoUnit avByGeoUnit = DALwcf.GetAbhiyaanVruttaByGeoUnitForApp(reqObj.GeoUnitID,
                        reqObj.AbhiyaanID, reqObj.VruttaDateFrom, reqObj.VruttaDateTo);

                respObj.MenCount = avByGeoUnit.MenCount;
                respObj.WomenCount = avByGeoUnit.WomenCount;
                respObj.AbhiyaanVruttaList = avByGeoUnit.AbhiyaanVruttaList;
                respObj.AbhiyaanVruttaSummary = avByGeoUnit.AbhiyaanVruttaSummary;
                respObj.AttendanceMen = avByGeoUnit.AttendanceMen;
                respObj.AttendanceWomen = avByGeoUnit.AttendanceWomen;
                respObj.Message = "Abhiyaan Vrutta Summary and List Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.AbhiyaanVruttaList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetAbhiyaanVruttaSummaryByGeoUnitForAppResponse GetAbhiyaanVruttaSummaryByGeoUnitForApp(GetAbhiyaanVruttaSummaryByGeoUnitForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            GetAbhiyaanVruttaSummaryByGeoUnitForAppResponse respObj = new GetAbhiyaanVruttaSummaryByGeoUnitForAppResponse();
            try
            {
                AbhiyaanVruttaSmmaryDetailByGeoUnit summaryAndDetail = DALwcf.GetAbhiyaanVruttaSummaryByGeoUnitForApp(
                        reqObj.GeoUnitID, reqObj.AbhiyaanID);
                //List<AbhiyaanVruttaSummaryByGeoUnit> avsByGeoUnitList = DALwcf.GetAbhiyaanVruttaSummaryByGeoUnitForApp(
                //	reqObj.GeoUnitID, reqObj.AbhiyaanID);

                respObj.VruttaList = summaryAndDetail.VruttaSummaryList;
                respObj.DetailVruttaList = summaryAndDetail.VruttaDetailList;
                respObj.Message = "Abhiyaan Vrutta Summary And Detail Report Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.VruttaList = null;
                respObj.DetailVruttaList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;

        }

        public GetVisheshVyaktisAppDataResponse GetVisheshVyaktisAppData(GetVisheshVyaktisAppDataRequest reqObj)
        {
            GetVisheshVyaktisAppDataResponse respObj = new GetVisheshVyaktisAppDataResponse();
            try
            {
                SetResponseHttpStatus(HttpStatusCode.OK, "Success");
                List<VisheshVyaktiMasterBALwcf> lstVishesh = DALwcf.GetVisheshVyaktisAppData(reqObj.AppUserID,
                        reqObj.BhaagID, reqObj.ShaharID, reqObj.NagarID, reqObj.MandalID, reqObj.GraamID, reqObj.VastiID,
                        reqObj.CategoryID, reqObj.SearchCriteria);

                respObj.VisheshVyaktiList = lstVishesh;
                respObj.Message = "Vishesh Vyakti List Returned Successfully";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.VisheshVyaktiList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public GetVisheshVyaktiDetailsForAppResponse GetVisheshVyaktiDetailsForApp(GetVisheshVyaktiDetailsForAppRequest reqObj)
        {
            GetVisheshVyaktiDetailsForAppResponse respObj = new GetVisheshVyaktiDetailsForAppResponse();
            try
            {
                SetResponseHttpStatus(HttpStatusCode.OK, "Success");
                VisheshVyaktiMasterBALwcf visheshVyakti = DALwcf.GetVisheshVyaktiDetailsForApp(reqObj.VisheshVyaktiID);

                respObj.VisheshVyaktiObject = visheshVyakti;
                respObj.Message = "Vishesh Vyakti Returned Successfully";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.VisheshVyaktiObject = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public SaveVisheshVyaktiAppDataResponse SaveVisheshVyaktiAppData(SaveVisheshVyaktiAppDataRequest reqObj)
        {
            SaveVisheshVyaktiAppDataResponse respObj = new SaveVisheshVyaktiAppDataResponse();
            try
            {
                SetResponseHttpStatus(HttpStatusCode.OK, "Success");
                Int32 oVisheshVyaktiID = DALwcf.SaveVisheshVyaktiAppData(reqObj.VisheshVyaktiList, reqObj.AppUserID);

                respObj.OutputVisheshVyaktiID = oVisheshVyaktiID;
                respObj.Message = "Vishesh Vyakti Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputVisheshVyaktiID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public GetAbhiyaanParticipantsForAppResponse GetAbhiyaanParticipantsForApp(GetAbhiyaanParticipantsForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetAbhiyaanParticipantsForAppResponse respObj = new GetAbhiyaanParticipantsForAppResponse();
            try
            {
                List<AbhiyaanParticipantBALwcf> apList = DALwcf.GetAbhiyaanParticipantsForApp(reqObj.GeoUnitID,
                        reqObj.SearchCriteria, reqObj.AbhiyaanParticipantID);

                respObj.AbhiyaanParticipantList = apList;
                respObj.Message = "Abhiyaan Participant List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.AbhiyaanParticipantList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveAbhiyaanParticipantAppDataResponse SaveAbhiyaanParticipantAppData(SaveAbhiyaanParticipantAppDataRequest reqObj)
        {
            SaveAbhiyaanParticipantAppDataResponse respObj = new SaveAbhiyaanParticipantAppDataResponse();
            try
            {
                SetResponseHttpStatus(HttpStatusCode.OK, "Success");
                Int32 oParticipantID = DALwcf.SaveAbhiyaanParticipantAppData(reqObj.AbhiyaanParticipantID,
                        reqObj.PraantID, reqObj.GeoUnitID, reqObj.AbhiyaanID, reqObj.ParticipantName,
                        reqObj.MobileNumber, reqObj.GenderID, reqObj.AppUserID);

                respObj.OutputAbhiyaanParticipantID = oParticipantID;
                respObj.Message = "Abhiyaan Participant Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.OutputAbhiyaanParticipantID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public GetAbhiyaanAttendanceGridForAppResponse GetAbhiyaanAttendanceGridForApp(GetAbhiyaanAttendanceGridForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetAbhiyaanAttendanceGridForAppResponse respObj = new GetAbhiyaanAttendanceGridForAppResponse();
            try
            {
                List<AbhiyaanAttendanceGridBALwcf> aagList = DALwcf.GetAbhiyaanAttendanceGridForApp(reqObj.GeoUnitID);

                respObj.AbhiyaanAttendanceGridList = aagList;
                respObj.Message = "Abhiyaan Attendance Grid List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.AbhiyaanAttendanceGridList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetAbhiyaanAttendanceForAppResponse GetAbhiyaanAttendanceForApp(GetAbhiyaanAttendanceForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetAbhiyaanAttendanceForAppResponse respObj = new GetAbhiyaanAttendanceForAppResponse();
            try
            {
                List<AbhiyaanAttendanceBALwcf> aaList = DALwcf.GetAbhiyaanAttendanceForApp(reqObj.GeoUnitID,
                        reqObj.WorkDateStr);

                respObj.AbhiyaanAttendanceList = aaList;
                respObj.Message = "Abhiyaan Attendance List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.AbhiyaanAttendanceList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SaveAbhiyaanAttendanceAppDataResponse SaveAbhiyaanAttendanceAppData(SaveAbhiyaanAttendanceAppDataRequest reqObj)
        {
            List<AbhiyaanAttendanceBALwcf> oList = new List<AbhiyaanAttendanceBALwcf>();
            SaveAbhiyaanAttendanceAppDataResponse respObj = new SaveAbhiyaanAttendanceAppDataResponse();
            try
            {
                SetResponseHttpStatus(HttpStatusCode.OK, "Success");
                //List<AbhiyaanAttendanceBALwcf> oList = DALwcf.SaveAbhiyaanAttendanceAppData(reqObj.AbhiyaanAttendnaceList,
                //	reqObj.AppUserID);
                oList = DALwcf.SaveAbhiyaanAttendanceAppData(reqObj.AbhiyaanAttendanceList,
                        reqObj.AppUserID);

                respObj.AbhiyaanAttendanceList = oList;
                respObj.Message = "Abhiyaan Attendance Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.AbhiyaanAttendanceList = null;
                respObj.Message = "Operation failed - " + reqObj.AbhiyaanAttendanceList + " # " + reqObj.AppUserID + " # " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public GetAbhiyaanVruttaGraphByGeoUnitForAppResponse GetAbhiyaanVruttaGraphByGeoUnitForApp(GetAbhiyaanVruttaGraphByGeoUnitForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            GetAbhiyaanVruttaGraphByGeoUnitForAppResponse respObj = new GetAbhiyaanVruttaGraphByGeoUnitForAppResponse();
            try
            {
                List<AbhiyaanVruttaGraphByGeoUnit> avgByGeoUnitList = DALwcf.GetAbhiyaanVruttaGraphByGeoUnitForApp(
                        reqObj.GeoUnitID, reqObj.AbhiyaanID);

                respObj.VruttaGraphList = avgByGeoUnitList;
                respObj.Message = "Abhiyaan Vrutta Graph Data Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.VruttaGraphList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;

        }
        #endregion

        public IsVersionCompatibleForAppResponse IsVersionCompatibleForApp(IsVersionCompatibleForAppRequest reqObj)
        {

            IsVersionCompatibleForAppResponse respObj = new IsVersionCompatibleForAppResponse();
            try
            {
                SetResponseHttpStatus(HttpStatusCode.OK, "Success");
                //Boolean retVal = DALwcf.IsVersionCompatibleForApp(reqObj.ClientAppVersionNumber);
                VersionCompatibilityReturnValue retVal = DALwcf.IsVersionCompatibleForApp(reqObj.AppUserID, reqObj.devicetype, reqObj.ClientAppVersionNumber, reqObj.buildnumber);

                respObj.IsVersionCompatible = retVal.IsVersionCompatible;
                respObj.IsDataSyncRequired = retVal.IsDataSyncRequired;
                respObj.Message = "App Version Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.IsVersionCompatible = false;
                respObj.IsDataSyncRequired = false;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public ChangePasswordForAppResponse ChangePasswordForApp(ChangePasswordForAppRequest reqObj)
        {
            ChangePasswordForAppResponse respObj = new ChangePasswordForAppResponse();
            try
            {
                SetResponseHttpStatus(HttpStatusCode.OK, "Success");
                DALwcf.ChangePasswordForApp(reqObj.AppUserID, reqObj.PraantID, reqObj.OldPassword
                        , reqObj.NewPassword);

                respObj.Message = "Password Changed Successfully";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;

        }

        public ResetDataForAppResponse ResetDataForApp(ResetDataForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            ResetDataForAppResponse respObj = new ResetDataForAppResponse();
            try
            {
                ResetDataForApp resetData = DALwcf.ResetDataForApp(reqObj.AppUserID);

                respObj.ResetData = resetData;
                respObj.Message = "Data Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ResetData = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public RefreshShaakhaaVruttaForAppResponse RefreshShaakhaaVruttaForApp(RefreshShaakhaaVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            RefreshShaakhaaVruttaForAppResponse respObj = new RefreshShaakhaaVruttaForAppResponse();
            try
            {
                ShaakhaaVruttaDataForApp shaakhaaData = DALwcf.RefreshShaakhaaVruttaForApp(reqObj.AppUserID,
                        reqObj.TargetGeoUnitID);

                respObj.ShaakhaaVruttaData = shaakhaaData;
                respObj.Message = "Shaakhaa Vrutta Data Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ShaakhaaVruttaData = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }
        public RefreshHomeScreenForAppResponse RefreshHomeScreenForApp(RefreshHomeScreenForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            RefreshHomeScreenForAppResponse respObj = new RefreshHomeScreenForAppResponse();
            try
            {
                HomeScreenDataForApp refreshData = DALwcf.RefreshHomeScreenForApp(reqObj.AppUserID,
                        reqObj.TargetGeoUnitID);

                respObj.HomeScreenData = refreshData;
                respObj.Message = "Home Screen Data Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.HomeScreenData = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public ResetAppPasswordResponse ResetAppPassword(ResetAppPasswordRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            ResetAppPasswordResponse respObj = new ResetAppPasswordResponse();
            try
            {
                DALwcf.ResetAppPassword(reqObj.SwayamsevakID);

                respObj.Message = "Password Reset Successfully";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }
        #region Annual Baithak Vrutta
        public GetAnnualBaithakShaakhaaVruttaForAppResponse GetAnnualBaithakShaakhaaVruttaForApp(GetAnnualBaithakShaakhaaVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            GetAnnualBaithakShaakhaaVruttaForAppResponse respObj = new GetAnnualBaithakShaakhaaVruttaForAppResponse();
            try
            {
                List<AnnualBaithakShaakhaaVruttaBALwcf> lstShaakhaaVrutta = DALwcf.GetAnnualBaithakShaakhaaVruttaForApp(
                        reqObj.AppUserID, reqObj.ShaharID, reqObj.NagarID, reqObj.AnnualBaithakTypeID,
                        reqObj.GeoUnitID, reqObj.LocId, reqObj.type);

                respObj.ListShaakhaaVrutta = lstShaakhaaVrutta;
                respObj.Message = "Annual Baithak Vrutta Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ListShaakhaaVrutta = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public SaveAnnualBaithakShaakhaaVruttaForAppResponse SaveAnnualBaithakShaakhaaVruttaForApp(SaveAnnualBaithakShaakhaaVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveAnnualBaithakShaakhaaVruttaForAppResponse respObj = new SaveAnnualBaithakShaakhaaVruttaForAppResponse();
            try
            {
                Int32 oAbShaakhaaVruttaID = DALwcf.SaveAnnualBaithakShaakhaaVruttaForApp(reqObj.AppUserID,
                        reqObj.AnnualBaithakShaakhaaVruttaID, reqObj.GeoUnitID, reqObj.AnnualBaithakTypeID,
                        reqObj.ConductingDayCount, reqObj.BaalAverage, reqObj.TarunVidyaarthiAverage, reqObj.TarunVyavasaayeeAverage,
                        reqObj.ProudhaVyavasaayeeAverage, reqObj.VaarshikotsavMonth, reqObj.IsSewaVastiDefined, reqObj.SewaVastiSamparkCount,
                        reqObj.IsSewaKaaryakartaaDefined, reqObj.SewaUpakramCount, reqObj.AnyaUpakramCount, reqObj.PraathamikCount,
                        reqObj.PraathamikSakriyaCount, reqObj.PrathamGeneralCount, reqObj.PrathamGeneralSakriyaCount, reqObj.PrathamSpecialCount,
                        reqObj.PrathamSpecialSakriyaCount, reqObj.DwitiyaGeneralCount, reqObj.DwitiyaGeneralSakriyaCount,
                        reqObj.DwitiyaSpecialCount, reqObj.DwitiyaSpecialSakriyaCount, reqObj.TrutiyaGeneralCount, reqObj.TrutiyaGeneralSakriyaCount,
                        reqObj.TrutiyaSpecialCount, reqObj.TrutiyaSpecialSakriyaCount, reqObj.IsShaakhaaToli,
                        reqObj.IsShaakhaaPaalak, reqObj.ModifiedBy, reqObj.ShishuAverage, reqObj.ShaakhaaToliBaithakCount, reqObj.IsSadhyaSuruAahe,
                        reqObj.PatSankhyaa, reqObj.SanghaDaayitvawaanSwCount,
                        reqObj.PreritSansthaaSangathanDaayitvawaanSwCount, reqObj.GatividhiDaayitvawaanSwCount,
                        reqObj.AayaamDaayitvawaanSwCount, reqObj.SociallyActiveSwCount,
                        reqObj.IsVaarshikNiyojanDone, reqObj.VaartaapatraCount, reqObj.SewaDivasKitiVela);

                respObj.AnnualBaithakShaakhaaVruttaID = oAbShaakhaaVruttaID;
                respObj.Message = "Annual Baithak Shaakhaa Vrutta Record Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.AnnualBaithakShaakhaaVruttaID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetAnnualBaithakShaakhaaViheenVruttaForAppResponse GetAnnualBaithakShaakhaaViheenVruttaForApp(GetAnnualBaithakShaakhaaViheenVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            GetAnnualBaithakShaakhaaViheenVruttaForAppResponse respObj = new GetAnnualBaithakShaakhaaViheenVruttaForAppResponse();
            try
            {
                List<AnnualBaithakShaakhaaViheenVruttaBALwcf> lstShaakhaaViheenVrutta = DALwcf.GetAnnualBaithakShaakhaaViheenVruttaForApp(
                        reqObj.AppUserID, reqObj.ShaharID, reqObj.NagarID, reqObj.AnnualBaithakTypeID,
                        reqObj.GeoUnitID);

                respObj.ListShaakhaaViheenVrutta = lstShaakhaaViheenVrutta;
                respObj.Message = "Annual Baithak Vrutta Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ListShaakhaaViheenVrutta = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public SaveAnnualBaithakShaakhaaViheenVruttaForAppResponse SaveAnnualBaithakShaakhaaViheenVruttaForApp(SaveAnnualBaithakShaakhaaViheenVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveAnnualBaithakShaakhaaViheenVruttaForAppResponse respObj = new SaveAnnualBaithakShaakhaaViheenVruttaForAppResponse();
            try
            {
                Int32 oAbShaakhaaViheenVruttaID = DALwcf.SaveAnnualBaithakShaakhaaViheenVruttaForApp(reqObj.AppUserID,
                        reqObj.AnnualBaithakShaakhaaViheenVruttaID, reqObj.PraantID, reqObj.GeoUnitID, reqObj.AnnualBaithakTypeID,
                        reqObj.IsShaakhaaInPast, reqObj.IsSaaptaahikInPast, reqObj.IsMandaliInPast, reqObj.PraathamikCount,
                        reqObj.PraathamikSakriyaCount, reqObj.PrathamGeneralCount, reqObj.PrathamGeneralSakriyaCount,
                        reqObj.PrathamSpecialCount, reqObj.PrathamSpecialSakriyaCount, reqObj.DwitiyaGeneralCount,
                        reqObj.DwitiyaGeneralSakriyaCount, reqObj.DwitiyaSpecialCount, reqObj.DwitiyaSpecialSakriyaCount,
                        reqObj.TrutiyaGeneralCount, reqObj.TrutiyaGeneralSakriyaCount, reqObj.TrutiyaSpecialCount,
                        reqObj.TrutiyaSpecialSakriyaCount, reqObj.ModifiedBy);

                respObj.AnnualBaithakShaakhaaViheenVruttaID = oAbShaakhaaViheenVruttaID;
                respObj.Message = "Annual Baithak Shaakhaa Viheen Vrutta Record Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.AnnualBaithakShaakhaaViheenVruttaID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetAnnualBaithakMukhyaMaargVruttaForAppResponse GetAnnualBaithakMukhyaMaargVruttaForApp(GetAnnualBaithakMukhyaMaargVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            GetAnnualBaithakMukhyaMaargVruttaForAppResponse respObj = new GetAnnualBaithakMukhyaMaargVruttaForAppResponse();
            try
            {
                List<AnnualBaithakMukhyaMaargVruttaBALwcf> lstMukhyaMaargVrutta = DALwcf.GetAnnualBaithakMukhyaMaargVruttaForApp(
                        reqObj.AppUserID, reqObj.ShaharID, reqObj.NagarID, reqObj.AnnualBaithakTypeID,
                        reqObj.GeoUnitID);

                respObj.ListMukhyaMaargVrutta = lstMukhyaMaargVrutta;
                respObj.Message = "Annual Baithak Mukhya Maarg Vrutta Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ListMukhyaMaargVrutta = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public SaveAnnualBaithakMukhyaMaargVruttaForAppResponse SaveAnnualBaithakMukhyaMaargVruttaForApp(SaveAnnualBaithakMukhyaMaargVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveAnnualBaithakMukhyaMaargVruttaForAppResponse respObj = new SaveAnnualBaithakMukhyaMaargVruttaForAppResponse();
            try
            {
                Int32 oAbMukhyaMaargVruttaID = DALwcf.SaveAnnualBaithakMukhyaMaargVruttaForApp(reqObj.AppUserID,
                        reqObj.AnnualBaithakMukhyaMaargVruttaID, reqObj.PraantID, reqObj.GeoUnitID, reqObj.AnnualBaithakTypeID,
                        reqObj.ShaakhaaCount, reqObj.SaaptaahikCount, reqObj.MaasikCount, reqObj.GraamPramukhName,
                        reqObj.ModifiedBy);

                respObj.AnnualBaithakMukhyaMaargVruttaID = oAbMukhyaMaargVruttaID;
                respObj.Message = "Annual Baithak Mukhya Maarg Vrutta Record Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.AnnualBaithakMukhyaMaargVruttaID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetAnnualBaithakGraamVikasVruttaForAppResponse GetAnnualBaithakGraamVikasVruttaForApp(GetAnnualBaithakGraamVikasVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            GetAnnualBaithakGraamVikasVruttaForAppResponse respObj = new GetAnnualBaithakGraamVikasVruttaForAppResponse();
            try
            {
                List<AnnualBaithakGraamVikasVruttaBALwcf> lstGraamVikasVrutta = DALwcf.GetAnnualBaithakGraamVikasVruttaForApp(
                        reqObj.AppUserID, reqObj.ShaharID, reqObj.NagarID, reqObj.AnnualBaithakTypeID,
                        reqObj.GeoUnitID);

                respObj.ListGraamVikasVrutta = lstGraamVikasVrutta;
                respObj.Message = "Annual Baithak Graam Vikas Vrutta Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ListGraamVikasVrutta = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public SaveAnnualBaithakGraamVikasVruttaForAppResponse SaveAnnualBaithakGraamVikasVruttaForApp(SaveAnnualBaithakGraamVikasVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveAnnualBaithakGraamVikasVruttaForAppResponse respObj = new SaveAnnualBaithakGraamVikasVruttaForAppResponse();
            try
            {
                Int32 oAbGraamVikasVruttaID = DALwcf.SaveAnnualBaithakGraamVikasVruttaForApp(reqObj.AppUserID,
                        reqObj.AnnualBaithakGraamVikasVruttaID, reqObj.PraantID, reqObj.GeoUnitID, reqObj.AnnualBaithakTypeID,
                        reqObj.IsUdayGraam, reqObj.IsPrabhaatGraam, reqObj.ModifiedBy);

                respObj.AnnualBaithakGraamVikasVruttaID = oAbGraamVikasVruttaID;
                respObj.Message = "Annual Baithak Graam Vikas Vrutta Record Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.AnnualBaithakGraamVikasVruttaID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetAnnualBaithakNagarVruttaForAppResponse GetAnnualBaithakNagarVruttaForApp(GetAnnualBaithakNagarVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            GetAnnualBaithakNagarVruttaForAppResponse respObj = new GetAnnualBaithakNagarVruttaForAppResponse();
            try
            {
                AnnualBaithakNagarVruttaBALwcf nagarVrutta = DALwcf.GetAnnualBaithakNagarVruttaForApp(
                        reqObj.AppUserID, reqObj.NagarID, reqObj.AnnualBaithakTypeID);

                respObj.NagarVrutta = nagarVrutta;
                respObj.Message = "Annual Baithak Nagar Vrutta Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.NagarVrutta = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public SaveAnnualBaithakNagarVruttaForAppResponse SaveAnnualBaithakNagarVruttaForApp(SaveAnnualBaithakNagarVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveAnnualBaithakNagarVruttaForAppResponse respObj = new SaveAnnualBaithakNagarVruttaForAppResponse();
            try
            {
                Int32 oAbNagarVruttaID = DALwcf.SaveAnnualBaithakNagarVruttaForApp(reqObj.AppUserID,
                        reqObj.AnnualBaithakNagarVruttaID, reqObj.PraantID, reqObj.GeoUnitID, reqObj.AnnualBaithakTypeID,
                        reqObj.SewaVastiCount, reqObj.ShaakhaaYuktaSewaVastiCount, reqObj.SewaKaaryaYuktaSewaVastiCount,
                        reqObj.ModifiedBy);

                respObj.AnnualBaithakNagarVruttaID = oAbNagarVruttaID;
                respObj.Message = "Annual Baithak Nagar Vrutta Record Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.AnnualBaithakNagarVruttaID = -1;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetAnnualBaithakEkatritVruttaForAppResponse GetAnnualBaithakEkatritVruttaForApp(GetAnnualBaithakEkatritVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            GetAnnualBaithakEkatritVruttaForAppResponse respObj = new GetAnnualBaithakEkatritVruttaForAppResponse();
            try
            {
                AnnualBaithakEkatritVruttaBALwcf ekatritVrutta = DALwcf.GetAnnualBaithakEkatritVruttaForApp(
                        reqObj.AppUserID, reqObj.AnnualBaithakTypeID, reqObj.GeoUnitID);

                respObj.EkatritVrutta = ekatritVrutta;
                respObj.Message = "Annual Baithak Ekatrit Vrutta Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.EkatritVrutta = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }
        #endregion

        public GetHelpVideosForAppResponse GetHelpVideosForApp(GetHelpVideosForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            GetHelpVideosForAppResponse respObj = new GetHelpVideosForAppResponse();
            try
            {
                List<HelpVideoBALwcf> lstHelpVide = DALwcf.GetHelpVideosForApp(reqObj.AppUserID);

                respObj.HelpVideoList = lstHelpVide;
                respObj.Message = "Help Videos List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.HelpVideoList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public getabhiyaan getabhiyaan()
        {
            getabhiyaan respObj = new getabhiyaan();
            try
            {
                List<AbhiyaanMaster> abhiyaanList = DALwcf.getabhiyaan();
                respObj.AbhiyaanList = abhiyaanList;
                respObj.Message = "Success";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }
            return respObj;
        }
        public SaveSwayamsevakAppPagesResponse SaveAbhiyanSwayamsevak(SaveAbhiyanSwayamsevak reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                DALwcf.SaveAbhiyanSwayamsevak(reqObj);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }
        public getAbhiyanSwayamsevak getAbhiyanSwayamsevak(GetAbhiyanSwayamsevakRequest objRequest)
        {
            getAbhiyanSwayamsevak respObj = new getAbhiyanSwayamsevak();
            try
            {
                List<AbhiyanSwayamsevak> abhiyaanswayamSewakList = DALwcf.getAbhiyanSwayamsevak(objRequest);
                respObj.AbhiyanSwayamsevakList = abhiyaanswayamSewakList;
                respObj.Message = "Success";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }
            return respObj;
        }


        public SaveSwayamsevakAppPagesResponse SaveUpdateAbhiyanGruhasampark(SaveUpdateAbhiyanGruhasamparkRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                DALwcf.SaveUpdateAbhiyanGruhasampark(reqObj);
                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public AbhiyanGruhasamparkResponse GetAbhiyanGruhasamparkResponse(AbhiyanGruhasamparkRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            AbhiyanGruhasamparkResponse respObj = new AbhiyanGruhasamparkResponse();
            try
            {
                respObj.AbhiyanGruhasamparkData = DALwcf.GetAbhiyanGruhasamparkResponse(reqObj);
                respObj.Message = "Success";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public GruhasamparkVisheshVyaktiResponse GruhasamparkVisheshVyakti(GruhasamparkVisheshVyaktiRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GruhasamparkVisheshVyaktiResponse respObj = new GruhasamparkVisheshVyaktiResponse();
            try
            {
                respObj.GruhasamparkVisheshVyaktiData = DALwcf.GruhasamparkVisheshVyakti(reqObj);
                respObj.Message = "Success";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public saveabhiyaan sendmail(mail reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                DALwcf.sendmail(reqObj);
                respObj.Message = "Thank you for contacting us, we will reach to you shortly";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public chkdate checklogoutdate(chkdates obj)
        {
            chkdate respObj = new chkdate();
            try
            {
                chkdate result = DALwcf.checklogoutdate(obj);
                respObj.isForceLogout = result.isForceLogout;
                respObj.ForceLogout = result.ForceLogout;
                respObj.Message = "Success";
                respObj.Status = "200";
            }
            catch (Exception e)
            {

                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }
            return respObj;
        }

        public saveabhiyaan changesavamsevakcanedit(canedit reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                DALwcf.Changesavamsevakcanedit(reqObj);
                respObj.Message = "Profile Updated Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public DeleteJoinRSSForAppResponse DeleteJoinRSSForApp(DeleteJoinRSSForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteJoinRSSForAppResponse respObj = new DeleteJoinRSSForAppResponse();
            try
            {
                DALwcf.DeleteJoinRSSForApp(reqObj.JoinRSSID);

                respObj.Message = "Join RSS Record Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }


        public getbaithakvarshikResponse getvarshikbhaithakvruttaforapp(getbhaithakvarshikvruttaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getbaithakvarshikResponse respObj = new getbaithakvarshikResponse();
            try
            {
                List<getbaithakvarshiklist> List = DALwcf.getvarshikbhaithakvruttaforapp(reqObj);
                respObj.getbaithakvarshiklist = List;
                respObj.Message = "List Return";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public saveabhiyaan deleteabhiyangruhasampark(deleteAbhiyanRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                DALwcf.deleteabhiyangruhasampark(reqObj);
                respObj.Message = "Abhiyan Gruhasampark Deleted Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public saveabhiyaan updatevayktivishesh(GruhasamparkVisheshVyaktiupdateRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                DALwcf.updatevayktivishesh(reqObj);
                respObj.Message = "Updated Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public tulnatmakEkatritVruttaForAppResponse tulnatmakEkatritVruttaForApp(tulnatmakEkatritVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            tulnatmakEkatritVruttaForAppResponse respObj = new tulnatmakEkatritVruttaForAppResponse();
            try
            {
                tulnatmakEkatritVruttaForAppResponse List = DALwcf.tulnatmakEkatritVruttaForApp(reqObj);
                respObj.baithak1a = List.baithak1a;
                respObj.baithak1b = List.baithak1b;
                respObj.baithak2a = List.baithak2a;
                respObj.baithak2b = List.baithak2b;
                respObj.baithak3a = List.baithak3a;
                respObj.baithak3b = List.baithak3b;
                respObj.Message = "List Return";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public saveabhiyaan deleteabhiyanswayamsevak(deleteAbhiyanSwayamsevakIDRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                DALwcf.deleteabhiyanswayamsevak(reqObj);
                respObj.Message = "Abhiyan Gruhasampark Deleted Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public sendotpforforgetpassResponse sendotpforforgetpass(sendotpforforgetpassRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            sendotpforforgetpassResponse respObj = new sendotpforforgetpassResponse();
            try
            {
                respObj = DALwcf.sendotpforforgetpass(reqObj);
                //respObj.Message = "Abhiyan Gruhasampark Deleted Successfully";
                //respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public SaveMyProfileAppDataResponse saveSwayamsevakpassword(saveSwayamsevakpasswordRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveMyProfileAppDataResponse respObj = new SaveMyProfileAppDataResponse();
            try
            {
                respObj = DALwcf.saveSwayamsevakpassword(reqObj);
                //respObj.Message = "Abhiyan Gruhasampark Deleted Successfully";
                //respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public GetAnnualBaithakShaakhaaVruttaForAppResponse GetAnnualBaithakShaakhaaVruttaForAppbyid(GetAnnualBaithakShaakhaaVruttaForAppbyidRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            GetAnnualBaithakShaakhaaVruttaForAppResponse respObj = new GetAnnualBaithakShaakhaaVruttaForAppResponse();
            try
            {
                List<AnnualBaithakShaakhaaVruttaBALwcf> lstShaakhaaVrutta = DALwcf.GetAnnualBaithakShaakhaaVruttaForAppbyid(
                        reqObj.AppUserID, reqObj.AnnualBaithakShaakhaaVruttaID, reqObj.AnnualBaithakTypeID,
                        reqObj.GeoUnitID);

                respObj.ListShaakhaaVrutta = lstShaakhaaVrutta;
                respObj.Message = "Annual Baithak Vrutta Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ListShaakhaaVrutta = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public chkdate logoutappuser(chklogout obj)
        {
            chkdate respObj = new chkdate();
            try
            {
                chkdate result = DALwcf.logoutappuser(obj);
                respObj.ForceLogout = "";
                respObj.Message = "Success";
                respObj.Status = "200";
            }
            catch (Exception e)
            {

                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }
            return respObj;
        }


        public offlinenotificationlistForAppResponse getofflinenotificationlist(SwayamsevakRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            offlinenotificationlistForAppResponse respObj = new offlinenotificationlistForAppResponse();
            try
            {
                var result = DALwcf.getofflinenotificationlist(reqObj.SwayamsevakID);

                respObj.list = result.Item1;
                respObj.Notificationcount = result.Item2;
                respObj.Message = "Offline Notification list";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.list = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }


        public chkdate changenotificationstatus(chkdates obj)
        {
            chkdate respObj = new chkdate();
            try
            {
                chkdate result = DALwcf.changenotificationstatus(obj);
                respObj.ForceLogout = "";
                respObj.Message = "Success";
                respObj.Status = "200";
            }
            catch (Exception e)
            {

                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }
            return respObj;
        }

        public GetJoinRSSGridForAppResponsebyid GetJoinRSSGridForAppById(GetJoinRSSDataForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetJoinRSSGridForAppResponsebyid respObj = new GetJoinRSSGridForAppResponsebyid();
            try
            {
                GetJoinRSSGridForAppTrans transObj = DALwcf.GetJoinRSSGridForAppById(reqObj.JoinRSSID, reqObj.AppUserID);

                respObj.ListJoinRSS = transObj.ListJoinRSS;
                respObj.Message = "Join RSS List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ListJoinRSS = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetSankalitBaithakVruttaDeatilsNamesResponse GetSankalitBaithakVruttaDeatilsNames(GetSankalitBaithakVruttaDeatilsNamesRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            GetSankalitBaithakVruttaDeatilsNamesResponse respObj = new GetSankalitBaithakVruttaDeatilsNamesResponse();
            try
            {
                List<spGetSankalitBaithakVruttaDeatilsNamescount> name = DALwcf.GetSankalitBaithakVruttaDeatilsNames(reqObj);

                respObj.listname = name;
                respObj.Message = "Annual Baithak Ekatrit Vrutta Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.listname = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public GetgeounitNamebyidResponse GetgeounitNamebyid(GetgeounitNamebyidRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetgeounitNamebyidResponse respObj = new GetgeounitNamebyidResponse();
            try
            {
                respObj = DALwcf.GetgeounitNamebyid(reqObj);
                respObj.Message = "Names";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public DeleteSwayamsevakDataForAppResponse UpdategeounitNamebyid(UpdategeounitNamebyidRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteSwayamsevakDataForAppResponse respObj = new DeleteSwayamsevakDataForAppResponse();
            try
            {
                DALwcf.UpdategeounitNamebyid(reqObj);
                respObj.Message = "Names";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }



        public saveabhiyaan vastiSarvekshanstep1(VastisarvekshanRequeststep1 reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                string uploadsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "Vastisarvekshanforms");

                //string uploadsFolder = context.Server.MapPath("~/applicationfile/docemp");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                if (reqObj.isImage == 1)
                {

                    vastiimg data = DALwcf.getvastinameforimg(reqObj.vastiid ?? 0);

                    string previousname = data.dname.Replace(" ", "_");
                    if (previousname != "")
                    {
                        string fullPath = Path.Combine(uploadsFolder, previousname);

                        if (File.Exists(fullPath))
                        {
                            File.Delete(fullPath);
                        }
                    }
                    string name = data.vname.Replace(" ", "_") + "_googlemap";




                    string filePath = Path.Combine(uploadsFolder, name);  // Adjust the path as needed

                    // Determine the file extension from the Base64 string
                    string fileExtension = GetFileExtensionFromBase64(reqObj.googlemap);


                    if (string.IsNullOrEmpty(fileExtension))
                    {
                        respObj.Message = "Invalid file format";
                        respObj.Status = "400";
                        return respObj;
                    }

                    // Append the file extension to the random file name
                    filePath += fileExtension;  // Complete file path with extension

                    // Save the googlemap Base64 string as a file with random name and proper extension
                    bool isFileSaved = SaveBase64File(reqObj.googlemap, filePath);

                    if (isFileSaved)
                    {
                        reqObj.googlemap = name + fileExtension;

                    }
                    else
                    {
                        reqObj.googlemap = "";
                    }
                }



                DALwcf.vastiSarvekshanstep1(reqObj);
                respObj.Message = "";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public static string GetFileExtensionFromBase64(string base64String)
        {
            if (string.IsNullOrWhiteSpace(base64String))
                return null;

            try
            {
                if (!base64String.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                    return null;

                int mimeStart = 5; // after "data:"
                int mimeEnd = base64String.IndexOf(";", mimeStart);
                if (mimeEnd < 0)
                    return null;

                string mimeType = base64String.Substring(mimeStart, mimeEnd - mimeStart).ToLower();

                switch (mimeType)
                {
                    case "image/png": return ".png";
                    case "image/jpeg": return ".jpg";
                    case "image/jpg": return ".jpg";
                    case "image/gif": return ".gif";
                    case "application/pdf": return ".pdf";
                    case "application/json": return ".json";
                    case "application/msword": return ".doc";
                    case "application/vnd.openxmlformats-officedocument.wordprocessingml.document": return ".docx";
                    case "application/vnd.ms-excel": return ".xls";
                    case "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet": return ".xlsx";
                    case "text/plain": return ".txt";
                    default: return null; // Unknown MIME type
                }
            }
            catch
            {
                return null; // Safely fail
            }
        }


        public static bool SaveBase64File(string base64String, string filePath)
        {
            try
            {
                // Clean up the Base64 string if necessary (remove the metadata part)
                string cleanBase64String = base64String.Split(',')[1].Trim();  // Strip out the metadata prefix like 'data:image/png;base64,'

                // Convert Base64 string to byte array
                byte[] fileBytes = Convert.FromBase64String(cleanBase64String);

                // Save the byte array as a file
                File.WriteAllBytes(filePath, fileBytes);
                return true;
            }
            catch (Exception ex)
            {
                // Handle error
                Console.WriteLine("Error saving file: " + ex.Message);
                return false;
            }
        }


        public getVastisarvekshanResponse getvastiSarvekshan(getVastisarvekshanRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getVastisarvekshanResponse respObj = new getVastisarvekshanResponse();
            try
            {
                Data Data = DALwcf.getvastiSarvekshan(reqObj);

                respObj.Vastisarvekshan = Data;
                respObj.Message = "List Return";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public VastisarvekshanmasterdataResponse Vastisarvekshanmasterdata(DeleteSwayamsevakDataForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            VastisarvekshanmasterdataResponse respObj = new VastisarvekshanmasterdataResponse();
            try
            {
                List<Vastisarvekshanmasterdata> data = DALwcf.Vastisarvekshanmasterdata(reqObj);

                respObj.masterdata = data;
                respObj.Message = "List Return";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public saveabhiyaan vastiSarvekshanstep2(VastisarvekshanRequeststep2 reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                DALwcf.vastiSarvekshanstep2(reqObj);
                respObj.Message = "";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public saveabhiyaan vastiSarvekshanstep3(VastisarvekshanRequeststep3 reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                DALwcf.vastiSarvekshanstep3(reqObj);
                respObj.Message = "";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public saveabhiyaan SendCustomNotification(SendCustomNotificationRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                DALwcf.SendCustomNotification(reqObj);
                respObj.Message = "";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public VastisarvekshanReportResponse VastisarvekshanReport(RefreshHomeScreenForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            VastisarvekshanReportResponse respObj = new VastisarvekshanReportResponse();
            try
            {
                VastisarvekshanReport refreshData = DALwcf.VastisarvekshanReport(reqObj.AppUserID, reqObj.TargetGeoUnitID);

                respObj.Vastisarvekshan = refreshData;
                respObj.Message = "Vasti Sarvekshan Report Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Vastisarvekshan = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public NagarVastisarvekshanReportResponse NagarVastisarvekshanReport(GetSankalitBaithakVruttaDeatilsNamesRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            NagarVastisarvekshanReportResponse respObj = new NagarVastisarvekshanReportResponse();
            try
            {
                respObj = DALwcf.NagarVastisarvekshanReport(reqObj.AppUserID ?? 0, reqObj.GeoUnitID ?? 0, reqObj.type);
                //respObj.NagarVastisarvekshanReportwithname = refreshData.NagarVastisarvekshanReportwithname;
                //respObj.vastiloksankhya = refreshData.vastiloksankhya;
                //respObj.bhaasacount = refreshData.bhaasacount;
                //respObj.vasahatprakar = refreshData.vasahatprakar;
                //respObj.prantshiti = refreshData.prantshiti;
                respObj.Message = "Vasti Sarvekshan Report Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.NagarVastisarvekshanReportwithname = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }


        public NagarVastisarvekshanReportformandalResponse NagarVastisarvekshanReportformandal(GetSankalitBaithakVruttaDeatilsNamesRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            NagarVastisarvekshanReportformandalResponse respObj = new NagarVastisarvekshanReportformandalResponse();
            try
            {
                respObj = DALwcf.NagarVastisarvekshanReportformandal(reqObj.AppUserID ?? 0, reqObj.GeoUnitID ?? 0, reqObj.type);
                //respObj.NagarVastisarvekshanReportwithname = refreshData.NagarVastisarvekshanReportwithname;
                respObj.Message = "Vasti Sarvekshan Report Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.talukamandalsarvekshanReportwithname = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }


        public mandalVastisarvekshanReportResponse mandalVastisarvekshanReport(mandalVastisarvekshanReportRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            mandalVastisarvekshanReportResponse respObj = new mandalVastisarvekshanReportResponse();
            try
            {
                respObj = DALwcf.mandalVastisarvekshanReport(reqObj.AppUserID ?? 0, reqObj.GeoUnitID ?? 0);
                //respObj.NagarVastisarvekshanReportwithname = refreshData.NagarVastisarvekshanReportwithname;
                //respObj.vastiloksankhya = refreshData.vastiloksankhya;
                //respObj.bhaasacount = refreshData.bhaasacount;
                //respObj.vasahatprakar = refreshData.vasahatprakar;
                //respObj.prantshiti = refreshData.prantshiti;
                respObj.Message = "Vasti Sarvekshan Report Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }



        public upnagarmandalresponse getupnagarmandaldataagainstnagar(getvijayadashamiutsavbyidRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            upnagarmandalresponse respObj = new upnagarmandalresponse();
            try
            {
                respObj = DALwcf.getupnagarmandaldataagainstnagar(reqObj.AppUserID ?? 0, reqObj.GeoUnitID ?? "", reqObj.isnagar ?? 0);
                respObj.Message = "List Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }


        public DeleteSwayamsevakDataForAppResponse updatevastimasndalparent(updatevastimasndalparentRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            DeleteSwayamsevakDataForAppResponse respObj = new DeleteSwayamsevakDataForAppResponse();
            try
            {
                respObj = DALwcf.updatevastimasndalparent(reqObj);
                respObj.Message = "Updated Successfully";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Failed";
            }
            return respObj;
        }


        public etDataWhileAddUpdateUPLevelresponse GetDataWhileAddUpdateUPLevel(getvijayadashamiutsavbyidRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            etDataWhileAddUpdateUPLevelresponse respObj = new etDataWhileAddUpdateUPLevelresponse();
            try
            {
                respObj = DALwcf.GetDataWhileAddUpdateUPLevel(reqObj.AppUserID ?? 0, reqObj.GeoUnitID ?? "", reqObj.isnagar ?? 0);
                respObj.Message = "List Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }


        public savesajjananya savesajjanskhatianyapravbhavilok(pravbhavilokreq reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            savesajjananya respObj = new savesajjananya();
            try
            {

                respObj = DALwcf.savesajjanskhatianyapravbhavilok(reqObj);
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public Getsajjanskhatianyapravbhavilokresponse Getsajjanskhatianyapravbhavilok(mandalVastisarvekshanReportRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            Getsajjanskhatianyapravbhavilokresponse respObj = new Getsajjanskhatianyapravbhavilokresponse();
            try
            {
                respObj = DALwcf.Getsajjanskhatianyapravbhavilok(reqObj.AppUserID ?? 0, reqObj.GeoUnitID ?? 0, reqObj.isupnagarmandal ?? 0);
                respObj.Message = "List Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }


        public saveabhiyaan saveupdatevijayadashamiutsav(VijayadashamiUtsav reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                DALwcf.LogException("Starting saveupdatevijayadashamiutsav at " + DateTime.Now);
                respObj = DALwcf.saveupdatevijayadashamiutsav(reqObj);
                DALwcf.LogException("Completed saveupdatevijayadashamiutsav at " + DateTime.Now + " with message: " + respObj.Message);
                respObj.Message = "hey";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                DALwcf.LogException("Exception in saveupdatevijayadashamiutsav at " + DateTime.Now + " - " + e.Message);
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }
            DALwcf.LogException("return respObj; " + DateTime.Now + " - " + respObj.Message);
            return respObj;

        }


        public VijayadashamiUtsavResponse getvijayadashamiutsavbyid(getvijayadashamiutsavbyidRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            VijayadashamiUtsavResponse respObj = new VijayadashamiUtsavResponse();
            try
            {
                respObj = DALwcf.getvijayadashamiutsavbyid(reqObj.AppUserID ?? 0, reqObj.GeoUnitID ?? "", reqObj.isnagar ?? 0, reqObj.pkid ?? 0);
                respObj.Message = "List Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public VijayadashamiUtsavReportResponse vijayadashamiutsavreport(mandalVastisarvekshanReportRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            VijayadashamiUtsavReportResponse respObj = new VijayadashamiUtsavReportResponse();
            try
            {
                respObj = DALwcf.vijayadashamiutsavreport(reqObj.AppUserID ?? 0, reqObj.GeoUnitID ?? 0);
                respObj.Message = "List Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public saveabhiyaan savevijayadashamiutsavfiles(vijayadashamiutsavfilesRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                string uploadsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "vijayadhasmifiles");

                //string uploadsFolder = context.Server.MapPath("~/applicationfile/docemp");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                if (!string.IsNullOrEmpty(reqObj.newfilebase))
                {
                    // Full path of the old file
                    string oldFilePath = Path.Combine(uploadsFolder, reqObj.filebase);

                    // Delete the old file if it exists
                    if (File.Exists(oldFilePath))
                    {
                        File.Delete(oldFilePath); // replacing your deletephoto method
                    }

                    // Update the file name to the new one
                    reqObj.filebase = reqObj.newfilebase;
                }

                string filename = "";


                if (reqObj.isimg == 1)
                {
                    string name = GenerateRandomAlphanumeric(6) + "_" + reqObj.type;

                    string filePath = Path.Combine(uploadsFolder, name);  // Adjust the path as needed

                    // Determine the file extension from the Base64 string
                    string fileExtension = GetFileExtensionFromBase64(reqObj.filebase);


                    if (string.IsNullOrEmpty(fileExtension))
                    {
                        respObj.Message = "Invalid file format";
                        respObj.Status = "400";
                        return respObj;
                    }

                    // Append the file extension to the random file name
                    filePath += fileExtension;  // Complete file path with extension

                    // Save the googlemap Base64 string as a file with random name and proper extension
                    bool isFileSaved = SaveBase64File(reqObj.filebase, filePath);

                    if (isFileSaved)
                    {
                        filename = name + fileExtension;
                    }
                    else
                    {
                        filename = "";
                    }
                }
                else
                {
                    filename = reqObj.filebase;
                }



                respObj = DALwcf.savevijayadashamiutsavfiles(reqObj.GeoUnitID, filename, reqObj.type, reqObj.pkid ?? 0);
                respObj.Message = respObj.Message;
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public DeleteSwayamsevakDataForAppResponse Deletevijayadashamiutsavfiles(DeletevijayadashamiutsavfilesRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteSwayamsevakDataForAppResponse respObj = new DeleteSwayamsevakDataForAppResponse();
            try
            {
                DALwcf.Deletevijayadashamiutsavfiles(reqObj.filepath, reqObj.GeoUnitID);

                respObj.Message = "Record Deleted Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }


        public upkhandupnagarreportResponse upkhandupnagarreport(upkhandupnagarreportRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            upkhandupnagarreportResponse respObj = new upkhandupnagarreportResponse();
            try
            {
                respObj = DALwcf.upkhandupnagarreport(reqObj.iAppUserID, reqObj.iGeoUnitID, reqObj.type);
                respObj.Message = "List Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public GetSwayamsevaksGruhResponse GetSwayamsevaksForGruh(GetSwayamsevaksForGruhMRequest reqNewObj)
        {

            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            GetSwayamsevaksGruhResponse respObj = new GetSwayamsevaksGruhResponse();
            try
            {
                GetSwayamsevaksGruhResponse swList = DALwcf.GetSwayamsevaksForGruh(reqNewObj);

                respObj.ispresentinassewak = 0;
                respObj.SwayamsevakList = swList.SwayamsevakList;

                respObj.Message = "Swayamsevak List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.SwayamsevakList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }

        public SaveSwayamsevakAppPagesResponse SaveAbhiyanSwayamsevakForGruh(SaveAbhiyanSwayamsevakforGruh reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                DALwcf.SaveAbhiyanSwayamsevakForGruh(reqObj);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public GetDataforGruhAbhiyaanResponse GetDataforGruhAbhiyaan(GetDataforGruhAbhiyaanRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetDataforGruhAbhiyaanResponse respObj = new GetDataforGruhAbhiyaanResponse();
            try
            {
                GetDataforGruhAbhiyaanResponse abc = DALwcf.GetDataforGruhAbhiyaan(reqObj);

                respObj.Abhiyaandata = abc.Abhiyaandata;
                respObj.SwayamsevakList = abc.SwayamsevakList;
                respObj.AbhiyaanList = abc.AbhiyaanList;
                respObj.AbhiyanGruhToliList = abc.AbhiyanGruhToliList;
                respObj.PreviousDay = abc.PreviousDay;
                respObj.pramukh = abc.pramukh;
                respObj.Message = "Data Get Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public addgruhvruttaResponse SaveDataforGruhAbhiyaan(SaveDataforGruhAbhiyaanRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            addgruhvruttaResponse respObj = new addgruhvruttaResponse();
            try
            {
                addgruhvruttaResponse abj = DALwcf.SaveDataforGruhAbhiyaan(reqObj);
                respObj.AbhiyanSwayamsevakData = abj.AbhiyanSwayamsevakData;
                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public vijayadashamiReportResponse vijayadashamiReport(GetSankalpForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            vijayadashamiReportResponse respObj = new vijayadashamiReportResponse();
            try
            {
                vijayadashamiReportResponse abc = DALwcf.vijayadashamiReport(reqObj.GeoUnitID ?? 0, reqObj.AppUserID ?? 0);

                respObj.data = abc.data;
                respObj.data2 = abc.data2;
                respObj.data3 = abc.data3;
                respObj.Message = "Data Get Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public GetGeoHierarchyDataResponse upkhandupnagarreportforexcel(upkhandupnagarreportRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            GetGeoHierarchyDataResponse respObj = new GetGeoHierarchyDataResponse();
            try
            {


                List<GeoHierarchy> swList = DALwcf.upkhandupnagarreportforexcel(reqObj.iAppUserID, reqObj.iGeoUnitID, reqObj.type);

                respObj.GeoHierarchyData = swList;

                respObj.Message = "List Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.GeoHierarchyData = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public etDataWhileAddUpdateUPLevelresponse GetDataWhileAddUpdateUPLevelForGruh(getvijayadashamiutsavbyidRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            etDataWhileAddUpdateUPLevelresponse respObj = new etDataWhileAddUpdateUPLevelresponse();
            try
            {
                respObj = DALwcf.GetDataWhileAddUpdateUPLevelForGruh(reqObj.AppUserID ?? 0, reqObj.GeoUnitID ?? "", reqObj.isnagar ?? 0);
                respObj.Message = "List Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }


        public checkexistsabhiyaankaryakartaresponse checkexistsabhiyaankaryakarta(GetSwayamsevaksForGruhRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            checkexistsabhiyaankaryakartaresponse respObj = new checkexistsabhiyaankaryakartaresponse();
            checkexistsabhiyaankaryakartaresponse respObja = new checkexistsabhiyaankaryakartaresponse();
            try
            {
                respObja = DALwcf.checkexistsabhiyaankaryakarta(reqObj);


                respObj.alreadyexists = respObja.alreadyexists;
                respObj.Message = "List Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }


        public SaveSwayamsevakAppPagesResponse saveabhiyaanKaryakarta(saveabhiyaanKaryakartaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                DALwcf.saveabhiyaanKaryakarta(reqObj);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public addtotoliResponse addtotoli(addtotoliRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            addtotoliResponse respObj = new addtotoliResponse();
            try
            {
                addtotoliResponse abc = DALwcf.addtotoli(reqObj);
                respObj.SwayamsevakList = abc.SwayamsevakList;
                respObj.AbhiyaanList = abc.AbhiyaanList;
                respObj.AbhiyanGruhToliList = abc.AbhiyanGruhToliList;
                respObj.Message = "Data Get Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public getgeounitdataforabhiyaanResponse getgeounitdataforabhiyaangruh(DeleteSwayamsevakDataForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getgeounitdataforabhiyaanResponse respObj = new getgeounitdataforabhiyaanResponse();
            try
            {
                getgeounitdataforabhiyaanResponse abc = DALwcf.getgeounitdataforabhiyaangruh(reqObj);
                respObj.GeoUnitListforAbhiyaan = abc.GeoUnitListforAbhiyaan;
                respObj.Message = "Data Get Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public forpramukhResponse searchSwayamsevakforpramukh(GetSwayamsevaksForGruhRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            forpramukhResponse respObj = new forpramukhResponse();
            try
            {
                forpramukhResponse abc = DALwcf.searchSwayamsevakforpramukh(reqObj);
                respObj.SwayamsevakList2 = abc.SwayamsevakList2;

                //if (respObj.SwayamsevakList2[0].SwayamsevakID == 0 || respObj.SwayamsevakList2[0].SwayamsevakID == null)
                //{
                //    List<abhiyaanmodel> abcd = new List<abhiyaanmodel>();
                //    respObj.SwayamsevakList2 = abcd;
                //}

                respObj.Message = "Data Get Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse addpramukhtogruh(addpramukhtogruhRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                DALwcf.addpramukhtogruh(reqObj);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse updatedataforgruhabhiyaanaspramukh(addpramukhtogruhvruttaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                DALwcf.updatedataforgruhabhiyaanaspramukh(reqObj);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public gruhsamparkareportResponse gruhsamparkareport(gruhsamparkareportRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            gruhsamparkareportResponse respObj = new gruhsamparkareportResponse();
            try
            {
                gruhsamparkareportResponse abc = DALwcf.gruhsamparkareport(reqObj);
                respObj.table1List = abc.table1List;
                respObj.table2List = abc.table2List;
                respObj.table3List = abc.table3List;
                respObj.table4List = abc.table4List;
                respObj.table5List = abc.table5List;
                respObj.ekununiquekaryakarta = abc.ekununiquekaryakarta;
                respObj.ekununiqueswayamsevak = abc.ekununiqueswayamsevak;
                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public GetDataforGruhAbhiyaanResponse GetAllAbhiyaanVruttaData(gruhsamparkareportRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetDataforGruhAbhiyaanResponse respObj = new GetDataforGruhAbhiyaanResponse();
            try
            {
                GetDataforGruhAbhiyaanResponse abc = DALwcf.GetAllAbhiyaanVruttaData(reqObj);
                respObj.PreviousDay = abc.PreviousDay;
                respObj.PreviousDayOther = abc.PreviousDayOther;
                respObj.Message = "Data Get Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public addvisheshgruhResponse addvisheshgruh(addaddvisheshgruhRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            addvisheshgruhResponse respObj = new addvisheshgruhResponse();
            try
            {
                addvisheshgruhResponse abc = DALwcf.addvisheshgruh(model);

                respObj.sajjan_shaktiids = abc.sajjan_shaktiids;
                respObj.anyaprabha_vi_lokamids = abc.anyaprabha_vi_lokamids;
                respObj.Names = abc.Names;
                respObj.Message = "Saved Successfully";
                respObj.Status = abc.Status;
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse removeswayamsevaktoliingruhabhiyaan(removeswayamsevaktoliingruhabhiyaanRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                DALwcf.removeswayamsevaktoliingruhabhiyaan(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public getdataforhindusanmelanResponse getdataforhindusanmelan(getvijayadashamiutsavbyidRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getdataforhindusanmelanResponse respObj = new getdataforhindusanmelanResponse();
            try
            {
                respObj = DALwcf.getdataforhindusanmelan(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public DeleteSwayamsevakDataForAppResponse deletehindusanmelanfiles(DeletevijayadashamiutsavfilesRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteSwayamsevakDataForAppResponse respObj = new DeleteSwayamsevakDataForAppResponse();
            try
            {
                DALwcf.deletehindusanmelanfiles(reqObj.filepath, reqObj.GeoUnitID);

                respObj.Message = "Record Deleted Successfully";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public saveabhiyaan savehindusanmelanfiles(vijayadashamiutsavfilesRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                string uploadsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "hindusanmelanfiles");

                //string uploadsFolder = context.Server.MapPath("~/applicationfile/docemp");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                if (!string.IsNullOrEmpty(reqObj.newfilebase))
                {
                    // Full path of the old file
                    string oldFilePath = Path.Combine(uploadsFolder, reqObj.filebase);

                    // Delete the old file if it exists
                    if (File.Exists(oldFilePath))
                    {
                        File.Delete(oldFilePath); // replacing your deletephoto method
                    }

                    // Update the file name to the new one
                    reqObj.filebase = reqObj.newfilebase;
                }


                string filename = "";


                if (reqObj.isimg == 1)
                {
                    string name = GenerateRandomAlphanumeric(6) + "_" + reqObj.type;

                    string filePath = Path.Combine(uploadsFolder, name);  // Adjust the path as needed

                    // Determine the file extension from the Base64 string
                    string fileExtension = GetFileExtensionFromBase64(reqObj.filebase);


                    if (string.IsNullOrEmpty(fileExtension))
                    {
                        respObj.Message = "Invalid file format";
                        respObj.Status = "400";
                        return respObj;
                    }

                    // Append the file extension to the random file name
                    filePath += fileExtension;  // Complete file path with extension

                    // Save the googlemap Base64 string as a file with random name and proper extension
                    bool isFileSaved = SaveBase64File(reqObj.filebase, filePath);

                    if (isFileSaved)
                    {
                        filename = name + fileExtension;
                    }
                    else
                    {
                        filename = "";
                    }
                }
                else
                {
                    filename = reqObj.filebase;
                }

                DALwcf.savehindusanmelanfiles(reqObj.GeoUnitID, filename, reqObj.type, reqObj.Desc, reqObj.pkid ?? 0);
                respObj.Message = filename;
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse savehindusanmelan(savehindusanmelanRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                DALwcf.savehindusanmelan(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public searchvisheshfromannyaResponse searchvisheshfromannya(searchvisheshfromannyaRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            searchvisheshfromannyaResponse respObj = new searchvisheshfromannyaResponse();
            try
            {
                respObj = DALwcf.searchvisheshfromannya(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse savevisheshfromannya(savevisheshfromannyaRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                DALwcf.savevisheshfromannya(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public hindusanmelanreportResponse hindusanmelanreport(getvijayadashamiutsavbyidRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            hindusanmelanreportResponse respObj = new hindusanmelanreportResponse();
            try
            {
                respObj = DALwcf.hindusanmelanreport(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public VastisarVekshanResponse VastisarVekshanDataDump(vastisarvekshandatadumpRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            VastisarVekshanResponse respObj = new VastisarVekshanResponse();
            try
            {
                respObj = DALwcf.VastisarVekshanDataDump(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }



        public respgetreleasenote getreleasenote()
        {
            respgetreleasenote respObj = new respgetreleasenote();
            try
            {
                releasenote data = DALwcf.getreleasenote();
                respObj.notes = data;
                respObj.Message = "Success";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }
            return respObj;
        }

        public getallsadbhavbaithakResponse getallsadbhavkendra(getallsadbhavbaithakRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getallsadbhavbaithakResponse respObj = new getallsadbhavbaithakResponse();
            try
            {
                respObj = DALwcf.getallsadbhavkendra(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public chkbhaitakexistsResponse chkkendraexists(chkbhaitakexistsRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            chkbhaitakexistsResponse respObj = new chkbhaitakexistsResponse();
            try
            {
                respObj = DALwcf.chkkendraexists(model);

            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse createupdatesadbhavkendra(createupdatesadbhavbaithakRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                respObj = DALwcf.createupdatesadbhavkendra(model);
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public getsadbhavbaithakbyidResponse getsadbhavkendrabyid(removeswayamsevaktoliingruhabhiyaanRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getsadbhavbaithakbyidResponse respObj = new getsadbhavbaithakbyidResponse();
            try
            {
                respObj = DALwcf.getsadbhavkendrabyid(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public SaveSwayamsevakAppPagesResponse createbaithak(createbaithakRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                respObj = DALwcf.createbaithak(model);


            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }






        public getsadbhavbaithakvruttaResponse getsadbhavbaithakvrutta(removeswayamsevaktoliingruhabhiyaanRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getsadbhavbaithakvruttaResponse respObj = new getsadbhavbaithakvruttaResponse();
            try
            {
                respObj = DALwcf.getsadbhavbaithakvrutta(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }



        public savesadbhavbaithakvruttaResponse savesadbhavbaithakvrutta(sadbhavbaithakvruttaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            savesadbhavbaithakvruttaResponse respObj = new savesadbhavbaithakvruttaResponse();
            savesadbhavbaithakvruttaResponse respObja = new savesadbhavbaithakvruttaResponse();
            try
            {

                respObja = DALwcf.savesadbhavbaithakvrutta(reqObj);

                respObj.Message = "";
                respObj.bhaitakdata = respObja.bhaitakdata;
                respObj.Status = respObja.Status;
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse deletesadbhavbaithak(deletesadbhavbaithakRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                DALwcf.deletesadbhavbaithak(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public sadbhavbaithakreportResponse sadbhavbaithakreport(getallsadbhavbaithakRequest mdl)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            sadbhavbaithakreportResponse respObj = new sadbhavbaithakreportResponse();
            try
            {
                respObj = DALwcf.sadbhavbaithakreport(mdl);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public savesadbhavbaithakvruttaResponse getallsadbhavkendrabaithak(getallsadbhavbaithakRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            savesadbhavbaithakvruttaResponse respObj = new savesadbhavbaithakvruttaResponse();
            savesadbhavbaithakvruttaResponse respObja = new savesadbhavbaithakvruttaResponse();
            try
            {

                respObja = DALwcf.getallsadbhavkendrabaithak(reqObj);

                respObj.Message = "";
                respObj.bhaitakdata = respObja.bhaitakdata;
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }



        #region

        public getallsadbhavbaithakResponse getallpramukhjan(getallsadbhavbaithakRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getallsadbhavbaithakResponse respObj = new getallsadbhavbaithakResponse();
            try
            {
                respObj = DALwcf.getallpramukhjan(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public chkbhaitakexistsResponse chkpramukhjanexists(chkbhaitakexistsRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            chkbhaitakexistsResponse respObj = new chkbhaitakexistsResponse();
            try
            {
                respObj = DALwcf.chkpramukhjanexists(model);

            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse createupdatepramukhjankendra(createupdatesadbhavbaithakRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                respObj = DALwcf.createupdatepramukhjankendra(model);
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public getsadbhavbaithakbyidResponse getpramukhjankendrabyid(removeswayamsevaktoliingruhabhiyaanRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getsadbhavbaithakbyidResponse respObj = new getsadbhavbaithakbyidResponse();
            try
            {
                respObj = DALwcf.getpramukhjankendrabyid(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public SaveSwayamsevakAppPagesResponse createpramukhjanbaithak(createbaithakRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                respObj = DALwcf.createpramukhjanbaithak(model);


            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }






        public getsadbhavbaithakvruttaResponse getpramukhjanvrutta(removeswayamsevaktoliingruhabhiyaanRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getsadbhavbaithakvruttaResponse respObj = new getsadbhavbaithakvruttaResponse();
            try
            {
                respObj = DALwcf.getpramukhjanvrutta(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }



        public savesadbhavbaithakvruttaResponse savepramukhjanvrutta(sadbhavbaithakvruttaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            savesadbhavbaithakvruttaResponse respObj = new savesadbhavbaithakvruttaResponse();
            savesadbhavbaithakvruttaResponse respObja = new savesadbhavbaithakvruttaResponse();
            try
            {

                respObja = DALwcf.savepramukhjanvrutta(reqObj);

                respObj.Message = "";
                respObj.bhaitakdata = respObja.bhaitakdata;
                respObj.Status = respObja.Status;
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse deletepramukhjan(deletesadbhavbaithakRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                DALwcf.deletepramukhjan(model);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public sadbhavbaithakreportResponse pramukhjanreport(getallsadbhavbaithakRequest mdl)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            sadbhavbaithakreportResponse respObj = new sadbhavbaithakreportResponse();
            try
            {
                respObj = DALwcf.pramukhjanreport(mdl);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public savesadbhavbaithakvruttaResponse getallpramukhjankendra(getallsadbhavbaithakRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            savesadbhavbaithakvruttaResponse respObj = new savesadbhavbaithakvruttaResponse();
            savesadbhavbaithakvruttaResponse respObja = new savesadbhavbaithakvruttaResponse();
            try
            {

                respObja = DALwcf.getallpramukhjankendra(reqObj);

                respObj.Message = "";
                respObj.bhaitakdata = respObja.bhaitakdata;
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        #endregion

        public getyuvasangammasterResponse getyuvasangammaster(getallsadbhavbaithakRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getyuvasangammasterResponse respObj = new getyuvasangammasterResponse();
            try
            {
                respObj = DALwcf.getyuvasangammaster(model);

                respObj.Status = "200";
                respObj.Message = "";

            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse createyuvasangammaster(createyuvasangammasterreq model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                respObj = DALwcf.createyuvasangammaster(model);
                respObj.Message = respObj.Message;
                respObj.Status = respObj.Status;

            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse updateyuvasangammasterdate(createbaithakRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                respObj = DALwcf.updateyuvasangammasterdate(model);
                respObj.Message = respObj.Message;
                respObj.Status = respObj.Status;
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public SaveSwayamsevakAppPagesResponse deleteyuvasangammaster(abc model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                respObj = DALwcf.deleteyuvasangammaster(model);
                respObj.Message = respObj.Message;
                respObj.Status = respObj.Status;

            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public getyuvavruttaResponse getyuvasangamvrutta(chkbhaitakexistsRequest model)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getyuvavruttaResponse respObj = new getyuvavruttaResponse();
            try
            {
                respObj = DALwcf.getyuvasangamvrutta(model);

                respObj.Status = "200";
                respObj.Message = "";

            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        public saveabhiyaan saveyuvasangamvrutta(yuvavruttasaveRequeststep reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                DALwcf.saveyuvasangamvrutta(reqObj);
                respObj.Message = "";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public getyuvasangamreportResponse yuvasangamreport(getallsadbhavbaithakRequest mdl)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getyuvasangamreportResponse respObj = new getyuvasangamreportResponse();
            try
            {
                respObj = DALwcf.yuvasangamreport(mdl);
                respObj.yuvrpt = respObj.yuvrpt;
                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }



        #region Shaakhaa Vistar

        public saveabhiyaan saveshakhaavistar(SaveShaakhaaAppDataRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                respObj = DALwcf.saveshakhaavistar(reqObj);

            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "500";
            }

            return respObj;

        }

        public GetShaakhaasForAppGridResponse GetvistarShaakhaasForAppGrid(GetShaakhaasForAppGridRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetShaakhaasForAppGridResponse respObj = new GetShaakhaasForAppGridResponse();
            try
            {
                List<ShaakhaaMasterBALwcf> skList = DALwcf.GetvistarShaakhaasForAppGrid(reqObj.AppUserID, reqObj.GeoUnitID, reqObj.ShaakhaaName);

                respObj.ShaakhaaList = skList;
                respObj.Message = "Shaakhaa List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ShaakhaaList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;

        }

        public GetvistarShaakhaaVruttaListForAppResponse GetVistarShaakhaaVruttaListForApp(GetvistarShaakhaaVruttaListForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetvistarShaakhaaVruttaListForAppResponse respObj = new GetvistarShaakhaaVruttaListForAppResponse();
            try
            {
                respObj = DALwcf.GetVistarShaakhaaVruttaListForApp(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Vrutta = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public saveabhiyaan SaveVistarShaakhaaVrutta(SavevistarShaakhaaVruttaForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                DALwcf.SaveVistarShaakhaaVrutta(reqObj);

                respObj.Message = "Shaakhaa Vrutta Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public getspGetVistarShaakhaaVruttaReportaResponse GetVistarShaakhaaVruttaReport(getreq reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getspGetVistarShaakhaaVruttaReportaResponse respObj = new getspGetVistarShaakhaaVruttaReportaResponse();
            try
            {
                respObj = DALwcf.GetVistarShaakhaaVruttaReport(reqObj);

                respObj.Message = "Shaakhaa Vrutta Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public vistarshakhageolistmain getshakhaforvistarreport(getreq reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            vistarshakhageolistmain respObj = new vistarshakhageolistmain();
            try
            {
                respObj = DALwcf.getshakhaforvistarreport(reqObj);

                respObj.Message = "Shaakhaa Vrutta Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public spgetskhaavistarbyidResp getskhaavistarbyid(GetShaakhaaDetailsForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            spgetskhaavistarbyidResp respObj = new spgetskhaavistarbyidResp();
            try
            {
                respObj = DALwcf.getskhaavistarbyid(reqObj);

                respObj.Message = "Shaakhaa Vrutta Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public getgeounitdataforabhiyaanResponse getgeounitdataforvistar(DeleteSwayamsevakDataForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getgeounitdataforabhiyaanResponse respObj = new getgeounitdataforabhiyaanResponse();
            try
            {
                getgeounitdataforabhiyaanResponse abc = DALwcf.getgeounitdataforvistar(reqObj);
                respObj.GeoUnitListforAbhiyaan = abc.GeoUnitListforAbhiyaan;
                respObj.Message = "Data Get Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }

        #endregion

        public yestardayShaakhaaVruttaResponse yestardayShaakhaaVrutta(RefreshHomeScreenForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            yestardayShaakhaaVruttaResponse respObj = new yestardayShaakhaaVruttaResponse();
            try
            {
                respObj = DALwcf.yestardayShaakhaaVrutta(reqObj);

                respObj.Message = "Shaakhaa Vrutta Saved Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public GetShaakhaaVruttabydateResp GetShaakhaaVruttabydate(GetShaakhaaVruttaListFortAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetShaakhaaVruttabydateResp respObj = new GetShaakhaaVruttabydateResp();
            try
            {
                respObj = DALwcf.GetShaakhaaVruttabydate(reqObj.ShaakhaaID, reqObj.Vruttadate, reqObj.AppUserID ?? 0);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.ShaakhaaVruttaList = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }


        #region ShaakhaaVruttaReport

        public shakhaadailyResponse shakhaavruttareport_shakhaadaily(shakhaadailyRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            shakhaadailyResponse respObj = new shakhaadailyResponse();
            try
            {
                respObj = DALwcf.shakhaavruttareport_shakhaadaily(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Data = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public shakhaadailyResponse shakhaavruttareport_shakhaaweekly(shakhaadailyRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            shakhaadailyResponse respObj = new shakhaadailyResponse();
            try
            {
                respObj = DALwcf.shakhaavruttareport_shakhaaweekly(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Data = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }



        public shakhaamonthlyResponse shakhaavruttareport_shakhaamonthly(shakhaadailyRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            shakhaamonthlyResponse respObj = new shakhaamonthlyResponse();
            try
            {
                respObj = DALwcf.shakhaavruttareport_shakhaamonthly(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.MData = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public shakhaamultimonthlyResponse shakhaavruttareport_shakhaamultimonthly(shakhaadailyRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            shakhaamultimonthlyResponse respObj = new shakhaamultimonthlyResponse();
            try
            {
                respObj = DALwcf.shakhaavruttareport_shakhaamultimonthly(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public alldailyResponse shakhaavruttareport_alldaily(shakhaadailyRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            alldailyResponse respObj = new alldailyResponse();
            try
            {
                respObj = DALwcf.shakhaavruttareport_alldaily(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.pData = null;
                respObj.aData = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public allweeklyResponse shakhaavruttareport_allweekly(shakhaadailyRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            allweeklyResponse respObj = new allweeklyResponse();
            try
            {
                respObj = DALwcf.shakhaavruttareport_allweekly(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.pData = null;
                respObj.aData = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public allmonthlyResponse shakhaavruttareport_allmonthly(shakhaadailyRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            allmonthlyResponse respObj = new allmonthlyResponse();
            try
            {
                respObj = DALwcf.shakhaavruttareport_allmonthly(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.pData = null;
                respObj.aData = null;
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public allmultimonthlyResponse shakhaavruttareport_allmultimonthly(shakhaadailyRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            allmultimonthlyResponse respObj = new allmultimonthlyResponse();
            try
            {
                respObj = DALwcf.shakhaavruttareport_allmultimonthly(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public karyakramResponse shakhaavruttareport_karyakram(karyakramRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            karyakramResponse respObj = new karyakramResponse();
            try
            {
                respObj = DALwcf.shakhaavruttareport_karyakram(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public tulnatmakResponse shakhaavruttareport_tulnatmak(shakhaadailyRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            tulnatmakResponse respObj = new tulnatmakResponse();
            try
            {
                respObj = DALwcf.shakhaavruttareport_tulnatmak(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }


        public MylvlResponse shakhaavruttareport_myshakhaa(mylvlRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            MylvlResponse respObj = new MylvlResponse();
            try
            {
                respObj = DALwcf.shakhaavruttareport_myshakhaa(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        #endregion

        #region Notification and SMS
        public DeleteSwayamsevakDataForAppResponse sendnotificationforvruttaShakhaa()
        { 
            DeleteSwayamsevakDataForAppResponse respObj = new DeleteSwayamsevakDataForAppResponse();
            try
            {
                DALwcf dal = new DALwcf();
                dal.sendnotificationforvruttaShakhaa();

                respObj.Message = "Success";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }
            return respObj;
        }
        public DeleteSwayamsevakDataForAppResponse sendnotificationforvruttaNagar()
        {
            DeleteSwayamsevakDataForAppResponse respObj = new DeleteSwayamsevakDataForAppResponse();
            try
            {
                DALwcf dal = new DALwcf();
                dal.sendnotificationforvruttaNagar();

                respObj.Message = "Success";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }
            return respObj;
        }

        public DeleteSwayamsevakDataForAppResponse chksmscount()
        {
            DeleteSwayamsevakDataForAppResponse respObj = new DeleteSwayamsevakDataForAppResponse();
            try
            {
                DALwcf dal = new DALwcf();
                dal.chksmscount();

                respObj.Message = "Success";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }
            return respObj;
        }

        public DeleteSwayamsevakDataForAppResponse deleteshaakha()
        {
            DeleteSwayamsevakDataForAppResponse respObj = new DeleteSwayamsevakDataForAppResponse();
            try
            {
                DALwcf dal = new DALwcf();
                dal.deleteshaakha();

                respObj.Message = "Success";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }
            return respObj;
        }

        public DeleteSwayamsevakDataForAppResponse sendnotificationforevent()
        {
            DeleteSwayamsevakDataForAppResponse respObj = new DeleteSwayamsevakDataForAppResponse();
            try
            {
                DALwcf dal = new DALwcf();
                dal.sendnotificationforevent();

                respObj.Message = "Success";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }
            return respObj;
        }

        #endregion

        public RefreshHomeScreenForAppNamesResponse RefreshHomeScreenForAppNames(RefreshHomeScreenNamesForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            RefreshHomeScreenForAppNamesResponse respObj = new RefreshHomeScreenForAppNamesResponse();
            try
            {
                respObj = DALwcf.RefreshHomeScreenForAppNames(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public yestardayShaakhaaVruttanamesResponse yestardayShaakhaaVruttanames(RefreshHomeScreenNamesForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            yestardayShaakhaaVruttanamesResponse respObj = new yestardayShaakhaaVruttanamesResponse();
            try
            {
                respObj = DALwcf.yestardayShaakhaaVruttanames(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public SearchSwayamsevakResponse SearchSwayamsevak(SearchSwayamsevak reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SearchSwayamsevakResponse respObj = new SearchSwayamsevakResponse();
            try
            {
                respObj = DALwcf.SearchSwayamsevak(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public ImportShaakhaaVruttaExcelResponse ExcelUploadsajjananya(ImportShaakhaaVruttaExcelRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            ImportShaakhaaVruttaExcelResponse respObj = new ImportShaakhaaVruttaExcelResponse();
            try
            {

                

                // ---- 1) type must be one of the two known types ----
                if (reqObj.type != ShaakhaaVruttaFileType.SajjanShakti &&
                    reqObj.type != ShaakhaaVruttaFileType.AnyaPrabhavi)
                {
                    respObj.Status = "Failed";
                    respObj.Message = "Invalid type. type must be 'SajjanShakti' or 'AnyaPrabhavi'.";
                    return respObj;
                }

                if (string.IsNullOrWhiteSpace(reqObj.ExcelBase64))
                {
                    respObj.Status = "Failed";
                    respObj.Message = "Excel file is required.";
                    return respObj;
                }

                byte[] fileBytes = Convert.FromBase64String(reqObj.ExcelBase64);


                // ---- 2) file must belong to the requested type ----
                // Sheet1!A1 holds a marker ("SajjanShakti"/"AnyaPrabhavi") baked into each template.
                // If type=SajjanShakti but an AnyaPrabhavi file (or vice versa) was uploaded, reject here.
                string markerValue = ExcelHelper.GetMarkerValue(fileBytes);
                if (!string.Equals(markerValue, reqObj.type, StringComparison.OrdinalIgnoreCase))
                {
                    respObj.Status = "Failed";
                    respObj.Message = reqObj.type == ShaakhaaVruttaFileType.SajjanShakti
                        ? "Uploaded file is not a valid Sajjan Shakti format excel."
                        : "Uploaded file is not a valid Anya Prabhavi format excel.";
                    return respObj;
                }

                // ---- 3) load master data for this type (used by the NEXT step to validate rows) ----
                object masterData = DALwcf.GetBulkExcelUploadsajjananya(reqObj.type);
                // type == SajjanShakti -> masterData is SajjanShaktiMasterData
                // type == AnyaPrabhavi -> masterData is AnyaPrabhaviMasterData

                // ---- 4) load every data row from the excel into alldata (no validation yet) ----
                List<ShaakhaaVruttaExcelRow> alldata = ExcelHelper.ReadExcelToAllData(fileBytes, reqObj.type);

                // ---- 5) map master-data text values on each row to their ddl ids ----
                ExcelHelper.MapMasterDataIds(alldata, reqObj.type, masterData);

                // buckets to be filled in the NEXT step
                List<ShaakhaaVruttaExcelRow> validdata = new List<ShaakhaaVruttaExcelRow>();
                List<ShaakhaaVruttaExcelRow> invaliddata = new List<ShaakhaaVruttaExcelRow>();
                List<ShaakhaaVruttaExcelRow> duplicatedata = new List<ShaakhaaVruttaExcelRow>();

                var excelDuplicateDoorbhash = alldata
                                            .Where(x => !string.IsNullOrWhiteSpace(x.Doorbhash))
                                            .GroupBy(x => x.Doorbhash.Trim())
                                            .Where(g => g.Count() > 1)
                                            .Select(g => g.Key)
                                            .ToHashSet(StringComparer.OrdinalIgnoreCase);

                for (int i = alldata.Count - 1; i >= 0; i--)
                {
                    var row = alldata[i];

                    if (!string.IsNullOrWhiteSpace(row.Doorbhash) &&
                        excelDuplicateDoorbhash.Contains(row.Doorbhash.Trim()))
                    {
                        row.RowStatus = "Duplicate";
                        duplicatedata.Add(row);
                        alldata.RemoveAt(i);
                    }
                }

                // ---- 6) duplicate check on Doorbhash against the DB (Vastisarsajjanshakti / VastisarAnyaprabhavilokam) ----
                List<string> allDoorbhashValues = new List<string>();
                foreach (var row in alldata)
                    allDoorbhashValues.Add(row.Doorbhash);

                HashSet<string> existingDoorbhashSet = DALwcf.GetExistingDoorbhashSet(reqObj.type, allDoorbhashValues);

                for (int i = alldata.Count - 1; i >= 0; i--)
                {
                    var row = alldata[i];
                    if (!string.IsNullOrWhiteSpace(row.Doorbhash) && existingDoorbhashSet.Contains(row.Doorbhash))
                    {
                        row.RowStatus = "Duplicate";
                        duplicatedata.Add(row);
                        alldata.RemoveAt(i);
                    }
                }

                // ---- 7) required-field check; incomplete rows move to invaliddata ----
                    invaliddata = ExcelHelper.ExtractInvalidRows(alldata, reqObj.type);
                    validdata = alldata;
                // whatever is left in alldata is valid
                foreach (var row in alldata)
                    row.RowStatus = "Valid";


                // TODO next step: validate each row in alldata against masterData
                // (and against the AppUserID / TargetGeoUnitID scope), splitting rows into
                // validdata / invaliddata / duplicatedata.
                respObj.Duplicate = duplicatedata;
                respObj.Valid = validdata;
                respObj.Invalid = invaliddata;
                respObj.Status = "Success";
                respObj.Message = alldata.Count + " rows read from excel.";
            }
            catch (Exception e)
            {
                respObj.Status = "Failed";
                respObj.Message = "Operation failed - " + e.Message;
            }
            return respObj;
        }



        public SaveSwayamsevakAppPagesResponse ChangeEventStatusForSwayamsevak(ChangeEventStatusForSwayamsevakRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveSwayamsevakAppPagesResponse respObj = new SaveSwayamsevakAppPagesResponse();
            try
            {
                DALwcf.ChangeEventStatusForSwayamsevak(reqObj);

                respObj.Message = "Saved Successfully";
                respObj.Status = "200";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "403";
            }

            return respObj;
        }


        public GetEventStatusForAllSwayamsevakResponse GetEventStatusForAllSwayamsevak(GetEventStatusForAllSwayamsevakRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            GetEventStatusForAllSwayamsevakResponse respObj = new GetEventStatusForAllSwayamsevakResponse();
            try
            {
                respObj = DALwcf.GetEventStatusForAllSwayamsevak(reqObj);

                respObj.Message = "Shaakhaa Vrutta List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public DeleteSwayamsevakDataForAppResponse DublicateEvent(DublicateEventRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteSwayamsevakDataForAppResponse respObj = new DeleteSwayamsevakDataForAppResponse();
            try
            {
                respObj = DALwcf.DublicateEvent(reqObj);                 
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }


        #region shaakha pustika

        public DeleteSwayamsevakDataForAppResponse createupdateshaakhapustika(createupdateshaakhapustikaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteSwayamsevakDataForAppResponse respObj = new DeleteSwayamsevakDataForAppResponse();
            try
            {
                string savedFileName = "";
                string uploadsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "shaakhapustika");
                 
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                if (!string.IsNullOrEmpty(reqObj.filebase64))
                {
                    string base64Data = reqObj.filebase64;

                    // If UI sends:
                    // data:video/mp4;base64,AAAA....
                    if (base64Data.Contains(","))
                    {
                        base64Data = base64Data.Substring(base64Data.IndexOf(",") + 1);
                    }

                    byte[] fileBytes = Convert.FromBase64String(base64Data);

                    // Don't blindly trust filename from UI
                    string extension = ".mp4";

                    savedFileName = Guid.NewGuid().ToString("N") + extension;

                    string filePath = Path.Combine(uploadsFolder, savedFileName);

                    File.WriteAllBytes(filePath, fileBytes);

                    // Store this path in DB
                    reqObj.filepath = "Files/shaakhapustika/" + savedFileName;
                }

                if (!string.IsNullOrEmpty(reqObj.anyabase64))
                {
                    string base64Data = reqObj.anyabase64;
                    string extension = ".dat"; // Safe fallback default if no prefix is found

                    // Check for the Data URL prefix (e.g., "data:video/mp4;base64,")
                    if (base64Data.Contains(","))
                    {
                        // 1. Extract the mime type part (e.g., "video/mp4")
                        string header = base64Data.Substring(0, base64Data.IndexOf(","));

                        // 2. Clean the string to isolate the mime type
                        if (header.Contains("/") && header.Contains(";"))
                        {
                            int startIdx = header.IndexOf("/") + 1;
                            int endIdx = header.IndexOf(";");

                            if (endIdx > startIdx)
                            {
                                // Extracts "mp4", "png", "pdf", etc.
                                string detectedType = header.Substring(startIdx, endIdx - startIdx);
                                extension = "." + detectedType;
                            }
                        }

                        // 3. Strip the prefix to get pure Base64 data
                        base64Data = base64Data.Substring(base64Data.IndexOf(",") + 1);
                    }

                    byte[] fileBytes = Convert.FromBase64String(base64Data);

                    // Generate unique name with the dynamically detected extension
                    savedFileName = Guid.NewGuid().ToString("N") + extension;

                    string filePath = Path.Combine(uploadsFolder, savedFileName);

                    File.WriteAllBytes(filePath, fileBytes);

                    // Store this path in DB
                    reqObj.anyapath = "Files/shaakhapustika/" + savedFileName;
                }



                respObj = DALwcf.createupdateshaakhapustika(reqObj);
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }


        public getshaakhapustikaResponse getshaakhapustikalist(getshaakhapustikalistRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getshaakhapustikaResponse respObj = new getshaakhapustikaResponse();
            try
            {
                respObj = DALwcf.getshaakhapustikalist(reqObj);
                respObj.Message = "List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }


        public getshaakhapustikabyidlistResponse getshaakhapustikabyid(abc reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getshaakhapustikabyidlistResponse respObj = new getshaakhapustikabyidlistResponse();
            try
            {
                respObj = DALwcf.getshaakhapustikabyid(reqObj);
                respObj.Message = "List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        #endregion


        #region Offlinedata

        public offlineshaakhapustikaResponse offlineuserdatasync(offlineshaakhapustikaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            offlineshaakhapustikaResponse respObj = new offlineshaakhapustikaResponse();
            try
            {
                respObj = DALwcf.offlineuserdatasync(reqObj);
                respObj.Message = "List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public getofflineshaakhapustikathismonthResponse getofflineshaakhapustikathismonth(offlineshaakhapustikaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getofflineshaakhapustikathismonthResponse respObj = new getofflineshaakhapustikathismonthResponse();
            try
            {
                respObj = DALwcf.getofflineshaakhapustikathismonth(reqObj);
                respObj.Message = "List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public syncshaaandvistarvruttadataResponse syncshaaandvistarvruttadata(syncshaaandvistarvruttadataRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            syncshaaandvistarvruttadataResponse respObj = new syncshaaandvistarvruttadataResponse();
            try
            {
                respObj = DALwcf.syncshaaandvistarvruttadata(reqObj);
                respObj.Message = "List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        #endregion

        #region downloadexcel
        public edownloadResponse sevavastiexceldownload(edownloadRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            edownloadResponse respObj = new edownloadResponse();
            try
            {
                respObj = DALwcf.sevavastiexceldownload(reqObj);
                respObj.Message = "List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }
        #endregion


        #region sajjanshaktiAnyaprabhavilokam
        public getsajjanshaktiAnyaprabhavilokamResponse getsajjanshaktiAnyaprabhavilokam(edownloadRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getsajjanshaktiAnyaprabhavilokamResponse respObj = new getsajjanshaktiAnyaprabhavilokamResponse();
            try
            {
                respObj = DALwcf.getsajjanshaktiAnyaprabhavilokam(reqObj);
                respObj.Message = "List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }


        public SaveMyProfileAppDataResponse deletesajjanshaktiAnyaprabhavilokam(deletesajjanshaktiAnyaprabhavilokamRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            SaveMyProfileAppDataResponse respObj = new SaveMyProfileAppDataResponse();
            try
            {
                respObj = DALwcf.deletesajjanshaktiAnyaprabhavilokam(reqObj);
                respObj.Message = "List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }


        public saveabhiyaan updatesajjanshaktibyid(updatesajjan reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                respObj = DALwcf.updatesajjanshaktibyid(reqObj); 
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }


        public saveabhiyaan updateAnyaprabhavilokambyid(updateAnyaprabhavilokam reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            saveabhiyaan respObj = new saveabhiyaan();
            try
            {
                respObj = DALwcf.updateAnyaprabhavilokambyid(reqObj); 
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }
        #endregion

        public checkuserstatusresp checkuserstatus(checkuserstatusRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            checkuserstatusresp respObj = new checkuserstatusresp();
            try
            {
                respObj = DALwcf.checkuserstatus(reqObj);
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public DeleteJoinRSSForAppResponse changeGeoForSajjanAnya(changeGeoForSajjanAnyaRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            DeleteJoinRSSForAppResponse respObj = new DeleteJoinRSSForAppResponse();
            try
            {
                DALwcf.changegeoforsajjananya(reqObj);

                respObj.Message = "Updated Successfully ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public checkmobilenoexitsResponse checkmobilenoexits(checkmobilenoexitsRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            checkmobilenoexitsResponse respObj = new checkmobilenoexitsResponse();
            try
            {
                respObj = DALwcf.checkmobilenoexits(reqObj);
                respObj.Message = "List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }

        public swayamsevaknivissthancountResponse swayamsevaknivissthancount(RefreshHomeScreenForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            swayamsevaknivissthancountResponse respObj = new swayamsevaknivissthancountResponse();
            try
            {
                respObj = DALwcf.swayamsevaknivissthancount(reqObj);
                respObj.Message = "List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }


        public RefreshHomeScreenForAppNamesResponse swayamsevaknivissthannames(RefreshHomeScreenNamesForAppRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");
            RefreshHomeScreenForAppNamesResponse respObj = new RefreshHomeScreenForAppNamesResponse();
            try
            {
                respObj = DALwcf.swayamsevaknivissthannames(reqObj); 
                respObj.Message = "Vasti Sarvekshan Report Returned";
                respObj.Status = "Success";
            }
            catch (Exception e)
            { 
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }
            return respObj;
        }

        public getsajjanshaktiAnyaprabhavilokamResponsebyid getsajjanshaktiAnyaprabhavilokambyid(efdownloadRequest reqObj)
        {
            SetResponseHttpStatus(HttpStatusCode.OK, "Success");

            getsajjanshaktiAnyaprabhavilokamResponsebyid respObj = new getsajjanshaktiAnyaprabhavilokamResponsebyid();
            try
            {
                respObj = DALwcf.getsajjanshaktiAnyaprabhavilokambyid(reqObj);
                respObj.Message = "List Returned ";
                respObj.Status = "Success";
            }
            catch (Exception e)
            {
                respObj.Message = "Operation failed - " + e.Message;
                respObj.Status = "Success";
            }

            return respObj;
        }
    }
}
