using System;

class Program
{
    // Функция для проверки существования треугольника
    static bool IsTriangleValid(int a, int b, int c)
    {
        // Проверка на неположительные числа
        if (a <= 0 || c <= 0 || b <= 0)
            return false;

        // Проверка неравенства треугольника
        if (a + b > c && a + c > b && b + c > a)
            return true;

        return false;
    }

    // Функция для определения типа треугольника
    static string DetermineTriangleType(int a, int b, int c)
    {
        // Проверка существования треугольника
        if (!IsTriangleValid(a, b, c))
        {
            return "Такого треугольника не существует";
        }

        // Определение типа треугольника
        if (a == b && b == c)
        {
            return "Равносторонний треугольник";
        }
        else if (a == b || a == c || b == c)
        {
            return "Равнобедренный треугольник";
        }
        else
        {
            return "Разносторонний треугольник";
        }
    }

    static void Main()
    {
        char choice;

        do
        {
            Console.WriteLine("=== ПРОВЕРКА ТРЕУГОЛЬНИКА ===");
            Console.WriteLine("Введите длины сторон треугольника:");

            Console.Write("Сторона A: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Сторона B: ");
            int b = int.Parse(Console.ReadLine());

            Console.Write("Сторона C: ");
            int c = int.Parse(Console.ReadLine());

            string result = DetermineTriangleType(a, b, c);
            Console.WriteLine("\nРезультат: " + result);

            Console.Write("\nНачать снова? (y/n): ");
            choice = Console.ReadKey().KeyChar;
            Console.WriteLine("\n");

        } while (choice == 'y' || choice == 'Y');

        Console.WriteLine("Программа завершена.");
    }
}