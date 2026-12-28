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
    }
}