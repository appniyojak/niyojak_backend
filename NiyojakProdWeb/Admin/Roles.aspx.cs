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
    public partial class Roles : BaseClass
    {

        #region Events

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    PageTitle = "Search Role";
                    PopulateDropdowns();
                    hdnOrganizationID.Value = UserDetails.PraantID.ToString();
                }

            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        #region Button

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                PopulateGrid();
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                mvMain.ActiveViewIndex = 1;
                PageTitle = "New Role";
                hdnRoleID.Value = "0";
                chkIsActive.Enabled = false;
                chkIsActive.Checked = true;
                PopulateTree();
                txtRoleName.Enabled = txtDesc.Enabled = trvPages.Enabled = chkIsActive.Checked;

            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            try
            {
                ClearControls();
                mvMain.ActiveViewIndex = 0;
                PageTitle = "Search Role";
                PopulateGrid();
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                PopulateTree();
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                RolesBAL role = new RolesBAL();
                role.RoleID = Convert.ToInt32(hdnRoleID.Value);
                role.RoleName = txtRoleName.Text.Trim();
                role.Description = txtDesc.Text.Trim();
                role.IsActive = chkIsActive.Checked;
                string RolePageIDs = "";
                string PageIDs = "";
                foreach (TreeNode trn in trvPages.CheckedNodes)
                {
                    if (trn.ChildNodes.Count > 0)
                        continue;
                    string[] strArray = trn.Value.Split(',');
                    RolePageIDs += RolePageIDs != "" ? "," + strArray[0] : strArray[0];
                    PageIDs += PageIDs != "" ? "," + strArray[1] : strArray[1];
                }
                role.RolePageIDs = RolePageIDs;
                role.PageIDs = PageIDs;
                RolesDAL.SaveRole(UserDetails.PraantID, role, UserDetails.UserID);
                ErrorMessage = "Successfully Saved";
                PopulateDropdowns();
                btnBack_Click(sender, e);
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        #endregion

        #region Grid

        protected void grdRoles_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && !Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsActive")))
            {
                e.Row.ForeColor = System.Drawing.ColorTranslator.FromHtml(CommonUtils.InvalidFocusColor);
            }
        }

        protected void grdRoles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditRole")
            {
                try
                {
                    mvMain.ActiveViewIndex = 1;
                    hdnRoleID.Value = e.CommandArgument.ToString();
                    PopulateTree();
                }
                catch (Exception ex)
                {
                    ErrorMessage = CommonUtils.GetErrorMessage(ex);
                }
            }
        }

        #endregion

        #endregion

        #region Methods

        protected void PopulateDropdowns()
        {
            ddlRoles.Items.Clear();
            ddlRoles.Items.Add(new ListItem("Select", "0"));
            ddlRoles.DataSource = RolesDAL.GetRole(null, UserDetails.PraantID);
            ddlRoles.DataTextField = "RoleName";
            ddlRoles.DataValueField = "RoleID";
            ddlRoles.DataBind();
        }

        protected void PopulateGrid()
        {
            grdRoles.DataSource = RolesDAL.GetRole(ddlRoles.SelectedValue == "0" ? null : (int?)Convert.ToInt32(ddlRoles.SelectedValue), UserDetails.PraantID);
            grdRoles.DataBind();
        }

        protected void PopulateTree()
        {
            trvPages.Nodes.Clear();
            DataTable dtRolePages = RolesDAL.GetRolePage(hdnRoleID.Value == "0" ? null : (int?)Convert.ToInt32(hdnRoleID.Value), UserDetails.PraantID, true);
            List<DataTable> lstDT = dtRolePages.AsEnumerable().Where(c => c.Field<Int32>("ModuleID") > 0).GroupBy(x => x.Field<Int32>("ModuleID")).Select(g => g.CopyToDataTable()).ToList();
            foreach (DataTable dt in lstDT)
            {
                TreeNode trnModule = new TreeNode()
                {
                    Text = dt.Rows[0]["ModuleName"].ToString(),
                    Value = dt.Rows[0]["ModuleID"].ToString()
                };
                bool AllChecked = true;
                foreach (DataRow dr in dt.Rows)
                {
                    TreeNode trnPage = new TreeNode()
                    {
                        Text = dr["PageName"].ToString(),
                        Value = dr["RolePageID"].ToString() + "," + dr["PageID"].ToString(),
                        Checked = Convert.ToInt32(dr["RolePageID"]) > 0 && Convert.ToBoolean(dr["IsRolePageActive"])
                    };
                    if (AllChecked)
                        AllChecked = trnPage.Checked;
                    trnModule.ChildNodes.Add(trnPage);
                }
                trnModule.Checked = AllChecked;
                trvPages.Nodes.Add(trnModule);
            }
            trvPages.ExpandAll();

            if ((Convert.ToInt32(hdnRoleID.Value) > 0) && dtRolePages.Rows.Count > 0)
            {
                DataRow dr = dtRolePages.Select("RoleID=" + hdnRoleID.Value).FirstOrDefault();
                PopulateRoleDetails(dr["RoleName"].ToString(), dr["Description"].ToString(), Convert.ToBoolean(dr["IsActive"]));
                PageTitle = dr["RoleName"].ToString();
            }
        }

        protected void PopulateRoleDetails(string roleName, string descreption, bool isActive)
        {
            txtRoleName.Text = roleName;
            txtDesc.Text = descreption;
            chkIsActive.Checked = isActive;
            chkIsActive.Enabled = true;
            txtRoleName.Enabled = txtDesc.Enabled = trvPages.Enabled = isActive;
        }

        protected void ClearControls()
        {
            txtRoleName.Text = txtDesc.Text = "";
        }

        #endregion
    }
}