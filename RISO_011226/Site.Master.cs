using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RISO_011226
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            pnlGuest.Visible = Session["Username"] is null;
            pnlUser.Visible = !(Session["Username"] is null);

            if (!(Session["Username"] is null)) 
            {
                lblUsername.Text = (string)Session["Username"];
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login");
        }
    }
}