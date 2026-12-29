using System;
using System.Collections.Generic;
using System.Linq;
using Zajednicko;

namespace Server
{
    // Proverava i razlaže poruku oblika "PRIJAVA: [ime], [igre]"
    // npr. "PRIJAVA: Ivana, mb,sk,as"
    public static class ObradaPrijave
    {
        // Igre koje postoje, u redosledu u kom se igraju
        private static readonly string[] DozvoljeneIgre =
        {
            Konstante.MojBroj, Konstante.Skocko, Konstante.Asocijacije
        };

        // Vraća true ako je poruka ispravna. Tada su popunjeni ime i igre.
        // Ako nije ispravna, vraća false, a u greska piše šta nije u redu.
        public static bool Parsiraj(string poruka, out string ime, out string[] igre, out string greska)
        {
            ime = null;
            igre = null;
            greska = null;

            if (string.IsNullOrWhiteSpace(poruka))
            {
                greska = "Poruka je prazna.";
                return false;
            }

            poruka = poruka.Trim();
            const string prefiks = "PRIJAVA:";

            if (!poruka.StartsWith(prefiks, StringComparison.OrdinalIgnoreCase))
            {
                greska = "Poruka mora da počinje sa 'PRIJAVA:'.";
                return false;
            }

            // Sve posle "PRIJAVA:" -> " Ivana, mb,sk,as"
            string ostatak = poruka.Substring(prefiks.Length);

            // Prvi zarez odvaja ime od liste igara
            int zarez = ostatak.IndexOf(',');
            if (zarez < 0)
            {
                greska = "Posle imena treba zarez i lista igara.";
                return false;
            }

            ime = ostatak.Substring(0, zarez).Trim();
            if (ime.Length == 0)
            {
                greska = "Ime ne sme biti prazno.";
                return false;
            }

            // Ostatak posle prvog zareza -> "mb,sk,as"
            string[] delovi = ostatak.Substring(zarez + 1).Split(',');
            List<string> izabrane = new List<string>();

            foreach (string deo in delovi)
            {
                string oznaka = deo.Trim().ToLower();
                if (oznaka.Length == 0)
                {
                    continue;
                }

                if (!DozvoljeneIgre.Contains(oznaka))
                {
                    greska = $"Nepoznata igra '{oznaka}'. Dozvoljene su: mb, sk, as.";
                    return false;
                }

                // Ako je neko dva puta napisao istu igru, uzimamo je samo jednom
                if (!izabrane.Contains(oznaka))
                {
                    izabrane.Add(oznaka);
                }
            }

            if (izabrane.Count == 0)
            {
                greska = "Morate izabrati bar jednu igru (mb, sk, as).";
                return false;
            }

            // Igre uvek idu redom mb -> sk -> as, bez obzira kako ih je igrač napisao
            igre = DozvoljeneIgre.Where(izabrane.Contains).ToArray();
            return true;
        }
    }
}