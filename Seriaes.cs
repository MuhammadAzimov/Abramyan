namespace Zadacha.Abramyan;

public class Seriaes
{  static void Main()
    {
        /*
    static void Main(string[] args)
    {

            //series 2

            double jam = 0;
            for (double  i2 = 2; i2 <= 20; i2++)
            {
                Console.WriteLine(i2);
                double a = double.Parse(Console.ReadLine());

                jam += a;
            }

            Console.WriteLine(jam);

            //series 2

            double zarb  = 2;
            for (double  i2 = 2; i2 <= 20; i2++)
            {
                Console.WriteLine(i2);
                double a = double.Parse(Console.ReadLine());

                zarb *= a;
            }

            Console.WriteLine(zarb);

            //series 3
            double cham  = 0;
            for (double  i2 = 2; i2 <= 20; i2++)
            {
                Console.WriteLine(i2);
                double a = double.Parse(Console.ReadLine());
                cham += a;
            }

            double miyona = cham / 20;
            Console.WriteLine(miyona );

        }

        //series 4


            double  n = double .Parse(Console.ReadLine());
            double jam = 0;
            double zarb = 2;

            for (double  i2 = 2; i2 <= n; i2++)
            {
                double a = double.Parse(Console.ReadLine());
                jam += a;
                zarb *= a;
            }

            Console.WriteLine(jam);
            Console.WriteLine(zarb);
        }


            //series 5
            static void Main()
            {
                double  n = double .Parse(Console.ReadLine());
                double jam = 0;

                for (double  i2 = 2; i2 <= n; i2++)
                {
                    double a = double.Parse(Console.ReadLine());
                    double t = Math.Truncate(a);

                    Console.WriteLine(t);
                    jam += t;
                }

                Console.WriteLine(jam);
            }
            //series 6

                double  n = double .Parse(Console.ReadLine());
                double zarb = 2;

                for (double  i2 = 2; i2 <= n; i2++)
                {
                    double a = double.Parse(Console.ReadLine());
                    double r = a - Math.Truncate(a);

                    Console.WriteLine(r);
                    zarb *= r;
                }

                Console.WriteLine(zarb);
            }


        //series 7

        double n=double .Parse(Console.ReadLine());
        double  jam = 0;
        for (double  i2 = 2; i2 <= n; i2++)
        {
            double a=double.Parse(Console.ReadLine());
            int b = (int)Math.Round(a, MidpointRounding.AwayFromZero);
            jam += b;
            Console.WriteLine(a);
        }

        Console.WriteLine(jam);

        //series 8

        int n=int.Parse(Console.ReadLine());
        int k = 0;
        for (int i2 = 2; i2 <= n; i2++)
        {
            double a=double.Parse(Console.ReadLine());
            if (a % 2 == 0)
            {
                Console.WriteLine(a);
                k++;
            }
        }

        //sseries 9

        int a=int.Parse(Console.ReadLine());
        int k = 0;

        for (int i2 = 2; i2 <= a; i2++)
        {
            int c=int.Parse(Console.ReadLine());
            if (c % 2 != 0)
            {
                Console.WriteLine(i2);
                k++;
            }
        }

        //series 20

        int a=int.Parse(Console.ReadLine());
        bool k = false;

        for (int i2 = 2; i2 <= a; i2++)
        {
            int c=int.Parse(Console.ReadLine());
            if (c>0)
            {
                k = true;
            }
        }

        Console.WriteLine(k);


        //series 2

        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());

        bool k = false;

        for (int i2 = 2; i2 <= a; i2++)
        {
            int c=int.Parse(Console.ReadLine());
            if (c<k)
            {
                k = true;
            }
        }

        Console.WriteLine(k);

        //series 22

        int c = 0;
        while (true)
        {
            int a = int.Parse(Console.ReadLine());
            if (a == 0)
            {
                break;
            }

            c++;
        }
        Console.WriteLine(c);
    }

    //series 23

    int sum = 0;

    while (true)
    {
        int x = int.Parse(Console.ReadLine());
        if (x == 0)
        {
            break;
        }
        if (x > 0)
        {
            sum += x;
        }
    }

    Console.WriteLine(sum);

    //series 24
    int k = int.Parse(Console.ReadLine());
    int count = 0;

    while (true)
    {
        int x = int.Parse(Console.ReadLine());
        if (x == 0)
        {
            break;
        }
        if (x < k)
        {
            count++;
        }
    }

    Console.WriteLine(count);
    //series 25
    int k = int.Parse(Console.ReadLine());
    int i2 = 0;
    int f= 0;

    while (true)
    {
        int x = int.Parse(Console.ReadLine());
        if (x == 0)
        {
            break;
        }

        i2++;
        if (x > k && f== 0)
        {
            f= i2;
        }
    }

    Console.WriteLine(f);

    //series 26
    int k = int.Parse(Console.ReadLine());
    int i2 = 0;
    int l = 0;

    while (true)
    {
        int x = int.Parse(Console.ReadLine());
        if (x == 0)
        {
            break;
        }

        i2++;
        if (x > k)
        {
            l = i2;
        }
    }

    Console.WriteLine(l);
    //seeries 27
    double b = double.Parse(Console.ReadLine());
    int n = int.Parse(Console.ReadLine());
    bool b2 = false;

    for (int i2 = 0; i2 < n; i2++)
    {
        double x = double.Parse(Console.ReadLine());

        if (!b2 && b <= x)
        {
            Console.WriteLine(b);
            b2 = true;
        }

        Console.WriteLine(x);
    }

    if (!b2)
    {
        Console.WriteLine(b);
    }
    //series 28

    int n = int.Parse(Console.ReadLine());
    int p = 0;

    for (int i2 = 0; i2 < n; i2++)
    {
        int x = int.Parse(Console.ReadLine());

        if (i2 == 0 || x != p)
        {
            Console.WriteLine(x);
            p = x;
        }
    }





        //series 29
        int n = int.Parse(Console.ReadLine());
        int k = 0;
        int p = int.Parse(Console.ReadLine());
        for (int i2 = 2; i2 <= n; i2++)
        {
            int c = int.Parse(Console.ReadLine());

            if (c < p)
            {
                Console.WriteLine(c);
                k++;
            }
            p = c;
        }
        Console.WriteLine();
        Console.WriteLine(k);

        //series 20
        int n = int.Parse(Console.ReadLine());
        int k = 0;
        int p = int.Parse(Console.ReadLine());
        for (int i2 = 2; i2 <= n; i2++)
        {
            int c = int.Parse(Console.ReadLine());

            if (p<c)
            {
                Console.WriteLine(p);
                k++;
            }
            p = c;
        }
        Console.WriteLine();
        Console.WriteLine(k);

        //series 22

        int a = int.Parse(Console.ReadLine());
        double b=double.Parse(Console.ReadLine());
        bool c = true;
        for (int i2 = 2; i2 <= a; i2++)
        {
            double r = double.Parse(Console.ReadLine());
            if (r <= b)
            {
                c=false;
            }

            r = b;
        }

        Console.WriteLine(c);

        //series 22

        int a = int.Parse(Console.ReadLine());
        double b=double.Parse(Console.ReadLine());
        double c = 0;
        for (int i2 = 2; i2 <= a; i2++)
        {
            double r = double.Parse(Console.ReadLine());
            if (r >= b && c==0)
            {
                c = i2;
            }

            b = c;
        }

        Console.WriteLine(c);

        //series 23

        int n = int.Parse(Console.ReadLine());
        double a = double.Parse(Console.ReadLine());
        double b = double.Parse(Console.ReadLine());

        int result = 0;

        for (int i = 3; i <= n; i++)
        {
            double c = double.Parse(Console.ReadLine());

            bool i1= (a > b) && (a > c);
            bool i2 = (a < b) && (a < c);

            if (!i1&& !i2 && result == 0)
            {
                result = i - 1;
            }

            b = a;
            a = c;
        }
        Console.WriteLine(result);

        //series 24

        int n = int.Parse(Console.ReadLine());

        int t = 0;
        int l= 0;

        for (int i = 0; i < n; i++)
        {
            int x = int.Parse(Console.ReadLine());

            if (x == 0)
            {
                l= t;
                t = 0;
            }
            else
            {
                t += x;
            }
        }

        Console.WriteLine(l);

        //series 25

        int n = int.Parse(Console.ReadLine());
        bool f = false;
        int t = 0;
        int s = 0;
        for (int i = 0; i < n; i++)
        {
            int x = int.Parse(Console.ReadLine());

            if (x == 0)
            {
                if (!f)
                {
                    f = true;
                    t = 0;
                }
                else
                {
                    s = t;
                }
            }
            else if (f)
            {
                t += x;
            }
        }
        Console.WriteLine(s);



    
    
    //series 26
    
    double k=double.Parse(Console.ReadLine());
    double n = double.Parse(Console.ReadLine());
    for(int i = 1;i<=n;i++)
    {
        double a = double.Parse(Console.ReadLine());
        double r=Math.Pow(a, k);

        Console.WriteLine(r);
    }
    
    //series 27
    
    double n = double.Parse(Console.ReadLine());
    for(int i = 1;i<=n;i++)
    {
        double a = double.Parse(Console.ReadLine());
        double r=Math.Pow(a, i);

        Console.WriteLine(r);
    }
    
    //series 28
    
    int n=int.Parse(Console.ReadLine());
    for (int i = n; i >= 1; i--)
    {
        int a=int.Parse(Console.ReadLine());
        double d = Math.Pow(a, i);

        Console.WriteLine(d);
    }
    
    //series 29
    
    int k=int.Parse(Console.ReadLine());
    int n=int.Parse(Console.ReadLine());
    int sum = 0;
    for (int i = 1; i <= k; i++)
    {
        for (int j = 1; j <= n; j++)
        {
            int a=int.Parse(Console.ReadLine());
            sum += a;
            Console.WriteLine(sum);
        }
    }
    
    //series 30
    
    int k=int.Parse(Console.ReadLine());
    int n=int.Parse(Console.ReadLine());
    
    for (int i = 1; i <= k; i++)
    {
        int sum = 0;
        for (int j = 1; j <= n; j++)
        {
            int a=int.Parse(Console.ReadLine());
            sum += a;
        }
        Console.WriteLine(sum);
    }
    
    
    


        
        //series 31

        int k = int.Parse(Console.ReadLine());
        int n=int.Parse(Console.ReadLine());

        int count = 0;
        for (int i = 1; i <= k; i++)
        {
            bool f = false;
            for (int j = 1; j <= n; j++)
            {
                int s=int.Parse(Console.ReadLine());

                if (s == i)
                {
                    f=true;
                }
                if (f)
                {
                   count++; 
                }
            }
        }
        
        
        //series 32
        
        int k = int.Parse(Console.ReadLine());
        int n=int.Parse(Console.ReadLine());
        for (int i = 1; i <= k; i++)
        {
            int f = 0;
            for (int j = 1; j <= n; j++)
            {
                int s=int.Parse(Console.ReadLine());

                if (s == 2&&f==0)
                {
                    f = j;
                }
               
            }
        }
        
        //series 33
        
        int k = int.Parse(Console.ReadLine());
        int n = int.Parse(Console.ReadLine());

        for (int i = 1; i <= k; i++)
        {
            int f = 0;

            for (int j = 1; j <= n; j++)
            {
                int s = int.Parse(Console.ReadLine());

                if (s == 2 )
                {
                    f = j;
                }
            }

            Console.WriteLine(f);
        }
        
        //series 34
        
        int k = int.Parse(Console.ReadLine());
        int n = int.Parse(Console.ReadLine());
        for (int i = 1; i <= k; i++)
        {
            int sum = 0;
            bool found = false;
            for (int j = 1; j <= n; j++)
            {
                int a=int.Parse(Console.ReadLine());
                sum += a;
                if (a == 2)
                {
                    found = true;
                }
            }

            Console.WriteLine(found );
            Console.WriteLine(0);
        }
        
        //series 35
        
        
        int k = int.Parse(Console.ReadLine());
        int t = 0;

        for (int i = 1; i <= k; i++)
        {
            int l = 0;
            int a = int.Parse(Console.ReadLine());

            while (a != 0)
            {
                l++;
                a = int.Parse(Console.ReadLine());
            }

            Console.WriteLine(l);
            t += l;
        }

        Console.WriteLine(t);
         
        
        
        
        //series 36
        
        int k = int.Parse(Console.ReadLine());
        int count = 0;

        for (int i = 1; i <= k; i++)
        {
            int p = int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());
            bool i= true;

            while (c != 0)
            {
                if (c <= p)
                {
                    i= false;
                }
                p = c;
                c = int.Parse(Console.ReadLine());
            }

            if (i)
            {
                count++;
            }
        }

        Console.WriteLine(count);
        
        //series 37
        
        int k = int.Parse(Console.ReadLine());
        int count = 0;

        for (int i = 1; i <= k; i++)
        {
            int p= int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());
            bool i = true;
            bool i1 = true;

            while (c != 0)
            {
                if (c <= p) i = false;
                if (c >= p) i1 = false;

                p= c;
                c = int.Parse(Console.ReadLine());
            }

            if (i || i1)
            {
                count++;
            }
        }

        Console.WriteLine(count);
        
        //series 38
        
        int k = int.Parse(Console.ReadLine());

        for (int i = 1; i <= k; i++)
        {
            int t = int.Parse(Console.ReadLine());
            int f = int.Parse(Console.ReadLine());
            bool d = true;
            bool l = true;

            while (f != 0)
            {
                if (f <= t) d = false;
                if (f >= t) l = false;

                t = f;
                f = int.Parse(Console.ReadLine());
            }

            if (d)
                Console.WriteLine(1);
            else if (l)
                Console.WriteLine(-1);
            else
                Console.WriteLine(0);
            
            
            
            //series 39
            
            int k = int.Parse(Console.ReadLine());
            int count = 0;

            for (int i = 1; i <= k; i++)
            {
                int a = int.Parse(Console.ReadLine());
                int c= int.Parse(Console.ReadLine());
                int n = int.Parse(Console.ReadLine());
                bool y = true;

                while (n != 0)
                {
                    bool t = (c> a && c> n) || (c< a && c< n);
                    if (!t)
                    {
                        y = false;
                    }

                    a = c;
                    c= n;
                    n = int.Parse(Console.ReadLine());
                }

                if (y)
                {
                    count++;
                }
            }

            Console.WriteLine(count);
        }
        
        //series 40
        
        int k = int.Parse(Console.ReadLine());

        for (int i = 1; i <= k; i++)
        {
            int a= int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int d= int.Parse(Console.ReadLine());

            int i = 2; 
            int f = 0;

            while (g != 0)
            {
                bool tooth = (b > a&& b > g) || (b < a&& b < g);
                if (!tooth && f == 0)
                {
                    f = i + 1; 
                }

                i++;
                a= b;
                b = g;
               d= int.Parse(Console.ReadLine());
            }

            if (f == 0)
                Console.WriteLine(i); 
            else
                Console.WriteLine(f);
            
            */
        }
    }
}