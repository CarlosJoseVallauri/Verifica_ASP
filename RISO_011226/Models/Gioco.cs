using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
public class Gioco
{
    public int IdGioco { get; set; }

    public string Titolo { get; set; }

    public int AnnoUscita { get; set; }

    public string Genere { get; set; }

    public string Piattaforma { get; set; }

    public string Copertina { get; set; }

    public string Descrizione { get; set; }

    public bool Disponibile { get; set; }
}