using System;
class Program
{
    static void Main(string[] args)
    {
        String[] input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        
        int centimeterH = int.Parse(input[0]);
        int aHossz = int.Parse(input[1]);
        int bHossz = int.Parse(input[2]);
        int aMennyiKell = new int();
        int bMennyiKell = new int();

        int legnagyobbA = centimeterH / aHossz;
        
        for (int a = 1; a <= legnagyobbA; a++)
        {
            int b = (centimeterH - a * aHossz) / bHossz;
            if (b >= 1 && a * aHossz + b * bHossz == centimeterH)
            {
                aMennyiKell = a;
                bMennyiKell = b;
                Console.WriteLine($"{aMennyiKell} {bMennyiKell}");
                return;
            }
        }
        if (centimeterH % aHossz == 0)
        {
            aMennyiKell = centimeterH / aHossz;
            bMennyiKell = 0;
            Console.WriteLine($"{aMennyiKell} {bMennyiKell}");
            return;
        }
        if (centimeterH % bHossz == 0)
        {
            bMennyiKell = centimeterH / bHossz;
            aMennyiKell = 0;
            Console.WriteLine($"{aMennyiKell} {bMennyiKell}");
            return;
        } 
        
        Console.WriteLine($"{aMennyiKell} {bMennyiKell}");
    }
}