namespace Zadacha.Abramyan;

public class Seriaes
{
    static void Main(string[] args)
    {
        /*
            //series 1

            double jam = 0;
            for (double  i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
                double a = double.Parse(Console.ReadLine());

                jam += a;
            }

            Console.WriteLine(jam);

            //series 2

            double zarb  = 1;
            for (double  i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
                double a = double.Parse(Console.ReadLine());

                zarb *= a;
            }

            Console.WriteLine(zarb);

            //series 3
            double cham  = 0;
            for (double  i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
                double a = double.Parse(Console.ReadLine());
                cham += a;
            }

            double miyona = cham / 10;
            Console.WriteLine(miyona );

        }

        //series 4


            double  n = double .Parse(Console.ReadLine());
            double jam = 0;
            double zarb = 1;

            for (double  i = 1; i <= n; i++)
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

                for (double  i = 1; i <= n; i++)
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
                double zarb = 1;

                for (double  i = 1; i <= n; i++)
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
        for (double  i = 1; i <= n; i++)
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
        for (int i = 1; i <= n; i++)
        {
            double a=double.Parse(Console.ReadLine());
            if (a % 2 == 0)
            {
                Console.WriteLine(a);
                k++;
            }
        }
        */
        //sseries 9
        
        int a=int.Parse(Console.ReadLine());
        int k = 0;

        for (int i = 1; i <= a; i++)
        {  
            int c=int.Parse(Console.ReadLine());
            if (c % 2 != 0)
            {
                Console.WriteLine(i);
                k++;
            }
        }
        
        //series 10
        
        int a=int.Parse(Console.ReadLine());
        bool k = false;

        for (int i = 1; i <= a; i++)
        {  
            int c=int.Parse(Console.ReadLine());
            if (c>0)
            {
                k = true;
            }
        }

        Console.WriteLine(k);
        
        
        //series 11
        
        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());
        
        bool k = false;

        for (int i = 1; i <= a; i++)
        {  
            int c=int.Parse(Console.ReadLine());
            if (c<k)
            {
                k = true;
            }
        }

        Console.WriteLine(k);
        
        //series 12
        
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
    
    //series 13
    
    
         







    }
}