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

        // Proverava izraz igrača i vraća broj osvojenih poena.
        // U "poruka" upisuje objašnjenje koje server šalje klijentu.
        //   tačan broj        -> 10 poena
        //   razlika do 50     -> 7 poena
        //   razlika 51 - 100  -> 5 poena
        //   razlika preko 100 -> 3 poena
        //   ne može da se izračuna, 0 ili negativan rezultat -> 0 poena
        public int ProveriIzraz(string izraz, out string poruka)
        {
            IzrazRezultata = (izraz ?? "").Trim();

            // 1) Da li izraz uopšte može da se izračuna
            if (!KalkulatorIzraza.Izracunaj(IzrazRezultata, out long rezultat, out List<int> korisceni, out string greska))
            {
                poruka = $"Izraz ne može da se izračuna: {greska} Osvojeno 0 poena.";
                return 0;
            }

            // 2) Da li su korišćeni samo ponuđeni brojevi (i ne više puta nego što su ponuđeni)
            if (!SuBrojeviDozvoljeni(korisceni, out string greskaBrojeva))
            {
                poruka = $"{greskaBrojeva} Osvojeno 0 poena.";
                return 0;
            }

            // 3) Nula ili negativan rezultat ne donosi poene
            if (rezultat <= 0)
            {
                poruka = $"Rezultat je {rezultat}. Za 0 ili negativan rezultat dobija se 0 poena.";
                return 0;
            }

            // 4) Koliko je rezultat daleko od traženog broja
            long razlika = Math.Abs(rezultat - TrazeniBroj);
            int poeni;

            if (razlika == 0)
            {
                poeni = 10;
            }
            else if (razlika <= 50)
            {
                poeni = 7;
            }
            else if (razlika <= 100)
            {
                poeni = 5;
            }
            else
            {
                poeni = 3;
            }

            if (razlika == 0)
            {
                poruka = $"Tačno! Rezultat je {rezultat}. Osvojeno {poeni} poena.";
            }
            else
            {
                poruka = $"Rezultat je {rezultat}, a traženi broj je {TrazeniBroj} (razlika {razlika}). Osvojeno {poeni} poena.";
            }

            return poeni;
        }

        // Proverava da je svaki broj iz izraza ponuđen i da nije
        // korišćen više puta nego što se pojavljuje među ponuđenima.
        // Npr. ako je ponuđena jedna 9, izraz "9*9" nije dozvoljen.
        private bool SuBrojeviDozvoljeni(List<int> korisceni, out string greska)
        {
            List<int> preostali = PonudjeniKaoLista();

            foreach (int broj in korisceni)
            {
                // Remove vraća false ako tog broja više nema u listi
                if (!preostali.Remove(broj))
                {
                    greska = $"Broj {broj} nije ponuđen ili je iskorišćen više puta nego što je ponuđen.";
                    return false;
                }
            }

            greska = null;
            return true;
        }

        // "3 9 1 7 15 75" -> lista { 3, 9, 1, 7, 15, 75 }
        private List<int> PonudjeniKaoLista()
        {
            List<int> lista = new List<int>();

            foreach (string deo in PonudjeniBrojevi.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                lista.Add(int.Parse(deo));
            }

            return lista;
        }
    }
}