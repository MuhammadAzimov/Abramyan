using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;

namespace Zadacha.Abramyan;

public class Func
{/*
    //func 1

    static int  Sing(double x)
    {
        if (x < 0)
        {
            Console.WriteLine(-1);
        }
        else if (x == 0)
        {
            Console.WriteLine(0);
            
        }
        else
        {
            Console.WriteLine(1);
        }

        
    }

    static void Main()
    {
        double a=double.Parse(Console.RdLine());
        double b=double.Parse(Console.RdLine());

        int result = Sing(a) + Sing(b);
        Console.WriteLine(Sing (a) );
        Console.WriteLine(Sing (b));
    }
    
    //func 2

    static double RootCount(double a, double b, double c)
    {
        double d= (b * b) - (4 * a * c);
        return d;

        if (d > 0)
        {
            Console.WriteLine(2); 
        }
        else if (d == 0)
        {
            Console.WriteLine(1);
        }
        else
        {
            Console.WriteLine(0);
        }
    }

    static void Main()
    {
        double a=double.Parse(Console.RdLine());
        double b=double.Parse(Console.RdLine());
        double c=double.Parse(Console.RdLine());
        double result = RootCount(a,b,c);
        Console.WriteLine($"{a}{b}{c}");
    }
    
    //func 3
    
    static double CircleS(double r)
    {
        return 3.14 * r * r;
    }

    static void Main()
    {
        for (int i = 1; i <= 3; i++)
        {
           
            double r = double.Parse(Console.RdLine());
            Console.WriteLine($" {i} {CircleS(r)}");
        }
    }
    //func 4
    static double RingS(double R1, double R2)
    {
        return 3.14 * R1 * R1 - 3.14 * R2 * R2;
    }

    static void Main()
    {
        for (int i = 1; i <= 3; i++)
        {
            
            double r1 = double.Parse(Console.RdLine());
            double r2 = double.Parse(Console.RdLine());
            Console.WriteLine($"{i} = {RingS(r1, r2)}");
        }
    }
    //finc 5
    static doubletriangleP(double a, double h)
    {
        double halfA = a / 2.0;
        double b = Math.Sqrt(halfA * halfA + h * h);
        return a + 2 * b;
    }

    static void Main()
    {
        for (int i = 1; i <= 3; i++)
        {
            double a = double.Parse(Console.RdLine());
        
            double h = double.Parse(Console.RdLine());
            Console.WriteLine($"{i} = {TriangleP(a, h)}");
        }
    }
    //func 6
    static int SumRange(int A, int B)
    {
        if (A > B)
            return 0;

        int sum = 0;
        for (int i = A; i <= B; i++)
        {
            sum += i;
        }
        return sum;
    }

    static void Main()
    {
        int A = int.Parse(Console.RdLine());
        int B = int.Parse(Console.RdLine());
        int C = int.Parse(Console.RdLine());

        Console.WriteLine($" {SumRange(A, B)}");
        Console.WriteLine($" {SumRange(B, C)}");
    //func 7
    static double Calc(double A, double B, int Op)
    {
        switch (Op)
        {
            case 1:
                return A - B;
            case 2:
                return A * B;
            case 3:
                return A / B;
            default:
                return A + B;
        }
    }

    static void Main()
    {
       
        double A = double.Parse(Console.RdLine());
        
        double B = double.Parse(Console.RdLine());

        int N1 = int.Parse(Console.RdLine());
      
        int N2 = int.Parse(Console.RdLine());
       
        int N3 = int.Parse(Console.RdLine());

        Console.WriteLine($" {Calc(A, B, N1)}");
        Console.WriteLine($" {Calc(A, B, N2)}");
        Console.WriteLine($" {Calc(A, B, N3)}");
    }
    //func 8
    static int Quarter(double x, double y)
    {
        if (x > 0 && y > 0)
            return 1;
        if (x < 0 && y > 0)
            return 2;
        if (x < 0 && y < 0)
            return 3;
        return 4;
    }

    static void Main()
    {
        for (int i = 1; i <= 3; i++)
        {0--
        
            double x = double.Parse(Console.RdLine());
        
            double y = double.Parse(Console.RdLine());
            Console.WriteLine($"{Quarter(x, y)}");
        }
    }
    //func 9
    static bool Even(int K)
    {
        return K % 2 == 0;
    }

    static void Main()
    {
        int evenCount = 0;

        for (int i = 1; i <= 10; i++)
        {
           
            int k = int.Parse(Console.RdLine());
            if (Even(k))
            {
                evenCount++;
            }
        }

        Console.WriteLine($" {evenCount}");
    }
    //finc 10
    static bool IsSquare(int K)
    {
        if (K < 0)
            return false;

        int r = (int)Math.Sqrt(K);
        return r * r == K;
    }

    static void Main()
    {
        int squareCount = 0;

        for (int i = 1; i <= 10; i++)
        {
           
            int k = int.Parse(Console.RdLine());
            if (IsSquare(k))
            {
                squareCount++;
            }
        }

        Console.WriteLine($" {squareCount}");
    }
    
    
    
    
    //func 11
    static bool IsPower5(int k)
    {
        if (k <= 0) return false;
        while (k > 1 && k % 5 == 0)
        {
            k /= 5;
        }
        return k == 1;
    }

    static void Main()
    {
        int count = 0;
        for (int i = 0; i < 10; i++)
        {
            int k = int.Parse(Console.RdLine()!);
            if (IsPower5(k))
            {
                count++;
            }
        }
        Console.WriteLine(count);
    }
    //func 12
    static bool IsPowerN(int k, int n)
    {
        if (k <= 0 || n <= 1) return false;
        while (k > 1 && k % n == 0)
        {
            k /= n;
        }
        return k == 1;
    }

    static void Main()
    {
        int n = int.Parse(Console.RdLine()!);
        int count = 0;

        for (int i = 0; i < 10; i++)
        {
            int k = int.Parse(Console.RdLine()!);
            if (IsPowerN(k, n))
            {
                count++;
            }
        }
        Console.WriteLine(count);
    }
    //func 13
    static bool IsPe(int n)
    {
        if (n <= 1) return false;
        for (int i = 2; i * i <= n; i++)
        {
            if (n % i == 0)
            {
                return false;
            }
        }
        return true;
    }

    static void Main()
    {
        int count = 0;
        for (int i = 0; i < 10; i++)
        {
            int n = int.Parse(Console.RdLine()!);
            if (IsPe(n))
            {
                count++;
            }
        }
        Console.WriteLine(count);
    }
    //func 14
    static int DigitCount(int k)
    {
        int count = 0;
        while (k > 0)
        {
            k /= 10;
            count++;
        }
        return count;
    }

    static void Main()
    {
        for (int i = 0; i < 5; i++)
        {
            int k = int.Parse(Console.RdLine()!);
            Console.WriteLine(DigitCount(k));
        }
    }
    //func 15
    static int DigitN(int k, int n)
    {
        for (int i = 1; i < n; i++)
        {
            k /= 10;
        }
        if (k == 0) return -1;
        return k % 10;
    }

    static void Main()
    {
        for (int i = 0; i < 5; i++)
        {
            int k = int.Parse(Console.RdLine()!);
            for (int pos = 1; pos <= 5; pos++)
            {
                Console.Write(DigitN(k, pos) + " ");
            }
            Console.WriteLine();
        }
    }
    //func 16
    static bool IsPalindrome(int k)
    {
        int original = k;
        int reversed = 0;

        while (k > 0)
        {
            reversed = reversed * 10 + (k % 10);
            k /= 10;
        }
        return original == reversed;
    }

    static void Main()
    {
        int count = 0;
        for (int i = 0; i < 10; i++)
        {
            int k = int.Parse(Console.RdLine()!);
            if (IsPalindrome(k))
            {
                count++;
            }
        }
        Console.WriteLine(count);
    }
    // func 17
    
    //func 18
    
    //func 19
    static double Fact(int n)
    {
        double res = 1.0;
        for (int i = 2; i <= n; i++)
        {
            res *= i;
        }
        return res;
    }

    static void Main()
    {
        for (int i = 0; i < 5; i++)
        {
            int n = int.Parse(Console.RdLine()!);
            Console.WriteLine(Fact(n));
        }
    }
    //func 20
    static double Fact2(int n)
    {
        double res = 1.0;
        for (int i = n; i >= 1; i -= 2)
        {
            res *= i;
        }
        return res;
    }

    static void Main()
    {
        for (int i = 0; i < 5; i++)
        {
            int n = int.Parse(Console.RdLine()!);
            Console.WriteLine(Fact2(n));
        }
    }
     
    
    //finc 21

    static void Fib(int n)
    {
        if (n == 1 || n == 2)
        {
            Console.WriteLine(1 );
        }
       int f1 = 1;
       int f2 = 2;
       int fk = 0;
       for (int i = 0; i <= n; i++)
       {
           fk = f1 + f2;
           f1 = f2;
           f2 = fk;
       }

       Console.WriteLine(fk);
    }

    static void Main()
    {
        for(int i=1;i<=5;i++)
        {
            int n = int.Parse(Console.RdLine());
            int t = Fib(n);
            Console.WriteLine(t);

        }
    
    }
    
    //func 22

    static int  kub(int a)
    {
        int r = a * a * a;
        return r;
        
    }

    static void Main()
    {
        int a=int.Parse(Console.RdLine());
        kub(int a);
        Console.WriteLine(kub);
    }
    
    //func 23
    static double   cub(double a, out double p2, out double p3, out double p4)
    {
        p2 = a * a;
        p3 = p2 * a;
        p4 = p3 * a;
     
        
    }

    static void Main()
    {
        int a=int.Parse(Console.RdLine());
        cub(double a, out double p2, out double p3, out double p4);
        Console.WriteLine(cub);
    }
    
    //func 24

    static void Mn(double x, double y, out double aMn, out double gMn)
    {
        aMn = (x + y) / 2.0;
        gMn = Math.Sqrt(x * y);
    }

    static void Main()
    {
        double a = double.Parse(Console.RdLine());
        double b = double.Parse(Console.RdLine());
        double c = double.Parse(Console.RdLine());
        double d = double.Parse(Console.RdLine());

        double am, gm;

        Mn(a, b, out am, out gm);
        Console.WriteLine($" {am}, {gm}");

        Mn(a, c, out am, out gm);
        Console.WriteLine($" {am}, {gm}");

        Mn(a, d, out am, out gm);
        Console.WriteLine($" {am}, {gm}");
    }
    
    //func 25
    
    static voidtr(double a, out double p, out double s)
    {
        p = 3 * a;
        s = (a * a * Math.Sqrt(3)) / 4.0;
    }

    static void Main()
    {
        for (int i = 0; i < 3; i++)
        {
            double a = double.Parse(Console.RdLine());
           tr(a, out double p, out double s);
            Console.WriteLine($"P = {p}, S = {s}");
        }
    }
    
    //func 26
    
    static void Re(double x1, double y1, double x2, double y2, out double p, out double s)
    {
        double width = Math.Abs(x2 - x1);
        double height = Math.Abs(y2 - y1);
        p = 2 * (width + height);
        s = width * height;
    }

    static void Main()
    {
        for (int i = 0; i < 3; i++)
        {
            double x1 = double.Parse(Console.RdLine());
            double y1 = double.Parse(Console.RdLine());
            double x2 = double.Parse(Console.RdLine());
            double y2 = double.Parse(Console.RdLine());

            Re(x1, y1, x2, y2, out double p, out double s);
            Console.WriteLine($"P = {p}, S = {s}");
        }
    }
    
    //func 27
    
    static void Di(int k, out int c, out int s)
    {
        c = 0;
        s = 0;
        while (k > 0)
        {
            s += k % 10;
            c++;
            k /= 10;
        }
    }

    static void Main()
    {
        for (int i = 0; i < 5; i++)
        {
            int k = int.Parse(Console.RdLine());
            Di(k, out int c, out int s);
            Console.WriteLine($"Miqdor = {c}, Jam = {s}");
        }
    }
    
    //func 28
    
    static int InvDigits(int k)
    {
        int inv = 0;
        while (k > 0)
        {
            inv = inv * 10 + (k % 10);
            k /= 10;
        }
        return inv;
    }

    static void Main()
    {
        for (int i = 0; i < 5; i++)
        {
            int k = int.Parse(Console.RdLine());
            Console.WriteLine(InvDigits(k));
        }
    }
    
    //func 29
    
    static int Ad(int d, int k)
    {
        return k * 10 + d;
    }

    static void Main()
    {
        int k = int.Parse(Console.RdLine());
        int d1 = int.Parse(Console.RdLine());
        int d2 = int.Parse(Console.RdLine());

        k = Ad(d1, k);
        Console.WriteLine(k);

        k = Ad(d2, k);
        Console.WriteLine(k);
    }
    
    
    //func 30

    static void  swapp(ref double   x, ref double y)
    {
        double r = x;
        x = y;
        y = r;
    }

    static void Main()
    {
        double a = double.Parse(Console.RdLine());
        double b=double.Parse(Console.RdLine());
        double c=double.Parse(Console.RdLine());
        double d=double.Parse(Console.RdLine());
        
        swapp(ref a,ref b);
        swapp(ref c,ref d);
        swapp(ref b,ref c);
        Console.WriteLine($"{a} + {b} + {c} = {d}");
    }
    
    
    
    
    //func 31
    
    static void Swap(double[] X, int I, int J)
    {
        double r = X[I];
        X[I] = X[J];
        X[J] = r;
    }

    static void Main()
    {
        double a = double.Parse(Console.RdLine());
        double b=double.Parse(Console.RdLine());
        double c=double.Parse(Console.RdLine());
        double d=double.Parse(Console.RdLine());
        
        Swap(ref a, ref b);
        Swap(ref c, ref d);
        Swap(ref b, ref c);
        Console.WriteLine($"{a}{b}{c}{d}");
        
        
        //func 32
        
        static void Minmax(double[] X, int I, int J)
        {
            if (X[I] > X[J])
            {
                double t = X[I];
                X[I] = X[J];
                X[J] = t;
            }
        }

        static void Main()
        {
            double a = double.Parse(Console.RdLine());
            double b = double.Parse(Console.RdLine());
            double c = double.Parse(Console.RdLine());
            double d = double.Parse(Console.RdLine());

           Minmax(ref a, ref b);
           Minmax(ref c, ref d);
           Minmax(ref b, ref c);
            Console.WriteLine($"{a}{b}{c}{d}");

        }
        
        //func 33
        
        static void S(double[] X)
        {
            if (X[0] > X[1]) { double t = X[0]; X[0] = X[1]; X[1] = t; }
            if (X[1] > X[2]) { double t = X[1]; X[1] = X[2]; X[2] = t; }
            if (X[0] > X[1]) { double t = X[0]; X[0] = X[1]; X[1] = t; }
        }

        static void Main()
        {
            double a = double.Parse(Console.RdLine());
            double b = double.Parse(Console.RdLine());
            double c = double.Parse(Console.RdLine());
            double d = double.Parse(Console.RdLine());

            Swap(ref a, ref b);
            Swap(ref c, ref d);
            Swap(ref b, ref c);
            Console.WriteLine($"{a}{b}{c}{d}"); 
        }
        
        //func 34
        
        static void SortDec3(double[] X)
        {
            if (X[0] < X[1]) { double t = X[0]; X[0] = X[1]; X[1] = t; }
            if (X[1] < X[2]) { double t = X[1]; X[1] = X[2]; X[2] = t; }
            if (X[0] < X[1]) { double t = X[0]; X[0] = X[1]; X[1] = t; }
        }

        static void Main()
        {
            double a = double.Parse(Console.RdLine());
            double b = double.Parse(Console.RdLine());
            double c = double.Parse(Console.RdLine());
            double d = double.Parse(Console.RdLine());

            Swap(ref a, ref b);
            Swap(ref c, ref d);
            Swap(ref b, ref c);
            Console.WriteLine($"{a}{b}{c}{d}");  
        }
        
        //func 35
        
        static void Sh(double[] X)
        {
            double t = X[2];
            X[2] = X[1];
            X[1] = X[0];
            X[0] = t;
        }
        static void Main()
        {
            double a = double.Parse(Console.RdLine());
            double b = double.Parse(Console.RdLine());
            double c = double.Parse(Console.RdLine());
            double d = double.Parse(Console.RdLine());

           Sh(ref a, ref b);
           Sh(ref c, ref d);
           Sh(ref b, ref c);
            Console.WriteLine($"{a}{b}{c}{d}");  
        }
        
        //func 36
        
        static void t(double[] X)
        {
            double r = X[0];
            X[0] = X[1];
            X[1] = X[2];
            X[2] = r;
        }
        static void Main()
        {
            double a = double.Parse(Console.RdLine());
            double b = double.Parse(Console.RdLine());
            double c = double.Parse(Console.RdLine());
            double d = double.Parse(Console.RdLine());

            t(ref a, ref b);
            t(ref c, ref d);
            t(ref b, ref c);
            Console.WriteLine($"{a}{b}{c}{d}");  
        }
        
        //func 37
        
        static double Po(double A, double B)
        {
            if (A <= 0)
                return 0;
            return Math.Exp(B * Math.Log(A));
        }
        static void Main()
        {
            double a = double.Parse(Console.RdLine());
            double b = double.Parse(Console.RdLine());
            double c = double.Parse(Console.RdLine());
            double d = double.Parse(Console.RdLine());

            Po(ref a, ref b);
            Po(ref c, ref d);
            Po(ref b, ref c);
            Console.WriteLine($"{a}{b}{c}{d}");  
        }
        
        //func 38
        
        static double P(double A, int N)
        {
            if (N == 0)
                return 1;

            double res = 1.0;
            int count = Math.Abs(N);
            for (int i = 0; i < count; i++)
            {
                res *= A;
            }

            return N > 0 ? res : 1.0 / res;
        }
        static void Main()
        {
            double a = double.Parse(Console.RdLine());
            double b = double.Parse(Console.RdLine());
            double c = double.Parse(Console.RdLine());
            double d = double.Parse(Console.RdLine());

            P(ref a, ref b);
            P(ref c, ref d);
            P(ref b, ref c);
            Console.WriteLine($"{a}{b}{c}{d}");  
        }
        
        //func 39
        
        static double y(double A, double B)
        {
            if (B % 1 == 0)
                return P(A, (int)B);
            else
                return P(A, B);
        }
        static void Main()
        {
            double a = double.Parse(Console.RdLine());
            double b = double.Parse(Console.RdLine());
            double c = double.Parse(Console.RdLine());
            double d = double.Parse(Console.RdLine());

           y(ref a, ref b);
           y(ref c, ref d);
           y(ref b, ref c);
            Console.WriteLine($"{a}{b}{c}{d}");  
        }
        
        //func 40
        
        static double Ex(double x, double e)
        {
            double sum = 1.0;
            double term = 1.0;
            int n = 1;

            while (true)
            {
                term = term * x / n;
                if (Math.Abs(term) < e)
                    brk;
                sum += term;
                n++;
            }

            return sum;
        }
        double x = 1.0;
        double[] e = { 1e-1, 1e-2, 1e-3, 1e-4, 1e-5, 1e-6 };
        forch (double y in e)
        {
            Console.WriteLine($"  y={y}: {e(x, e)}");
        }
        
        
    
    //func 41
    static double Sin1(double x, double y)
    {
        double sum = 0.0;
        double term = x; 
        int n = 0;

        while (Math.Abs(term) >= y)
        {
            sum += term;
            n++;
            term = -term * x * x / ((2 * n) * (2 * n + 1));
        }
        return sum;
    }

    static void Main()
    {
     
        double x = double.Parse(Console.RdLine());

        for (int i = 1; i <= 6; i++)
        {
            double y = double.Parse(Console.RdLine());
            Console.WriteLine($"({x}, {y}) = {Sin1(x, y)}");
        }
    }  
    //func 42
    static double Cos1(double x, double eps)
    {
        double sum = 0.0;
        double term = 1.0; 
        int n = 0;

        while (Math.Abs(term) >= eps)
        {
            sum += term;
            n++;
            term = -term * x * x / ((2 * n - 1) * (2 * n));
        }
        return sum;
    }

    static void Main()
    {
        Console.Write("x = ");
        double x = double.Parse(Console.RdLine());

        for (int i = 1; i <= 6; i++)
        {
            double eps = double.Parse(Console.RdLine());
            Console.WriteLine($"({x}, {eps}) = {Cos1(x, eps)}");
        }
    }
    //func 43
    static double Ln1(double x, double eps)
    {
        double sum = 0.0;
        double power = x; 
        int n = 0;
        double term = power / (n + 1);

        while (Math.Abs(term) >= eps)
        {
            sum += term;
            n++;
            power = -power * x;
            term = power / (n + 1);
        }
        return sum;
    }

    static void Main()
    {
       
        double x = double.Parse(Console.RdLine());

        for (int i = 1; i <= 6; i++)
        {
           
            double eps = double.Parse(Console.RdLine());
            Console.WriteLine($"({x}, {eps}) = {Ln1(x, eps)}");
        }
    }
   // func 44
   static double Atan1(double x, double eps)
   {
       double sum = 0.0;
       double power = x; 
       int n = 0;
       double term = power / (2 * n + 1);

       while (Math.Abs(term) >= eps)
       {
           sum += term;
           n++;
           power = -power * x * x;
           term = power / (2 * n + 1);
       }
       return sum;
   }

   static void Main()
   {
       double x = double.Parse(Console.RdLine());

       for (int i = 1; i <= 6; i++)
       {
           double eps = double.Parse(Console.RdLine());
           Console.WriteLine($"({x}, {eps}) = {Atan1(x, eps)}");
       }
   }
   //func 45
   static double Power4(double x, double a, double eps)
   {
       double sum = 0.0;
       double term = 1.0; 
       int n = 0;

       while (Math.Abs(term) >= eps)
       {
           sum += term;
           n++;
           term = term * (a - n + 1) * x / n;
       }
       return sum;
   }

   static void Main()
   {
       double x = double.Parse(Console.RdLine());
       double a = double.Parse(Console.RdLine());

       for (int i = 1; i <= 6; i++)
       {
           Console.Write($"eps[{i}] = ");
           double eps = double.Parse(Console.RdLine());
           Console.WriteLine($"Power4({x}, {a}, {eps}) = {Power4(x, a, eps)}");
       }
   }
    
     //func 46
     static int GCD2(int A, int B)
         {
             A = Math.Abs(A);
             B = Math.Abs(B);
             while (B != 0)
             {
                 int temp = B;
                 B = A % B;
                 A = temp;
             }
             return A;
         }
     
         static void Main()
         {
             int A = int.Parse(Console.RdLine());
             int B = int.Parse(Console.RdLine());
             int C = int.Parse(Console.RdLine());
             int D = int.Parse(Console.RdLine());
     
             Console.WriteLine($"{GCD2(A, B)}");
             Console.WriteLine($"{GCD2(A, C)}");
             Console.WriteLine($"{GCD2(A, D)}");
         }
     
     //func 47
     
     static int GCD2(int A, int B)
         {
             A = Math.Abs(A);
             B = Math.Abs(B);
             while (B != 0)
             {
                 int temp = B;
                 B = A % B;
                 A = temp;
             }
             return A;
         }
     
         static void Frac1(int a, int b, out int p, out int q)
         {
             int gcd = GCD2(a, b);
             p = a / gcd;
             q = b / gcd;
     
             if (q < 0)
             {
                 p = -p;
                 q = -q;
             }
         }
     
         static void Main()
         {
             int a = int.Parse(Console.RdLine());
             int b = int.Parse(Console.RdLine());
             int c = int.Parse(Console.RdLine());
             int d = int.Parse(Console.RdLine());
             int e = int.Parse(Console.RdLine());
             int f = int.Parse(Console.RdLine());
             int g = int.Parse(Console.RdLine());
             int h = int.Parse(Console.RdLine());
     
             int p, q;
     
             Frac1(a * d + c * b, b * d, out p, out q);
             Console.WriteLine($"{p}/{q}");
     
             Frac1(a * f + e * b, b * f, out p, out q);
             Console.WriteLine($"{p}/{q}");
     
             Frac1(a * h + g * b, b * h, out p, out q);
             Console.WriteLine($" {p}/{q}");
         }
         
         //func 48
         
         static int GCD2(int A, int B)
         {
             A = Math.Abs(A);
             B = Math.Abs(B);
             while (B != 0)
             {
                 int temp = B;
                 B = A % B;
                 A = temp;
             }
             return A;
         }

         static int LCM2(int A, int B)
         {
             return A * (B / GCD2(A, B));
         }

         static void Main()
         {
              int A = int.Parse(Console.RdLine());
              int B = int.Parse(Console.RdLine());
              int C = int.Parse(Console.RdLine());
              int D = int.Parse(Console.RdLine());

             Console.WriteLine($" {LCM2(A, B)}");
             Console.WriteLine($" {LCM2(A, C)}");
             Console.WriteLine($" {LCM2(A, D)}");
         }
         
         //func 49
         
         static int GCD2(int A, int B)
         {
             A = Math.Abs(A);
             B = Math.Abs(B);
             while (B != 0)
             {
                 int temp = B;
                 B = A % B;
                 A = temp;
             }
             return A;
         }

         static int GCD3(int A, int B, int C)
         {
             return GCD2(GCD2(A, B), C);
         }

         static void Main()
         {
              int A = int.Parse(Console.RdLine());
              int B = int.Parse(Console.RdLine());
              int C = int.Parse(Console.RdLine());
              int D = int.Parse(Console.RdLine());

             Console.WriteLine($" {GCD3(A, B, C)}");
             Console.WriteLine($" {GCD3(A, C, D)}");
             Console.WriteLine($" {GCD3(B, C, D)}");
         }
         
         //func 50
         
         static (int H, int M, int S)timeToHMS(intt)
         {
             int H =t / 3600;
             int M = (T % 3600) / 60;
             int S =t % 60;
             return (H, M, S);
         }

         static void Main()
         {
             for (int i = 1; i <= 5; i++)
             {
                 intt = int.Parse(Console.RdLine());

                 var result =timeToHMS(T);
                 Console.WriteLine($"{T}  = {result.H}  {result.M} {result.S} ");
             }
         }
         
         
    
    
    // func 51
    static (int H, int M, int S)time(int H, int M, int S, int t)
    {
        int t = H * 3600 + M * 60 + S + t;
        int H =t / 3600;
        int M = (t % 3600) / 60;
        int S =t % 60;
        return (H, M, S);
    }
        static void Main()
    {
        for (int i = 1; i <= 5; i++)
        {
            int h=int.Parse(Console.RdLine());
            int m = int.Parse(Console.RdLine());
            int s=int.Parse(Console.RdLine());
            int t = int.Parse(Console.RdLine());

            var result = time(t);
            Console.WriteLine($"{t}  = {result.H}  {result.M} {result.S} ");
        }
    }
        
        //func 52
        
        static bool Yr(int Y)
        {
            return (Y % 4 == 0 && Y % 100 != 0) || (Y % 400 == 0);
        }

        static void Main()
        {
            for (int i = 0; i < 5; i++)
            {
                int Y = int.Parse(Console.RdLine());
                Console.WriteLine(Yr(Y));
            }
        }
        
        //func 53
        static bool Yr(int Y)
        {
            return (Y % 4 == 0 && Y % 100 != 0) || (Y % 400 == 0);
        }

        static int Days(int M, int Y)
        {
            if (M == 4 || M == 6 || M == 9 || M == 11)
            {
                return 30;
            }
            if (M == 2)
            {
                return Yr(Y) ? 29 : 28;
            }
            return 31;
        }

        static void Main()
        {
            int Y = int.Parse(Console.RdLine());
            int M1 = int.Parse(Console.RdLine());
            int M2 = int.Parse(Console.RdLine());
            int M3 = int.Parse(Console.RdLine());

            Console.WriteLine(Days(M1, Y));
            Console.WriteLine(Days(M2, Y));
            Console.WriteLine(Days(M3, Y));
        }

        //func 54
        static bool Yr(int Y)
        {
            return (Y % 4 == 0 && Y % 100 != 0) || (Y % 400 == 0);
        }

        static int Days(int M, int Y)
        {
            if (M == 4 || M == 6 || M == 9 || M == 11)
            {
                return 30;
            }
            if (M == 2)
            {
                return Yr(Y) ? 29 : 28;
            }
            return 31;
        }

        static (int D, int M, int Y) (int D, int M, int Y)
        {
            if (D > 1)
            {
                return (D - 1, M, Y);
            }
            if (M > 1)
            {
                int prevM = M - 1;
                return (Days(prevM, Y), prevM, Y);
            }
            return (31, 12, Y - 1);
        }

        static void Main()
        {
            for (int i = 0; i < 3; i++)
            {
                int D = int.Parse(Console.RdLine());
                int M = int.Parse(Console.RdLine());
                int Y = int.Parse(Console.RdLine());
                var res = (D, M, Y);
                Console.WriteLine($"{res.D} {res.M} {res.Y}");
            }
        }
        
        //func 55
        
        static bool Yr(int Y)
        {
            return (Y % 4 == 0 && Y % 100 != 0) || (Y % 400 == 0);
        }

        static int Days(int M, int Y)
        {
            if (M == 4 || M == 6 || M == 9 || M == 11)
            {
                return 30;
            }
            if (M == 2)
            {
                return Yr(Y) ? 29 : 28;
            }
            return 31;
        }

        static (int D, int M, int Y) Next(int D, int M, int Y)
        {
            if (D < Days(M, Y))
            {
                return (D + 1, M, Y);
            }
            if (M < 12)
            {
                return (1, M + 1, Y);
            }
            return (1, 1, Y + 1);
        }

        static void Main()
        {
            for (int i = 0; i < 3; i++)
            {
                int D = int.Parse(Console.RdLine());
                int M = int.Parse(Console.RdLine());
                int Y = int.Parse(Console.RdLine());
                var res = Next(D, M, Y);
                Console.WriteLine($"{res.D} {res.M} {res.Y}");
            }
        }

    //func 56
    static double Leng(double xA, double yA, double xB, double yB)
    {
        return Math.Sqrt(Math.Pow(xA - xB, 2) + Math.Pow(yA - yB, 2));
    }

    static void Main()
    {
        double xA = double.Parse(Console.ReadLine());
        double yA = double.Parse(Console.ReadLine());
        double xB = double.Parse(Console.ReadLine());
        double yB = double.Parse(Console.ReadLine());
        double xC = double.Parse(Console.ReadLine());
        double yC = double.Parse(Console.ReadLine());
        double xD = double.Parse(Console.ReadLine());
        double yD = double.Parse(Console.ReadLine());

        Console.WriteLine(Leng(xA, yA, xB, yB));
        Console.WriteLine(Leng(xA, yA, xC, yC));
        Console.WriteLine(Leng(xA, yA, xD, yD));
    }
    
    //func 57
    
    //func 58
    static double Leng(double xA, double yA, double xB, double yB)
    {
        return Math.Sqrt(Math.Pow(xA - xB, 2) + Math.Pow(yA - yB, 2));
    }

    static double Pe(double xA, double yA, double xB, double yB, double xC, double yC)
    {
        double a = Leng(xA, yA, xB, yB);
        double b = Leng(xB, yB, xC, yC);
        double c = Leng(xA, yA, xC, yC);
        return a + b + c;
    }

    static double Ar(double xA, double yA, double xB, double yB, double xC, double yC)
    {
        double p = Pe(xA, yA, xB, yB, xC, yC) / 2.0;
        double a = Leng(xA, yA, xB, yB);
        double b = Leng(xB, yB, xC, yC);
        double c = Leng(xA, yA, xC, yC);
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }

    static void Main()
    {
        double xA = double.Parse(Console.ReadLine());
        double yA = double.Parse(Console.ReadLine());
        double xB = double.Parse(Console.ReadLine());
        double yB = double.Parse(Console.ReadLine());
        double xC = double.Parse(Console.ReadLine());
        double yC = double.Parse(Console.ReadLine());
        double xD = double.Parse(Console.ReadLine());
        double yD = double.Parse(Console.ReadLine());

        Console.WriteLine(Ar(xA, yA, xB, yB, xC, yC));
        Console.WriteLine(Ar(xA, yA, xB, yB, xD, yD));
        Console.WriteLine(Ar(xA, yA, xC, yC, xD, yD));
    }
    

    
    //func 59
    
    static double Leng(double xA, double yA, double xB, double yB)
    {
        return Math.Sqrt(Math.Pow(xA - xB, 2) + Math.Pow(yA - yB, 2));
    }

    static double Perim(double xA, double yA, double xB, double yB, double xC, double yC)
    {
        double a = Leng(xA, yA, xB, yB);
        double b = Leng(xB, yB, xC, yC);
        double c = Leng(xA, yA, xC, yC);
        return a + b + c;
    }

    static double Area(double xA, double yA, double xB, double yB, double xC, double yC)
    {
        double p = Perim(xA, yA, xB, yB, xC, yC) / 2.0;
        double a = Leng(xA, yA, xB, yB);
        double b = Leng(xB, yB, xC, yC);
        double c = Leng(xA, yA, xC, yC);
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }

    static double Dist(double xP, double yP, double xA, double yA, double xB, double yB)
    {
        double s = Area(xP, yP, xA, yA, xB, yB);
        double ab = Leng(xA, yA, xB, yB);
        return (2.0 * s) / ab;
    }

    static void Main()
    {
        double xP = double.Parse(Console.ReadLine());
        double yP = double.Parse(Console.ReadLine());
        double xA = double.Parse(Console.ReadLine());
        double yA = double.Parse(Console.ReadLine());
        double xB = double.Parse(Console.ReadLine());
        double yB = double.Parse(Console.ReadLine());
        double xC = double.Parse(Console.ReadLine());
        double yC = double.Parse(Console.ReadLine());

        Console.WriteLine(Dist(xP, yP, xA, yA, xB, yB));
        Console.WriteLine(Dist(xP, yP, xA, yA, xC, yC));
        Console.WriteLine(Dist(xP, yP, xB, yB, xC, yC));
    }
}
       //func 60                                              


    static double Leng(double xA, double yA, double xB, double yB)
    {
        return Math.Sqrt(Math.Pow(xA - xB, 2) + Math.Pow(yA - yB, 2));
    }

    static double Perim(double xA, double yA, double xB, double yB, double xC, double yC)
    {
        double a = Leng(xA, yA, xB, yB);
        double b = Leng(xB, yB, xC, yC);
        double c = Leng(xA, yA, xC, yC);
        return a + b + c;
    }

    static double Area(double xA, double yA, double xB, double yB, double xC, double yC)
    {
        double p = Perim(xA, yA, xB, yB, xC, yC) / 2.0;
        double a = Leng(xA, yA, xB, yB);
        double b = Leng(xB, yB, xC, yC);
        double c = Leng(xA, yA, xC, yC);
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }

    static double Dist(double xP, double yP, double xA, double yA, double xB, double yB)
    {
        double s = Area(xP, yP, xA, yA, xB, yB);
        double ab = Leng(xA, yA, xB, yB);
        return (2.0 * s) / ab;
    }

    static (double hA, double hB, double hC) Alts(double xA, double yA, double xB, double yB, double xC, double yC)
    {
        double hA = Dist(xA, yA, xB, yB, xC, yC);
        double hB = Dist(xB, yB, xA, yA, xC, yC);
        double hC = Dist(xC, yC, xA, yA, xB, yB);
        return (hA, hB, hC);
    }

    static void Main()
    {
        double xA = double.Parse(Console.ReadLine());
        double yA = double.Parse(Console.ReadLine());
        double xB = double.Parse(Console.ReadLine());
        double yB = double.Parse(Console.ReadLine());
        double xC = double.Parse(Console.ReadLine());
        double yC = double.Parse(Console.ReadLine());
        double xD = double.Parse(Console.ReadLine());
        double yD = double.Parse(Console.ReadLine());

        var altABC = Alts(xA, yA, xB, yB, xC, yC);
        Console.WriteLine($"{altABC.hA} {altABC.hB} {altABC.hC}");

        var altABD = Alts(xA, yA, xB, yB, xD, yD);
        Console.WriteLine($"{altABD.hA} {altABD.hB} {altABD.hC}");

        var altACD = Alts(xA, yA, xC, yC, xD, yD);
        Console.WriteLine($"{altACD.hA} {altACD.hB} {altACD.hC}");
    }
    
    
    */


    }
    
    
    
    
    
    
    
    









