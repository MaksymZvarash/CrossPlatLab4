using System;

class VectorFloat
{
    protected float[] FArray;
    protected uint num;
    protected int codeError;
    protected static uint num_vec;

    public VectorFloat()
    {
        num = 1;
        FArray = new float[1];
        FArray[0] = 0;
        num_vec++;
    }

    public VectorFloat(uint size)
    {
        num = size;
        FArray = new float[size];
        for (int i = 0; i < size; i++)
            FArray[i] = 0;
        num_vec++;
    }

    public VectorFloat(uint size, float value)
    {
        num = size;
        FArray = new float[size];
        for (int i = 0; i < size; i++)
            FArray[i] = value;
        num_vec++;
    }

    ~VectorFloat()
    {
        Console.WriteLine("Vector destroyed");
    }

    public void Input()
    {
        for (int i = 0; i < num; i++)
        {
            Console.Write($"[{i}] = ");
            FArray[i] = Convert.ToSingle(Console.ReadLine());
        }
    }

    public void Print()
    {
        for (int i = 0; i < num; i++)
            Console.Write(FArray[i] + " ");
        Console.WriteLine();
    }

    public void SetValue(float value)
    {
        for (int i = 0; i < num; i++)
            FArray[i] = value;
    }

    public static uint CountVectors()
    {
        return num_vec;
    }

    public uint Size => num;

    public int CodeError
    {
        get { return codeError; }
        set { codeError = value; }
    }

    public float this[int index]
    {
        get
        {
            if (index < 0 || index >= num)
            {
                codeError = -1;
                return 0;
            }
            return FArray[index];
        }
        set
        {
            if (index < 0 || index >= num)
            {
                codeError = -1;
            }
            else
            {
                FArray[index] = value;
            }
        }
    }

    public static VectorFloat operator ++(VectorFloat v)
    {
        for (int i = 0; i < v.num; i++)
            v.FArray[i]++;
        return v;
    }

    public static VectorFloat operator --(VectorFloat v)
    {
        for (int i = 0; i < v.num; i++)
            v.FArray[i]--;
        return v;
    }

    public static bool operator true(VectorFloat v)
    {
        if (v.num == 0) return false;
        foreach (var x in v.FArray)
            if (x != 0) return true;
        return false;
    }

    public static bool operator false(VectorFloat v)
    {
        return !(v);
    }

    public static bool operator !(VectorFloat v)
    {
        return v.num != 0;
    }

    public static VectorFloat operator ~(VectorFloat v)
    {
        VectorFloat res = new VectorFloat(v.num);
        for (int i = 0; i < v.num; i++)
            res.FArray[i] = (float)Math.Floor(-v.FArray[i]);
        return res;
    }

    public static VectorFloat operator +(VectorFloat a, VectorFloat b)
    {
        int n = Math.Min((int)a.num, (int)b.num);
        VectorFloat res = new VectorFloat((uint)n);
        for (int i = 0; i < n; i++)
            res[i] = a[i] + b[i];
        return res;
    }

    public static VectorFloat operator +(VectorFloat a, float s)
    {
        VectorFloat res = new VectorFloat(a.num);
        for (int i = 0; i < a.num; i++)
            res[i] = a[i] + s;
        return res;
    }

    public static VectorFloat operator -(VectorFloat a, VectorFloat b)
    {
        int n = Math.Min((int)a.num, (int)b.num);
        VectorFloat res = new VectorFloat((uint)n);
        for (int i = 0; i < n; i++)
            res[i] = a[i] - b[i];
        return res;
    }

    public static VectorFloat operator *(VectorFloat a, float s)
    {
        VectorFloat res = new VectorFloat(a.num);
        for (int i = 0; i < a.num; i++)
            res[i] = a[i] * s;
        return res;
    }

    public static VectorFloat operator /(VectorFloat a, float s)
    {
        VectorFloat res = new VectorFloat(a.num);
        for (int i = 0; i < a.num; i++)
            res[i] = a[i] / s;
        return res;
    }

    public static bool operator ==(VectorFloat a, VectorFloat b)
    {
        if (a.num != b.num) return false;
        for (int i = 0; i < a.num; i++)
            if (a[i] != b[i]) return false;
        return true;
    }

    public static bool operator !=(VectorFloat a, VectorFloat b)
    {
        return !(a == b);
    }

    public static bool operator >(VectorFloat a, VectorFloat b)
    {
        for (int i = 0; i < Math.Min(a.num, b.num); i++)
            if (a[i] <= b[i]) return false;
        return true;
    }

    public static bool operator <(VectorFloat a, VectorFloat b)
    {
        for (int i = 0; i < Math.Min(a.num, b.num); i++)
            if (a[i] >= b[i]) return false;
        return true;
    }

    public static bool operator >=(VectorFloat a, VectorFloat b)
    {
        return a > b || a == b;
    }

    public static bool operator <=(VectorFloat a, VectorFloat b)
    {
        return a < b || a == b;
    }

    public override bool Equals(object obj)
    {
        return this == (VectorFloat)obj;
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }
}
class Program
{
    static void Main()
    {
        VectorFloat v1 = new VectorFloat(3, 2);
        VectorFloat v2 = new VectorFloat(3, 1);

        Console.WriteLine("v1:");
        v1.Print();

        Console.WriteLine("v2:");
        v2.Print();

        var v3 = v1 + v2;
        Console.WriteLine("v1 + v2:");
        v3.Print();

        Console.WriteLine($"Кількість векторів: {VectorFloat.CountVectors()}");

        if (v1)
            Console.WriteLine("v1 = true");

        Console.WriteLine("~v1:");
        (~v1).Print();
    }
}