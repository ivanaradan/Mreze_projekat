using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Zajednicko;

namespace Klijent
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== KLIJENT - TV Slagalica ===");

            if (!Prijava(out string tcpIp, out int tcpPort, out int mojId))
            {
                Zavrsi();
                return;
            }

            Console.WriteLine($"Prijava uspešna! Vaš ID je {mojId}.");
            Console.WriteLine($"Povezujem se na TCP utičnicu servera {tcpIp}:{tcpPort}...");

            Socket tcpSocket = PoveziSe(tcpIp, tcpPort, mojId);
            if (tcpSocket == null)
            {
                Zavrsi();
                return;
            }

            // Server šalje pozdravnu poruku
            string pozdrav = Komunikacija.Primi(tcpSocket);
            if (pozdrav == null || pozdrav.StartsWith("GRESKA|"))
            {
                Console.WriteLine("Server je odbio konekciju: " + Tekst(pozdrav));
                tcpSocket.Close();
                Zavrsi();
                return;
            }

            Console.WriteLine();
            Console.WriteLine(Tekst(pozdrav));

            PosaljiSpreman(tcpSocket);

            // Čekamo da server javi da kviz počinje (kad su svi igrači spremni)
            Console.WriteLine("Čekam ostale igrače...");
            string pocetak = Komunikacija.Primi(tcpSocket);
            Console.WriteLine(Tekst(pocetak));

            IgrajKviz(tcpSocket);

            tcpSocket.Close();
            Zavrsi();
        }

        static void Zavrsi()
        {
            Console.WriteLine("Pritisnite bilo koji taster za izlaz...");
            Console.ReadKey();
        }

        // Iz poruke "TIP|tekst" vraća samo tekst
        static string Tekst(string poruka)
        {
            if (poruka == null)
            {
                return "(veza sa serverom je prekinuta)";
            }

            int crta = poruka.IndexOf('|');
            return crta >= 0 ? poruka.Substring(crta + 1) : poruka;
        }

        // ===================== UDP - PRIJAVA =====================

        // Šalje poruku PRIJAVA preko UDP-a dok je server ne prihvati.
        // Vraća true i podatke o TCP utičnici ako je prijava uspela.
        static bool Prijava(out string tcpIp, out int tcpPort, out int id)
        {
            tcpIp = null;
            tcpPort = 0;
            id = 0;

            Socket udpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            udpSocket.ReceiveTimeout = 5000; // ako server ne odgovori za 5 s, odustajemo

            EndPoint serverEP = new IPEndPoint(IPAddress.Parse(Konstante.ServerIp), Konstante.UdpPortPrijava);
            byte[] bafer = new byte[Konstante.VelicinaBafera];

            Console.WriteLine("Prijavite se u formatu: PRIJAVA: [ime], [igre]");
            Console.WriteLine("Igre: mb (Moj broj), sk (Skočko), as (Asocijacije)");
            Console.WriteLine("Primer: PRIJAVA: Ivana, mb,sk,as");

            while (true)
            {
                Console.Write("> ");
                string poruka = Console.ReadLine() ?? "";

                udpSocket.SendTo(Encoding.UTF8.GetBytes(poruka), serverEP);

                try
                {
                    EndPoint odKoga = new IPEndPoint(IPAddress.Any, 0);
                    int primljeno = udpSocket.ReceiveFrom(bafer, ref odKoga);
                    string odgovor = Encoding.UTF8.GetString(bafer, 0, primljeno);

                    // Odgovor je "OK|ip|port|id" ili "GRESKA|opis"
                    string[] delovi = odgovor.Split('|');

                    if (delovi[0] == "OK" && delovi.Length == 4)
                    {
                        tcpIp = delovi[1];
                        tcpPort = int.Parse(delovi[2]);
                        id = int.Parse(delovi[3]);
                        udpSocket.Close();
                        return true;
                    }

                    string opis = delovi.Length > 1 ? delovi[1] : odgovor;
                    Console.WriteLine($"Server je odbio prijavu: {opis}");
                    Console.WriteLine("Pokušajte ponovo.");
                }
                catch (SocketException)
                {
                    Console.WriteLine("Server ne odgovara (nije pokrenut ili je partija već popunjena).");
                    udpSocket.Close();
                    return false;
                }
            }
        }

        // ===================== TCP - TOK KVIZA =====================

        // Povezuje se na TCP utičnicu servera i odmah šalje svoj ID,
        // da bi server znao koji je igrač na ovoj konekciji
        static Socket PoveziSe(string ip, int port, int id)
        {
            Socket tcpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            try
            {
                tcpSocket.Connect(new IPEndPoint(IPAddress.Parse(ip), port));
            }
            catch (SocketException)
            {
                Console.WriteLine("Ne mogu da se povežem na TCP utičnicu servera.");
                tcpSocket.Close();
                return null;
            }

            Komunikacija.Posalji(tcpSocket, "ID|" + id);
            return tcpSocket;
        }

        // Prima poruke od servera i reaguje na njih dok ne stigne KRAJ.
        // Klijent ne zna pravila igara - samo ispisuje šta server pošalje
        // i šalje serveru ono što igrač upiše.
        static void IgrajKviz(Socket tcpSocket)
        {
            while (true)
            {
                string poruka = Komunikacija.Primi(tcpSocket);
                if (poruka == null)
                {
                    Console.WriteLine("Veza sa serverom je prekinuta.");
                    return;
                }

                // "TIP|tekst" -> tip i tekst
                int crta = poruka.IndexOf('|');
                string tip = crta >= 0 ? poruka.Substring(0, crta) : poruka;
                string tekst = crta >= 0 ? poruka.Substring(crta + 1) : "";

                switch (tip)
                {
                    case "INFO":
                        Console.WriteLine(tekst);
                        break;

                    case "UNOS":
                        Console.Write(tekst + " ");
                        string unos = Console.ReadLine() ?? "";
                        Komunikacija.Posalji(tcpSocket, unos);
                        break;

                    case "KRAJ":
                        Console.WriteLine();
                        Console.WriteLine(tekst);
                        return;

                    case "GRESKA":
                        Console.WriteLine("Greška: " + tekst);
                        break;

                    default:
                        Console.WriteLine(tekst);
                        break;
                }
            }
        }

        // Traži od korisnika da upiše SPREMAN i šalje to serveru
        static void PosaljiSpreman(Socket tcpSocket)
        {
            while (true)
            {
                Console.Write("Upišite SPREMAN za početak kviza: ");
                string unos = (Console.ReadLine() ?? "").Trim();

                if (unos.ToUpper() == "SPREMAN")
                {
                    Komunikacija.Posalji(tcpSocket, "SPREMAN");
                    return;
                }

                Console.WriteLine("Morate upisati SPREMAN.");
            }
        }
    }
}