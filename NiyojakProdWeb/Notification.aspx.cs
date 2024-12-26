using BAL;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NiyojakProdWeb
{
    public partial class Notification : BaseClass
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulateDropDowns();
                PopulateDetails();
                 
            }
        }

        protected void PopulateDetails()
        {
            DataTable dt = DaayitvaMasterDAL.GetDaayitvaMasterDetails((Int32)UserDetails.PraantID, null,null,true);
            if (dt.Rows.Count > 0)
            {
                ddlDaayitvaFor.Items.Clear();
                ddlDaayitvaFor.DataSource = dt;
                ddlDaayitvaFor.DataTextField = "DaayitvaName"; // Display name
                ddlDaayitvaFor.DataValueField = "DaayitvaForID"; // Value
                ddlDaayitvaFor.DataBind();

                // Optionally, add a default item
                ddlDaayitvaFor.Items.Insert(0, new ListItem("-- Select --", "0"));

            }
            else
                ErrorMessage = "Record not found";
        }

        protected void PopulateDropDowns()
        {
             
            ddlMahaNagar.Items.Clear();
            ddlMahaNagar.AppendDataBoundItems = true;
            ddlMahaNagar.Items.Add(new ListItem("Select", "0"));
            ddlMahaNagar.DataSource = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, LevelName: "Mahaanagar", isActive: true); 
            ddlMahaNagar.DataTextField = "GeoUnitName";
            ddlMahaNagar.DataValueField = "GeoUnitID";
            ddlMahaNagar.DataBind();
 

            PopulateVibhaagDropDown();
            PopulateBhaagDropDown(0);
            PopulateNagarDropDown(0);
            PopulateMandalDropDown(0);
            PopulateVastiDropDown(0);
            PopulateGramDropDown(0);
            PopulateSakhaDropDown(0,0);
        }

        protected void PopulateVibhaagDropDown(int? parentMahaNagarID = null)
        {
            ddlvibhag.Items.Clear();
            ddlvibhag.AppendDataBoundItems = true;
            ddlvibhag.Items.Add(new ListItem("Select", "0"));

            var data = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, ParentMahaanagarID: parentMahaNagarID, LevelName: "Vibhaag", isActive: true);
            ddlvibhag.DataSource = data;
            ddlvibhag.DataTextField = "GeoUnitName";
            ddlvibhag.DataValueField = "GeoUnitID";
            ddlvibhag.DataBind();
        }

        protected void PopulateBhaagDropDown(int? parentvibhagID = null)
        {
            ddlSearchBhaag.Items.Clear();
            ddlSearchBhaag.AppendDataBoundItems = true;
            ddlSearchBhaag.Items.Add(new ListItem("Select", "0"));

            var data = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, ParentVibhaagID: parentvibhagID, LevelName: "Bhaag", isActive: true);
            ddlSearchBhaag.DataSource = data;
            ddlSearchBhaag.DataTextField = "GeoUnitName";
            ddlSearchBhaag.DataValueField = "GeoUnitID";
            ddlSearchBhaag.DataBind();
        }

        protected void PopulateNagarDropDown(int? parentbhagID = null)
        {
            ddlSearchNagar.Items.Clear();
            ddlSearchNagar.AppendDataBoundItems = true;
            ddlSearchNagar.Items.Add(new ListItem("Select", "0"));

            var data = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, ParentBhaagID: parentbhagID, LevelName: "Nagar", isActive: true);
            ddlSearchNagar.DataSource = data;
            ddlSearchNagar.DataTextField = "GeoUnitName";
            ddlSearchNagar.DataValueField = "GeoUnitID";
            ddlSearchNagar.DataBind();
        }

        protected void PopulateMandalDropDown(int? parentNagarID = null)
        {
            ddlSearchMandal.Items.Clear();
            ddlSearchMandal.AppendDataBoundItems = true;
            ddlSearchMandal.Items.Add(new ListItem("Select", "0"));

            var data = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, ParentNagarID: parentNagarID, LevelName: "Mandal", isActive: true);
            ddlSearchMandal.DataSource = data;
            ddlSearchMandal.DataTextField = "GeoUnitName";
            ddlSearchMandal.DataValueField = "GeoUnitID";
            ddlSearchMandal.DataBind();
        }

        protected void PopulateVastiDropDown(int? parentNagarID = null)
        {
            ddlVasti.Items.Clear();
            ddlVasti.AppendDataBoundItems = true;
            ddlVasti.Items.Add(new ListItem("Select", "0"));

            var data = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, ParentNagarID: parentNagarID, LevelName: "Vasti", isActive: true);
            ddlVasti.DataSource = data;
            ddlVasti.DataTextField = "GeoUnitName";
            ddlVasti.DataValueField = "GeoUnitID";
            ddlVasti.DataBind();
        }

        protected void PopulateGramDropDown(int? parentMandalID = null)
        {
            ddlgram.Items.Clear();
            ddlgram.AppendDataBoundItems = true;
            ddlgram.Items.Add(new ListItem("Select", "0"));

            var data = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, ParentMandalID: parentMandalID, LevelName: "Graam", isActive: true);
            ddlgram.DataSource = data;
            ddlgram.DataTextField = "GeoUnitName";
            ddlgram.DataValueField = "GeoUnitID";
            ddlgram.DataBind();
        }

        protected void PopulateSakhaDropDown(int? vastid = null, int? gramid = null)
        {
            ddlShaakhaa.Items.Clear();
            ddlShaakhaa.AppendDataBoundItems = true;
            ddlShaakhaa.Items.Add(new ListItem("Select", "0"));
            var data = GeoUnitDAL.GetGeoUnitMasterDetails(PraantID: UserDetails.PraantID, ParentGraamID: gramid, ParentVastiID: vastid, LevelName: "Shaakhaa", isActive: true);
            ddlShaakhaa.DataSource = data;
            ddlShaakhaa.DataTextField = "GeoUnitName";
            ddlShaakhaa.DataValueField = "GeoUnitID";
            ddlShaakhaa.DataBind();
        }

        protected void ddlMahaNagar_SelectedIndexChanged(object sender, EventArgs e)
        {
            //int? id = int.TryParse(ddlMahaNagar.SelectedValue, out var parsedId) ? (int?)parsedId : null;
            int? id = int.Parse(ddlMahaNagar.SelectedValue);
            if (id == 0)
            {
                id = null;
                
            }
               
            PopulateVibhaagDropDown(id);
 
        }

        protected void ddlvibhag_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = int.Parse(ddlvibhag.SelectedValue);
            PopulateBhaagDropDown(id);
             
        }

        protected void ddlSearchBhaag_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = int.Parse(ddlSearchBhaag.SelectedValue);
            PopulateNagarDropDown(id);
             
        }

        protected void ddlSearchNagar_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = int.Parse(ddlSearchNagar.SelectedValue);
            PopulateMandalDropDown(id);
            PopulateVastiDropDown(id);
            PopulateGramDropDown(0);
            
        }

        protected void ddlSearchMandal_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = int.Parse(ddlSearchMandal.SelectedValue);
            PopulateGramDropDown(id);
            
        }

        protected void ddlVasti_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = int.Parse(ddlVasti.SelectedValue);
            PopulateSakhaDropDown(id,null);
             
        }

        protected void ddlgram_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = int.Parse(ddlgram.SelectedValue);
            PopulateSakhaDropDown(null,id);
           
        }
        protected void ddlShaakhaa_SelectedIndexChanged(object sender, EventArgs e)
        {
            

        }



        protected void btnSearch_Click(object sender, EventArgs e)
        {
            hdnPageNo.Value = "1";
            PopulateGrid();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            PopulateDropDowns();
            PopulateDetails();
            
        }


        protected void PopulateGrid()
        {
            int pageno = 1;
            int? geounitid = null;
            int? lvlid = null;
        

            if (ddlSearchNagar.SelectedValue != null && ddlSearchNagar.SelectedValue != "0")
            {
                geounitid = Convert.ToInt32(ddlSearchNagar.SelectedValue);
                lvlid = 1;
            }
            else if (ddlVasti.SelectedValue != null && ddlVasti.SelectedValue != "0")
            {
                geounitid = Convert.ToInt32(ddlVasti.SelectedValue);
                lvlid = 2;
            }
            else if (ddlgram.SelectedValue != null && ddlgram.SelectedValue != "0")
            {
                geounitid = Convert.ToInt32(ddlgram.SelectedValue);
                lvlid = 3;
            }
            else if (ddlSearchMandal.SelectedValue != null && ddlSearchMandal.SelectedValue != "0")
            {
                geounitid = Convert.ToInt32(ddlSearchMandal.SelectedValue);
                lvlid = 4;
            }
            
            else if (ddlSearchNagar.SelectedValue != null && ddlSearchNagar.SelectedValue != "0")
            {
                geounitid = Convert.ToInt32(ddlSearchNagar.SelectedValue);
                lvlid = 6;
            }
            else if (ddlSearchBhaag.SelectedValue != null && ddlSearchBhaag.SelectedValue != "0")
            {
                geounitid = Convert.ToInt32(ddlSearchBhaag.SelectedValue);
                lvlid = 7;
            }
            else if (ddlvibhag.SelectedValue != null && ddlvibhag.SelectedValue != "0")
            {
                geounitid = Convert.ToInt32(ddlvibhag.SelectedValue);
                lvlid = 8;
            }
            else if (ddlMahaNagar.SelectedValue != null && ddlMahaNagar.SelectedValue != "0")
            {
                geounitid = Convert.ToInt32(ddlMahaNagar.SelectedValue);
                lvlid = 9;
            }
            else
            {
                geounitid = 0;
                lvlid = 0;
            }
             

           int Daayitvaid = Convert.ToInt32(ddlDaayitvaFor.SelectedValue);



            DataTable dt = DaayitvaMasterDAL.GetlistofSwayamsevakfornotification(geounitid, lvlid, Daayitvaid, Convert.ToInt32(hdnPageNo.Value));

            if (dt.Rows.Count > 0)
                Session["SwayamsevakData"] = dt;
            grdGeoUnit.VirtualItemCount = Convert.ToInt32(dt.Rows[0]["TotalRows"]);

   
            grdGeoUnit.DataSource = dt;
            grdGeoUnit.DataBind();

            //if (dt.Rows.Count > 0)
            //{
            //    // Store full data in session to manage it during paging
            //    Session["SwayamsevakData"] = dt;
            //}

            ////if (dt.Rows.Count > 0)
            ////    Session["SwayamsevakData"] = dt;

            //grdGeoUnit.DataSource = dt;
            ////grdGeoUnit.PageSize = 500; // Specify PageSize
            ////grdGeoUnit.PageIndex = pageIndex; // Set current page index
            //grdGeoUnit.DataBind();

            //int pageSize = 500;
            //var pagedData = dt.AsEnumerable()
            //                  .Skip(pageIndex * pageSize)
            //                  .Take(pageSize)
            //                  .CopyToDataTable();

            //grdGeoUnit.DataSource = pagedData;

            ////grdGeoUnit.DataSource = dt;
            //grdGeoUnit.DataBind();
            //grdGeoUnit.PageIndex = Convert.ToInt32(hdnPageNo.Value);
        }

        protected void grdGeoUnit_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            DataTable dt = (DataTable)Session["SwayamsevakData"];

            hdnPageNo.Value = (Convert.ToInt32(e.NewPageIndex) + 1).ToString();

            if (dt != null)
            {
                // Set the new page index for the GridView
                grdGeoUnit.PageIndex = e.NewPageIndex;

                // Clear the existing data source before setting the new one
                grdGeoUnit.DataSource = null; // First clear the DataSource

                // Optionally, if you want to update the VirtualItemCount for pagination (assuming you are using paging)
                if (dt.Rows.Count > 0)
                {
                    grdGeoUnit.VirtualItemCount = Convert.ToInt32(dt.Rows[0]["TotalRows"]);
                }

                // Rebind the GridView with the DataTable (or filtered data)
                grdGeoUnit.DataSource = dt; // Assign the new DataSource
                grdGeoUnit.DataBind();
            }
            else
            {
                // Handle the case where DataTable is null (optional)
                // For example, show an error message or reset the GridView
                //lblErrorMessage.Text = "No data available to display.";
            }


            //PopulateGrid();
            //grdGeoUnit.DataSource = dt;
            //grdGeoUnit.DataBind();
            //grdGeoUnit.PageIndex = e.NewPageIndex;
            //int pageSize = 500;

            //// Calculate the records to show based on the new page index
            //var pagedData = dt.AsEnumerable()
            //                  .Skip(grdGeoUnit.PageIndex * pageSize)
            //                  .Take(pageSize)
            //                  .CopyToDataTable();
            //grdGeoUnit.DataSource = pagedData;
            //grdGeoUnit.DataBind();
        }

        protected void grdGeoUnit_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Select")
            {
                // Get the row index of the command
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = grdGeoUnit.Rows[index];

                // Find the CheckBox in the row and check if it's selected
                CheckBox chkItemSelect = (CheckBox)row.FindControl("chkItemSelect");
                if (chkItemSelect != null && chkItemSelect.Checked)
                {
                    // Perform action on selected row
                    int swayamsevakID = Convert.ToInt32(grdGeoUnit.DataKeys[index].Value);
                    // Do something with swayamsevakID, like adding to a list for further processing
                }
            }
        }

        protected void chkHeaderSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox headerCheckbox = (CheckBox)sender;

            // Register the JavaScript function to toggle checkboxes
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ToggleCheckboxes","ToggleCheckBoxes(document.getElementById('" + headerCheckbox.ClientID + "'));", true);

        }

        protected void btnSend_Click(object sender, EventArgs e)
        {

            DaayitvaMasterDAL dad = new DaayitvaMasterDAL();
            // Initialize a list to hold the SwayamsevakIDs
            List<string> swayamsevakIDs = new List<string>();

            // Loop through each row in the GridView
            foreach (GridViewRow row in grdGeoUnit.Rows)
            {
                // Ensure the row is not a footer or a header row
                if (row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)row.FindControl("chkItemSelect");

                    // Check if the checkbox is selected
                    if (chkSelect != null && chkSelect.Checked)
                    {
                        // Get the SwayamsevakID from the DataKey
                        string swayamsevakID = grdGeoUnit.DataKeys[row.RowIndex].Value.ToString();

                        // Add the SwayamsevakID to the list
                        swayamsevakIDs.Add(swayamsevakID);
                    }
                }
            }

            // Create a comma-separated string from the list of SwayamsevakIDs
            string commaSeparatedSwayamsevakIDs = string.Join(",", swayamsevakIDs);

            string yash = "";

            if(commaSeparatedSwayamsevakIDs != "")
            {
                dad.sendnotificationtoswayamsewak(commaSeparatedSwayamsevakIDs,"msg");
            }
           

        }

        protected void FilterGridView(object sender, EventArgs e)
        {
            // Get filter values
            TextBox txtSwayamsevakName = (TextBox)grdGeoUnit.HeaderRow.FindControl("txtSwayamsevakName");
            TextBox txtMobileNumber = (TextBox)grdGeoUnit.HeaderRow.FindControl("txtMobileNumber");
            TextBox txtEmail = (TextBox)grdGeoUnit.HeaderRow.FindControl("txtEmail");

            string swayamsevakName = txtSwayamsevakName != null ? txtSwayamsevakName.Text.Trim() : string.Empty;
            string mobileNumber = txtMobileNumber != null ? txtMobileNumber.Text.Trim() : string.Empty;
            string email = txtEmail != null ? txtEmail.Text.Trim() : string.Empty;

            // Call a method to filter and bind the GridView
            BindGrid(swayamsevakName, mobileNumber, email);
        }

        private void BindGrid(string swayamsevakName, string mobileNumber, string email)
        {
            // Assuming GetFilteredData is a method in your DAL that accepts filter parameters
            if (grdGeoUnit.DataSource != null)
            {
                // Get the data source (DataTable) from the GridView
                DataTable dt = (DataTable)grdGeoUnit.DataSource;

                // Apply filtering using LINQ on the existing data
                var filteredRows = dt.AsEnumerable()
                          .Where(row => (string.IsNullOrEmpty(swayamsevakName) || row.Field<string>("FullName").ToLower().Contains(swayamsevakName.ToLower())) &&
                                        (string.IsNullOrEmpty(mobileNumber) || row.Field<string>("MobileNumber").Contains(mobileNumber)) &&
                                        (string.IsNullOrEmpty(email) || row.Field<string>("Email").ToLower().Contains(email.ToLower())))
                          .CopyToDataTable();

                // Bind the filtered data to the GridView
                grdGeoUnit.DataSource = filteredRows;
                grdGeoUnit.DataBind();
            }
            else
            {
                // No data available in the GridView to filter
                // Optionally, handle the case where no data is loaded yet
               // lblMessage.Text = "No data available to filter.";
            }
        }


    }
}