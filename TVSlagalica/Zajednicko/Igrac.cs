using System;

namespace Zajednicko
{
    // [Serializable] je obavezan da bi BinaryFormatter mogao da pretvori
    // objekat u bajtove i pošalje ga mrežom.
    [Serializable]
    public class Igrac
    {
        // Identifikacioni broj - dodeljuje ga server prilikom prijave
        public int Id { get; set; }

        // Ime ili nadimak igrača
        public string Ime { get; set; }

        // Igre koje je igrač izabrao pri prijavi, npr. { "mb", "sk", "as" }
        public string[] Igre { get; set; }

        // Broj poena po svakoj igri. Ima onoliko elemenata
        // koliko je igara igrač izabrao (Poeni[i] su poeni za Igre[i]).
        public double[] Poeni { get; set; }

        public Igrac(int id, string ime, string[] igre)
        {
            Id = id;
            Ime = ime;
            Igre = igre;
            Poeni = new double[igre.Length]; // svi poeni su na početku 0
        }
        // Dodaje poene igraču za određenu igru (npr. "sk")
        public void DodajPoene(string oznakaIgre, double poeni)
        {
            int indeks = Array.IndexOf(Igre, oznakaIgre);
            if (indeks >= 0)
            {
                Poeni[indeks] += poeni;
            }
        }

        // Vraća poene koje je igrač osvojio u određenoj igri
        public double PoeniUIgri(string oznakaIgre)
        {
            int indeks = Array.IndexOf(Igre, oznakaIgre);
            return indeks >= 0 ? Poeni[indeks] : 0;
        }

        // Zbir poena iz svih igara
        public double UkupnoPoena()
        {
            double zbir = 0;
            foreach (double p in Poeni)
            {
                zbir += p;
            }
            return zbir;
        }

        // Kako se igrač ispisuje na konzoli, npr. "[1] Andrea - 45 poena"
        public override string ToString()
        {
            return $"[{Id}] {Ime} - {UkupnoPoena()} poena";
        }
    }
}