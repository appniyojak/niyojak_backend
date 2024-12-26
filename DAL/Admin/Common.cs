using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
//using MySql.Data.MySqlClient;
using System.Configuration;
using BAL;
using System.Net;
using System.Globalization;
using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json;
using System.IO;

namespace DAL
{
    public class Common
    {
        #region Properties

        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["NiyojakProdDBConn"].ToString(); }
        }

        public static string DBName
        {
            get
            {
                //return new MySqlConnectionStringBuilder(ConnectionString).Database;
                return new SqlConnectionStringBuilder(ConnectionString).DataSource;
            }
        }

        #endregion


        public static decimal EmployeePFPercentage { get { return Convert.ToDecimal(ConfigurationManager.AppSettings["EmployeePFPercentage"]); } }

        public static decimal EmployeeESICPercentage { get { return Convert.ToDecimal(ConfigurationManager.AppSettings["EmployeeESICPercentage"]); } }

        public static decimal EmployeePFCAP { get { return Convert.ToDecimal(ConfigurationManager.AppSettings["EmployeePFCAP"]); } }

        public static string CurDate
        {
            get
            {
                TimeZoneInfo India_Standard_Time = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                DateTime dateTime_Indian = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, India_Standard_Time);
                return dateTime_Indian.ToString("yyyy-MM-dd");
            }
        }

        #region Send SMS
        /// <summary>
        /// This Method provides facility to send Transactional SMS 
        /// </summary>
        /// <param name="">To know the SMS Service Provider Details like UserID, Password etc.</param>
        /// <param name="toMobileNo">Comma Separated Mobile nos with ISDCode e.g.919833486870,919819062701</param>
        /// <param name="smsText">SMS Text to be sent</param>
        //public static void SendSMSTr(string toMobileNo, string smsText)
        //{
        //    //OrganizationMasterBAL org = OrganizationMasterDAL.GetOrganizations(, null, PageSize: 1)[0];
        //    if (org.SMSServiceProviderID == 0)
        //        return;

        //    switch (org.SMSServiceProviderName)
        //    {
        //        case "BusinessSMS":
        //            BSWS.BSWSSoapClient SMSGateWay = new BSWS.BSWSSoapClient();
        //            SMSGateWay.SubmitSMS(org.SMSUserName, org.SMSPassword, toMobileNo.Trim(), smsText.Trim(), "", 1, org.SMSSenderCode, "");
        //            break;
        //        case "SwarajInfotech":
        //            string smsServiceURL = org.SMSServiceURL.Replace("@mobileno", toMobileNo.Trim()).Replace("@message",smsText.Trim().Replace(" ","%20"));

        //            SwarajInfotechSMSResponse responseObj = new SwarajInfotechSMSResponse();
        //            //Sending Request to API "SMSServiceURL"
        //            using (WebClient client = new WebClient())
        //            {
        //                client.Credentials = CredentialCache.DefaultCredentials;
        //                string responseJson = client.DownloadString(smsServiceURL);

        //                responseObj = JsonConvert.DeserializeObject<SwarajInfotechSMSResponse>(responseJson);
        //            }
        //            if (responseObj.ErrorMessage.Equals("Success"))
        //            {

        //            }
        //            break;
        //    }
        //}
        #endregion


        #region FormatCurrency
        public static string GetCommaSeparatedAmount(string amount)
        {
            string FormatedString = "";
            if (amount != "" && amount != null)
            {
                decimal parsed = decimal.Parse(amount, CultureInfo.InvariantCulture);
                CultureInfo hindi = new CultureInfo("hi-IN");
                FormatedString = string.Format(hindi, "{0:c}", parsed);
            }
            else
            {
                FormatedString = "0";
            }

            return FormatedString;
        }
        #endregion

        #region Method for Converting Numbers to Words
        public static string NumberToWord(int number)
        {
            int flag = 0; int lflag = 0;

            string words = String.Empty;

            string[] places = { "Ones", "Ten", "Hundred", "Thousand", "Ten Thousand", "Lakh", "Ten lakh", "Crore", "Ten Crore", "Billon" };

            string rawnumber = number.ToString();

            char[] a = rawnumber.ToCharArray();

            Array.Reverse(a);

            if (a.Length >= 2)
            {
                for (int i = a.Length - 1; i >= 0; i--)
                {
                    if (i % 2 == 0 && i > 2)
                    {
                        if (int.Parse(a[i].ToString()) > 1)
                        {
                            if (int.Parse(a[i - 1].ToString()) == 0)
                            {
                                words = words + getNumberStringty(int.Parse(a[i].ToString())) + " " + places[i - 1] + " ";
                            }
                            else
                            {
                                words = words + getNumberStringty(int.Parse(a[i].ToString())) + " ";
                            }
                        }

                        else if (int.Parse(a[i].ToString()) == 1)
                        {
                            if (int.Parse(a[i - 1].ToString()) == 0)
                            {
                                words = words + "Ten" + " ";
                            }
                            else
                            {
                                words = words + getNumberStringteen(int.Parse(a[i - 1].ToString())) + " ";
                            }

                            flag = 1;
                        }
                    }
                    else
                    {
                        if (i == 1 || i == 0)
                        {
                            if (int.Parse(a[i].ToString()) > 1)
                            {
                                words = words + getNumberStringty(int.Parse(a[i].ToString())) + " " + getNumberString(int.Parse(a[0].ToString())) + " ";
                                break;
                            }
                            else if (int.Parse(a[i].ToString()) == 1)
                            {
                                if (int.Parse(a[i - 1].ToString()) == 0)
                                {
                                    words = words + "Ten" + " ";
                                }
                                else
                                {
                                    words = words + getNumberStringteen(int.Parse(a[i - 1].ToString())) + " ";
                                }
                                break;
                            }

                            else if (int.Parse(a[i - 1].ToString()) != 0)
                            {
                                words = words + getNumberString(int.Parse(a[i - 1].ToString())) + " ";
                                break;
                            }
                            else
                            {
                                break;
                            }
                        }

                        else
                        {
                            if (flag == 0)
                            {
                                for (int l = i; l >= 0; l--)
                                {
                                    if (int.Parse(a[l].ToString()) != 0)
                                    {
                                        lflag = 1;
                                    }
                                }

                                if (lflag == 1 && int.Parse(a[i].ToString()) != 0)
                                {
                                    words = words + getNumberString(int.Parse(a[i].ToString())) + " " + places[i] + " ";
                                    lflag = 0;
                                }
                                else if (lflag == 0)
                                {
                                    lflag = 0;
                                    break;
                                }
                            }
                            else
                            {
                                words = words + " " + places[i] + " ";
                                flag = 0;
                            }
                        }
                    }
                }
            }
            else
            {
                words = getNumberString(int.Parse(a[0].ToString()));
            }

            return words.Trim() + " Only";

        }

        static string getNumberString(int num)
        {
            string Word = String.Empty;

            switch (num)
            {
                case 1:
                    Word = "One";
                    break;
                case 2:
                    Word = "Two";
                    break;
                case 3:
                    Word = "Three";
                    break;
                case 4:
                    Word = "Four";
                    break;
                case 5:
                    Word = "Five";
                    break;
                case 6:
                    Word = "Six";
                    break;
                case 7:
                    Word = "Seven";
                    break;
                case 8:
                    Word = "Eight";
                    break;
                case 9:
                    Word = "Nine";
                    break;
            }

            return Word;
        }

        static string getNumberStringty(int num)
        {

            string Word = String.Empty;

            switch (num)
            {
                case 2:
                    Word = "Twenty";
                    break;
                case 3:
                    Word = "Thirty";
                    break;
                case 4:
                    Word = "Fourty";
                    break;
                case 5:
                    Word = "Fifty";
                    break;
                case 6:
                    Word = "Sixty";
                    break;
                case 7:
                    Word = "Seventy";
                    break;
                case 8:
                    Word = "Eighty";
                    break;
                case 9:
                    Word = "Ninety";
                    break;
            }
            return Word;
        }

        static string getNumberStringteen(int num)
        {

            string Word = String.Empty;

            switch (num)
            {
                case 1:
                    Word = "Eleven";
                    break;
                case 2:
                    Word = "Tewlve";
                    break;
                case 3:
                    Word = "Thirteen";
                    break;
                case 4:
                    Word = "Fourteen";
                    break;
                case 5:
                    Word = "Fifteen";
                    break;
                case 6:
                    Word = "Sixteen";
                    break;
                case 7:
                    Word = "Seventeen";
                    break;
                case 8:
                    Word = "Eighteen";
                    break;
                case 9:
                    Word = "Nineteen";
                    break;
            }
            return Word;
        }
        #endregion

        public void getsetnotificationdata(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    string DeviceID = dt.Rows[i]["devicekey"].ToString();
                    string MsgTitle = dt.Rows[i]["msgtitle"].ToString();
                    string msgtxt = dt.Rows[i]["msgtext"].ToString();
                    string refid = dt.Rows[i]["refid"].ToString();
                    string activity = dt.Rows[i]["activity"].ToString();
                    string MsgID = dt.Rows[i]["msgid"].ToString();
                   

                    PushAndroidNotification(DeviceID, MsgTitle, msgtxt, refid, activity,  MsgID);
                     
                }
            }
        }


        public string PushAndroidNotification(string deviceToken, string messageTitle, string messageBody, string refid, string activity, string msgid)
        {
            try
            {

                var dataMessage = new
                {
                    title = messageTitle,
                    body = messageBody,
                    action = activity,
                    action_id = refid,
                    current_datetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    android_channel_id = "noti_push_app_2",
                    click_action = "FLUTTER_NOTIFICATION_CLICK",
                    action_click = activity
                };
                if (!string.IsNullOrEmpty(deviceToken))
                {
                    string url = "https://fcm.googleapis.com/v1/projects/niyojak-cdd79/messages:send"; // Update Firebase project URL
                    var payload = new
                    {
                        message = new
                        {
                            data = dataMessage,
                            notification = new
                            {
                                title = messageTitle,
                                body = messageBody
                            },
                            token = deviceToken,
                            android = new
                            {
                                notification = new
                                {
                                    channel_id = "noti_push_app_2"
                                }
                            },
                            apns = new
                            {
                                payload = new
                                {
                                    aps = new
                                    {
                                        content_available = true
                                    }
                                }
                            }
                        }
                    };
                    // Get the access token asynchronously
                    string accessToken = GetAccessTokenAsync();
                    string jsonPayload = JsonConvert.SerializeObject(payload);
                    var response = PostRequest(url, accessToken, jsonPayload);
                    if (!string.IsNullOrEmpty(response))
                    {
                        return "success";
                    }
                    else
                    {
                        return "error";
                    }
                }
                else
                {
                    Console.WriteLine("-------------token list is blank-----------------------");
                    return "error";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                return "error";
            }
        }


        public string GetAccessTokenAsync()
        {
            var credential = GoogleCredential.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "niyojak-cdd79-e5f93ad046b8.json"))
                .CreateScoped("https://www.googleapis.com/auth/firebase.messaging");
            var token = credential.UnderlyingCredential.GetAccessTokenForRequestAsync().GetAwaiter().GetResult();
            return token;
        }


        private static string PostRequest(string url, string accessToken, string jsonPayload)
        {
            try
            {
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "POST";
                httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer " + accessToken);
                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(jsonPayload);
                    streamWriter.Flush();
                    streamWriter.Close();
                }
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    return streamReader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.ToString());
                return "error";
            }
        }

    }

    #region SwarajInfotech SMS API Response Objects
    public class MessagePart
    {
        public string MsgId { get; set; }
        public int PartId { get; set; }
        public string Text { get; set; }
    }

    public class MessageData
    {
        public string Number { get; set; }
        public List<MessagePart> MessageParts { get; set; }
    }

    public class SwarajInfotechSMSResponse
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string JobId { get; set; }
        public List<MessageData> MessageData { get; set; }
    }
    #endregion
}
