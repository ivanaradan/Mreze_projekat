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

            foreach (IgracVeza veza in veze)
            {
                // Svaki igrač ima svoj objekat (čuva njegov izraz), ali sa istim brojevima
                MojBroj igra = new MojBroj(zadatak.TrazeniBroj, zadatak.PonudjeniBrojevi);

                string izraz = TraziOdgovor(veza, "Unesite izraz:");
                if (izraz == null)
                {
                    continue; // igrač je prekinuo vezu
                }

                int poeni = igra.ProveriIzraz(izraz, out string poruka);
                veza.Igrac.DodajPoene(Konstante.MojBroj, poeni);

                Console.WriteLine($"  -> {poruka}");
                Posalji(veza, "INFO", poruka);
            }
        }
    }
}