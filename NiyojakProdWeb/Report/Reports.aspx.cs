using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NiyojakProdWeb
{
    public partial class Reports : BaseClass
    {
        #region Event Handlers
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (UserDetails.Roles.Contains("Admin"))
                    {
                        PopulateDropDowns();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "CallMyFunction", "ChkLvl();", true);
                    }
                }
                if (UserDetails.Roles.Contains("Admin"))
                    divFilters.Visible = true;
                else
                    divFilters.Visible = false;


                ScriptManager scr = ScriptManager.GetCurrent(this.Page);
                scr.RegisterPostBackControl(btnVruttaSummary);
                scr.RegisterPostBackControl(btnVruttaComparativeSummary);
                scr.RegisterPostBackControl(btnAbhiyaanAttendance);
                scr.RegisterPostBackControl(btnSwayamsevakReport);
                scr.RegisterPostBackControl(btnVisheshVyakti);
                scr.RegisterPostBackControl(btnGeoUnits);
                scr.RegisterPostBackControl(btnVruttaDetailed);
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnSwayamsevakReport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetSwayamSevakDataByLevel();
                GenerateExcel(dt, "SwayamSevak Details");
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnVruttaComparativeSummary_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetVruttaComparativeDataByLevel();
                GenerateExcel(dt, "Abhiyaan Vrutta Comparative Details");
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnVruttaSummary_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetVruttaDataByLevel();
                GenerateExcel(dt, "Abhiyaan Vrutta Details");
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnAbhiyaanAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetAttendanceDataByLevel();
                GenerateExcel(dt, "Attendance Details");
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnVisheshVyakti_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetVisheshVyaktiDataByLevel();
                GenerateExcel(dt, "Vishesh Vyakti Details");
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnGeoUnits_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetGeoUnitsDataByLevel();
                GenerateExcel(dt, "GeoUnits Details");
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnVruttaDetailed_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetAbhiyaanVruttaDetailsByLevel();
                if (dt.Rows.Count > 0)
                {
                    string HeaderStyle = "style=\"font-size: 12px;text-align: center; vertical-align: middle;";
                    string SubStyle = "style=\"font-size: 11px;text-align: center; vertical-align: middle;\"";
                    string DataSty = "style=\"font-size: 11px;\"";

                    StringBuilder sb = new StringBuilder();
                    StringBuilder sb1 = new StringBuilder();
                    sb.Append("<html><head><style>table,td {border:thin solid black;}</style></head><body><br/><br/><br/>");
                    sb.Append("<table width=\"100%\"><tr>");
                    sb.Append("<td rowspan=10 colspan=3 " + " " + HeaderStyle + "\"><img src=\"https://soft-iq.com/sadyasthiti" + UserDetails.LogoFilePath.Substring(1) + "\" alt=\"Org Logo\" width=\"150\" height=\"150\"></td>");
                    sb.Append("<tr><td " + " " + HeaderStyle + "\"><b>Abhiyaan Vrutta Details</b></td></tr>");
                    if (UserDetails.Roles.Contains("Admin"))
                    {
                        sb.Append("<tr><td " + " " + HeaderStyle + "\"><b>Filter:</b></td></tr>" +
                              "<tr><td " + " " + HeaderStyle + "\"><b>Vibhaag : " + ddlVibhaag.SelectedItem.Text + "</b></td></tr>");
                        sb.Append(hdnBhaagName.Value.Trim() == "" ? "" : "<tr><td " + " " + HeaderStyle + "\"><b>Bhaag: " + hdnBhaagName.Value + "</b></td></tr>");
                        sb.Append(hdnShaharName.Value.Trim() == "" ? "" : "<tr><td " + " " + HeaderStyle + "\"><b>Shahar: " + hdnShaharName.Value + "</b></td></tr>");
                        sb.Append(hdnNagarName.Value.Trim() == "" ? "" : "<tr><td " + " " + HeaderStyle + "\"><b>Nagar: " + hdnNagarName.Value + "</b></td>");
                        sb.Append(hdnMandalName.Value.Trim() == "" ? "" : "<tr><td " + " " + HeaderStyle + "\"><b>Mandal: " + hdnMandalName.Value + "</b></td></tr>");
                        sb.Append(hdnGraamName.Value.Trim() == "" ? "" : "<tr><td " + " " + HeaderStyle + "\"><b>Graam: " + hdnGraamName.Value + "</b></td></tr>");
                        sb.Append(hdnVastiName.Value.Trim() == "" ? "" : "<tr><td " + " " + HeaderStyle + "\"><b>Vasti: " + hdnVastiName.Value + "</b></td></tr>");
                    }
                    else
                    {
                        sb.Append("<tr><td " + " " + HeaderStyle + "\"><b>Filter:</b></td></tr>" +
                              "<tr><td " + " " + HeaderStyle + "\"><b>" + UserDetails.DaayitvaLevelName + " : " + UserDetails.DaayitvaGeoUnitName + "</b></td></tr>");
                    }
                    sb.Append("</table>");
                    sb.Append("<table width=\"100%\"><tr>");
                    sb.Append("<td rowspan=2 " + " " + HeaderStyle + "\"><b>MahaNagar</b></td>");
                    sb.Append("<td rowspan=2 " + " " + HeaderStyle + "\"><b>Vibhaag</b></td>");
                    sb.Append("<td rowspan=2 " + " " + HeaderStyle + "\"><b>Bhaag</b></td>");
                    sb.Append("<td rowspan=2 " + " " + HeaderStyle + "\"><b>Nagar</b></td>");
                    sb.Append("<td rowspan=2 " + " " + HeaderStyle + "\"><b>Shahar</b></td>");
                    sb.Append("<td rowspan=2 " + " " + HeaderStyle + "\"><b>Mandal</b></td>");
                    sb.Append("<td rowspan=2 " + " " + HeaderStyle + "\"><b>Vasti/Graam</b></td>");
                    sb.Append("<td rowspan=2 " + " " + HeaderStyle + "\"><b>Total Sankalan</b></td>");
                    sb.Append("<td rowspan=2 " + " " + HeaderStyle + "\"><b>Total Samparkit Homes</b></td>");
                    for (DateTime date = new DateTime(2021, 01, 15); date <= new DateTime(2021, 02, 15); date = date.AddDays(1))
                    {
                        sb.Append("<td colspan=11 " + " " + HeaderStyle + "\"><b>" + date.ToString("dd-MMM-yyyy") + "</b></td>");
                        sb1.Append("<td " + " " + SubStyle + "\"><b>Samparkit Homes Count</b></td>");
                        sb1.Append("<td " + " " + SubStyle + "\"><b>Men</b></td>");
                        sb1.Append("<td " + " " + SubStyle + "\"><b>Women</b></td>");
                        sb1.Append("<td " + " " + SubStyle + "\"><b>₹ 10</b></td>");
                        sb1.Append("<td " + " " + SubStyle + "\"><b>₹ 100</b></td>");
                        sb1.Append("<td " + " " + SubStyle + "\"><b>₹ 1000</b></td>");
                        sb1.Append("<td " + " " + SubStyle + "\"><b>Coupon Cash Total</b></td>");
                        sb1.Append("<td " + " " + SubStyle + "\"><b>Rcpt Count: Cash/Chq./Total</b></td>");
                        sb1.Append("<td " + " " + SubStyle + "\"><b>Cash In Receipt</b></td>");
                        sb1.Append("<td " + " " + SubStyle + "\"><b>Cheque Amount</b></td>");
                        sb1.Append("<td " + " " + SubStyle + "\"><b>Sankalan</b></td>");
                    }
                    sb.Append("</tr>");
                    sb.Append("<tr>" + sb1.ToString() + "</tr>");

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        sb.Append("<tr><td " + " " + DataSty + "\">" + dt.Rows[i]["MahaNagar"].ToString() + "</td>");
                        sb.Append("<td " + " " + DataSty + "\">" + dt.Rows[i]["Vibhaag"].ToString() + "</td>");
                        sb.Append("<td " + " " + DataSty + "\">" + dt.Rows[i]["Bhaag"].ToString() + "</td>");
                        sb.Append("<td " + " " + DataSty + "\">" + dt.Rows[i]["Nagar"].ToString() + "</td>");
                        sb.Append("<td " + " " + DataSty + "\">" + dt.Rows[i]["Shahar"].ToString() + "</td>");
                        sb.Append("<td " + " " + DataSty + "\">" + dt.Rows[i]["Mandal"].ToString() + "</td>");
                        sb.Append("<td " + " " + DataSty + "\">" + dt.Rows[i]["Vasti/Graam"].ToString() + "</td>");
                        sb.Append("<td " + " " + DataSty + "\">" + dt.Rows[i]["Total"].ToString() + "</td>");
                        sb.Append("<td " + " " + DataSty + "\">" + dt.Rows[i]["Samparkit Homes Count"].ToString() + "</td>");
                        for (DateTime date = new DateTime(2021, 01, 15); date <= new DateTime(2021, 02, 15); date = date.AddDays(1))
                        {
                            string colName = date.ToString("dd-MMM-yyyy");
                            String value = dt.Rows[i][colName].ToString();
                            if (value == "-")
                            {
                                sb.Append("<td " + " " + DataSty + "\">-</td>" + "<td " + " " + DataSty + "\">-</td>" +
                                          "<td " + " " + DataSty + "\">-</td>" + "<td " + " " + DataSty + "\">-</td>" +
                                          "<td " + " " + DataSty + "\">-</td>" + "<td " + " " + DataSty + "\">-</td>" +
                                          "<td " + " " + DataSty + "\">-</td>" + "<td " + " " + DataSty + "\">-</td>" +
                                          "<td " + " " + DataSty + "\">-</td>" + "<td " + " " + DataSty + "\">-</td>" +
                                          "<td " + " " + DataSty + "\">-</td>");
                            }
                            else
                            {
                                var data = value.Split('~');
                                sb.Append("<td " + " " + DataSty + "\">" + data[0] + "</td>");
                                sb.Append("<td " + " " + DataSty + "\">" + data[1] + "</td>");
                                sb.Append("<td " + " " + DataSty + "\">" + data[2] + "</td>");
                                sb.Append("<td " + " " + DataSty + "\">" + data[3] + "</td>");
                                sb.Append("<td " + " " + DataSty + "\">" + data[4] + "</td>");
                                sb.Append("<td " + " " + DataSty + "\">" + data[5] + "</td>");
                                sb.Append("<td " + " " + DataSty + "\">" + data[6] + "</td>");
                                sb.Append("<td " + " " + DataSty + "\">" + data[7] + "</td>");
                                sb.Append("<td " + " " + DataSty + "\">" + data[8] + "</td>");
                                sb.Append("<td " + " " + DataSty + "\">" + data[9] + "</td>");
                                sb.Append("<td " + " " + DataSty + "\">" + data[10] + "</td>");
                            }
                        }
                        sb.Append("</tr>");
                    }

                    sb.Append("</table></body></html>");


                    Response.Clear();
                    Response.Buffer = true;
                    Response.AddHeader("content-disposition", "attachment;filename="+UserDetails.UserID.ToString()+"_AbhiyaanVruttaDetails_" + DateTime.Now.ToString("ddmmyyyyhhmmss") + ".xls");
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.ms-excel";
                    Response.Output.Write(sb.ToString());
                    Response.Flush();
                    Response.End();
                }
                else
                {
                    ErrorMessage = "No Data Found";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }
        #endregion

        #region Methods
        protected void PopulateDropDowns()
        {
            ddlVibhaag.Items.Clear();
            ddlVibhaag.AppendDataBoundItems = true;
            ddlVibhaag.Items.Add(new ListItem("Select", "0"));
            ddlVibhaag.DataSource = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, LevelName: "Vibhaag", isActive: true); ;
            ddlVibhaag.DataTextField = "GeoUnitName";
            ddlVibhaag.DataValueField = "GeoUnitID";
            ddlVibhaag.DataBind();
        }

        protected DataTable GetSwayamSevakDataByLevel()
        {
            DataTable dt = new DataTable();
            int GeoUnitID = 0;
            string LevelName = "";
            if (UserDetails.Roles.Contains("Admin"))
            {
                if (hdnVasti.Value != null && hdnVasti.Value != "0")
                {
                    GeoUnitID = Convert.ToInt32(hdnVasti.Value);
                    LevelName = "Vasti";
                }
                else if (hdnGraam.Value != null && hdnGraam.Value != "0")
                {
                    GeoUnitID = Convert.ToInt32(hdnGraam.Value);
                    LevelName = "Graam";
                }
                else if (hdnMandal.Value != null && hdnMandal.Value != "0")
                {
                    GeoUnitID = Convert.ToInt32(hdnMandal.Value);
                    LevelName = "Mandal";
                }
                else if (hdnNagar.Value != null && hdnNagar.Value != "0")
                {
                    GeoUnitID = Convert.ToInt32(hdnNagar.Value);
                    LevelName = "Nagar";
                }
                else if (hdnShahar.Value != null && hdnShahar.Value != "0")
                {
                    GeoUnitID = Convert.ToInt32(hdnShahar.Value);
                    LevelName = "Shahar";
                }
                else if (hdnBhaag.Value != null && hdnBhaag.Value != "0")
                {
                    GeoUnitID = Convert.ToInt32(hdnBhaag.Value);
                    LevelName = "Bhaag";
                }
                else if (ddlVibhaag.SelectedValue != null && ddlVibhaag.SelectedValue != "0")
                {
                    GeoUnitID = Convert.ToInt32(ddlVibhaag.SelectedValue);
                    LevelName = "Vibhaag";
                }
            }
            else
            {
                GeoUnitID = UserDetails.DaayitvaGeoUnitID;
                LevelName = UserDetails.DaayitvaLevelName;
            }

            if (GeoUnitID > 0)
                dt = ReportDAL.GetSwayamsevaksForWebReport(LevelName, Convert.ToInt32(GeoUnitID), UserDetails.PraantID);

            return dt;
        }

        protected DataTable GetVruttaComparativeDataByLevel()
        {
            DataTable dt = new DataTable();
            int GeoUnitID = 0;
            if (UserDetails.Roles.Contains("Admin"))
            {
                if (hdnVasti.Value != null && hdnVasti.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnVasti.Value);
                else if (hdnGraam.Value != null && hdnGraam.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnGraam.Value);
                else if (hdnMandal.Value != null && hdnMandal.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnMandal.Value);
                else if (hdnNagar.Value != null && hdnNagar.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnNagar.Value);
                else if (hdnShahar.Value != null && hdnShahar.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnShahar.Value);
                else if (hdnBhaag.Value != null && hdnBhaag.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnBhaag.Value);
                else if (ddlVibhaag.SelectedValue != null && ddlVibhaag.SelectedValue != "0")
                    GeoUnitID = Convert.ToInt32(ddlVibhaag.SelectedValue);
            }
            else
                GeoUnitID = UserDetails.DaayitvaGeoUnitID;

            if (GeoUnitID > 0)
                dt = ReportDAL.GetAbhiyaanVruttaSummaryByGeoUnitForWeb(GeoUnitID: GeoUnitID);

            return dt;
        }

        protected DataTable GetVruttaDataByLevel()
        {
            DataTable dt = new DataTable();
            int GeoUnitID = 0;
            if (UserDetails.Roles.Contains("Admin"))
            {
                if (hdnVasti.Value != null && hdnVasti.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnVasti.Value);
                else if (hdnGraam.Value != null && hdnGraam.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnGraam.Value);
                else if (hdnMandal.Value != null && hdnMandal.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnMandal.Value);
                else if (hdnNagar.Value != null && hdnNagar.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnNagar.Value);
                else if (hdnShahar.Value != null && hdnShahar.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnShahar.Value);
                else if (hdnBhaag.Value != null && hdnBhaag.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnBhaag.Value);
                else if (ddlVibhaag.SelectedValue != null && ddlVibhaag.SelectedValue != "0")
                    GeoUnitID = Convert.ToInt32(ddlVibhaag.SelectedValue);
            }
            else
                GeoUnitID = UserDetails.DaayitvaGeoUnitID;

            if (GeoUnitID > 0)
                dt = ReportDAL.GetAbhiyaanVruttaByGeoUnitForWeb(GeoUnitID: GeoUnitID);

            return dt;
        }

        protected DataTable GetAttendanceDataByLevel()
        {
            DataTable dt = new DataTable();
            int GeoUnitID = 0;
            if (UserDetails.Roles.Contains("Admin"))
            {
                if (hdnVasti.Value != null && hdnVasti.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnVasti.Value);
                else if (hdnGraam.Value != null && hdnGraam.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnGraam.Value);
                else if (hdnMandal.Value != null && hdnMandal.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnMandal.Value);
                else if (hdnNagar.Value != null && hdnNagar.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnNagar.Value);
                else if (hdnShahar.Value != null && hdnShahar.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnShahar.Value);
                else if (hdnBhaag.Value != null && hdnBhaag.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnBhaag.Value);
                else if (ddlVibhaag.SelectedValue != null && ddlVibhaag.SelectedValue != "0")
                    GeoUnitID = Convert.ToInt32(ddlVibhaag.SelectedValue);
            }
            else
                GeoUnitID = UserDetails.DaayitvaGeoUnitID;

            if (GeoUnitID > 0)
                dt = ReportDAL.GetAbhiyaanAttendanceGridForWeb(GeoUnitID: GeoUnitID);

            return dt;
        }

        protected DataTable GetVisheshVyaktiDataByLevel()
        {
            DataTable dt = new DataTable();
            int GeoUnitID = 0;
            if (UserDetails.Roles.Contains("Admin"))
            {
                if (hdnVasti.Value != null && hdnVasti.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnVasti.Value);
                else if (hdnGraam.Value != null && hdnGraam.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnGraam.Value);
                else if (hdnMandal.Value != null && hdnMandal.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnMandal.Value);
                else if (hdnNagar.Value != null && hdnNagar.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnNagar.Value);
                else if (hdnShahar.Value != null && hdnShahar.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnShahar.Value);
                else if (hdnBhaag.Value != null && hdnBhaag.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnBhaag.Value);
                else if (ddlVibhaag.SelectedValue != null && ddlVibhaag.SelectedValue != "0")
                    GeoUnitID = Convert.ToInt32(ddlVibhaag.SelectedValue);
            }
            else
                GeoUnitID = UserDetails.DaayitvaGeoUnitID;

            if (GeoUnitID > 0)
                dt = ReportDAL.GetVisheshVyaktiGridForWeb(GeoUnitID: GeoUnitID);

            return dt;
        }

        protected DataTable GetGeoUnitsDataByLevel()
        {
            DataTable dt = new DataTable();
            int GeoUnitID = 0;
            if (UserDetails.Roles.Contains("Admin"))
            {
                if (hdnVasti.Value != null && hdnVasti.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnVasti.Value);
                else if (hdnGraam.Value != null && hdnGraam.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnGraam.Value);
                else if (hdnMandal.Value != null && hdnMandal.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnMandal.Value);
                else if (hdnNagar.Value != null && hdnNagar.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnNagar.Value);
                else if (hdnShahar.Value != null && hdnShahar.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnShahar.Value);
                else if (hdnBhaag.Value != null && hdnBhaag.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnBhaag.Value);
                else if (ddlVibhaag.SelectedValue != null && ddlVibhaag.SelectedValue != "0")
                    GeoUnitID = Convert.ToInt32(ddlVibhaag.SelectedValue);
            }
            else
                GeoUnitID = UserDetails.DaayitvaGeoUnitID;

            if (GeoUnitID > 0)
                dt = ReportDAL.GetGeoUnitsReportForWeb(GeoUnitID: GeoUnitID);

            return dt;
        }

        protected DataTable GetAbhiyaanVruttaDetailsByLevel()
        {
            DataTable dt = new DataTable();
            int GeoUnitID = 0;
            if (UserDetails.Roles.Contains("Admin"))
            {
                if (hdnVasti.Value != null && hdnVasti.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnVasti.Value);
                else if (hdnGraam.Value != null && hdnGraam.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnGraam.Value);
                else if (hdnMandal.Value != null && hdnMandal.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnMandal.Value);
                else if (hdnNagar.Value != null && hdnNagar.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnNagar.Value);
                else if (hdnShahar.Value != null && hdnShahar.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnShahar.Value);
                else if (hdnBhaag.Value != null && hdnBhaag.Value != "0")
                    GeoUnitID = Convert.ToInt32(hdnBhaag.Value);
                else if (ddlVibhaag.SelectedValue != null && ddlVibhaag.SelectedValue != "0")
                    GeoUnitID = Convert.ToInt32(ddlVibhaag.SelectedValue);
            }
            else
                GeoUnitID = UserDetails.DaayitvaGeoUnitID;

            if (GeoUnitID > 0)
                dt = ReportDAL.GetVruttaDetailedReportForWeb(GeoUnitID: GeoUnitID, PraantID: UserDetails.PraantID);

            return dt;
        }

        protected void GenerateExcel(DataTable dt, string FileName)
        {
            StringBuilder sb;
            if (dt.Rows.Count > 0)
            {
                if (UserDetails.Roles.Contains("Admin"))
                {
                    sb = new StringBuilder("Vibhaag : " + ddlVibhaag.SelectedItem.Text + "|");
                    sb.Append(hdnBhaagName.Value.Trim() == "" ? "" : "Bhaag: " + hdnBhaagName.Value + "|");
                    sb.Append(hdnShaharName.Value.Trim() == "" ? "" : "Shahar: " + hdnShaharName.Value + "|");
                    sb.Append(hdnNagarName.Value.Trim() == "" ? "" : "Nagar: " + hdnNagarName.Value + "|");
                    sb.Append(hdnMandalName.Value.Trim() == "" ? "" : "Mandal: " + hdnMandalName.Value + "|");
                    sb.Append(hdnGraamName.Value.Trim() == "" ? "" : "Graam: " + hdnGraamName.Value + "|");
                    sb.Append(hdnVastiName.Value.Trim() == "" ? "" : "Vasti: " + hdnVastiName.Value + "|");
                }
                else
                    sb = new StringBuilder(UserDetails.DaayitvaLevelName + " : " + UserDetails.DaayitvaGeoUnitName + "|");

                Export(FileName, FileName, dt, false, sb.ToString(), UserDetails.FullName + " (" + UserDetails.UserName + ")");
            }
            else
            {
                ErrorMessage = "No Data Found";
            }

            if (UserDetails.Roles.Contains("Admin"))
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CallMyFunction", "ChkLvl();", true);
        }

        protected void Export(string fileName, string sitemapPath, DataTable dt, bool isEditable, string filterCriteria, string sheetName)
        {
            CommonUtils.ExportToExcel(fileName, sitemapPath, dt, true, filterCriteria, sheetName);
        }


        #endregion


    }
}