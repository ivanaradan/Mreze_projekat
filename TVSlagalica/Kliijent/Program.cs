using System;
using Zajednicko;

namespace Klijent
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== KLIJENT - TV Slagalica ===");
            Console.WriteLine($"Server: {Konstante.ServerIp}:{Konstante.UdpPortPrijava}");
            Console.ReadKey();
        }
    }
}
