using System.Net.Sockets;
using Zajednicko;

namespace Server
{
    // Povezuje igrača sa njegovom TCP utičnicom na serveru,
    // da bismo znali preko koje utičnice šaljemo poruke kom igraču.
    public class IgracVeza
    {
        public Igrac Igrac { get; }
        public Socket Socket { get; }

        // false kad igrač prekine vezu - tada mu više ništa ne šaljemo
        // i ne čekamo njegove odgovore
        public bool Aktivna { get; set; } = true;

        public IgracVeza(Igrac igrac, Socket socket)
        {
            Igrac = igrac;
            Socket = socket;
        }
    }
}