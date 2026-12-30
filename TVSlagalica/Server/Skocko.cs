using System;

namespace Server
{
    // Igra "Skočko": igrač pogađa kombinaciju od 4 znaka.
    // Znakovi: H-herc, T-tref, P-pik, K-karo, S-skočko, Z-zvezda
    public class Skocko
    {
        // Svi mogući znakovi
        public const string Znakovi = "HTPKSZ";

        // Igrač ima najviše 6 pokušaja
        public const int MaxPokusaja = 6;

        // Jedan Random za celu klasu (ako se pravi više Random objekata
        // u istom trenutku, mogu dati iste brojeve)
        private static readonly Random random = new Random();

        // Kombinacija koju igrač treba da pogodi, npr. "HZKT"
        public string TrazenaKombinacija { get; private set; }

        // Poslednja kombinacija koju je igrač poslao
        public string TekucaKombinacija { get; private set; }

        // Koliko je puta igrač do sada pokušao
        public int BrojPokusaja { get; private set; }

        // Da li je igrač pogodio kombinaciju
        public bool Pogodjeno { get; private set; }

        // Nova igra sa nasumičnom kombinacijom
        public Skocko()
        {
            GenerisiKombinaciju();
        }

        // Nova igra sa zadatom kombinacijom - kad dva igrača
        // treba da pogađaju istu kombinaciju
        public Skocko(string trazenaKombinacija)
        {
            TrazenaKombinacija = trazenaKombinacija;
            TekucaKombinacija = "";
            BrojPokusaja = 0;
            Pogodjeno = false;
        }

        // Popunjava traženu kombinaciju sa 4 nasumična znaka
        public void GenerisiKombinaciju()
        {
            char[] kombinacija = new char[4];

            for (int i = 0; i < 4; i++)
            {
                int indeks = random.Next(Znakovi.Length); // broj od 0 do 5
                kombinacija[i] = Znakovi[indeks];
            }

            TrazenaKombinacija = new string(kombinacija);
            TekucaKombinacija = "";
            BrojPokusaja = 0;
            Pogodjeno = false;
        }
    }
}
