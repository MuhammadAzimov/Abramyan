using System.Globalization;

namespace Zadacha.Abramyan;

public class Boolean
{
  
        /*
        //boolean 1
        
        int a = int.Parse(Console.ReadLine());
        bool b = (a > 0);
        Console.WriteLine(b);
        
        //boolean 2
        
        int  c = int.Parse(Console.ReadLine());
        bool d= c%2==1;
        Console.WriteLine(d);
        
        //Boolean 3
        
        int  c = int.Parse(Console.ReadLine());
        bool d= c%2==0;
        Console.WriteLine(d);
        
        //Boolean 4
        
        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());
        bool c = a > 2  && b <= 3;
        Console.WriteLine(c);
        
        //Boolean 5
        
        int d=int.Parse(Console.ReadLine());
        int v=int.Parse(Console.ReadLine());
        bool r = d>= 0 || v  <-2;
        Console.WriteLine(r);

        //Boolean 6
        
        int q=int.Parse(Console.ReadLine());
        int e=int.Parse(Console.ReadLine());
        int t=int.Parse(Console.ReadLine());
        bool p = q < e && e < t;
        Console.WriteLine(p);
        
        //Boolean 7
        int A=int.Parse(Console.ReadLine());
        int B=int.Parse(Console.ReadLine());
        int C=int.Parse(Console.ReadLine());
        bool p = (A < B && B < C) || (C < B && B < A);
        Console.WriteLine(p);
        
        //Boolean 8
        
        int D=int.Parse(Console.ReadLine());
        int E=int.Parse(Console.ReadLine());
        bool M = A % 2 != 0 && B % 2 != 0;
        Console.WriteLine(M);
        
        //Boolean 9
        
        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());
        bool c = a % 2 != 0 || b % 2 != 0;
        Console.WriteLine(c);
        
        //boolean 10
        
        int A=int.Parse(Console.ReadLine());
        int B=int.Parse(Console.ReadLine());
        bool z = (A % 2 != 0 && B % 2 == 0) || (A % 2 == 0 && B % 2 != 0);
        Console.WriteLine(z);
        
        //Boolean 30
        
        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());
        int c=int.Parse(Console.ReadLine());
        bool s=a == b || a == c ||b == c;
        Console.WriteLine(s);
        
        //Boolean 31
        
        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());
        int c=int.Parse(Console.RedLine());
        bool d= c=a == b || a == c || b == c
        Console.WriteLine(d);
        
        //Boolean 32
        
        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());
        int c=int.Parse(Console.ReadLine());
        bool d = (a * a == b * b + c * c || b * b == a * a + c * c || c * c == a * a + b * b);
        Console.WriteLine(d);
        
        //booolean 33
        
        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());
        int c=int.Parse(Console.ReadLine());
        bool s = (a + b > c) && (a + c > b) && (b + c > a);
        Console.WriteLine(s);
        
        //Boolean34
        
        int x = int.Parse(Console.ReadLine());
        int y = int.Parse(Console.ReadLine());
        bool i = (x + y) % 2 != 0;
        Console.WriteLine(i);
        
        //Boolean 35
        
        int x1 = int.Parse(Console.ReadLine());
        int y1 = int.Parse(Console.ReadLine());
        int x2 = int.Parse(Console.ReadLine());
        int y2 = int.Parse(Console.ReadLine());

        bool s = (x1 + y1) % 2 == (x2 + y2) % 2;
        Console.WriteLine(s);
        
        //Boolean 36
        
        int x1 = int.Parse(Console.ReadLine());
        int y1 = int.Parse(Console.ReadLine());
        int x2 = int.Parse(Console.ReadLine());
        int y2 = int.Parse(Console.ReadLine());

        bool c = (x1 == x2) || (y1 == y2);
        Console.WriteLine(c);
        
        //Boolean 37
        
        int x1 = int.Parse(Console.ReadLine());
        int y1 = int.Parse(Console.ReadLine());
        int x2 = int.Parse(Console.ReadLine());
        int y2 = int.Parse(Console.ReadLine());

        bool c = Math.Abs(x1 - x2) <= 1 && Math.Abs(y1 - y2) <= 1 && (x1 != x2 || y1 != y2);
        Console.WriteLine(c);
        
        //Boolean 38
        
        int x1 = int.Parse(Console.ReadLine());
        int y1 = int.Parse(Console.ReadLine());
        int x2 = int.Parse(Console.ReadLine());
        int y2 = int.Parse(Console.ReadLine());

        bool c= Math.Abs(x1 - x2) == Math.Abs(y1 - y2);
        Console.WriteLine(c);
        
        //Boolean 39
        
        int x1 = int.Parse(Console.ReadLine());
        int y1 = int.Parse(Console.ReadLine());
        int x2 = int.Parse(Console.ReadLine());
        int y2 = int.Parse(Console.ReadLine());

        bool c = (x1 == x2 || y1 == y2) || (Math.Abs(x1 - x2) == Math.Abs(y1 - y2));
        Console.WriteLine(c);
        
        //Bolean 40
        
        int x1 = int.Parse(Console.ReadLine());
        int y1 = int.Parse(Console.ReadLine());
        int x2 = int.Parse(Console.ReadLine());
        int y2 = int.Parse(Console.ReadLine()); 
        bool c = (Math.Abs(x1 - x2) == 1 && Math.Abs(y1 - y2) == 2) || 
                       (Math.Abs(x1 - x2) == 2 && Math.Abs(y1 - y2) == 1);                                                     
        Console.WriteLine(c);
        
        
        //boolean 11


        int  a =int.Parse(Console.ReadLine());
        int   b=int.Parse(Console.ReadLine());
        bool t = a % 2 == b % 2;
        Console.WriteLine(t);
        
        //booolean 12
        
        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());
        int c=int.Parse(Console.ReadLine());

   bool t = (a > 0 && b > 0 && c > 0);
   Console.WriteLine(t);
   
   //boolean 13
   
   

   int a=int.Parse(Console.ReadLine());
   int b=int.Parse(Console.ReadLine());
   int c=int.Parse(Console.ReadLine());

   bool t = (a > 0 ||b > 0 || c > 0);
   Console.WriteLine(t);
   
   
   //boolean 14
   
   
   int a=int.Parse(Console.ReadLine());
   int b=int.Parse(Console.ReadLine());
   int c=int.Parse(Console.ReadLine());
   bool t=a > 0 && b <= 0 && c <= 0;
   bool t1=a <= 0 && b > 0 && c <= 0;
   bool t2=a <= 0 && b <= 0 && c > 0;
   bool result = t || t1 || t2;
   Console.WriteLine(result );

        
        //boolean 15
        
        

        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());
        int c=int.Parse(Console.ReadLine());
         bool t = a > 0 && b > 0 && c <= 0;
         bool t1 = a > 0 && c > 0 && b <= 0;
         bool t2 = b > 0 && c > 0 && a <= 0;
        bool result = t || t1 || t2;
        Console.WriteLine(result );
   
        //boolean 16
        
        int a=int.Parse(Console.ReadLine());
        bool t =a>0&& a >= 10 && a <= 99;
        bool t1=a >= 10 && a <= 99 && a % 2 == 0;
        bool result=(t&& t1);
        Console.WriteLine(result );


        //boolean 17
        
        int a=int.Parse(Console.ReadLine());
        bool t = a >= 100 && a <= 999;
        bool t1 = a % 2 != 0;
        bool result=(t&& t1);
        Console.WriteLine(result );
        
        //bolean 18
        
        
 
        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());
        int c=int.Parse(Console.ReadLine());
        bool t = a == b ||  a == c || b == c;

        Console.WriteLine(t );
     
        
        //boolean 19
        
        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());
        int c=int.Parse(Console.ReadLine());
        bool t = a == -b ||  a == -c || b == -c;

        Console.WriteLine(t );
        
        
        //boolean 20
        
        int a = int.Parse(Console.ReadLine());
        int s = a / 100;
        int d = (a % 100) / 10;
        int v = a % 10;

        bool t = s != d && s != v && d != v;
        Console.WriteLine(t);
        
       
        //boolean 21
        
        int a = int.Parse(Console.ReadLine());
        int s = a / 100;
        int d = (a % 100) / 10;
        int v = a % 10;

        bool t = s < d && d < v;
        Console.WriteLine(t);
     
        //boolean 22
        
        int a = int.Parse(Console.ReadLine());
        int s = a / 100;
        int d = (a % 100) / 10;
        int v = a % 10;

        bool t = (s < d && d < v) || (s > d && d > v);
        Console.WriteLine(t);
        
        //bolean 23
        
        int a = int.Parse(Console.ReadLine());
        int s = a / 100;
        int d = (a % 100) / 10;
        int v = a % 10;

        bool t = s == v;
        Console.WriteLine(t);
        
        //boolean 24
        double a = double.Parse(Console.ReadLine());
        double b = double.Parse(Console.ReadLine());
        double c = double.Parse(Console.ReadLine());

        double d = b * b - 4 * a * c;
        bool t = d >= 0;
        Console.WriteLine(t);
        //boolean 25
        double x = double.Parse(Console.ReadLine());
        double y = double.Parse(Console.ReadLine());

        bool t = x < 0 && y > 0;
        Console.WriteLine(t);
        //Bollean 26
        double x = double.Parse(Console.ReadLine());
        double y = double.Parse(Console.ReadLine());

        bool t = x > 0 && y < 0;
        Console.WriteLine(t);
        //Boolean 27
        double x = double.Parse(Console.ReadLine());
        double y = double.Parse(Console.ReadLine());

        bool t = x < 0 && y != 0;
        Console.WriteLine(t);
        //boooelan 28
        double x = double.Parse(Console.ReadLine());
        double y = double.Parse(Console.ReadLine());

        bool t = (x > 0 && y > 0) || (x < 0 && y < 0);
        Console.WriteLine(t);
        //boolean 29
        
        double x = double.Parse(Console.ReadLine());
        double y = double.Parse(Console.ReadLine());
        double x1 = double.Parse(Console.ReadLine());
        double y1 = double.Parse(Console.ReadLine());
        double x2 = double.Parse(Console.ReadLine());
        double y2 = double.Parse(Console.ReadLine());

        bool t = (x > x1 && x < x2) && (y > y2 && y < y1);
        Console.WriteLine(t);*/
        
        
        






}
