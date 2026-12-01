using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace RISO_011226.Controllers
{
    public static class GiocoController
    {
        public static List<Gioco> GetAll()
        {
            return (from DataRow row 
                in SQLServer.Query("SELECT IdGioco, Titolo, AnnoUscita, Genere, Piattaforma, Copertina, Descrizione, Disponibile FROM Giochi ORDER BY Titolo ASC;").Rows
            select 
                row.ToGioco()).ToList();
        }

        public static Gioco GetById(int idGioco)
        {
            var giochi = SQLServer.Query(
                "SELECT IdGioco, Titolo, AnnoUscita, Genere, Piattaforma, Copertina, Descrizione, Disponibile FROM Giochi WHERE IdGioco = @id;", 
                new Dictionary<string, object>()
                {
                    { "@id", idGioco }
                }
            );

            if(giochi.Rows.Count != 1)
            {
                return null;
            }

            return giochi.Rows[0].ToGioco();
        }

        public static bool Insert(Gioco g)
        {
            return SQLServer.NonQuery(
                "INSERT INTO Giochi (Titolo, AnnoUscita, Genere, Piattaforma, Copertina, Descrizione, Disponibile) VALUES (@titolo, @annoUscita, @genere, @piattaforma, @copertina, @descrizione, @disponibile);",
                new Dictionary<string, object>()
                {
                    { "@titolo", g.Titolo },
                    { "@annoUscita", g.AnnoUscita },
                    { "@genere", g.Genere },
                    { "@piattaforma", g.Piattaforma },
                    { "@copertina", g.Copertina },
                    { "@descrizione", g.Descrizione },
                    { "@disponibile", g.Disponibile } 
                }
            ) == 1;
        }

        public static bool Delete(int idGioco) 
        {
            try
            {
                return SQLServer.NonQuery(
                    "DELETE FROM Giochi WHERE IdGioco = @id;",
                    new Dictionary<string, object>()
                    {
                    { "@id", idGioco }
                    }
                ) == 1;
            }
            catch (SqlException) { return false; }
        }

        internal static Gioco ToGioco(this DataRow row) 
        {
            return new Gioco()
            {
                IdGioco = (int)row["IdGioco"],
                Titolo = (string)row["Titolo"],
                AnnoUscita = (int)row["AnnoUscita"],
                Genere = (string)row["Genere"],
                Piattaforma = (string)row["Piattaforma"],
                Copertina = (string)row["Copertina"],
                Descrizione = (string)row["Descrizione"],
                Disponibile = (bool)row["Disponibile"]
            };
        }
    }
}