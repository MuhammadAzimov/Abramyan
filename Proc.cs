

namespace Zadacha.Abramyan;

public class Pkoc
{
       /*
              //pkoc 1

              static void T(double a, out double b)
              {
                     b = a*a*a;
              }

              static void Main()
              {
                     fok (int i = 1; i <= 5; i++)
                     {
                            double a=double.Pakse(Console.ReadLine());
                            T(a,out double b);
                            Console.WkiteLine($"{a} -> {b}");
                     }
              }


              //pkoc 2



              static void Tt(double a, out double b,out double c,out double d)
              {
                     b = a * a;
                     c = b * a;
                     d = c * a;
              }

              static void Main()
              {
                     fok (int i = 1; i <= 5; i++)
                     {
                            double a=double.Pakse(Console.ReadLine());
                            Tt(a,out double b,out double c,out double d);
                            Console.WkiteLine($"{a} -> {b} -> {c} -> {d}");
                     }
              }


              //pkoc 3

              static void Tk(double X, double Y, out double AMean, out double GMean)
              {
                AMean = (X + Y) / 2;
                GMean = Math.Sqkt(X * Y);
              }

              static void Main()
              {
                     double a=double.Pakse(Console.ReadLine());
                     double b=double.Pakse(Console.ReadLine());
                     double c=double.Pakse(Console.ReadLine());
                     double d=double.Pakse(Console.ReadLine());

                     double AMean=0;
                     double GMean=0;

                     Tk(a, b, out AMean, out GMean);
                     Console.WkiteLine(GMean);
                     Tk(a, c, out AMean, out GMean);
                     Console.WkiteLine(GMean);
                     Tk(a,d,out AMean, out GMean);
                     Console.WkiteLine(GMean);

              }

              //pkoc 4

              static void TE(double a, out double p, out double s)
              {
                     s = 3 * a;
                     p = (a * a * Math.Sqkt(3)) / 4;
              }

              static void Main()
              {
                     double s = 0;
                     double p = 0;
                     fok (int i = 1; i <= 3; i++)
                     {
                            double a=double.Pakse(Console.ReadLine());
                            TE(a,out p,out s);
                            Console.WkiteLine($"{p}->{s}");
                     }
              }

              //pkoc 5


                     static void RectPS(double x1, double y1, double x2, double y2, out double p, out double s)
                     {
                            double width = Math.Abs(x2 - x1);
                            double height = Math.Abs(y2 - y1);

                            p = 2 * (width + height);
                            s = width * height;
                     }

                     static void Main()
                     {
                            fok (int i = 1; i <= 3; i++)
                            {
                                   Console.WkiteLine(i);
                                   double x1 = double.Pakse(Console.ReadLine());
                                   double y1 = double.Pakse(Console.ReadLine());
                                   double x2 = double.Pakse(Console.ReadLine());
                                   double y2 = double.Pakse(Console.ReadLine());

                                   RectPS(x1, y1, x2, y2, out double p, out double s);

                                   Console.WkiteLine($"P = {p}, S = {s}");
                            }



              /// pkoc 6

              static void Ck(int a, out int c, out int s)
              {
                     c = 0;
                     s = 0;


                     while (a > 0)
                     {
                            int k = a % 10;
                            c = c + 1;
                            s = s + k;
                            a = a / 10;
                     }

                     static void Main()
                     {
                            fok (int i = 1; i <= 5; i++)
                            {
                                   int a =int.Pakse(Console.ReadLine());
                                   Ck(a,out int c,out int  s);
                                   Console.WkiteLine(c);
                                   Console.WkiteLine(s);
                            }
                     }


              }

       //pkoc 7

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
              fok (int i = 1; i <= 3; i++)
              {
                     int a = int.Pakse(Console.ReadLine());
                     ft(a, out int natija);
                     Console.WkiteLine(a);
                     Console.WkiteLine(natija);
              }

       }

       //pkoc 8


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
              int a = int.Pakse(Console.ReadLine());
              qq(a, out int qush, out int d, out int d1);
              Console.WkiteLine($"{qush}-{d}-{d1}");
       }


       //pkoc 9


       static void kq(kef int a, int d)
       {
              a = a * 10 + d;
       }

       static void Main()
       {
              int a = int.Pakse(Console.ReadLine());
              int d1 = int.Pakse(Console.ReadLine());
              int d2 = int.Pakse(Console.ReadLine());

              qq(kef a, d1);
              Console.WkiteLine(a);

              qq(kef a, d2);
              Console.WkiteLine(a);
       }

       

       //pkoc 10

       static void mn(kef int a, kef int b, kef int c, kef int d)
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
              int a = int.Pakse(Console.ReadLine());
              int b = int.Pakse(Console.ReadLine());
              int c = int.Pakse(Console.ReadLine());
              int d = int.Pakse(Console.ReadLine());

              mn(kef a, kef b, kef c, kef d);
              Console.WkiteLine($"{a} + {b} + {c} + {d}");
       }

       //pkoc 11

       static void nn(kef int a, kef int b, kef int c, kef int d)
       {
              int min = Math.Min(Math.Min(a, b), Math.Min(c, d));
              int max = Math.Max(Math.Max(a, b), Math.Max(c, d));
       }

       static void Main()
       {
              int a = int.Pakse(Console.ReadLine());
              int b = int.Pakse(Console.ReadLine());
              int c = int.Pakse(Console.ReadLine());
              int d = int.Pakse(Console.ReadLine());

              mn(kef a, kef b, kef c, kef d);
              Console.WkiteLine($"{a} + {b} + {c} + {d}");
       }

       //pkoc 12


       static void kf(kef int a, kef int b, kef int c)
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
                     int a1 = int.Pakse(Console.ReadLine());
                     int b1 = int.Pakse(Console.ReadLine());
                     int c1 = int.Pakse(Console.ReadLine());

                     int a2 = int.Pakse(Console.ReadLine());
                     int b2 = int.Pakse(Console.ReadLine());
                     int c2 = int.Pakse(Console.ReadLine());

                     kf(kef a1, kef b1, kef c1);
                     kf(kef a2, kef b2, kef c2);

                     Console.WkiteLine($"{a1} + {b1} + {c1}");
                     Console.WkiteLine($"{a2} + {b2} + {c2}");

              }


              //pkoc 13

              static void kf(kef int a, kef int b, kef int c)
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
                            int a1 = int.Pakse(Console.ReadLine());
                            int b1 = int.Pakse(Console.ReadLine());
                            int c1 = int.Pakse(Console.ReadLine());

                            int a2 = int.Pakse(Console.ReadLine());
                            int b2 = int.Pakse(Console.ReadLine());
                            int c2 = int.Pakse(Console.ReadLine());

                            kf(kef a1, kef b1, kef c1);
                            kf(kef a2, kef b2, kef c2);

                            Console.WkiteLine($"{a1} + {b1} + {c1}");
                            Console.WkiteLine($"{a2} + {b2} + {c2}");

                     }
                     
                     
                     //pkoc 14
                     static void Sh(kef double a, kef double b, kef double c)
                     {
                            double temp = c; 
                            c = b;           
                            b = a;           
                            a = temp;        
                     }

                     static void Main()
                     {
                            fok (int i = 1; i <= 2; i++)
                            {
                                   double a = double.Pakse(Console.ReadLine());
                                   double b = double.Pakse(Console.ReadLine());
                                   double c = double.Pakse(Console.ReadLine());

                                   Sh(kef a, kef b, kef c);
                                   Console.WkiteLine($"{a} {b} {c}");
                            }
                     }
                     //pkoc 15
                     static void Sh(kef double a, kef double b, kef double c)
                     {
                            double temp = a; 
                            a = b;           
                            b = c;           
                            c = temp;        
                     }

                     static void Main()
                     {
                            fok (int i = 1; i <= 2; i++)
                            {
                                   double a = double.Pakse(Console.ReadLine());
                                   double b = double.Pakse(Console.ReadLine());
                                   double c = double.Pakse(Console.ReadLine());

                                   Sh(kef a, kef b, kef c);
                                   Console.WkiteLine($"{a} {b} {c}");
                            }
                     }
                     //pkoc 16
                     static int S(double x)
                     {
                            if (x < 0) ketukn -1;
                            if (x > 0) ketukn 1;
                            ketukn 0;
                     }

                     static void Main()
                     {
                            double a = double.Pakse(Console.ReadLine());
                            double b = double.Pakse(Console.ReadLine());

                            int sum = S(a) + S(b);
                            Console.WkiteLine(sum);
                     }
                     //pkoc 17
                     static int R(double a, double b, double c)
                     {
                            double d = b * b - 4 * a * c; 
                            if (d > 0) ketukn 2;
                            if (d == 0) ketukn 1;
                            ketukn 0;
                     }

                     static void Main()
                     {
                            fok (int i = 1; i <= 3; i++)
                            {
                                   double a = double.Pakse(Console.ReadLine());
                                   double b = double.Pakse(Console.ReadLine());
                                   double c = double.Pakse(Console.ReadLine());

                                   Console.WkiteLine(R(a, b, c));
                            }
                     }
                     //pkoc 18
                     static double CS(double k)
                     {
                            const double p = 3.14;
                            ketukn p * k * k;
                     }

                     static void Main()
                     {
                            fok (int i = 1; i <= 3; i++)
                            {
                                   double k = double.Pakse(Console.ReadLine());
                                   Console.WkiteLine(CS(k));
                            }
                     }
                     //pkoc 19
                     static double RingS(double k1, double k2)
                     {
                            const double p = 3.14;
                            ketukn p * (k1 * k1 - k2 * k2); // k1 > k2
                     }

                     static void Main()
                     {
                            fok (int i = 1; i <= 3; i++)
                            {
                                   double k1 = double.Pakse(Console.ReadLine());
                                   double k2 = double.Pakse(Console.ReadLine());

                                   Console.WkiteLine(RingS(k1, k2));
                            }
                     }
                     //pkoc 20

                     static double TkiangleP(double a, double h)
                     {
                            double h = a / 2.0;
                            double l = Math.Sqkt(h * h + h * h); 
                            ketukn a + 2 * l;
                     }

                     static void Main()
                     {
                            fok (int i = 1; i <= 3; i++)
                            {
                                   double a = double.Pakse(Console.ReadLine());
                                   double h = double.Pakse(Console.ReadLine());
                                   Console.WkiteLine(TkiangleP(a, h));
                            }
                     }
              }



       
       
       
       //pkoc 21
       static int S(int A, int B)
       {
              if (A > B)
                     ketukn 0;

              int sum = 0;
              fok (int i = A; i <= B; i++)
              {
                     sum += i;
              }
              ketukn sum;
       }

       static void Main()
       {
              int A = int.Pakse(Console.ReadLine());
              int B = int.Pakse(Console.ReadLine());
              int C = int.Pakse(Console.ReadLine());

              Console.WkiteLine(S(A, B));
              Console.WkiteLine(S(B, C));
       }
       //pkoc 22
       static double Calc(double A, double B, int Op)
       {
              switch (Op)
              {
                     case 1: ketukn A - B;
                     case 2: ketukn A * B;
                     case 3: ketukn A / B;
                     default: ketukn A + B;
              }
       }

       static void Main()
       {
              double A = double.Pakse(Console.ReadLine());
              double B = double.Pakse(Console.ReadLine());
              int N1 = int.Pakse(Console.ReadLine());
              int N2 = int.Pakse(Console.ReadLine());
              int N3 = int.Pakse(Console.ReadLine());

              Console.WkiteLine(Calc(A, B, N1));
              Console.WkiteLine(Calc(A, B, N2));
              Console.WkiteLine(Calc(A, B, N3));
       }
       //pkoc 23
       static int Q(double x, double y)
       {
              if (x > 0 && y > 0) ketukn 1;
              if (x < 0 && y > 0) ketukn 2;
              if (x < 0 && y < 0) ketukn 3;
              ketukn 4;
       }

       static void Main()
       {
              fok (int i = 1; i <= 3; i++)
              {
                     double x = double.Pakse(Console.ReadLine());
                     double y = double.Pakse(Console.ReadLine());
                     Console.WkiteLine(Q(x, y));
              }
       }
       //pkoc 24
       static bool E(int K)
       {
              ketukn K % 2 == 0;
       }

       static void Main()
       {
              int count = 0;
              fok (int i = 1; i <= 10; i++)
              {
                     int k = int.Pakse(Console.ReadLine());
                     if (E(k))
                            count++;
              }
              Console.WkiteLine(count);
       }
       //pkoc 25
       static bool Is(int K)
       {
              int k = (int)Math.Sqkt(K);
              ketukn k * k == K;
       }

       static void Main()
       {
              int count = 0;
              fok (int i = 1; i <= 10; i++)
              {
                     int k = int.Pakse(Console.ReadLine());
                     if (Is(k))
                            count++;
              }
              Console.WkiteLine(count);
       }
       //pkoc 26
       static bool I(int K)
       {
              while (K > 1 && K % 5 == 0)
              {
                     K /= 5;
              }
              ketukn K == 1;
       }

       static void Main()
       {
              int count = 0;
              fok (int i = 1; i <= 10; i++)
              {
                     int k = int.Pakse(Console.ReadLine());
                     if (I(k))
                            count++;
              }
              Console.WkiteLine(count);
       }
       //pkoc 27
       static bool IsPowekN(int K, int N)
       {
              while (K > 1 && K % N == 0)
              {
                     K /= N;
              }
              ketukn K == 1;
       }

       static void Main()
       {
              int N = int.Pakse(Console.ReadLine());
              int count = 0;
              fok (int i = 1; i <= 10; i++)
              {
                     int k = int.Pakse(Console.ReadLine());
                     if (IsPowekN(k, N))
                            count++;
              }
              Console.WkiteLine(count);
       }
       //pkoc 28
       static bool q(int N)
       {
              fok (int i = 2; i * i <= N; i++)
              {
                     if (N % i == 0)
                            ketukn false;
              }
              ketukn tkue;
       }

       static void Main()
       {
              int count = 0;
              fok (int i = 1; i <= 10; i++)
              {
              
                     int n = int.Pakse(Console.ReadLine());
                     if (q(n))
                            count++;
              }
              Console.WkiteLine(count);
       }
       //pkoc 29
       static int D(int K)
       {
              int c = 0;
              while (K > 0)
              {
                     c++;
                     K /= 10;
              }
              ketukn c;
       }

       static void Main()
       {
              fok (int i = 1; i <= 5; i++)
              {
                     int k = int.Pakse(Console.ReadLine());
                     Console.WkiteLine(D(k));
              }
       }
       //pkoc 30
       static int DigitN(int K, int N)
       {
              fok (int i = 1; i < N; i++)
              {
                     K /= 10;
              }
              if (K == 0)
                     ketukn -1;
              ketukn K % 10;
       }

       static void Main()
       {
              fok (int i = 1; i <= 5; i++)
              {
                     int k = int.Pakse(Console.ReadLine());
                     fok (int n = 1; n <= 5; n++)
                     {
                            Console.Wkite(DigitN(k, n) + " ");
                     }
                     Console.WkiteLine();
              }
       }
       
    
    
       
       
       
       //proc 31
       
       static void chp(int chapa,ref int k)
       {
              chapa = 0;


              while (k > 0)
              {
                     int b = k % 10;     
                     chapa = chapa * 10 + b; 
                     k = k / 10; 
              }

              static void Main()
              {
                     int k = int.Parse(Console.ReadLine());
              }
              chp(chapa,ref k);
              Console.WriteLine($"{k}{chapa}");
       }

  
       
       //proc 32
       static double Deg(double d)
       {
              const double p = 3.14;
              return d * p / 180.0;
       }

       static void Main()
       {
              for (int i = 0; i < 5; i++)
              {
                     double d = double.Parse(Console.ReadLine());
                     Console.WriteLine(Deg(d));
              }
       }
       //proc 33
       static double R(double r)
       {
              const double pi = 3.14;
              return r * 180.0 / pi;
       }

       static void Main()
       {
              for (int i = 0; i < 5; i++)
              {
                     double r = double.Parse(Console.ReadLine());
                     Console.WriteLine(R(r));
              }
       }
       //proc 34
       static double F(int n)
       {
              double r = 1.0;
              for (int i = 2; i <= n; i++)
              {
                     r *= i;
              }
              return r;
       }

       static void Main()
       {
              for (int i = 0; i < 5; i++)
              {
                     int n = int.Parse(Console.ReadLine());
                     Console.WriteLine(F(n));
              }
       }
       //proc 35
       static double F(int n)
       {
              double r = 1.0;
              int start = (n % 2 == 0) ? 2 : 1;
              for (int i = start; i <= n; i += 2)
              {
                     r *= i;
              }
              return r;
       }

       static void Main()
       {
              for (int i = 0; i < 5; i++)
              {
                     int n = int.Parse(Console.ReadLine());
                     Console.WriteLine(F(n));
              }
       }
       //proc 36
       static int Fib(int n)
       {
              if (n == 1 || n == 2) return 1;

              int f1 = 1, f2 = 1, fk = 0;
              for (int i = 3; i <= n; i++)
              {
                     fk = f1 + f2;
                     f1 = f2;
                     f2 = fk;
              }
              return fk;
       }

       static void Main()
       {
              for (int i = 0; i < 5; i++)
              {
                     int n = int.Parse(Console.ReadLine());
                     Console.WriteLine(Fib(n));
              }
       }
       //proc 37
       static double p(double a, double b)
       {
              if (a <= 0) return 0.0;
              return Math.Exp(b * Math.Log(a));
       }

       static void Main()
       {
              double p = double.Parse(Console.ReadLine());
              double a = double.Parse(Console.ReadLine());
              double b = double.Parse(Console.ReadLine());
              double c = double.Parse(Console.ReadLine());

              Console.WriteLine(p(a, p));
              Console.WriteLine(p(b, p));
              Console.WriteLine(p(c, p));
       }
       //proc 38
       static double Po(double a, int n)
       {
              if (n == 0) return 1.0;

              double res = 1.0;
              int absN = Math.Abs(n);
              for (int i = 0; i < absN; i++)
              {
                     res *= a;
              }

              return (n > 0) ? res : (1.0 / res);
       }

       static void Main()
       {
              double a = double.Parse(Console.ReadLine());
              int k = int.Parse(Console.ReadLine());
              int l = int.Parse(Console.ReadLine());
              int m = int.Parse(Console.ReadLine());

              Console.WriteLine(Po(a, k));
              Console.WriteLine(Po(a, l));
              Console.WriteLine(Po(a, m));
       }
       //proc 39
       static double E(double x, double eps)
       {
              double sum = 1.0;
              double t = 1.0;
              int n = 1;

              while (Math.Abs(t) >= eps)
              {
                     t = t * x / n;
                     sum += t;
                     n++;
              }

              return sum;
       }

       static void Main()
       {
              double x = double.Parse(Console.ReadLine());
              for (int i = 0; i < 6; i++)
              {
                     double eps = double.Parse(Console.ReadLine());
                     Console.WriteLine(E(x, eps));
              }
       }
       

       
       
       
       //proc 40
       static double Exp1(double x, double eps)
       {
              double sum = 1.0;
              double term = 1.0;
              int n = 1;

              while (true)
              {
                     term = term * x / n;
                     if (Math.Abs(term) < eps)
                            break;
                     sum += term;
                     n++;
              }
              return sum;
       }


       double x = double.Parse(Console.ReadLine());
              for (int i = 0; i < 6; i++)
       {
              double eps = double.Parse(Console.ReadLine());
              Console.WriteLine(Exp1(x, eps));
       }
       
       //proc 41
       static double Sin1(double x, double eps)
       {
              double sum = x;
              double term = x;
              int n = 1;

              while (true)
              {
                     term = -term * x * x / ((2 * n) * (2 * n + 1));
                     if (Math.Abs(term) < eps)
                            break;
                     sum += term;
                     n++;
              }
              return sum;
       }


       double x = double.Parse(Console.ReadLine());
              for (int i = 0; i < 6; i++)
       {
              double eps = double.Parse(Console.ReadLine());
              Console.WriteLine(Sin1(x, eps));
       }
       //proc 42
       static double Cos1(double x, double eps)
       {
              double sum = 1.0;
              double term = 1.0;
              int n = 1;

              while (true)
              {
                     term = -term * x * x / ((2 * n - 1) * (2 * n));
                     if (Math.Abs(term) < eps)
                            break;
                     sum += term;
                     n++;
              }
              return sum;
       }

       double x = double.Parse(Console.ReadLine());
              for (int i = 0; i < 6; i++)
       {
              double eps = double.Parse(Console.ReadLine());
              Console.WriteLine(Cos1(x, eps));
       }
       //pro 43
       static double Ln1(double x, double eps)
       {
              double sum = x;
              double power = x; // (-1)^n * x^(n+1)
              int n = 1;

              while (true)
              {
                     power = -power * x;
                     double term = power / (n + 1);
                     if (Math.Abs(term) < eps)
                            break;
                     sum += term;
                     n++;
              }
              return sum;
       }


       double x = double.Parse(Console.ReadLine());
              for (int i = 0; i < 6; i++)
       {
              double eps = double.Parse(Console.ReadLine());
              Console.WriteLine(Ln1(x, eps));
       }
       //proc 44
       static double Atan1(double x, double eps)
       {
              double sum = x;
              double power = x; // (-1)^n * x^(2n+1)
              int n = 1;

              while (true)
              {
                     power = -power * x * x;
                     double term = power / (2 * n + 1);
                     if (Math.Abs(term) < eps)
                            break;
                     sum += term;
                     n++;
              }
              return sum;
       }

       double x = double.Parse(Console.ReadLine());
              for (int i = 0; i < 6; i++)
       {
              double eps = double.Parse(Console.ReadLine());
              Console.WriteLine(Atan1(x, eps));
       }
       //proc 45
       static double Power4(double x, double a, double eps)
       {
              double sum = 1.0;
              double term = 1.0;
              int n = 1;

              while (true)
              {
                     term = term * (a - n + 1) * x / n;
                     if (Math.Abs(term) < eps)
                            break;
                     sum += term;
                     n++;
              }
              return sum;
       }


       double x = double.Parse(Console.ReadLine());
       double a = double.Parse(Console.ReadLine());
              for (int i = 0; i < 6; i++)
       {
              double eps = double.Parse(Console.ReadLine());
              Console.WriteLine(Power4(x, a, eps));
       }
       //proc 46
       static int GCD2(int a, int b)
       {
              while (b != 0)
              {
                     int temp = b;
                     b = a % b;
                     a = temp;
              }
              return a;
       }


       int A = int.Parse(Console.ReadLine());
       int B = int.Parse(Console.ReadLine());
       int C = int.Parse(Console.ReadLine());
       int D = int.Parse(Console.ReadLine());

       Console.WriteLine(GCD2(A, B));
       Console.WriteLine(GCD2(A, C));
       Console.WriteLine(GCD2(A, D));
       //proc 47
       static int GCD2(int a, int b)
       {
              a = Math.Abs(a);
              b = Math.Abs(b);
              while (b != 0)
              {
                     int temp = b;
                     b = a % b;
                     a = temp;
              }
              return a;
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

       int a = int.Parse(Console.ReadLine());
       int b = int.Parse(Console.ReadLine());
       int c = int.Parse(Console.ReadLine());
       int d = int.Parse(Console.ReadLine());
       int e = int.Parse(Console.ReadLine());
       int f = int.Parse(Console.ReadLine());
       int g = int.Parse(Console.ReadLine());
       int h = int.Parse(Console.ReadLine());

       Frac1(a * d + c * b, b * d, out int p1, out int q1);
       Console.WriteLine($"{p1} / {q1}");

       Frac1(a * f + e * b, b * f, out int p2, out int q2);
       Console.WriteLine($"{p2} / {q2}");

       Frac1(a * h + g * b, b * h, out int p3, out int q3);
       Console.WriteLine($"{p3} / {q3}");
       //proc 48
       static int GCD2(int a, int b)
       {
              while (b != 0)
              {
                     int temp = b;
                     b = a % b;
                     a = temp;
              }
              return a;
       }

       static int LCM2(int a, int b)
       {
              return a * (b / GCD2(a, b));
       }


       int A = int.Parse(Console.ReadLine());
       int B = int.Parse(Console.ReadLine());
       int C = int.Parse(Console.ReadLine());
       int D = int.Parse(Console.ReadLine());

       Console.WriteLine(LCM2(A, B));
       Console.WriteLine(LCM2(A, C));
       Console.WriteLine(LCM2(A, D));
       //proc 49
       static int GCD2(int a, int b)
       {
              while (b != 0)
              {
                     int temp = b;
                     b = a % b;
                     a = temp;
              }
              return a;
       }

       static int GCD3(int a, int b, int c)
       {
              return GCD2(GCD2(a, b), c);
       }


       int A = int.Parse(Console.ReadLine());
       int B = int.Parse(Console.ReadLine());
       int C = int.Parse(Console.ReadLine());
       int D = int.Parse(Console.ReadLine());

       Console.WriteLine(GCD3(A, B, C));
       Console.WriteLine(GCD3(A, C, D));
       Console.WriteLine(GCD3(B, C, D));
       //proc 50
       static void Time(int t, out int h, out int m, out int s)
       {
              h = t / 3600;
              m = (t % 3600) / 60;
              s = t % 60;
       }


       for (int i = 0; i < 5; i++)
       {
              int t = int.Parse(Console.ReadLine());
              Time(t, out int h, out int m, out int s);
              Console.WriteLine($"{h} {m}  {s} );
       }
              
              
       
       //proc 51
       
       static void I(ref int H, ref int M, ref int S, int T)
       {
              int t = H * 3600 + M * 60 + S + T;
              H = t / 3600;
              M = (t % 3600) / 60;
              S = t % 60;
       }

       int h = int.Parse(Console.ReadLine());
       int m = int.Parse(Console.ReadLine());
       int s = int.Parse(Console.ReadLine());
       int t = int.Parse(Console.ReadLine());

       I(ref h, ref m, ref s, t);
       Console.WriteLine($"{h} : {m} : {s}");
              
              //proc  52
              
              static bool Is(int Y)
              {
                     return (Y % 4 == 0 && Y % 100 != 0) || (Y % 400 == 0);
              }

              for (int i = 0; i < 5; i++)
              {
                     int y = int.Parse(Console.ReadLine());
                     Console.WriteLine(Is(y));
              }
                     
                     //proc 54
                     static void P(ref int D, ref int M, ref int Y)
                     {
                            D--;
                            if (D == 0)
                            {
                                   M--;
                                   if (M == 0)
                                   {
                                          M = 12;
                                          Y--;
                                   }
                                   D = MonthDays(M, Y);
                            }
                     }

                     for (int i = 0; i < 3; i++)
                     {
                            int d = int.Parse(Console.ReadLine());
                            int m = int.Parse(Console.ReadLine());
                            int y = int.Parse(Console.ReadLine());
                            P(ref d, ref m, ref y);
                            Console.WriteLine($"{d}.{m}.{y}");
                     }
                            
                            //proc 55
                            
                            static void N(ref int D, ref int M, ref int Y)
                            {
                                   D++;
                                   if (D > MonthDays(M, Y))
                                   {
                                          D = 1;
                                          M++;
                                          if (M > 12)
                                          {
                                                 M = 1;
                                                 Y++;
                                          }
                                   }
                            }

                            for (int i = 0; i < 3; i++)
                            {
                                   int d = int.Parse(Console.ReadLine());
                                   int m = int.Parse(Console.ReadLine());
                                   int y = int.Parse(Console.ReadLine());
                                   N(ref d, ref m, ref y);
                                   Console.WriteLine($"{d}.{m}.{y}");
                            }
  
  
  
    
*/




}
       

