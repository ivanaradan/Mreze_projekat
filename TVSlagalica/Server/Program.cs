using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Zajednicko;

namespace Server
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8; // da se lepo vide č, ć, š, ž, đ
            Console.WriteLine("=== SERVER - TV Slagalica ===");

            int brojIgraca = UnesiBrojIgraca();
            bool trening = brojIgraca == 1;

            // TCP utičnicu otvaramo PRE prijava. Klijent se poveže odmah posle
            // UDP prijave, pa utičnica mora već da "sluša" (Listen).
            Socket tcpListenSocket = OtvoriTcpUticnicu();

            List<Igrac> igraci = PrimiPrijave(brojIgraca);

            Console.WriteLine();
            Console.WriteLine("Svi igrači su prijavljeni:");
            foreach (Igrac igrac in igraci)
            {
                Console.WriteLine($"  {igrac} | igre: {string.Join(", ", igrac.Igre)}");
            }

            List<IgracVeza> veze = PrihvatiKonekcije(tcpListenSocket, igraci);
            PosaljiPozdrav(veze, trening);
            CekajSpremne(veze);

            Console.WriteLine();
            Console.WriteLine("Svi igrači su spremni. Kviz počinje!");

            // Igranje svih igara redom (TokKviza.cs)
            IgrajKviz(veze);

            Console.WriteLine("Pritisnite bilo koji taster za izlaz...");
            Console.ReadKey();

            foreach (IgracVeza veza in veze)
            {
                veza.Socket.Close();
            }
            tcpListenSocket.Close();
        }

        // Pita administratora servera koliko igrača učestvuje
        static int UnesiBrojIgraca()
        {
            while (true)
            {
                Console.Write("Unesite broj igrača (1 - trening, 2 - takmičenje): ");
                string unos = Console.ReadLine();

                if (unos == "1" || unos == "2")
                {
                    return int.Parse(unos);
                }

                Console.WriteLine("Neispravan unos, pokušajte ponovo.");
            }
        }

        // ===================== UDP - PRIJAVA =====================

        // Otvara UDP utičnicu i prima poruke PRIJAVA dok se ne prijavi dovoljno igrača
        static List<Igrac> PrimiPrijave(int brojIgraca)
        {
            List<Igrac> igraci = new List<Igrac>();

            // UDP utičnica: SocketType.Dgram + ProtocolType.Udp
            Socket udpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            udpSocket.Bind(new IPEndPoint(IPAddress.Any, Konstante.UdpPortPrijava));

            Console.WriteLine($"UDP utičnica otvorena na portu {Konstante.UdpPortPrijava}.");
            Console.WriteLine($"Čekam prijave ({brojIgraca})...");

            byte[] bafer = new byte[Konstante.VelicinaBafera];
            int sledeciId = 1;

            while (igraci.Count < brojIgraca)
            {
                // ReceiveFrom upisuje u "posiljalac" adresu i port klijenta,
                // da bismo znali kome da vratimo odgovor
                EndPoint posiljalac = new IPEndPoint(IPAddress.Any, 0);
                int primljeno = udpSocket.ReceiveFrom(bafer, ref posiljalac);
                string poruka = Encoding.UTF8.GetString(bafer, 0, primljeno);

                Console.WriteLine($"Primljeno od {posiljalac}: {poruka}");

                string odgovor;
                if (ObradaPrijave.Parsiraj(poruka, out string ime, out string[] igre, out string greska))
                {
                    Igrac igrac = new Igrac(sledeciId, ime, igre);
                    sledeciId++;
                    igraci.Add(igrac);

                    // Odgovor: OK|IP adresa TCP utičnice|TCP port|ID igrača
                    odgovor = $"OK|{Konstante.ServerIp}|{Konstante.TcpPortIgra}|{igrac.Id}";
                    Console.WriteLine($"  -> Prijavljen igrač {igrac.Id}: {igrac.Ime}");
                }
                else
                {
                    odgovor = "GRESKA|" + greska;
                    Console.WriteLine($"  -> Prijava odbijena: {greska}");
                }

                byte[] odgovorBajtovi = Encoding.UTF8.GetBytes(odgovor);
                udpSocket.SendTo(odgovorBajtovi, posiljalac);
            }

            // Svi su se prijavili, UDP utičnica nam više ne treba
            udpSocket.Close();
            return igraci;
        }

        // ===================== TCP - TOK KVIZA =====================

        // Pravi TCP utičnicu koja čeka konekcije igrača
        static Socket OtvoriTcpUticnicu()
        {
            // TCP utičnica: SocketType.Stream + ProtocolType.Tcp
            Socket listenSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listenSocket.Bind(new IPEndPoint(IPAddress.Any, Konstante.TcpPortIgra));
            listenSocket.Listen(5); // najviše 5 zahteva za konekciju u redu čekanja

            // Neblokirajući režim - Accept se poziva tek kad Select javi da ima zahteva
            listenSocket.Blocking = false;

            Console.WriteLine($"TCP utičnica sluša na portu {Konstante.TcpPortIgra}.");
            return listenSocket;
        }

        // Prihvata TCP konekciju od svakog prijavljenog igrača.
        // Prva poruka koju klijent pošalje je "ID|broj", da bismo znali koji je to igrač.
        static List<IgracVeza> PrihvatiKonekcije(Socket listenSocket, List<Igrac> igraci)
        {
            List<IgracVeza> veze = new List<IgracVeza>();

            Console.WriteLine();
            Console.WriteLine("Čekam TCP konekcije igrača...");

            while (veze.Count < igraci.Count)
            {
                // Select čeka najviše 1 s da na listen utičnici stigne zahtev za konekciju.
                // Posle poziva u listi ostaju samo utičnice na kojima se nešto desilo.
                List<Socket> checkRead = new List<Socket> { listenSocket };
                Socket.Select(checkRead, null, null, 1000000);

                if (checkRead.Count == 0)
                {
                    continue; // isteklo je 1 s, nema novih konekcija - čekamo dalje
                }

                Socket klijentSocket = listenSocket.Accept();
                klijentSocket.Blocking = false; // i utičnica klijenta je neblokirajuća
                IPEndPoint adresa = klijentSocket.RemoteEndPoint as IPEndPoint;
                Console.WriteLine($"Nova TCP konekcija: {adresa.Address}:{adresa.Port}");

                string prvaPoruka = Komunikacija.Primi(klijentSocket);
                Igrac igrac = PronadjiIgraca(prvaPoruka, igraci, veze);

                if (igrac == null)
                {
                    Console.WriteLine("  -> Nepoznat igrač, konekcija se zatvara.");
                    Komunikacija.Posalji(klijentSocket, "GRESKA|Niste prijavljeni preko UDP-a.");
                    klijentSocket.Close();
                    continue;
                }

                veze.Add(new IgracVeza(igrac, klijentSocket));
                Console.WriteLine($"  -> Povezan igrač {igrac.Id}: {igrac.Ime}");
            }

            return veze;
        }

        // Iz poruke "ID|1" pronalazi igrača sa tim ID-jem koji još nije povezan
        static Igrac PronadjiIgraca(string poruka, List<Igrac> igraci, List<IgracVeza> veze)
        {
            if (poruka == null || !poruka.StartsWith("ID|"))
            {
                return null;
            }

            if (!int.TryParse(poruka.Substring(3), out int id))
            {
                return null;
            }

            foreach (Igrac igrac in igraci)
            {
                if (igrac.Id == id && !veze.Exists(v => v.Igrac.Id == id))
                {
                    return igrac;
                }
            }

            return null;
        }

        // Šalje svakom igraču pozdravnu poruku.
        // Reč "trening" se piše samo kad igra jedan igrač.
        static void PosaljiPozdrav(List<IgracVeza> veze, bool trening)
        {
            foreach (IgracVeza veza in veze)
            {
                string pozdrav = trening
                    ? $"Dobrodošli u trening igru kviza TV Slagalica, današnji takmičar je {veza.Igrac.Ime}"
                    : $"Dobrodošli u igru kviza TV Slagalica, današnji takmičar je {veza.Igrac.Ime}";

                Komunikacija.Posalji(veza.Socket, "POZDRAV|" + pozdrav);
            }
        }

        // Čeka da svi igrači pošalju SPREMAN, pa svima javi da kviz počinje.
        // Select prati utičnice SVIH igrača odjednom, pa nije bitno ko se prvi javi.
        static void CekajSpremne(List<IgracVeza> veze)
        {
            Console.WriteLine();
            Console.WriteLine("Čekam da igrači pošalju SPREMAN...");

            List<IgracVeza> cekamo = new List<IgracVeza>(veze);

            while (cekamo.Count > 0)
            {
                List<Socket> checkRead = cekamo.Select(v => v.Socket).ToList();
                Socket.Select(checkRead, null, null, 1000000);

                if (checkRead.Count == 0)
                {
                    continue; // niko se nije javio u poslednjoj sekundi
                }

                foreach (Socket socket in checkRead)
                {
                    IgracVeza veza = cekamo.First(v => v.Socket == socket);
                    string poruka = Komunikacija.Primi(socket);

                    if (poruka == null)
                    {
                        Console.WriteLine($"Igrač {veza.Igrac.Ime} je prekinuo vezu.");
                        veza.Aktivna = false;
                        cekamo.Remove(veza);
                    }
                    else if (poruka.Trim().ToUpper() == "SPREMAN")
                    {
                        Console.WriteLine($"  -> Igrač {veza.Igrac.Ime} je spreman.");
                        cekamo.Remove(veza);
                    }
                    else
                    {
                        Posalji(veza, "GRESKA", "Pošaljite SPREMAN da biste počeli.");
                    }
                }
            }

            PosaljiSvima(veze, "POCETAK", "Svi igrači su spremni. Kviz počinje!");
        }
    }
}