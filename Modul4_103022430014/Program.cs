using Modul4_103022430014;
using System;

class Program
{
    static void Main(string[] args)
    {
        KodePaket kodePaket = new KodePaket();
        Console.WriteLine("Kode Family:  " + kodePaket.getKodePaket("Family"));
        Console.ReadLine();
    }
}