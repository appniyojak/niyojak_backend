using DAL;
using BAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Resources;

namespace NiyojakProdWeb
{
    public partial class SwayamsevakSanghShikshan : BaseClass
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            try
            {
                if (!IsPostBack)
                {
                    formTitle.InnerText = LanguageResource.EditSanghShikshan;
                    ResetEditForm();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = CommonUtils.GetErrorMessage(ex);
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Swayamsevak");
        }

        private void ResetEditForm() {
            PopulateSharirikVishay();
        }

        private void PopulateSharirikVishay() {
            rdlstMuShaaVishay.Items.Clear();
            chklstAShaaVishay.Items.Clear();

            List<StaticMasterBAL> lst = CacheMaster.GetStatics("ShaaririkVishay");

            foreach (StaticMasterBAL obj in lst)
            {
                ListItem li = new ListItem();
                li.Text = obj.CodeForDisplay;
                li.Value = obj.StaticID.ToString();
                li.Enabled = true;
                rdlstMuShaaVishay.Items.Add(li);
                chklstAShaaVishay.Items.Add(li);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}