using RISO_011226.Controllers;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RISO_011226
{
    public partial class Libreria : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdUtente"] is null)
            {
                Response.Redirect("/Login");
            }

            if (!IsPostBack)
            {
                CaricaLibreria();
            }
        }

        private void CaricaLibreria()
        {
            int id = (int)Session["IdUtente"];
            gvLibreria.DataSource = LibreriaController.GetByUtente(id);
            gvLibreria.DataBind();
        }

        protected void gvLibreria_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "rimuovi")
            {
                int idGioco = int.Parse((string)e.CommandArgument);
                int idUtente = (int)Session["IdUtente"];

                try
                {
                    lblMessaggio.Text = LibreriaController.Remove(idUtente, idGioco) ? "Gioco rimosso con successo." : "Gioco non rimosso dalla libreria.";
                    CaricaLibreria();
                }
                catch(SqlException exception)
                {
                    lblMessaggio.Text = $"Errore nella rimozione dalla libreria: {exception.Message}";
                }
            }
        }
    }
}