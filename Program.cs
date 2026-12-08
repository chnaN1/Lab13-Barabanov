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

            Console.WriteLine("Шаг 5. Перегрузка методов:");

            Console.WriteLine(Add(2, 3));
            Console.WriteLine(Add(2.5, 3.5));
            Console.WriteLine(Add(2, 3, 4));
            Console.WriteLine();

            Console.WriteLine("Задача А. Разделитель:");

            PrintDivider();
            Console.WriteLine("Текст между разделителями");
            PrintDivider();
            Console.WriteLine();

            Console.WriteLine("Задача Г. Максимум в массиве:");

            Console.WriteLine($"Максимум: {MaxInArray(grades)}");
            Console.WriteLine();

            Console.WriteLine("Индивидуальный вариант:");

            Console.Write("Введите свою фамилию: ");
            string surname = Console.ReadLine()!.Trim();

            if (string.IsNullOrEmpty(surname))
            {
                Console.WriteLine("Фамилия не введена. Завершение работы.");
                return;
            }

            Random rnd = new(surname.Sum(c => c) + DateTime.Now.DayOfYear);

            var assigned = Enumerable.Range(1, 10)
                .OrderBy(_ => rnd.Next())
                .Take(2)
                .OrderBy(x => x)
                .ToList();

            Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");
            Console.WriteLine();

            RunVariant(assigned[0]);
            RunVariant(assigned[1]);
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

        static int Add(int a, int b)
        {
            return a + b;
        }

        static double Add(double a, double b)
        {
            return a + b;
        }

        static int Add(int a, int b, int c)
        {
            return a + b + c;
        }

        static void PrintDivider()
        {
            Console.WriteLine("-------------------");
        }

        static int MaxInArray(int[] numbers)
        {
            int max = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > max)
                {
                    max = numbers[i];
                }
            }

            return max;
        }

        static void RunVariant(int number)
        {
            switch (number)
            {
                case 1:
                    PrintDivider();
                    Console.WriteLine("Вариант 1: разделитель напечатан");
                    PrintDivider();
                    Console.WriteLine();
                    break;
                case 2:
                    Console.WriteLine($"Вариант 2. Площадь: {CalculateArea(4, 5)}");
                    Console.WriteLine();
                    break;
                case 3:
                    Console.WriteLine($"Вариант 3. IsPositive(-7) = {IsPositive(-7)}");
                    Console.WriteLine($"IsPositive(3) = {IsPositive(3)}");
                    Console.WriteLine();
                    break;
                case 4:
                    int[] numbers = { 3, 8, 2, 9 };
                    Console.WriteLine($"Вариант 4. Сумма массива: {SumArray(numbers)}");
                    Console.WriteLine();
                    break;
                case 5:
                    Console.WriteLine($"Вариант 5. ИМТ: {CalculateBmi(68.5, 1.75):F1}");
                    Console.WriteLine();
                    break;
                case 6:
                    Console.WriteLine($"Вариант 6. Гласных в слове: {CountVowels("Программирование")}");
                    Console.WriteLine();
                    break;
                case 7:
                    int[] values = { 3, 8, 2, 9 };
                    Console.WriteLine($"Вариант 7. Минимум: {MinInArray(values)}");
                    Console.WriteLine();
                    break;
                case 8:
                    Console.WriteLine($"Вариант 8. 25 °C = {CelsiusToFahrenheit(25)} °F");
                    Console.WriteLine();
                    break;
                case 9:
                    int[] search = { 4, 7, 9, 12 };
                    Console.WriteLine($"Вариант 9. ContainsValue(9): {ContainsValue(search, 9)}");
                    Console.WriteLine();
                    break;
                case 10:
                    Console.WriteLine($"Вариант 10. IsPalindrome(шалаш): {IsPalindrome("шалаш")}");
                    Console.WriteLine($"IsPalindrome(кот): {IsPalindrome("кот")}");
                    Console.WriteLine();
                    break;
            }
        }

        static double CalculateArea(double width, double height)
        {
            return width * height;
        }

        static bool IsPositive(int number)
        {
            return number > 0;
        }

        static int SumArray(int[] numbers)
        {
            int sum = 0;

            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }

            return sum;
        }

        static double CalculateBmi(double weight, double heightMeters)
        {
            return weight / (heightMeters * heightMeters);
        }

        static int CountVowels(string word)
        {
            string vowels = "аеёиоуыэюя";
            int count = 0;

            foreach (char letter in word.ToLower())
            {
                if (vowels.Contains(letter))
                {
                    count++;
                }
            }

            return count;
        }

        static int MinInArray(int[] numbers)
        {
            int min = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] < min)
                {
                    min = numbers[i];
                }
            }

            return min;
        }

        static double CelsiusToFahrenheit(double celsius)
        {
            return celsius * 9 / 5 + 32;
        }

        static bool ContainsValue(int[] numbers, int target)
        {
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == target)
                {
                    return true;
                }
            }

            return false;
        }

        static bool IsPalindrome(string word)
        {
            for (int i = 0; i < word.Length / 2; i++)
            {
                if (word[i] != word[word.Length - 1 - i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
