using System;
using Zajednicko;

namespace Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SERVER - TV Slagalica ===");
            Console.WriteLine($"UDP port za prijavu: {Konstante.UdpPortPrijava}");
            Console.WriteLine($"TCP port za igru: {Konstante.TcpPortIgra}");
            Console.ReadKey();
        }
    }
}