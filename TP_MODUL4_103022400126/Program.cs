using System;

class Program
{
    static void Main(string[] args)
    {
       string kelurahan = "Batununggal";
        Console.WriteLine($"Kode pos {kelurahan} adalah: {KodePos.getKodePos(kelurahan)}");
        Console.WriteLine();

        DoorMachine pintu = new DoorMachine(); 
        pintu.BukaPintu();                     
        pintu.KunciPintu();                    
        pintu.KunciPintu();                    
        pintu.BukaPintu();                     
    }
}