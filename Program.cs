using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Random r = new Random();
int rep = 100;
Console.WriteLine($"Ітерацій: {rep}");

List<int> ss = new List<int> { 1, 2, 3, 4, 6, 13 };
Table(ss, r);

string RandStr(Random r, int len)
{
    const string abc = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    StringBuilder sb = new StringBuilder(len);

    for (int i = 0; i < len; i++)
    {
        sb.Append(abc[r.Next(abc.Length)]);
    }

    return sb.ToString();
}

double Err(double a, int s, Random r)
{
    double sum = 0;
    int n = (int)Math.Round(a * Bloom.N);

    for (int t1 = 0; t1 < rep; t1++)
    {
        Bloom bf = new Bloom(s, r);
        HashSet<string> set = new HashSet<string>();

        int k = 0;
        while (set.Count < n)
        {
            int len = k % Bloom.Max + 1;
            string str = RandStr(r, len);
            k++;

            if (set.Add(str))
            {
                bf.Add(str);
            }
        }

        int m = 0;
        while (true)
        {
            int len = r.Next(1, Bloom.Max + 1);
            string str = RandStr(r, len);

            if (set.Contains(str))
            {
                continue;
            }

            m++;

            if (bf.Hash(str))
            {
                sum += 1.0 / m;
                break;
            }
        }
    }

    return sum / rep;
}

void Table(List<int> ss, Random r)
{
    int wa = 5;
    int ws0 = 2;
    int wp = 5;
    Console.Write("alpha".PadLeft(wa));
    Console.Write(" ");
    Console.Write("s0".PadLeft(ws0));

    for (int i = 0; i < ss.Count; i++)
    {
        Console.Write(" ");
        Console.Write(ss[i].ToString().PadLeft(wp));
    }

    Console.WriteLine();

    for (int i = 1; i <= 10; i++)
    {
        double a = i * 0.05;
        int s0 = (int)Math.Floor(Math.Log(2.0) / a);

        Console.Write(a.ToString("F2").PadLeft(wa));
        Console.Write(" ");
        Console.Write(s0.ToString().PadLeft(ws0));

        for (int j = 0; j < ss.Count; j++)
        {
            double p = Err(a, ss[j], r);
            Console.Write(" ");
            PrintVal(p, wp);
        }

        Console.Write("\x1b[0m");
        Console.WriteLine();
    }

    Console.Write("\x1b[0m");
}

void PrintVal(double x, int w)
{
    string text = $"{x:F3}".PadLeft(w);
    Console.Write(Color(text, x));
}

string Color(string text, double x)
{
    if (x < 0) x = 0;
    if (x > 1) x = 1;

    int rr;
    int gg;

    if (x <= 0.5)
    {
        rr = (int)(x * 2 * 255);
        gg = 255;
    }
    else
    {
        rr = 255;
        gg = (int)((1 - (x - 0.5) * 2) * 255);
    }

    return $"\x1b[38;2;{rr};{gg};0m{text}\x1b[0m";
}

class Bloom
{
    public const int N = 1 << 16;
    public const int Max = 100;

    int s;
    ushort[] ks;
    ulong[] t;

    public Bloom(int s, Random r)
    {
        this.s = s;
        ks = new ushort[s];
        t = new ulong[N / 64];

        HashSet<ushort> set = new HashSet<ushort>();

        for (int i = 0; i < s; i++)
        {
            ushort k = (ushort)r.Next(0, N);

            while (set.Contains(k))
            {
                k = (ushort)r.Next(0, N);
            }

            set.Add(k);
            ks[i] = k;
        }
    }

    public void Add(string str)
    {
        for (int i = 0; i < s; i++)
        {
            Set(Hpoly(ks[i], str));
        }
    }

    public bool Hash(string str)
    {
        for (int i = 0; i < s; i++)
        {
            if (!Get(Hpoly(ks[i], str)))
            {
                return false;
            }
        }

        return true;
    }

    void Set(int i)
    {
        t[i >> 6] |= 1UL << (i & 63);
    }

    bool Get(int i)
    {
        return (t[i >> 6] & (1UL << (i & 63))) != 0;
    }

    public static int Hpoly(ushort k, string str)
    {
        byte[] b = Encoding.UTF8.GetBytes(str);
        uint h = 1;

        for (int i = 0; i < b.Length; i += 2)
        {
            int x1 = b[i];
            int x2 = i + 1 < b.Length ? b[i + 1] : 0;
            int x = x1 + (x2 << 8);
            h = (h * k + (uint)x) & 65535u;
        }

        return (int)h;
    }
}