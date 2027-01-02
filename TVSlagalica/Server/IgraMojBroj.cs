using System;
using System.Collections.Generic;
using Zajednicko;

namespace Server
{
    // Tok igre "Moj broj" preko mreže (deo klase Program)
    internal partial class Program
    {
        static void IgrajMojBroj(List<IgracVeza> veze)
        {
            // Jedan zadatak za sve igrače - svi dobijaju iste brojeve
            MojBroj zadatak = new MojBroj();

            Console.WriteLine($"Traženi broj: {zadatak.TrazeniBroj}");
            Console.WriteLine($"Ponuđeni brojevi: {zadatak.PonudjeniBrojevi}");

            PosaljiSvima(veze, "INFO",
                $"Traženi broj: {zadatak.TrazeniBroj}\n" +
                $"Ponuđeni brojevi: {zadatak.PonudjeniBrojevi}\n" +
                "Dozvoljeno je + - * / i zagrade. Deljenje mora biti bez ostatka.");

            // Svi igrači odgovaraju ISTOVREMENO (Select), odgovori stižu redom kojim su poslati
            List<Odgovor> odgovori = PrikupiOdgovore(veze, "Unesite izraz:");

            foreach (Odgovor odgovor in odgovori)
            {
                if (odgovor.PrekinutaVeza)
                {
                    continue;
                }

                // Svaki igrač ima svoj objekat (čuva njegov izraz), ali sa istim brojevima
                MojBroj igra = new MojBroj(zadatak.TrazeniBroj, zadatak.PonudjeniBrojevi);

                int poeni = igra.ProveriIzraz(odgovor.Tekst, out string poruka);
                odgovor.Veza.Igrac.DodajPoene(Konstante.MojBroj, poeni);

                Console.WriteLine($"  -> {odgovor.Veza.Igrac.Ime} ({odgovor.Redosled}. po redu): {poruka}");
                Posalji(odgovor.Veza, "INFO", poruka);
            }

            if (veze.Count > 1 && odgovori.Count > 0)
            {
                PosaljiSvima(veze, "INFO", $"Prvi je odgovorio: {odgovori[0].Veza.Igrac.Ime}");
            }
        }
    }
}