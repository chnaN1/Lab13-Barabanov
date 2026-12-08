using System;
using System.Linq;

namespace Lab13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Шаг 1. Метод без параметров:");

            PrintReport();
            Console.WriteLine();

            Console.WriteLine("Шаг 2. Метод с параметрами:");

            PrintStudent("Аня", 20, "ИСП-253");
            PrintStudent("Борис", 19, "ИСП-253");
            Console.WriteLine();

            Console.WriteLine("Шаг 3. Метод, возвращающий значение:");

            double average = 4.7;
            double scholarship = CalculateScholarship(average);

            if (IsEligibleForBonus(average))
            {
                scholarship = scholarship + 500;
                Console.WriteLine($"Есть надбавка, стипендия: {scholarship}");
            }
            else
            {
                Console.WriteLine($"Стипендия: {scholarship}");
            }
            Console.WriteLine();

            Console.WriteLine("Шаг 4. Массив как параметр:");

            int[] grades = { 5, 4, 3, 5, 4 };

            Console.WriteLine($"Средний балл: {Average(grades):F2}");
            Console.WriteLine($"Пятёрок: {CountFives(grades)}");
            Console.WriteLine();
        }

        static void PrintReport()
        {
            Console.WriteLine("Отчёт по практике");
            Console.WriteLine("Студент: Барабанов Георгий");
            Console.WriteLine("Дата формирования отчёта: 15 мая");
        }

        static void PrintStudent(string name, int age, string group)
        {
            Console.WriteLine($"{name}, {age} лет, группа {group}");
        }

        static double CalculateScholarship(double averageGrade)
        {
            return averageGrade * 1000;
        }

        static bool IsEligibleForBonus(double averageGrade)
        {
            return averageGrade >= 4.5;
        }

        static double Average(int[] grades)
        {
            int sum = 0;

            for (int i = 0; i < grades.Length; i++)
            {
                sum += grades[i];
            }

            return (double)sum / grades.Length;
        }

        static int CountFives(int[] grades)
        {
            int count = 0;

            for (int i = 0; i < grades.Length; i++)
            {
                if (grades[i] == 5)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
