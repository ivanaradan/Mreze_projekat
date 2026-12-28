namespace Zajednicko
{
    // Vrednosti koje moraju biti iste i na serveru i na klijentu.
    // Kad su na jednom mestu, menjamo ih samo ovde.
    public static class Konstante
    {
        // Adresa servera (127.0.0.1 = isti računar)
        public const string ServerIp = "127.0.0.1";

        // Port UDP utičnice na koju klijenti šalju poruku PRIJAVA
        public const int UdpPortPrijava = 50001;

        // Port TCP utičnice preko koje teče kviz
        public const int TcpPortIgra = 50002;

        // Veličina bafera za prijem poruka (u bajtovima)
        public const int VelicinaBafera = 4096;

        // Oznake igara iz poruke PRIJAVA
        public const string MojBroj = "mb";
        public const string Skocko = "sk";
        public const string Asocijacije = "as";
    }
}
