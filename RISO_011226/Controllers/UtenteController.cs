using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace RISO_011226.Controllers
{
    public static class UtenteController
    {
        public static Utente Login(string username, string password)
        {
            var users = SQLServer.Query("SELECT IdUtente, Username, Ruolo FROM Utenti WHERE username = @username AND password = @password", new Dictionary<string, object>
            {
                { "@username", username },
                { "@password", password }
            }).Rows;

            if (users.Count != 1)
            {
                return null;
            }

            return users[0].ToUser();
        }

        private static Utente ToUser(this DataRow row)
        {
            return new Utente()
            {
                IdUtente = (int)row["IdUtente"],
                Username = (string)row["Username"],
                Ruolo = (string)row["Ruolo"]
            };
        }
    }
}