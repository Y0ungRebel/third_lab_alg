using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace third_lab
{
    public class ParameterizedLoops
    {
        public static int calculateSumOfRow(int n)
        {
            int sum = 0;
            for (int i = 1; i <= n; i++)
            {
                int p = 1;
                for (int j = i; j <= 2 * i; j++) p *= j;
                sum += p;
                //Console.WriteLine($"Произведение от {i} до {2 * i} = {p}");
            }
            return sum;
        }

        public static int degreeOfNumber(int n)
        {
            int res = 1;
            if (n % 2 == 0) for (int i = 2; i <= n; i += 2) res *= i;
            else if (n % 2 != 0) for (int i = 1; i <= n; i += 2) res *= i;
            return res;
        }

        public static string isArmstrong(int a, int b)
        {
            for (int i = a; i <= b; i++)
            {
                int count = i.ToString().Length;
                double sum = 0;
                int temp = i;
                for (int j = 1; j <= count; j++)
                {
                    sum += Math.Pow(temp % 10, count);
                    temp /= 10;
                }
                if (i == sum) return $"{i} - число Армстронга";
            }
            return "";
        }

        public static string findFriendlyPair(int a, int b)
        {
            for (int n = a; n <= b; n++)
            {
                int sumN = 0;
                for (int i = 1; i <= n / 2; i++) if (n % i == 0) sumN += i;

                if (sumN >= a && sumN <= b && sumN != n)
                {
                    int sumM = 0;
                    for (int i = 1; i <= sumN / 2; i++) if (sumN % i == 0) sumM += i;
                    if (sumM == n && n < sumN) return $"Дружественная пара: {n} и {sumN}";
                }
            }
            return "";
        }

        public static int findDegreeOfNumber(int a, int b)
        {
            int res = 1;
            for (int i = 0; i < b; i++) res *= a;
            return res;
        }

        public static string isHappyTicket(int a, int b)
        {
            for (int i = a; i <= b; i++)
            {
                int first_part = i / 1000;
                int first_sum = (first_part % 10) + ((first_part / 10) % 10) + (first_part / 100);
                int second_part = i % 1000;
                int second_sum = (second_part % 10) + ((second_part / 10) % 10) + (second_part / 100);
                if (first_sum == second_sum) Console.WriteLine($"Билет {i} - счастливый");
            }
            return "";
        }

        public static int isFibbonachi(int value)
        {
            int f = 1;
            int s = 1;
            int newVal = 0;
            //Console.Write($"{f}, {s}");
            for (int n = 3; n <= value; n++)
            {
                newVal = f + s;
                f = s;
                s = newVal;
                //Console.Write($", {newVal}");
            }
            return newVal;
        }

        public static double functionOfGorner(int x)
        {
            double res = 0;
            for (int i = 1; i <= 10; i++)
            {
                int powVal = 11 - i;
                res += i * Math.Pow(x, powVal);
            }
            return res + 11;
        }
    }
}
