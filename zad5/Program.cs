/*5. Да се дефинира двумерен масив от имената на месеците и броя на дните във всеки месец. 
Да се изведе информация всеки месец какъв брой дни има. 
Упътване: Да се използват масиви от тип string. Информацията за броя на дните да е представена като низове, 
а не като числови стойности.*/

using System;
class Program
{
    static void Main()
    {
        string[,] meseci =
        {
            {"Yanuary","31"},
            {"February","28"},
            {"March","31"},
            {"April","30"},
            {"May","31"},
            {"June","30"},
            {"July","31"},
            {"August","31"},
            {"September","30"},
            {"Oktober","31"},
            {"November","30"},
            {"December","31"}
        };

        for (int i = 0; i < 12; i++)
        {
            Console.WriteLine(meseci[i, 0] + " ima " + meseci[i, 1] + " dni.");
        }
    }
}