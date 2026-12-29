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
                Console.WriteLine("Pritisnite bilo koji taster za izlaz...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Prijava uspešna! Vaš ID je {mojId}.");
            Console.WriteLine($"TCP utičnica servera: {tcpIp}:{tcpPort}");

            // Sledeći korak (dan 3): povezivanje na TCP utičnicu servera

            Console.WriteLine("Pritisnite bilo koji taster za izlaz...");
            Console.ReadKey();
        }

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
    }
}