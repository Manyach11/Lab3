/*6. Да се създаде конзолно приложение, с което се обработват следните метереологични данни: 
измерени са температури в дадени станции и се извлича следната информация – в коя станция е измерена най-висока 
и в коя най-ниска температура; каква е температурната разлика между двете температури.
Да се отчита и факта, че в повече от една станции може да е измерена еднаква температура. 
Упътване: Да се създадат два масива – единият да съдържа имената на станциите, а втория – измерените температури. 
Да се реализира търсене на стойност и на индекс на най-голям и най-малък елемент на масива с измерени температури.
Да се направи проверка дали има повече от един елементи, които имат еднаква стойност.*/

using System;

class Program
{
    static void Main()
    {
        string[] stancii = { "Sofia", "Plovdiv", "Varna", "Burgas", "Ruse" };
        double[] temperaturi = { 22.5, 25.3, 24.1, 25.3, 20.8 };

        double max = temperaturi[0];
        double min = temperaturi[0];

        for (int i = 0; i < temperaturi.Length; i++)
        {
            if (temperaturi[i] > max)
                max = temperaturi[i];

            if (temperaturi[i] < min)
                min = temperaturi[i];
        }

        Console.WriteLine("Nai-visoka temperatura:");

        for (int i = 0; i < temperaturi.Length; i++)
        {
            if (temperaturi[i] == max)
                Console.WriteLine(stancii[i] + " - " + max);
        }

        Console.WriteLine("Nai-niska temperatura:");

        for (int i = 0; i < temperaturi.Length; i++)
        {
            if (temperaturi[i] == min)
                Console.WriteLine(stancii[i] + " - " + min);
        }

        Console.WriteLine("Temperaturna razlika: " + (max - min));
    }
}