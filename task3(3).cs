// ЗАПИС
using System;
using System.Linq;

record Student(string Name, string Address, string Group, double Rating);

class Program
{
    static void Main()
    {
        Console.Write("Кількість студентів: ");
        int n = int.Parse(Console.ReadLine());

        Student[] students = new Student[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\nСтудент {i + 1}:");

            Console.Write("ПІБ: ");
            string name = Console.ReadLine();

            Console.Write("Адреса: ");
            string addr = Console.ReadLine();

            Console.Write("Група: ");
            string group = Console.ReadLine();

            Console.Write("Рейтинг: ");
            double rating = double.Parse(Console.ReadLine());

            students[i] = new Student(name, addr, group, rating);
        }

        Console.Write("\nМінімальний рейтинг: ");
        double minRating = double.Parse(Console.ReadLine());

        students = students.Where(s => s.Rating >= minRating).ToArray();

        Console.WriteLine("\nНовий студент:");
        Console.Write("ПІБ: ");
        string n1 = Console.ReadLine();
        Console.Write("Адреса: ");
        string a1 = Console.ReadLine();
        Console.Write("Група: ");
        string g1 = Console.ReadLine();
        Console.Write("Рейтинг: ");
        double r1 = double.Parse(Console.ReadLine());

        students = students.Append(new Student(n1, a1, g1, r1)).ToArray();

        Console.WriteLine("\nРезультат:");
        foreach (var s in students)
        {
            Console.WriteLine($"{s.Name}, {s.Group}, {s.Rating}");
        }
    }
}