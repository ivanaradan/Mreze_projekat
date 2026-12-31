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

        // Proverava da li je unos 4 znaka iz skupa H, T, P, K, S, Z
        public static bool JeIspravanUnos(string unos)
        {
            if (unos == null || unos.Length != 4)
            {
                return false;
            }

            foreach (char znak in unos)
            {
                if (Znakovi.IndexOf(znak) < 0)
                {
                    return false;
                }
            }

            return true;
        }

        // Proverava pokušaj igrača i vraća poruku koju server šalje klijentu.
        // Primer: tražena HZKT, poslato HZTP
        //   -> "2 na mestu, 1 nije na mestu, 1 nije deo kombinacije"
        public string ProveriKombinaciju(string pokusaj)
        {
            pokusaj = (pokusaj ?? "").Trim().ToUpper();

            if (!JeIspravanUnos(pokusaj))
            {
                return "Neispravan unos. Unesite tačno 4 znaka od: H, T, P, K, S, Z.";
            }

            TekucaKombinacija = pokusaj;
            BrojPokusaja++;

            // 1) Znakovi na pravom mestu
            int naMestu = 0;
            bool[] iskorisceniTrazeni = new bool[4];   // znakovi tražene kombinacije koje smo već "potrošili"
            bool[] iskorisceniPokusaj = new bool[4];   // znakovi pokušaja koje smo već "potrošili"

            for (int i = 0; i < 4; i++)
            {
                if (pokusaj[i] == TrazenaKombinacija[i])
                {
                    naMestu++;
                    iskorisceniTrazeni[i] = true;
                    iskorisceniPokusaj[i] = true;
                }
            }

            // 2) Znakovi koji postoje u kombinaciji, ali na drugom mestu
            int nijeNaMestu = 0;

            for (int i = 0; i < 4; i++)
            {
                if (iskorisceniPokusaj[i])
                {
                    continue;
                }

                for (int j = 0; j < 4; j++)
                {
                    if (!iskorisceniTrazeni[j] && pokusaj[i] == TrazenaKombinacija[j])
                    {
                        nijeNaMestu++;
                        iskorisceniTrazeni[j] = true;
                        break;
                    }
                }
            }

            // 3) Ostali znakovi nisu deo kombinacije
            int nijeDeo = 4 - naMestu - nijeNaMestu;

            if (naMestu == 4)
            {
                Pogodjeno = true;
                return $"Pogodak iz {BrojPokusaja}. pokušaja!";
            }

            return $"{naMestu} na mestu, {nijeNaMestu} nije na mestu, {nijeDeo} nije deo kombinacije";
        }

        // Igra je gotova kad igrač pogodi ili potroši svih 6 pokušaja
        public bool IgraZavrsena
        {
            get { return Pogodjeno || BrojPokusaja >= MaxPokusaja; }
        }

        // Poeni zavise od toga iz kog pokušaja je igrač pogodio:
        // 1. -> 30, 2. -> 25, 3. -> 20, 4. -> 15, 5. i 6. -> 10
        public int OsvojeniPoeni()
        {
            if (!Pogodjeno)
            {
                return 0;
            }

            switch (BrojPokusaja)
            {
                case 1: return 30;
                case 2: return 25;
                case 3: return 20;
                case 4: return 15;
                default: return 10;
            }
        }
    }
}
