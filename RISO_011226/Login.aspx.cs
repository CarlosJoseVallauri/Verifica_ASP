using RISO_011226.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RISO_011226
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //if (!(Session["Username"] is null))
            //{
            //    Response.Redirect("Libreria");
            //}
        }

        protected void btnAccedi_Click(object sender, EventArgs e)
        {
            if (!IsValid)
            {
                return;
            }

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            var utente = UtenteController.Login(username, password);

            if(utente is null)
            {
                lblMessaggio.Text = "Username o password non corretti.";
                return;
            }

            Session["Username"] = utente.Username;
            Session["IdUtente"] = utente.IdUtente;
            Session["Ruolo"] = utente.Ruolo;
            Response.Redirect("Libreria");
        }
    }
}