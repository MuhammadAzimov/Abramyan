namespace Zadacha.Abramyan;

public class MinMAb
{
  static void Main()
  {
/*
    //minmax 1
    int a = int.Parse(Console.ReadLine());
    double b = int.Parse(Console.ReadLine());
    double min = b;
    double max = b;
    for (int i = 2; i <= a; i++)
    {
      b = double.Parse(Console.ReadLine());
      if (b < min) min = b;
      if (b > max) max = b;
    }

    Console.WriteLine(min);
    Console.WriteLine(max);


    //minmax 2
    int n = int.Parse(Console.ReadLine());

    int a = int.Parse(Console.ReadLine());
    double b = int.Parse(Console.ReadLine());
    double min = a * b;

    for (int i = 2; i <= n; i++)
    {
      a = int.Parse(Console.ReadLine());
      b = int.Parse(Console.ReadLine());
      double s = a * b
      if (s < min)
      {
        min = s;
      }
    }

    Console.WriteLine(min);
    
    //minmax 3
    
    int n = int.Parse(Console.ReadLine());

    double a = double.Parse(Console.ReadLine());
    double b = double.Parse(Console.ReadLine());
    double max = 2 * (a + b);

    for (int i = 2; i <= n; i++)
    {
      a = double.Parse(Console.ReadLine());
      b = double.Parse(Console.ReadLine());
      double p = 2 * (a + b);

      if (p > max)
      {
        max = p;
      }
    }

    Console.WriteLine(max);
    
    //minmax  4
    
    int  a = int .Parse(Console.ReadLine());
    int  b = int .Parse(Console.ReadLine());

    int min = x;
    int mini = 1;

    for (int i = 2; i <= n; i++)
    {
      int x = int.Parse(Console.ReadLine());
      
      if(x < min) 
        mini = i;
    }

    Console.WriteLine(mini);
    
    //minmax 5
    
    int n = int.Parse(Console.ReadLine());

    double m = double.Parse(Console.ReadLine());
    double v = double.Parse(Console.ReadLine());
    double max = m / v;
    int maxI = 1;

    for (int i = 2; i <= n; i++)
    {
      m = double.Parse(Console.ReadLine());
      v = double.Parse(Console.ReadLine());
      double p = m / v;

      if (p > max)
      {
        max = p;
        maxI = i;
      }
    }

    Console.WriteLine(maxI);
    Console.WriteLine(max);
    

// minmax 6

    int n = int.Parse(Console.ReadLine());
    int x = int.Parse(Console.ReadLine());

    int min = x, max = x;
    int f = 1, l = 1;

    for (int i = 2; i <= n; i++)
    {
      x = int.Parse(Console.ReadLine());
      if (x < min) { min = x; f = i; }
      if (x >= max) { max = x; l = i; }
    }

    Console.WriteLine($"{f} {l}");
    
    //minmax 7
    
    int n = int.Parse(Console.ReadLine());
    int x = int.Parse(Console.ReadLine());

    int min = x, max = x;
    int f = 1, l = 1;

    for (int i = 2; i <= n; i++)
    {
      x = int.Parse(Console.ReadLine());
      if (x > max) { max = x; f = i; }
      if (x <= min) { min = x; l = i; }
    }

    Console.WriteLine($"{f} {l}");
    
    //minmax 8
    
    int n = int.Parse(Console.ReadLine());
    int x = int.Parse(Console.ReadLine());

    int min = x;
    int f = 1, l = 1;

    for (int i = 2; i <= n; i++)
    {
      x = int.Parse(Console.ReadLine());
      if (x < min)
      {
        min = x;
        f = i;
        l = i;
      }
      else if (x == min)
      {
        l = i;
      }
    }

    Console.WriteLine($"{f} {l}");
    
    //minmax 9
    
    int n = int.Parse(Console.ReadLine());
    int x = int.Parse(Console.ReadLine());

    int max = x;
    int d = 1, k = 1;

    for (int i = 2; i <= n; i++)
    {
      x = int.Parse(Console.ReadLine());
      if (x > max)
      {
        max = x;
        d = i;
        k = i;
      }
      else if (x == max)
      {
        k = i;
      }
    }

    Console.WriteLine($"{d} {k}");
    
    //minmax 10
    int n = int.Parse(Console.ReadLine());
    int x = int.Parse(Console.ReadLine());

    int min = x, max = x;
    int min1= 1, max1= 1;

    for (int i = 2; i <= n; i++)
    {
      x = int.Parse(Console.ReadLine());
      if (x < min) { min = x; min1= i; }
      if (x > max) { max = x; max1= i; }
    }

    int c= Math.Min(min1, max1);
    Console.WriteLine(c);
    
    //minmax 11
    
    int n = int.Parse(Console.ReadLine());
    int x = int.Parse(Console.ReadLine());

    int min = x, max = x;
    int minx = 1, maxx = 1;

    for (int i = 2; i <= n; i++)
    {
      x = int.Parse(Console.ReadLine());
      if (x <= min) { min = x; minx = i; }
      if (x >= max) { max = x; maxx = i; }
    }

    int v = Math.Max(minx, maxx);
    Console.WriteLine(v);
//mimax 12

    int n = int.Parse(Console.ReadLine());
    double min= 0;
    bool f = false;

    for (int i = 1; i <= n; i++)
    {
      double x = double.Parse(Console.ReadLine());
      if (x > 0 && (!f || x < min))
      {
        min= x;
        f = true;
      }
    }

    Console.WriteLine(f ? min: 0);


      //minmax 13
      
      int n = int.Parse(Console.ReadLine());
      int max = 0;
      int maxI = 0;

      for (int i = 1; i <= n; i++)
      {
        int x = int.Parse(Console.ReadLine());
        if (x % 2 != 0)
        {
          if (maxI == 0 || x > max)
          {
            max = x;
            maxI = i;
          }
        }
      }

      Console.WriteLine(maxI);

      
      //minmax 14
      
      double b = double.Parse(Console.ReadLine());
      double min = 0.0;
      int minI = 0;

      for (int i = 1; i <= 10; i++)
      {
        double x = double.Parse(Console.ReadLine());
        if (x > b)
        {
          if (minI == 0 || x < min)
          {
            min = x;
            minI = i;
          }
        }
      }

      Console.WriteLine($"{min} {minI}");
      
      //minmax 15
      
      double b = double.Parse(Console.ReadLine());
      double c = double.Parse(Console.ReadLine());
      double max = 0.0;
      int maxI = 0;

      for (int i = 1; i <= 10; i++)
      {
        double x = double.Parse(Console.ReadLine());
        if (x > b && x < c)
        {
          if (maxI == 0 || x > max)
          {
            max = x;
            maxI = i;
          }
        }
      }

      Console.WriteLine($"{max} {maxI}");
      
      //minmax 16
      
      int n = int.Parse(Console.ReadLine());
      int max = 0;
      int maxI = 0;

      for (int i = 1; i <= n; i++)
      {
        int x = int.Parse(Console.ReadLine());
        if (i == 1 || x >= max)
        {
          max = x;
          maxI = i;
        }
      }

      Console.WriteLine(n - maxI);
      
      //minmax 17
      
      int n = int.Parse(Console.ReadLine());
      int min = 0;
      int minI = 0;

      for (int i = 1; i <= n; i++)
      {
        int x = int.Parse(Console.ReadLine());
        if (i == 1 || x < min)
        {
          min = x;
          minI = i;
        }
      }

      Console.WriteLine(minI - 1);
      
      */
  }

}
