﻿using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab02: IL, HEX, Debug vs Release");
        Console.WriteLine($"Add(2, 3) = {Add(2, 3)}");

        
        SumTo(100_000_000);

        Console.WriteLine("Замеры SumTo(1_000_000_000):");
        for (int run = 1; run <= 5; run++)
        {
            Stopwatch sw = Stopwatch.StartNew();
            long sum = SumTo(1_000_000_000);
            sw.Stop();
            Console.WriteLine($"Запуск {run}: {sw.ElapsedMilliseconds} мс (сумма {sum:N0})");
        }
    }

    static long Add(long a, long b)
    {
        return a + b;
    }

    static long SumTo(long n)
    {
        long sum = 0;
        for (long i = 1; i <= n; i++)
        {
            sum += i;
        }
        return sum;
    }
}