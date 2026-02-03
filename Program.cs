using System;
using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static void Main(string[] args)
    {


        Random r = new Random();
        Console.WriteLine("How many integers do you wish to generate?");
        int size = int.Parse(Console.ReadLine());      
        Console.WriteLine($"\nGenerated {size} Numbers");

        int[] numbers = new int [size];
        for (int i = 0; i < size; i++)
        {
            numbers[i] = r.Next(1, 10);
        }

        foreach (int number in numbers)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{number}");
            Console.ForegroundColor = ConsoleColor.White;
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Total of the numbers array = {Add(numbers)}");
        Console.WriteLine($"Product of the numbers array = {Multiply(numbers)}");
        Console.ForegroundColor = ConsoleColor.White;
    }
    static int Add(params int[] numbers)
    {
        int total = 0;
        foreach (int number in numbers)
        {
            total += number;
        }
        return total;
    }

    static int Multiply(params int[] numbers)
    {
        int total = 1;
        foreach (int number in numbers)
        {
            total *= number;
        }
        return total;
    }

}