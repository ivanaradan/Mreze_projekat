using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using Zajednicko;

namespace Server
{
    // "partial" znači da je klasa Program podeljena u više fajlova.
    // Ovde je tok kviza, a svaka igra ima svoj fajl (IgraMojBroj.cs, ...).
    // Tako Ivana i Andrea ne menjaju isti fajl u isto vreme.
    //
    // PROTOKOL (server -> klijent), poruke oblika TIP|tekst:
    //   INFO|tekst   - klijent samo ispiše tekst
    //   UNOS|tekst   - klijent ispiše tekst, igrač nešto upiše i to se pošalje serveru
    //   KRAJ|tekst   - klijent ispiše tekst i završava
    internal partial class Program
    {
        // Igra sve izabrane igre redom, pa svima javi kraj kviza
        static void IgrajKviz(List<IgracVeza> veze)
        {
            string[] igre = OdrediIgre(veze);

            Console.WriteLine();
            Console.WriteLine($"Igre koje se igraju: {string.Join(", ", igre.Select(NazivIgre))}");
            PosaljiSvima(veze, "INFO", $"Igre u ovom kvizu: {string.Join(", ", igre.Select(NazivIgre))}");

            foreach (string igra in igre)
            {
                string naslov = $"===== {NazivIgre(igra).ToUpper()} =====";
                Console.WriteLine();
                Console.WriteLine(naslov);
                PosaljiSvima(veze, "INFO", "\n" + naslov);

                switch (igra)
                {
                    case Konstante.MojBroj:
                        IgrajMojBroj(veze);
                        break;

                    default:
                        PosaljiSvima(veze, "INFO", $"Igra {NazivIgre(igra)} još nije napravljena.");
                        break;
                }

                // Posle svake igre svaki igrač vidi svoje ukupne poene
                foreach (IgracVeza veza in veze)
                {
                    Posalji(veza, "INFO", $"Ukupno imate {veza.Igrac.UkupnoPoena()} poena.");
                }
            }

            Console.WriteLine();
            Console.WriteLine("===== KRAJ KVIZA =====");
            foreach (IgracVeza veza in veze)
            {
                Console.WriteLine($"  {veza.Igrac}");
            }

            foreach (IgracVeza veza in veze)
            {
                Posalji(veza, "KRAJ", $"Kraj kviza! Osvojili ste ukupno {veza.Igrac.UkupnoPoena()} poena.");
            }
        }

        // Određuje koje se igre igraju:
        //  - trening (1 igrač): igre koje je igrač izabrao
        //  - 2 igrača: igre koje su OBA izabrala; ako nemaju nijednu zajedničku,
        //    igraju se sve koje je bar jedan izabrao
        // Igre se uvek igraju redom: Moj broj -> Skočko -> Asocijacije
        static string[] OdrediIgre(List<IgracVeza> veze)
        {
            if (veze.Count == 1)
            {
                return veze[0].Igrac.Igre;
            }

            string[] redosled = { Konstante.MojBroj, Konstante.Skocko, Konstante.Asocijacije };

            string[] zajednicke = redosled
                .Where(igra => veze.All(v => v.Igrac.Igre.Contains(igra)))
                .ToArray();

            if (zajednicke.Length == 0)
            {
                zajednicke = redosled
                    .Where(igra => veze.Any(v => v.Igrac.Igre.Contains(igra)))
                    .ToArray();
            }

            // Svi igrači igraju iste igre, pa im i niz poena mora imati isti broj elemenata
            foreach (IgracVeza veza in veze)
            {
                veza.Igrac.Igre = zajednicke;
                veza.Igrac.Poeni = new double[zajednicke.Length];
            }

            return zajednicke;
        }

        // "mb" -> "Moj broj" itd.
        static string NazivIgre(string oznaka)
        {
            switch (oznaka)
            {
                case Konstante.MojBroj: return "Moj broj";
                case Konstante.Skocko: return "Skočko";
                case Konstante.Asocijacije: return "Asocijacije";
                default: return oznaka;
            }
        }

        // Šalje poruku TIP|tekst jednom igraču (ako je još povezan)
        static void Posalji(IgracVeza veza, string tip, string tekst)
        {
            if (!veza.Aktivna)
            {
                return;
            }

            try
            {
                Komunikacija.Posalji(veza.Socket, tip + "|" + tekst);
            }
            catch (SocketException)
            {
                Console.WriteLine($"Ne mogu da pošaljem poruku igraču {veza.Igrac.Ime} - veza je prekinuta.");
                veza.Aktivna = false;
            }
        }

        // Šalje istu poruku svim igračima
        static void PosaljiSvima(List<IgracVeza> veze, string tip, string tekst)
        {
            foreach (IgracVeza veza in veze)
            {
                Posalji(veza, tip, tekst);
            }
        }

        // Traži od igrača da nešto upiše i čeka njegov odgovor.
        // Vraća null ako je igrač prekinuo vezu.
        static string TraziOdgovor(IgracVeza veza, string pitanje)
        {
            Posalji(veza, "UNOS", pitanje);
            string odgovor = Komunikacija.Primi(veza.Socket);

            if (odgovor == null)
            {
                Console.WriteLine($"Igrač {veza.Igrac.Ime} je prekinuo vezu.");
            }
            else
            {
                Console.WriteLine($"  {veza.Igrac.Ime}: {odgovor}");
            }

            return odgovor;
        }

        // Šalje pitanje SVIM igračima odjednom i prikuplja njihove odgovore.
        // Socket.Select prati utičnice svih igrača istovremeno, pa server prima
        // odgovor od onog ko se PRVI javi - ne čeka igrače jednog po jednog.
        // Za svaki odgovor pamti se vreme i redosled (ko je bio prvi).
        static List<Odgovor> PrikupiOdgovore(List<IgracVeza> veze, string pitanje)
        {
            List<IgracVeza> cekamo = veze.Where(v => v.Aktivna).ToList();
            List<Odgovor> odgovori = new List<Odgovor>();

            PosaljiSvima(cekamo, "UNOS", pitanje);
            DateTime vremePitanja = DateTime.Now;

            while (cekamo.Count > 0)
            {
                // Liste za Select: utičnice igrača koji još nisu odgovorili
                List<Socket> checkRead = cekamo.Select(v => v.Socket).ToList();
                List<Socket> checkError = cekamo.Select(v => v.Socket).ToList();

                // Čekamo najviše 1 s. Posle poziva u listama ostaju samo utičnice
                // na kojima se nešto desilo (stigla poruka ili greška).
                Socket.Select(checkRead, null, checkError, 1000000);

                if (checkRead.Count == 0 && checkError.Count == 0)
                {
                    continue; // isteklo je 1 s, niko nije odgovorio - čekamo dalje
                }

                // Greška na utičnici = igrač je ispao
                foreach (Socket socket in checkError)
                {
                    IgracVeza veza = cekamo.FirstOrDefault(v => v.Socket == socket);
                    if (veza == null)
                    {
                        continue;
                    }

                    Console.WriteLine($"Greška na vezi sa igračem {veza.Igrac.Ime}.");
                    veza.Aktivna = false;
                    odgovori.Add(new Odgovor(veza, null, DateTime.Now - vremePitanja, odgovori.Count + 1));
                    cekamo.Remove(veza);
                }

                // Stigla je poruka
                foreach (Socket socket in checkRead)
                {
                    IgracVeza veza = cekamo.FirstOrDefault(v => v.Socket == socket);
                    if (veza == null)
                    {
                        continue;
                    }

                    string tekst = Komunikacija.Primi(socket);
                    TimeSpan vreme = DateTime.Now - vremePitanja;

                    if (tekst == null)
                    {
                        Console.WriteLine($"Igrač {veza.Igrac.Ime} je prekinuo vezu.");
                        veza.Aktivna = false;
                    }
                    else
                    {
                        Console.WriteLine($"  {veza.Igrac.Ime} (posle {vreme.TotalSeconds:0.0} s): {tekst}");
                    }

                    odgovori.Add(new Odgovor(veza, tekst, vreme, odgovori.Count + 1));
                    cekamo.Remove(veza);
                }
            }

            return odgovori;
        }
    }
}