namespace Zadacha.Abramyan;

public class While
{
    static void Main()
    {
        /*
         //while 1


         double a=double.Parse(Console.ReadLine());
         double b=double.Parse(Console.ReadLine());
         while (a >= b)
         {
             a =a- b;
         }
         Console.WriteLine(a);


         //while 2

         double c =double.Parse(Console.ReadLine());
         double d=double.Parse(Console.ReadLine());
         int count = 0;
         while (c >= d)
         {
             c = c - b;
             count++;
             Console.WriteLine(count);
         }
         
        //while 3

        double n=double.Parse(Console.ReadLine());
        double k=double.Parse(Console.ReadLine());
        int count = 0;
        while (n >= k)
        {
            n = n - k;
            count++;
            Console.WriteLine(count);
            Console.WriteLine(n);
        }
        
        //while 4
        
        
        int n = int.Parse(Console.ReadLine());

        while (n > 1 && n % 3 == 0)
        {
            n /= 3;
        }

        Console.WriteLine(n == 1);
        
        //while 5
        int n = int.Parse(Console.ReadLine());
        int k = 0;

        while (n > 1)
        {
            n /= 2;
            k++;
        }

        Console.WriteLine(k);
        
        //while 6
        int n = int.Parse(Console.ReadLine());
        double result = 1;

        while (n > 1)
        {
            result *= n;
            n -= 2;
        }

        Console.WriteLine(result);
        //while 7
        int n = int.Parse(Console.ReadLine());
        int k = 1;

        while (k * k <= n)
        {
            k++;
        }

        Console.WriteLine(k);
        //while 8
        int n = int.Parse(Console.ReadLine());
        int k = 1;

        while ((k + 1) * (k + 1) <= n)
        {
            k++;
        }

        Console.WriteLine(k);
        //while 9
        int n = int.Parse(Console.ReadLine());
        int k = 0;
        long power = 1;

        while (power <= n)
        {
            power *= 3;
            k++;
        }

        Console.WriteLine(k);
        //while 10
        int n = int.Parse(Console.ReadLine());
        int k = 0;
        long power = 1;

        while (power * 3 < n)
        {
            power *= 3;
            k++;
        }

        Console.WriteLine(k);
        //while 11
        int n = int.Parse(Console.ReadLine());
        int k = 0;
        int sum = 0;

        while (sum < n)
        {
            k++;
            sum += k;
        }

        Console.WriteLine($"{k} {sum}");
        //while 12
        int n = int.Parse(Console.ReadLine());
        int k = 0;
        int sum = 0;

        while (sum + (k + 1) <= n)
        {
            k++;
            sum += k;
        }

        Console.WriteLine($"{k} {sum}");
        //while 13
        double a = double.Parse(Console.ReadLine());
        int k = 0;
        double sum = 0;

        while (sum <= a)
        {
            k++;
            sum += 1.0 / k;
        }

        Console.WriteLine($"{k} {sum}");
        //while 14
        double a = double.Parse(Console.ReadLine());
        int k = 0;
        double sum = 0;

        while (sum + 1.0 / (k + 1) < a)
        {
            k++;
            sum += 1.0 / k;
        }

        Console.WriteLine($"{k} {sum}");
        //while 15
        double p = double.Parse(Console.ReadLine());
        double s = 1000;
        int k = 0;

        while (s <= 1100)
        {
            s += s * p / 100.0;
            k++;
        }

        Console.WriteLine($"{k} {s}");
        //while 16
        double p = double.Parse(Console.ReadLine());
        double daily = 10;
        double total = 10;
        int k = 1;

        while (total <= 200)
        {
            daily += daily * p / 100.0;
            total += daily;
            k++;
        }

        Console.WriteLine($"{k} {total}");
        //while 17
        int n = int.Parse(Console.ReadLine());

        while (n > 0)
        {
            Console.WriteLine(n % 10);
            n /= 10;
        }
        //while 18
        int n = int.Parse(Console.ReadLine());
        int count = 0;
        int sum = 0;

        while (n > 0)
        {
            sum += n % 10;
            count++;
            n /= 10;
        }

        Console.WriteLine($"{count} {sum}");
        //while 19
        int n = int.Parse(Console.ReadLine());
        int reversed = 0;

        while (n > 0)
        {
            reversed = reversed * 10 + (n % 10);
            n /= 10;
        }

        Console.WriteLine(reversed);
        //while20
        int n = int.Parse(Console.ReadLine());
        bool h = false;

        while (n > 0)
        {
            if (n % 10 == 2)
            {
                h = true;
                break;
            }
            n /= 10;
        }

        Console.WriteLine(h);
        

       // while 21
       
       int n = int.Parse(Console.ReadLine());
       bool hasOdd = false;

       while (n > 0)
       {
           int d = n % 10;
           if (d % 2 == 1)
           {
               hasOdd = true;
               break;
           }
           n = n / 10;
       }

       Console.WriteLine(hasOdd);
       
       //while22
       
      
               int n = int.Parse(Console.ReadLine());

               int d = 2;
               bool soda= true;

               while (d < n )
               {
                   if (n % d == 0)
                   {
                       soda= false;
                   }
                   d++;
               }

               Console.WriteLine(soda);
               
               
               
               //while 23
               
               int a=int.Parse(Console.ReadLine());
               int b = int.Parse(Console.ReadLine());
               while (b != 0)
               {
                  int  r1 = a % b;

                  int r2= a = b;

                  int r3 = b = r1;
               }
               Console.WriteLine(a);
               
               //while 24
               
               int n = int.Parse(Console.ReadLine());
               int p = 1;
               int c = 1;

               while (c < n)
               {
                   int n = p + c;
                   p = c;
                   c = n;
               }

               Console.WriteLine(c == n);
               
               //while 25
               
               int n = int.Parse(Console.ReadLine());
               int prev = 1;
               int curr = 1;

               while (curr <= n)
               {
                   int next = prev + curr;
                   prev = curr;
                   curr = next;
               }

               Console.WriteLine(curr);
               
               //while 26
               
               
               int n = int.Parse(Console.ReadLine());
               int p = 1;
               int c = 1;

               while (c < n)
               {
                   int n = p + c;
                   p = c;
                   c = n;
               }

               int nx = c + n;
               Console.WriteLine(p );
               Console.WriteLine(nx);
               
               
               //while 27
               
               
               
               int n = int.Parse(Console.ReadLine());
               int p = 1;
               int c = 1;
               int s = 2;

               while (c < n)
               {
                   int n = p + c;
                   p = c;
                   c = n;
                   s++;
               }

               Console.WriteLine(s++);

               
               */
        
      
        
        

    }
       }




       
       












    

