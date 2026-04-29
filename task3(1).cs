// СТРУКТУРА
using System;
using System.Linq;

struct Student
{
    public string FullName;
    public string Address;
    public string Group;
    public double Rating;
}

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
            students[i].FullName = Console.ReadLine();

            Console.Write("Адреса: ");
            students[i].Address = Console.ReadLine();

            Console.Write("Група: ");
            students[i].Group = Console.ReadLine();

            Console.Write("Рейтинг: ");
            students[i].Rating = double.Parse(Console.ReadLine());
        }

        Console.Write("\nМінімальний рейтинг: ");
        double minRating = double.Parse(Console.ReadLine());

        // Фільтрація
        students = students.Where(s => s.Rating >= minRating).ToArray();

        // Додавання
        Console.WriteLine("\nНовий студент:");
        Student newStudent = new Student();
        Console.Write("ПІБ: ");
        newStudent.FullName = Console.ReadLine();
        Console.Write("Адреса: ");
        newStudent.Address = Console.ReadLine();
        Console.Write("Група: ");
        newStudent.Group = Console.ReadLine();
        Console.Write("Рейтинг: ");
        newStudent.Rating = double.Parse(Console.ReadLine());

        students = students.Append(newStudent).ToArray();

        // Вивід
        Console.WriteLine("\nРезультат:");
        foreach (var s in students)
        {
            Console.WriteLine($"{s.FullName}, {s.Group}, {s.Rating}");
        }
    }
}