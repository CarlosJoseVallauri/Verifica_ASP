using RISO_011226.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RISO_011226
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CaricaGiochi();
            }
        }
        private void CaricaGiochi()
        {
            gvGiochi.DataSource = GiocoController.GetAll();
            gvGiochi.DataBind();
        }
    }
}