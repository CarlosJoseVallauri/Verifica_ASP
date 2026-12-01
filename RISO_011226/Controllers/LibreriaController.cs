using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace RISO_011226.Controllers
{
    public static class LibreriaController
    {
        public static List<Gioco> GetByUtente(int idUtente)
        {
            return (
                from DataRow row
                in SQLServer.Query(
                    "SELECT G.IdGioco, Titolo, AnnoUscita, Genere, Piattaforma, Copertina, Descrizione, Disponibile FROM Giochi AS G " +
                    "JOIN LibreriaUtente AS L ON G.IdGioco = L.IdGioco " +
                    "WHERE L.IdUtente = @id " +
                    "ORDER BY Titolo ASC;",
                    new Dictionary<string, object>()
                    {
                        { "@id", idUtente }
                    }
                ).Rows
                select row.ToGioco()
            ).ToList();
        }

        public static bool Add(int idUtente, int idGioco)
        {
            try
            {
                return SQLServer.NonQuery(
                    "INSERT INTO LibreriaUtente (IdUtente, IdGioco) VALUES (@idUtente, @idGioco);",
                    new Dictionary<string, object>()
                    {
                    { "@idUtente", idUtente },
                    { "@idGioco", idGioco }
                    }
                ) == 1;
            }
            catch(SqlException) { return false; }
        }

        public static bool Remove(int idUtente, int idGioco)
        {
            return SQLServer.NonQuery(
                "DELETE FROM LibreriaUtente WHERE IdUtente = @idUtente AND IdGioco = @idGioco;",
                new Dictionary<string, object>()
                {
                    { "@idUtente", idUtente },
                    { "@idGioco", idGioco }
                }
            ) == 1;
        }
    }
}