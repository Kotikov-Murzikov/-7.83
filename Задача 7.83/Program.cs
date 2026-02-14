
using System;
class Program
{
    static void Main()
    {
        Console.Write("Kolichestvo n: ");
        int n = int.Parse(Console.ReadLine());

        bool h = false;
        for (int i = 0; i <= n; i++)
        {
            int c = int.Parse(Console.ReadLine());
            if (c % 2 == 0)
                h = true;
        }
        Console.WriteLine($"{h}");


    }
}