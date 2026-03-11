/*Да се създаде конзолно приложение на C#, което се дефинира едномерен масив от п реални елемента с двойна точност.
Стойността на п се въвежда от клавиатурата.
Да се въведат стойност на елементите и да се изведат елементите с четен и нечетен ндекс. Използвам foreach*/
using System;

class Program
{
    static void Main()
    {
        Console.Write("Vuvedete broi elementi n: ");
        int n = int.Parse(Console.ReadLine());

        double[] arr = new double[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"arr[{i}] = ");
            arr[i] = double.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nElementi s cheten indeks:");
        int index = 0;
        foreach (double num in arr)
        {
            if (index % 2 == 0)
            {
                Console.WriteLine(num);
            }
            index++;

        }

        Console.WriteLine("\nElementi s necheten indeks:");
        index = 0;
        foreach (double num in arr)
        {
            if (index % 2 != 0)
            {
                Console.WriteLine(num);
            }
            index++;
        }
    }
}