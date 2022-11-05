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
    public partial class PraantData : BaseClass
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    GetPraantDetails();
                }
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
                int PassCnt = txtPassCnt.Text.Trim() == "" ? 0 : Convert.ToInt32(txtPassCnt.Text);
                int ExpDayCnt = txtPasswordExpiryDayCount.Text.Trim() == "" ? 0 : Convert.ToInt32(txtPasswordExpiryDayCount.Text);
                if(ddlCulture.SelectedValue=="0")
                {
                    ErrorMessage = "Please Select Culture";
                    return;
                }
                PraantDAL.UpdatePraantDetails(UserDetails.PraantID, PassCnt, ExpDayCnt,ddlCulture.SelectedValue);
                ErrorMessage = "Saved Sucessfully";
                GetPraantDetails();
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
                GetPraantDetails();
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void GetPraantDetails()
        {
            DataTable dt = PraantDAL.GetPraantDetails(PraantID: (int)UserDetails.PraantID, isActive: true);
            if (dt.Rows.Count > 0)
            {
                txtPraantName.Text = dt.Rows[0]["PraantName"].ToString();
                txtPassCnt.Text = dt.Rows[0]["UniquePasswordCount"].ToString();
                txtPasswordExpiryDayCount.Text = dt.Rows[0]["PasswordExpiryDayCount"].ToString();
                ddlCulture.SelectedValue = dt.Rows[0]["Culture"].ToString();
            }
            else
            {
                txtPraantName.Text = UserDetails.PraantName;
                txtPassCnt.Text = dt.Rows[0]["UniquePasswordCount"].ToString();
                txtPasswordExpiryDayCount.Text = dt.Rows[0]["PasswordExpiryDayCount"].ToString();
                ddlCulture.SelectedValue = "0";
            }
        }
    }
}