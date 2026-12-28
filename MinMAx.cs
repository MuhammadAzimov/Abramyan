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
      
      

        //minmax 18
        
       
        int n = int.Parse(Console.ReadLine());
        int max = 0;
        int first = 0;
        int last = 0;
        for (int i = 1; i <= n; i++)
        {
          Console.Write($"a[{i}]: ");
          int num = int.Parse(Console.ReadLine());

          if (i == 1)
          {
            max = num;
            first = i;
            last = i;
          }
          else if (num > max)
          {
            max = num;
            first = i;
            last = i;
          }
          else if (num == max)
          {
            last = i;
          }
        }

        if (first == last)
          Console.WriteLine(0);
        else
          Console.WriteLine(last - first - 1);
  }
  
  //minmax 19
  
  int n = int.Parse(Console.ReadLine());
  int min = 0;
  int count = 0;
    for (int i = 1; i <= n; i++)
  {
    Console.Write($"a[{i}]: ");
    int num = int.Parse(Console.ReadLine());

    if (i == 1)
    {
      min = num;
      count = 1;
    }
    else if (num < min)
    {
      min = num;
      count = 1;
    }
    else if (num == min)
    {
      count++;
    }
  

  Console.WriteLine(count );
  
  //minmax 20
  
  int n = int.Parse(Console.ReadLine());
  int min = 0, max = 0;
  int min1= 0, max1= 0;
  for (int i = 1; i <= n; i++)
  {
    int num = int.Parse(Console.ReadLine());
    if (i == 1)
    {
      min = max = num;
      min1= max1= 1;
    }
    else
    {
      if (num < min)
      {
        min = num;
        min1= 1;
      }
      else if (num == min)
      {
        min1++;
      }

      if (num > max)
      {
        max = num;
        max1= 1;
      }
      else if (num == max)
      {
        max1++;
      }
      
      //minmax 21
      
      int n = int.Parse(Console.ReadLine());
      double min = 0, max = 0, sum = 0;
      for (int i = 1; i <= n; i++)
      {
        double num = double.Parse(Console.ReadLine());
        sum += num;

        if (i == 1)
        {
          min = max = num;
        }
        else
        {
          if (num < min) min = num;
          if (num > max) max = num;
        }
      }

      double average = (sum - min - max) / (n - 2);
  
      //minmax 22
      
      int n = int.Parse(Console.ReadLine());
      double min1 = double.MaxValue; 
      double min2 = double.MaxValue; 

      for (int i = 1; i <= n; i++)
      {
        Console.Write($"a[{i}]: ");
        double num = double.Parse(Console.ReadLine());

        if (num < min1)
        {
          min2 = min1;
          min1 = num;
        }
        else if (num < min2)
        {
          min2 = num;
        }
      }

      Console.WriteLine($"{min1} {min2}");
      */
  }
}
