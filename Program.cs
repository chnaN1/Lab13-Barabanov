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
    }
}
