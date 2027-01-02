using System;
using System.Net.Sockets;
using System.Text;

namespace Zajednicko
{
    // Pomoćna klasa za slanje i prijem tekstualnih poruka preko TCP-a.
    //
    // PROBLEM: TCP je tok bajtova. Jedan Send ne znači jedan Receive -
    // dve poruke mogu stići spojene, ili jedna poruka u dva dela (Vežbe 7).
    //
    // REŠENJE: ispred svake poruke šaljemo njenu dužinu (4 bajta, int).
    // Primalac prvo pročita 4 bajta, sazna koliko je poruka dugačka,
    // pa čita tačno toliko bajtova.
    public static class Komunikacija
    {
        // Šalje jednu poruku: [dužina - 4 bajta][tekst poruke]
        public static void Posalji(Socket socket, string poruka)
        {
            byte[] podaci = Encoding.UTF8.GetBytes(poruka);
            byte[] duzina = BitConverter.GetBytes(podaci.Length);

            PosaljiSve(socket, duzina);
            PosaljiSve(socket, podaci);
        }

        // Prima jednu celu poruku. Vraća null ako je druga strana prekinula vezu.
        public static string Primi(Socket socket)
        {
            byte[] duzinaBajtovi = PrimiTacno(socket, 4);
            if (duzinaBajtovi == null)
            {
                return null;
            }

            int duzina = BitConverter.ToInt32(duzinaBajtovi, 0);
            if (duzina == 0)
            {
                return "";
            }

            byte[] podaci = PrimiTacno(socket, duzina);
            if (podaci == null)
            {
                return null;
            }

            return Encoding.UTF8.GetString(podaci);
        }

        // Send može poslati manje bajtova nego što smo tražili,
        // zato šaljemo u petlji dok ne pošaljemo sve.
        private static void PosaljiSve(Socket socket, byte[] bajtovi)
        {
            int poslato = 0;

            while (poslato < bajtovi.Length)
            {
                try
                {
                    poslato += socket.Send(bajtovi, poslato, bajtovi.Length - poslato, SocketFlags.None);
                }
                catch (SocketException ex) when (ex.SocketErrorCode == SocketError.WouldBlock)
                {
                    // Neblokirajuća utičnica: bafer za slanje je pun, sačekamo malo
                    socket.Poll(100000, SelectMode.SelectWrite);
                }
            }
        }

        // Receive može vratiti manje bajtova nego što nam treba,
        // zato primamo u petlji dok ne dobijemo tačno "broj" bajtova.
        private static byte[] PrimiTacno(Socket socket, int broj)
        {
            byte[] bafer = new byte[broj];
            int primljeno = 0;

            while (primljeno < broj)
            {
                int procitano;

                try
                {
                    procitano = socket.Receive(bafer, primljeno, broj - primljeno, SocketFlags.None);
                }
                catch (SocketException ex) when (ex.SocketErrorCode == SocketError.WouldBlock)
                {
                    // Neblokirajuća utičnica: ostatak poruke još nije stigao, sačekamo malo
                    socket.Poll(100000, SelectMode.SelectRead);
                    continue;
                }

                if (procitano == 0)
                {
                    return null; // druga strana je zatvorila vezu
                }

                primljeno += procitano;
            }

            return bafer;
        }
    }
}