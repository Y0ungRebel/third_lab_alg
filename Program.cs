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

            //Console.Write("Введите n: ");
            //int n = Convert.ToInt32(Console.ReadLine());
            //int sum = 0;
            //for (int i = 1; i <= n; i++)
            //{
            //    int p = 1;
            //    for (int j = i; j <= 2 * i; j++) p *= j;
            //    sum += p;
            //    Console.WriteLine($"Произведение от {i} до {2 * i} = {p}");
            //}
            //Console.WriteLine($"\nСумма: {sum}");



            //2nd

            //Console.Write("Введите n: ");
            //int n = Convert.ToInt32(Console.ReadLine());
            //int res = 1;
            //if (n % 2 == 0) for (int i = 2; i <= n; i += 2) res *= i;
            //else if (n % 2 != 0) for (int i = 1; i <= n; i += 2) res *= i;
            //Console.WriteLine($"\nРезультат: {res}");



            //3rd

            //Console.Write("Введите первое число интервала: ");
            //int a = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите второе число интервала: ");
            //int b = Convert.ToInt32(Console.ReadLine());
            //for (int i = a; i <= b; i++)
            //{
            //    int count = i.ToString().Length;
            //    double sum = 0;
            //    int temp = i;
            //    for (int j = 1; j <= count; j++)
            //    {                    
            //        sum += Math.Pow(temp % 10, count);
            //        temp /= 10;
            //    }
            //    if (i == sum) Console.WriteLine($"{i} - число Армстронга");
            //}



            //4th

            //Console.Write("Введите первое число интервала: ");
            //int a = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите второе число интервала: ");
            //int b = Convert.ToInt32(Console.ReadLine());
            //for (int n = a; n <= b; n++)
            //{
            //    int sumN = 0;
            //    for (int i = 1; i <= n / 2; i++) if (n % i == 0) sumN += i;

            //    if (sumN >= a && sumN <= b && sumN != n)
            //    {
            //        int sumM = 0;
            //        for (int i = 1; i <= sumN / 2; i++) if (sumN % i == 0) sumM += i;
            //        if (sumM == n && n < sumN)  Console.WriteLine($"Дружественная пара: {n} и {sumN}");
            //    }
            //}



            //5th

            //Console.Write("Введите число: ");
            //int a = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите степень: ");
            //int b = Convert.ToInt32(Console.ReadLine());
            //int res = 1;
            //for (int i = 0; i < b; i++) res *= a;
            //Console.WriteLine($"Число {a} в степени {b} = {res}");



            //6th

            //for (int i = 100000; i <= 999999; i++)
            //{
            //    int first_part = i / 1000;
            //    int first_sum = (first_part % 10) + ((first_part / 10) % 10) + (first_part / 100);
            //    int second_part = i % 1000;
            //    int second_sum = (second_part % 10) + ((second_part / 10) % 10) + (second_part / 100);
            //    if (first_sum == second_sum) Console.WriteLine($"Билет {i} - счастливый");
            //}



            //7th

            //Console.Write("Введите порядковый номер: ");
            //int value = Convert.ToInt32(Console.ReadLine());
            //int f = 1;
            //int s = 1;
            //int newVal = 0;
            //Console.Write($"{f}, {s}");
            //for (int n = 3; n <= value; n++)
            //{
            //    newVal = f + s;
            //    f = s;
            //    s = newVal;
            //    Console.Write($", {newVal}");
            //}
            //Console.WriteLine($"\nЧисло ряда Фиббоначи под №{value} - {newVal}");



            //8th

            //Console.Write("Введите значение x: ");
            //int x = Convert.ToInt32(Console.ReadLine());
            //double res = 0;
            //for (int i = 1; i <= 10; i++)
            //{
            //    int powVal = 11 - i;
            //    res += i * Math.Pow(x, powVal);
            //}
            //Console.WriteLine($"Значение функции y по схеме Горнера (при x = {x}) = {res + 11}");
        }
    }
}
