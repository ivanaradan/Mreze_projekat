using System;
using System.Collections.Generic;

namespace Server
{
    // Računa izraz koji igrač pošalje u igri Moj broj, npr. "(9+1)*75-15*3".
    // Dozvoljeni su celi brojevi, + - * / i zagrade.
    // Deljenje mora biti bez ostatka (kao u pravoj Slagalici).
    //
    // Pravila prioriteta (kao u matematici):
    //   Izraz  = Clan   { (+ ili -) Clan }       -> sabiranje i oduzimanje
    //   Clan   = Faktor { (* ili /) Faktor }     -> množenje i deljenje (jače od + i -)
    //   Faktor = broj  ili  ( Izraz )            -> zagrade su najjače
    public class KalkulatorIzraza
    {
        private readonly List<string> tokeni; // izraz razbijen na delove: "(", "9", "+", ...
        private int pozicija;                 // koji deo trenutno čitamo

        // Svi brojevi koji se pojavljuju u izrazu, da bismo proverili da su ponuđeni
        private readonly List<int> korisceniBrojevi = new List<int>();

        private KalkulatorIzraza(List<string> tokeni)
        {
            this.tokeni = tokeni;
            pozicija = 0;
        }

        // Vraća true ako izraz može da se izračuna.
        // Tada su popunjeni rezultat i lista korišćenih brojeva.
        // Ako ne može, vraća false, a u greska piše zašto.
        public static bool Izracunaj(string izraz, out long rezultat, out List<int> brojevi, out string greska)
        {
            rezultat = 0;
            brojevi = null;
            greska = null;

            try
            {
                List<string> tokeni = Tokenizuj(izraz);
                if (tokeni.Count == 0)
                {
                    throw new FormatException("Izraz je prazan.");
                }

                KalkulatorIzraza kalkulator = new KalkulatorIzraza(tokeni);
                long vrednost = kalkulator.Izraz();

                // Ako je nešto ostalo nepročitano, npr. "5 5" ili "3+2)"
                if (kalkulator.pozicija < tokeni.Count)
                {
                    throw new FormatException($"Neočekivan znak '{tokeni[kalkulator.pozicija]}'.");
                }

                rezultat = vrednost;
                brojevi = kalkulator.korisceniBrojevi;
                return true;
            }
            catch (FormatException ex)
            {
                greska = ex.Message;
                return false;
            }
            catch (DivideByZeroException)
            {
                greska = "Deljenje nulom nije dozvoljeno.";
                return false;
            }
            catch (OverflowException)
            {
                greska = "Rezultat je prevelik.";
                return false;
            }
        }

        // Razbija tekst na delove (tokene): brojeve, operatore i zagrade.
        // "(9+1)*75" -> "(", "9", "+", "1", ")", "*", "75"
        private static List<string> Tokenizuj(string izraz)
        {
            List<string> tokeni = new List<string>();
            izraz = izraz ?? "";
            int i = 0;

            while (i < izraz.Length)
            {
                char znak = izraz[i];

                if (char.IsWhiteSpace(znak))
                {
                    i++;
                    continue;
                }

                if (znak >= '0' && znak <= '9')
                {
                    // Čitamo sve cifre zaredom, da "75" bude jedan broj, a ne "7" i "5"
                    int pocetak = i;
                    while (i < izraz.Length && izraz[i] >= '0' && izraz[i] <= '9')
                    {
                        i++;
                    }
                    tokeni.Add(izraz.Substring(pocetak, i - pocetak));
                    continue;
                }

                if ("+-*/()".IndexOf(znak) >= 0)
                {
                    tokeni.Add(znak.ToString());
                    i++;
                    continue;
                }

                throw new FormatException($"Nedozvoljen znak '{znak}'.");
            }

            return tokeni;
        }

        // Token koji trenutno čitamo (ili null ako smo stigli do kraja)
        private string Trenutni
        {
            get { return pozicija < tokeni.Count ? tokeni[pozicija] : null; }
        }

        // Izraz = Clan { (+ ili -) Clan }
        private long Izraz()
        {
            long vrednost = Clan();

            while (Trenutni == "+" || Trenutni == "-")
            {
                string operacija = Trenutni;
                pozicija++;
                long desno = Clan();

                vrednost = operacija == "+"
                    ? checked(vrednost + desno)
                    : checked(vrednost - desno);
            }

            return vrednost;
        }

        // Clan = Faktor { (* ili /) Faktor }
        private long Clan()
        {
            long vrednost = Faktor();

            while (Trenutni == "*" || Trenutni == "/")
            {
                string operacija = Trenutni;
                pozicija++;
                long desno = Faktor();

                if (operacija == "*")
                {
                    vrednost = checked(vrednost * desno);
                }
                else
                {
                    if (desno == 0)
                    {
                        throw new DivideByZeroException();
                    }
                    if (vrednost % desno != 0)
                    {
                        throw new FormatException($"Deljenje {vrednost}/{desno} nije bez ostatka.");
                    }
                    vrednost = vrednost / desno;
                }
            }

            return vrednost;
        }

        // Faktor = broj ili ( Izraz )
        private long Faktor()
        {
            string token = Trenutni;

            if (token == null)
            {
                throw new FormatException("Izraz se neočekivano završava.");
            }

            if (token == "(")
            {
                pozicija++;
                long vrednost = Izraz();

                if (Trenutni != ")")
                {
                    throw new FormatException("Nedostaje zatvorena zagrada ')'.");
                }

                pozicija++;
                return vrednost;
            }

            if (token[0] >= '0' && token[0] <= '9')
            {
                pozicija++;

                if (!int.TryParse(token, out int broj))
                {
                    throw new FormatException($"Broj {token} je prevelik.");
                }

                korisceniBrojevi.Add(broj);
                return broj;
            }

            throw new FormatException($"Neočekivan znak '{token}'.");
        }
    }
}