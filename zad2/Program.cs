/* Да се създаде конзолно приложение, което създава масив с 20 елемента от целочислен тип 
и да се инициализира всеки от елементите със стойност, равна на индекса на елемента умножен по 5. 
Елементите на масива да се изведат на конзолата.*/

using System;

class Program
{
    static void Main()
    {
        int[] masiv = new int[20];

        for (int i = 0; i < masiv.Length; i++)
        {
            masiv[i] = i * 5;
        }

        Console.WriteLine("Elementite na masiva:");

        foreach (int x in masiv)
        {
            Console.WriteLine(x);
        }
    }
}