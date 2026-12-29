using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Zajednicko;

namespace Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8; // da se lepo vide č, ć, š, ž, đ
            Console.WriteLine("=== SERVER - TV Slagalica ===");

            int brojIgraca = UnesiBrojIgraca();
            List<Igrac> igraci = PrimiPrijave(brojIgraca);

            Console.WriteLine();
            Console.WriteLine("Svi igrači su prijavljeni:");
            foreach (Igrac igrac in igraci)
            {
                Console.WriteLine($"  {igrac} | igre: {string.Join(", ", igrac.Igre)}");
            }

            // Sledeći korak (dan 3): TCP konekcija sa igračima

            Console.WriteLine("Pritisnite bilo koji taster za izlaz...");
            Console.ReadKey();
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
    }
}