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
        double a=double.Parse(Console.ReadLine());
        double b=double.Parse(Console.ReadLine());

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
        double a=double.Parse(Console.ReadLine());
        double b=double.Parse(Console.ReadLine());
        double c=double.Parse(Console.ReadLine());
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
           
            double r = double.Parse(Console.ReadLine());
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
            
            double r1 = double.Parse(Console.ReadLine());
            double r2 = double.Parse(Console.ReadLine());
            Console.WriteLine($"{i} = {RingS(r1, r2)}");
        }
    }
    //finc 5
    static double TriangleP(double a, double h)
    {
        double halfA = a / 2.0;
        double b = Math.Sqrt(halfA * halfA + h * h);
        return a + 2 * b;
    }

    static void Main()
    {
        for (int i = 1; i <= 3; i++)
        {
            double a = double.Parse(Console.ReadLine());
        
            double h = double.Parse(Console.ReadLine());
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
        int A = int.Parse(Console.ReadLine());
        int B = int.Parse(Console.ReadLine());
        int C = int.Parse(Console.ReadLine());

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
       
        double A = double.Parse(Console.ReadLine());
        
        double B = double.Parse(Console.ReadLine());

        int N1 = int.Parse(Console.ReadLine());
      
        int N2 = int.Parse(Console.ReadLine());
       
        int N3 = int.Parse(Console.ReadLine());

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
        {
        
            double x = double.Parse(Console.ReadLine());
        
            double y = double.Parse(Console.ReadLine());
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
           
            int k = int.Parse(Console.ReadLine());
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
           
            int k = int.Parse(Console.ReadLine());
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
            int k = int.Parse(Console.ReadLine()!);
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
        int n = int.Parse(Console.ReadLine()!);
        int count = 0;

        for (int i = 0; i < 10; i++)
        {
            int k = int.Parse(Console.ReadLine()!);
            if (IsPowerN(k, n))
            {
                count++;
            }
        }
        Console.WriteLine(count);
    }
    //func 13
    static bool IsPrime(int n)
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
            int n = int.Parse(Console.ReadLine()!);
            if (IsPrime(n))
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
            int k = int.Parse(Console.ReadLine()!);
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
            int k = int.Parse(Console.ReadLine()!);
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
            int k = int.Parse(Console.ReadLine()!);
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
            int n = int.Parse(Console.ReadLine()!);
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
            int n = int.Parse(Console.ReadLine()!);
            Console.WriteLine(Fact2(n));
        }
    }
       */  
    }
    
    
    









}