using System;

namespace Server
{
    // Jedan odgovor igrača na pitanje servera.
    // Pamtimo i KADA je stigao i KOJI je po redu, jer prvi tačan odgovor
    // dobija sve poene, a onaj koji kasni dobija manje (zadatak 8).
    public class Odgovor
    {
        // Igrač koji je odgovorio
        public IgracVeza Veza { get; }

        // Šta je igrač upisao (null ako je prekinuo vezu)
        public string Tekst { get; }

        // Koliko je vremena prošlo od pitanja do odgovora
        public TimeSpan VremeOdgovora { get; }

        // 1 = prvi je odgovorio, 2 = drugi...
        public int Redosled { get; }

        public bool PrekinutaVeza
        {
            get { return Tekst == null; }
        }

        public Odgovor(IgracVeza veza, string tekst, TimeSpan vremeOdgovora, int redosled)
        {
            Veza = veza;
            Tekst = tekst;
            VremeOdgovora = vremeOdgovora;
            Redosled = redosled;
        }
    }
}