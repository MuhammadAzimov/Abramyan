namespace Zadacha.Abramyan;

public class Proc
{
       /*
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



              /// proc 6

              static void Cr(int a, out int c, out int s)
              {
                     c = 0;
                     s = 0;


                     while (a > 0)
                     {
                            int r = a % 10;
                            c = c + 1;
                            s = s + r;
                            a = a / 10;
                     }

                     static void Main()
                     {
                            for (int i = 1; i <= 5; i++)
                            {
                                   int a =int.Parse(Console.ReadLine());
                                   Cr(a,out int c,out int  s);
                                   Console.WriteLine(c);
                                   Console.WriteLine(s);
                            }
                     }


              }

       //proc 7

       static void ft(int a, out int natija)
       {
              natija = 0;

              while (a > 0)
              {
                     a = a * 10 + 3;
                     a = a * 10 + 2;
                     a = a * 10 + 1;
              }

       }

       static void Main()
       {
              for (int i = 1; i <= 3; i++)
              {
                     int a = int.Parse(Console.ReadLine());
                     ft(a, out int natija);
                     Console.WriteLine(a);
                     Console.WriteLine(natija);
              }

       }

       //proc 8


       static void qq(int a, out int qush, out int d, out int d1)
       {
              d1 = 0;
              d = 0;
              qush = 0;
              while (a > 0)
              {
                     a = a * d;
                     a = a + d;
                     d = a * d1;
              }
       }

       static void Main()
       {
              int a = int.Parse(Console.ReadLine());
              qq(a, out int qush, out int d, out int d1);
              Console.WriteLine($"{qush}-{d}-{d1}");
       }


       //proc 9


       static void rq(ref int a, int d)
       {
              a = a * 10 + d;
       }

       static void Main()
       {
              int a = int.Parse(Console.ReadLine());
              int d1 = int.Parse(Console.ReadLine());
              int d2 = int.Parse(Console.ReadLine());

              qq(ref a, d1);
              Console.WriteLine(a);

              qq(ref a, d2);
              Console.WriteLine(a);
       }

       

       //proc 10

       static void mn(ref int a, ref int b, ref int c, ref int d)
       {
              int temp = a;
              a = b;
              b = c;
              c = d;
              d = temp;
              //(a, b) = (b, a);
              //(c, d) = (d, c);
       }

       static void Main()
       {
              int a = int.Parse(Console.ReadLine());
              int b = int.Parse(Console.ReadLine());
              int c = int.Parse(Console.ReadLine());
              int d = int.Parse(Console.ReadLine());

              mn(ref a, ref b, ref c, ref d);
              Console.WriteLine($"{a} + {b} + {c} + {d}");
       }

       //proc 11

       static void nn(ref int a, ref int b, ref int c, ref int d)
       {
              int min = Math.Min(Math.Min(a, b), Math.Min(c, d));
              int max = Math.Max(Math.Max(a, b), Math.Max(c, d));
       }

       static void Main()
       {
              int a = int.Parse(Console.ReadLine());
              int b = int.Parse(Console.ReadLine());
              int c = int.Parse(Console.ReadLine());
              int d = int.Parse(Console.ReadLine());

              mn(ref a, ref b, ref c, ref d);
              Console.WriteLine($"{a} + {b} + {c} + {d}");
       }

       //proc 12


       static void rf(ref int a, ref int b, ref int c)
       {
              int t;

              if (a > b)
              {
                     t = a;
                     a = b;
                     b = t;
              }

              if (b > c)
              {
                     t = b;
                     b = c;
                     c = t;
              }

              if (c > b)
              {
                     t = a;
                     a = b;
                     b = t;
              }

              static void Main()
              {
                     int a1 = int.Parse(Console.ReadLine());
                     int b1 = int.Parse(Console.ReadLine());
                     int c1 = int.Parse(Console.ReadLine());

                     int a2 = int.Parse(Console.ReadLine());
                     int b2 = int.Parse(Console.ReadLine());
                     int c2 = int.Parse(Console.ReadLine());

                     rf(ref a1, ref b1, ref c1);
                     rf(ref a2, ref b2, ref c2);

                     Console.WriteLine($"{a1} + {b1} + {c1}");
                     Console.WriteLine($"{a2} + {b2} + {c2}");

              }


              //proc 13

              static void rf(ref int a, ref int b, ref int c)
              {
                     int t;

                     if (a < b)
                     {
                            t = a;
                            a = b;
                            b = t;
                     }

                     if (b < c)
                     {
                            t = b;
                            b = c;
                            c = t;
                     }

                     if (c < b)
                     {
                            t = a;
                            a = b;
                            b = t;
                     }

                     static void Main()
                     {
                            int a1 = int.Parse(Console.ReadLine());
                            int b1 = int.Parse(Console.ReadLine());
                            int c1 = int.Parse(Console.ReadLine());

                            int a2 = int.Parse(Console.ReadLine());
                            int b2 = int.Parse(Console.ReadLine());
                            int c2 = int.Parse(Console.ReadLine());

                            rf(ref a1, ref b1, ref c1);
                            rf(ref a2, ref b2, ref c2);

                            Console.WriteLine($"{a1} + {b1} + {c1}");
                            Console.WriteLine($"{a2} + {b2} + {c2}");

                     }
                     
                     
                     //proc 14
                     static void Sh(ref double a, ref double b, ref double c)
                     {
                            double temp = c; 
                            c = b;           
                            b = a;           
                            a = temp;        
                     }

                     static void Main()
                     {
                            for (int i = 1; i <= 2; i++)
                            {
                                   double a = double.Parse(Console.ReadLine());
                                   double b = double.Parse(Console.ReadLine());
                                   double c = double.Parse(Console.ReadLine());

                                   Sh(ref a, ref b, ref c);
                                   Console.WriteLine($"{a} {b} {c}");
                            }
                     }
                     //proc 15
                     static void Sh(ref double a, ref double b, ref double c)
                     {
                            double temp = a; 
                            a = b;           
                            b = c;           
                            c = temp;        
                     }

                     static void Main()
                     {
                            for (int i = 1; i <= 2; i++)
                            {
                                   double a = double.Parse(Console.ReadLine());
                                   double b = double.Parse(Console.ReadLine());
                                   double c = double.Parse(Console.ReadLine());

                                   Sh(ref a, ref b, ref c);
                                   Console.WriteLine($"{a} {b} {c}");
                            }
                     }
                     //proc 16
                     static int S(double x)
                     {
                            if (x < 0) return -1;
                            if (x > 0) return 1;
                            return 0;
                     }

                     static void Main()
                     {
                            double a = double.Parse(Console.ReadLine());
                            double b = double.Parse(Console.ReadLine());

                            int sum = S(a) + S(b);
                            Console.WriteLine(sum);
                     }
                     //proc 17
                     static int R(double a, double b, double c)
                     {
                            double d = b * b - 4 * a * c; 
                            if (d > 0) return 2;
                            if (d == 0) return 1;
                            return 0;
                     }

                     static void Main()
                     {
                            for (int i = 1; i <= 3; i++)
                            {
                                   double a = double.Parse(Console.ReadLine());
                                   double b = double.Parse(Console.ReadLine());
                                   double c = double.Parse(Console.ReadLine());

                                   Console.WriteLine(R(a, b, c));
                            }
                     }
                     //proc 18
                     static double CS(double r)
                     {
                            const double pi = 3.14;
                            return pi * r * r;
                     }

                     static void Main()
                     {
                            for (int i = 1; i <= 3; i++)
                            {
                                   double r = double.Parse(Console.ReadLine());
                                   Console.WriteLine(CS(r));
                            }
                     }
                     //proc 19
                     static double RingS(double r1, double r2)
                     {
                            const double pi = 3.14;
                            return pi * (r1 * r1 - r2 * r2); // r1 > r2
                     }

                     static void Main()
                     {
                            for (int i = 1; i <= 3; i++)
                            {
                                   double r1 = double.Parse(Console.ReadLine());
                                   double r2 = double.Parse(Console.ReadLine());

                                   Console.WriteLine(RingS(r1, r2));
                            }
                     }
                     //proc 20

                     static double TriangleP(double a, double h)
                     {
                            double h = a / 2.0;
                            double l = Math.Sqrt(h * h + h * h); 
                            return a + 2 * l;
                     }

                     static void Main()
                     {
                            for (int i = 1; i <= 3; i++)
                            {
                                   double a = double.Parse(Console.ReadLine());
                                   double h = double.Parse(Console.ReadLine());
                                   Console.WriteLine(TriangleP(a, h));
                            }
                     }
              }



       
       
       
       //proc 21
       static int S(int A, int B)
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

              Console.WriteLine(S(A, B));
              Console.WriteLine(S(B, C));
       }
       //proc 22
       static double Calc(double A, double B, int Op)
       {
              switch (Op)
              {
                     case 1: return A - B;
                     case 2: return A * B;
                     case 3: return A / B;
                     default: return A + B;
              }
       }

       static void Main()
       {
              double A = double.Parse(Console.ReadLine());
              double B = double.Parse(Console.ReadLine());
              int N1 = int.Parse(Console.ReadLine());
              int N2 = int.Parse(Console.ReadLine());
              int N3 = int.Parse(Console.ReadLine());

              Console.WriteLine(Calc(A, B, N1));
              Console.WriteLine(Calc(A, B, N2));
              Console.WriteLine(Calc(A, B, N3));
       }
       //proc 23
       static int Q(double x, double y)
       {
              if (x > 0 && y > 0) return 1;
              if (x < 0 && y > 0) return 2;
              if (x < 0 && y < 0) return 3;
              return 4;
       }

       static void Main()
       {
              for (int i = 1; i <= 3; i++)
              {
                     double x = double.Parse(Console.ReadLine());
                     double y = double.Parse(Console.ReadLine());
                     Console.WriteLine(Q(x, y));
              }
       }
       //proc 24
       static bool E(int K)
       {
              return K % 2 == 0;
       }

       static void Main()
       {
              int count = 0;
              for (int i = 1; i <= 10; i++)
              {
                     int k = int.Parse(Console.ReadLine());
                     if (E(k))
                            count++;
              }
              Console.WriteLine(count);
       }
       //proc 25
       static bool Is(int K)
       {
              int r = (int)Math.Sqrt(K);
              return r * r == K;
       }

       static void Main()
       {
              int count = 0;
              for (int i = 1; i <= 10; i++)
              {
                     int k = int.Parse(Console.ReadLine());
                     if (Is(k))
                            count++;
              }
              Console.WriteLine(count);
       }
       //proc 26
       static bool I(int K)
       {
              while (K > 1 && K % 5 == 0)
              {
                     K /= 5;
              }
              return K == 1;
       }

       static void Main()
       {
              int count = 0;
              for (int i = 1; i <= 10; i++)
              {
                     int k = int.Parse(Console.ReadLine());
                     if (I(k))
                            count++;
              }
              Console.WriteLine(count);
       }
       //proc 27
       static bool IsPowerN(int K, int N)
       {
              while (K > 1 && K % N == 0)
              {
                     K /= N;
              }
              return K == 1;
       }

       static void Main()
       {
              int N = int.Parse(Console.ReadLine());
              int count = 0;
              for (int i = 1; i <= 10; i++)
              {
                     int k = int.Parse(Console.ReadLine());
                     if (IsPowerN(k, N))
                            count++;
              }
              Console.WriteLine(count);
       }
       //proc 28
       static bool q(int N)
       {
              for (int i = 2; i * i <= N; i++)
              {
                     if (N % i == 0)
                            return false;
              }
              return true;
       }

       static void Main()
       {
              int count = 0;
              for (int i = 1; i <= 10; i++)
              {
                     int n = int.Parse(Console.ReadLine());
                     if (q(n))
                            count++;
              }
              Console.WriteLine(count);
       }
       //proc 29
       static int D(int K)
       {
              int c = 0;
              while (K > 0)
              {
                     c++;
                     K /= 10;
              }
              return c;
       }

       static void Main()
       {
              for (int i = 1; i <= 5; i++)
              {
                     int k = int.Parse(Console.ReadLine());
                     Console.WriteLine(D(k));
              }
       }
       //proc 30
       static int DigitN(int K, int N)
       {
              for (int i = 1; i < N; i++)
              {
                     K /= 10;
              }
              if (K == 0)
                     return -1;
              return K % 10;
       }

       static void Main()
       {
              for (int i = 1; i <= 5; i++)
              {
                     int k = int.Parse(Console.ReadLine());
                     for (int n = 1; n <= 5; n++)
                     {
                            Console.Write(DigitN(k, n) + " ");
                     }
                     Console.WriteLine();
              }
       }
    
    */   
       
       
}
       

