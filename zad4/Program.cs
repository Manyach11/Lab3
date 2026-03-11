/*4. Да се създаде конзолно приложение на С#, с което се дефинира едномерен масив от n целочислени елемента.
Да се въведат стойности на елементите и да се създаде втори масив, в който да се копират само 
положителните елементи от първия масив. Да се изведат на екрана стойностите на двата масива. 
Упътване: Да се определи колко от елементите на първия масив са положителни числа. 
Тази стойност определя размера на втория масив. Ако достъпът до елементите на първия масив е чрез индекс, 
то стойностите на индексите на първия и на втория масив са различни. 
За да се избегне работа с два индекса в решението може да се използва конструкция foreach.*/

using System;

class Program
{
    static void Main()
    {
        Console.Write("Vavedi n: ");
        int n = int.Parse(Console.ReadLine());

        int[] masiv = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write("Vavedi element [" + i + "]: ");
            masiv[i] = int.Parse(Console.ReadLine());
        }

        int broi = 0;

        foreach (int x in masiv)
        {
            if (x > 0)
                broi++;
        }

        int[] polojitelni = new int[broi];

        int index = 0;

        foreach (int x in masiv)
        {
            if (x > 0)
            {
                polojitelni[index] = x;
                index++;
            }
        }

        Console.WriteLine("Parvi masiv:");

        foreach (int x in masiv)
            Console.WriteLine(x);

        Console.WriteLine("Polojitelni elementi:");

        foreach (int x in polojitelni)
            Console.WriteLine(x);
    }
}