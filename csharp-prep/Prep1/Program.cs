using System;
using System.Diagnostics.CodeAnalysis;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("What is your first name? ");
        string first = Console.ReadLine();
        Console.WriteLine("what is your last name? " );
        string second = Console.ReadLine();

        Console.WriteLine($"your name is {second}, {first} {second}.");
    }
}