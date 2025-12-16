using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace third_lab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1st
            Console.WriteLine($"Сумма: {ParameterizedLoops.calculateSumOfRow(6)}");

            //2nd
            Console.WriteLine($"Результат: {ParameterizedLoops.degreeOfNumber(6)}");

            //3rd
            Console.WriteLine(ParameterizedLoops.isArmstrong(140, 160));

            //4th
            Console.WriteLine(ParameterizedLoops.findFriendlyPair(200, 3000));

            //5th
            Console.WriteLine(ParameterizedLoops.findDegreeOfNumber(3, 3));

            //6th
            Console.WriteLine(ParameterizedLoops.isHappyTicket(100000, 103300)); //изменить 2 параметр на 999999 (согласно условию)

            //7th
            Console.WriteLine($"Число ряда Фиббоначи под указанным порядковым номером: {ParameterizedLoops.isFibbonachi(8)}");
            
            //8th
            Console.WriteLine($"Значение функции y по схеме Горнера = {ParameterizedLoops.functionOfGorner(2)}");
        }
    }
}
