namespace Zadacha.Abramyan;

public class Proc
{   /* 
       //proc 1

       static void T(double a, out double b)
       {
              b = a*a*a;
       }

       static void Main()
       {
              for (int i = 1; i <= 5; i++)
              {
                     double a=double.Parse(Console.ReadLine());
                     T(a,out double b);
                     Console.WriteLine($"{a} -> {b}");
              }
       }
        
       
       //proc 2
       
       
        
       static void Tt(double a, out double b,out double c,out double d)
       {
              b = a * a;
              c = b * a;
              d = c * a;
       }

       static void Main()
       {
              for (int i = 1; i <= 5; i++)
              {
                     double a=double.Parse(Console.ReadLine());
                     Tt(a,out double b,out double c,out double d);
                     Console.WriteLine($"{a} -> {b} -> {c} -> {d}");
              }
       }
    
       
       //proc 3

       static void Tr(double X, double Y, out double AMean, out double GMean)
       {
         AMean = (X + Y) / 2;
         GMean = Math.Sqrt(X * Y);
       }

       static void Main()
       {
              double a=double.Parse(Console.ReadLine());
              double b=double.Parse(Console.ReadLine());
              double c=double.Parse(Console.ReadLine());
              double d=double.Parse(Console.ReadLine());
              
              double AMean=0;
              double GMean=0;

              Tr(a, b, out AMean, out GMean);
              Console.WriteLine(GMean);
              Tr(a, c, out AMean, out GMean);
              Console.WriteLine(GMean);
              Tr(a,d,out AMean, out GMean);
              Console.WriteLine(GMean);

       }
       
       //proc 4

       static void TE(double a, out double p, out double s)
       {
              s = 3 * a;
              p = (a * a * Math.Sqrt(3)) / 4;
       }

       static void Main()
       {
              double s = 0;
              double p = 0;
              for (int i = 1; i <= 3; i++)
              {
                     double a=double.Parse(Console.ReadLine());
                     TE(a,out p,out s);
                     Console.WriteLine($"{p}->{s}");
              }
       }
       
       //proc 5

      
              static void RectPS(double x1, double y1, double x2, double y2, out double p, out double s)
              {
                     double width = Math.Abs(x2 - x1);
                     double height = Math.Abs(y2 - y1);

                     p = 2 * (width + height);
                     s = width * height;
              }

              static void Main()
              {
                     for (int i = 1; i <= 3; i++)
                     {
                            Console.WriteLine(i);
                            double x1 = double.Parse(Console.ReadLine());
                            double y1 = double.Parse(Console.ReadLine());
                            double x2 = double.Parse(Console.ReadLine());
                            double y2 = double.Parse(Console.ReadLine());

                            RectPS(x1, y1, x2, y2, out double p, out double s);

                            Console.WriteLine($"P = {p}, S = {s}");
                     }
    */
}