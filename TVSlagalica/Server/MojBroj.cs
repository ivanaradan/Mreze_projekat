using System;
using System.Collections.Generic;

namespace Server
{
    // Igra "Moj broj": od ponuđenih brojeva treba napraviti izraz
    // čiji je rezultat traženi broj (ili što bliži njemu).
    public class MojBroj
    {
        // Jedan Random za celu klasu
        private static readonly Random random = new Random();

        // Traženi broj - nasumičan broj od 100 do 999
        public int TrazeniBroj { get; private set; }

        // Ponuđeni brojevi odvojeni razmacima, npr. "3 9 1 7 15 75"
        public string PonudjeniBrojevi { get; private set; }

        // Izraz koji je igrač poslao, npr. "(9+1)*75-15*3"
        public string IzrazRezultata { get; private set; }

        // Nova igra sa nasumičnim brojevima
        public MojBroj()
        {
            GenerisiBrojeve();
        }

        // Nova igra sa zadatim brojevima - kad dva igrača
        // treba da dobiju iste brojeve
        public MojBroj(int trazeniBroj, string ponudjeniBrojevi)
        {
            TrazeniBroj = trazeniBroj;
            PonudjeniBrojevi = ponudjeniBrojevi;
            IzrazRezultata = "";
        }

        // Popunjava traženi broj i ponuđene brojeve:
        // četiri jednocifrena, jedan od (10, 15, 20) i jedan od (25, 50, 75, 100)
        public void GenerisiBrojeve()
        {
            // random.Next(100, 1000) daje broj od 100 do 999 (gornja granica se ne uključuje)
            TrazeniBroj = random.Next(100, 1000);

            // Četiri jednocifrena broja od 1 do 9
            int[] jednocifreni = new int[4];
            for (int i = 0; i < 4; i++)
            {
                jednocifreni[i] = random.Next(1, 10);
            }

            // Uvek mora biti bar jedan broj 9
            if (Array.IndexOf(jednocifreni, 9) < 0)
            {
                jednocifreni[random.Next(4)] = 9;
            }

            // Jedan dvocifreni: 10, 15 ili 20
            int[] srednji = { 10, 15, 20 };
            int srednjiBroj = srednji[random.Next(srednji.Length)];

            // Jedan od 25, 50, 75, 100 - broj 100 ima najmanje šanse:
            // 25, 50 i 75 po 30%, a 100 samo 10%
            int veliki;
            int slucaj = random.Next(10); // 0 - 9
            if (slucaj < 3)
            {
                veliki = 25;
            }
            else if (slucaj < 6)
            {
                veliki = 50;
            }
            else if (slucaj < 9)
            {
                veliki = 75;
            }
            else
            {
                veliki = 100;
            }

            PonudjeniBrojevi = $"{jednocifreni[0]} {jednocifreni[1]} {jednocifreni[2]} {jednocifreni[3]} {srednjiBroj} {veliki}";
            IzrazRezultata = "";
        }
    }
}