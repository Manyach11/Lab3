/*3. Да се създаде конзолно приложение, с което се дефинира едномерен масив от n дробно-десетични елемента.
 Последователно да се въведат стойности на елементите и да се намери следното:
 • Стойността и позицията на елемента с най-малка стойност 
 • Стойността и позицията на елемента с най-голяма стоиност 
 • Сумата на всички елементи 
 • Средноаритеметичната стойност на всички елементи 
Упътване: В реализацията на задачата да не се използват методи на клас Array.*/

using System;

class Program
{
    static void Main()
    {
        Console.Write("Vavedi n: ");
        int n = int.Parse(Console.ReadLine());

        decimal[] masiv = new decimal[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write("Vavedi element [" + i + "]: ");
            masiv[i] = decimal.Parse(Console.ReadLine());
        }

        decimal min = masiv[0];
        decimal max = masiv[0];
        int minIndex = 0;
        int maxIndex = 0;
        decimal suma = 0;

        for (int i = 0; i < n; i++)
        {
            if (masiv[i] < min)
            {
                min = masiv[i];
                minIndex = i;
            }

            if (masiv[i] > max)
            {
                max = masiv[i];
                maxIndex = i;
            }

            suma += masiv[i];
        }

        decimal sredno = suma / n;

        Console.WriteLine("Min element: " + min + " na poziciq " + minIndex);
        Console.WriteLine("Max element: " + max + " na poziciq " + maxIndex);
        Console.WriteLine("Suma: " + suma);
        Console.WriteLine("Sredno aritmetichno: " + sredno);
    }
}