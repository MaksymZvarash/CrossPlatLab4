using System;

class Trapeze
{
    private int a, b, h;
    private int color;

    public Trapeze(int a, int b, int h, int color)
    {
        this.a = a;
        this.b = b;
        this.h = h;
        this.color = color;
    }

    public int A { get => a; set => a = value; }
    public int B { get => b; set => b = value; }
    public int H { get => h; set => h = value; }
    public int Color { get => color; }

    public int this[int index]
    {
        get
        {
            return index switch
            {
                0 => a,
                1 => b,
                2 => h,
                3 => color,
                _ => throw new IndexOutOfRangeException("Неправильний індекс!")
            };
        }
        set
        {
            switch (index)
            {
                case 0: a = value; break;
                case 1: b = value; break;
                case 2: h = value; break;
                case 3: color = value; break;
                default: throw new IndexOutOfRangeException("Неправильний індекс!");
            }
        }
    }

    public double Area() => (a + b) / 2.0 * h;

    public double Perimeter()
    {
        double side = Math.Sqrt(Math.Pow((a - b) / 2.0, 2) + h * h);
        return a + b + 2 * side;
    }

    public bool IsValid()
    {
        return a > 0 && b > 0 && h > 0;
    }

    public static Trapeze operator ++(Trapeze t)
    {
        t.a++;
        t.b++;
        return t;
    }

    public static Trapeze operator --(Trapeze t)
    {
        t.a--;
        t.b--;
        return t;
    }

    public static Trapeze operator *(Trapeze t, int k)
    {
        return new Trapeze(t.a * k, t.b, t.h * k, t.color);
    }

    public static Trapeze operator *(int k, Trapeze t)
    {
        return t * k;
    }

    public static bool operator true(Trapeze t)
    {
        return t.IsValid();
    }

    public static bool operator false(Trapeze t)
    {
        return !t.IsValid();
    }

    public static implicit operator string(Trapeze t)
    {
        return $"{t.a},{t.b},{t.h},{t.color}";
    }

    public static explicit operator Trapeze(string s)
    {
        string[] parts = s.Split(',');

        if (parts.Length != 4)
            throw new FormatException("Невірний формат рядка!");

        return new Trapeze(
            int.Parse(parts[0]),
            int.Parse(parts[1]),
            int.Parse(parts[2]),
            int.Parse(parts[3])
        );
    }

    public void Print()
    {
        Console.WriteLine($"a={a}, b={b}, h={h}, color={color}");
    }
}

class Program
{
    static void Main()
    {
        Trapeze t = new Trapeze(3, 5, 4, 1);

        Console.WriteLine(t[0]);
        t[1] = 10;

        t++;
        t.Print();

        t = t * 2;
        t.Print();

        if (t)
            Console.WriteLine("Трапеція існує");
        else
            Console.WriteLine("Трапеція не існує");

        string s = t;
        Console.WriteLine(s);
        Trapeze t2 = (Trapeze)"7,7,7,2";
        t2.Print();
    }
}