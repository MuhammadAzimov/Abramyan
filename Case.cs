namespace Zadacha.Abramyan;

public class Case
{
     /*
        // Case1
        Console.WriteLine("week");
        int k = int.Parse(Console.ReadLine());
        switch (k)
        {
            case 1:
                Console.WriteLine("Mondey");
                break;
            case 2:
                Console.WriteLine("Tuesday");
                break;
            case 3:
                Console.WriteLine("wednesday");
                break;
            case 4:
                Console.WriteLine("Thursday");
                break;
            case 5:
                Console.WriteLine("Friday");
                break;
            case 6:
                Console.WriteLine("Saturday");
                break;
            case 7:
                Console.WriteLine("Sunday");
                break;
            default:
                Console.WriteLine("Mondey");
                break;
        }
        // case 2


        Console.WriteLine("rate it");
        int Rate = int.Parse(Console.ReadLine());
        switch (Rate)
        {
            case 1:
                Console.WriteLine("khub");
                break;
            case 2:
                Console.WriteLine("qanoatmand");
                break;
            case 3:
                Console.WriteLine("miyona");
                break;
            case 4:
                Console.WriteLine("bad");
                break;
            case 5:
                Console.WriteLine("xele bad");
                break;
            default:
                Console.WriteLine("x");
                break;
        }

        // Case 3

        Console.WriteLine("Month");
        int Season = int.Parse(Console.ReadLine());
        Console.WriteLine("Month");
        int Month = int.Parse(Console.ReadLine());
        switch (Season)
        {
            case 1:
                switch (Month)
                {
                    case 1: Console.WriteLine("Winter - January "); break;
                    case 2: Console.WriteLine("Winter - February "); break;
                    case 3: Console.WriteLine("Winter - December "); break;
                    default: Console.WriteLine("xato (1-3)"); break;
                }

                break;
            case 2:
                switch (Month)
                {
                    case 1: Console.WriteLine("Spring - March "); break;
                    case 2: Console.WriteLine("Spring - April"); break;
                    case 3: Console.WriteLine("Spring - May"); break;
                    default: Console.WriteLine("xato (1-3)"); break;
                }

                break;
            case 3:
                switch (Month)
                {
                    case 1: Console.WriteLine("Summer - June"); break;
                    case 2: Console.WriteLine("Summer - Jule"); break;
                    case 3: Console.WriteLine("Summer - August"); break;
                    default: Console.WriteLine("xato (1-3)"); break;
                }

                break;
            case 4:
                switch (Month)
                {
                    case 1: Console.WriteLine("Autumn - September"); break;
                    case 2: Console.WriteLine("Autumn - Oktober"); break;
                    case 3: Console.WriteLine("Autumn - November"); break;
                    default: Console.WriteLine("xato (1-3)"); break;
                }

                break;
            default:
                Console.WriteLine("x");
                break;

                //Case 4

                Console.WriteLine("month 31.30.28");
                int month = int.Parse(Console.ReadLine());
                switch (month)
                {
                    case 31 :
                        Console.WriteLine("1, 3, 5, 7, 8, 10, 12"); break;
                    case 30:
                        Console.WriteLine("4,6,9,11"); break;
                    case 29:
                        Console.WriteLine("2"); break;
                }
                
                //Case 5

            
                double a=double.Parse(Console.ReadLine());
                double b=double.Parse(Console.ReadLine());
                Console.WriteLine("1+.2-.3/.4*");
                int n = int.Parse(Console.ReadLine());
                switch (n)
                {
                    case 1:
                        double v = a + b;
                        Console.WriteLine(v); break;
                    case 2:
                          double r= a - b;
                        Console.WriteLine(r); break;
                    case 3:
                        double t = a / b;
                        Console.WriteLine(t); break;
                    case 4:
                        double h = a * b;
                        Console.WriteLine(h); break;
                    default: Console.WriteLine("x"); break;
                }
                
        //case 6
        
        
        double a=double.Parse(Console.ReadLine());

        string  n =string Console.ReadLine();
        switch (n)
        {
            case "DM":
                double v = a /  n;
                Console.WriteLine(v); break;
            case "KM":
                double r= a *1000;
                Console.WriteLine(r); break;
            case "M":
                Console.WriteLine(a); break;
            case "MM":
                double h = a * 100;
                Console.WriteLine(h); break;
            case "SM":
                double l = a  /1000;
                Console.WriteLine(l); break;
            default: Console.WriteLine("x"); break;
        }
        
        //Case 7
        
        double a=double.Parse(Console.ReadLine());
        string  n =string Console.ReadLine();
        switch (n)
        {
            case "DM":
                double v = a / a;
                Console.WriteLine(v); break;
            case "KM":
                double r= a *1000;
                Console.WriteLine(r); break;
            case "M":
                Console.WriteLine(a); break;
            case "MM":
                double h = a * 100;
                Console.WriteLine(h); break;
            case "SM":
                double l = a  /1000;
                Console.WriteLine(l); break;
            default: Console.WriteLine("x"); break;
        }
        
        //Case 8
        
        int d = int.Parse(Console.ReadLine());
        int m = int.Parse(Console.ReadLine());

        d--;

        if (d == 0)
        {
            m--;
            if (m == 0)
            {
                m = 12;
            }

            switch (m)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    d = 31;
                    break;
                case 4:
                case 6:
                case 9:
                case 11:
                    d = 30;
                    break;
                case 2:
                    d = 28;
                    break;
            }
        }

        Console.WriteLine($"{d} {m}");
        
        // Case 9
        
          int d = int.Parse(Console.ReadLine());
            int m = int.Parse(Console.ReadLine());

            d++;

            int maxDays = 31;
            switch (m)
            {
                case 4:
                case 6:
                case 9:
                case 11:
                    maxDays = 30;
                    break;
                case 2:
                    maxDays = 28;
                    break;
            }

            if (d > maxDays)
            {
                d = 1;
                m++;
                if (m > 12)
                {
                    m = 1;
                }
            }

            Console.WriteLine($"{d} {m}");
            
        
            
            //Case 10
            
            char c = char.Parse(Console.ReadLine());
            int n = int.Parse(Console.ReadLine());

            switch (n)
            {
                case 0:
                    break;
                case 1: 
                    c = c switch
                    {
                        'N' => 'W',
                        'W' => 'S',
                        'S' => 'E',
                        'E' => 'N',
                        _ => c
                    };
                    break;
                case -1:
                    c = c switch
                    {
                        'N' => 'E',
                        'E' => 'S',
                        'S' => 'W',
                        'W' => 'N',
                        _ => c
                    };
                    break;
            }

            Console.WriteLine(c);

     
     
     
     //case 11
     
    
     string  c = 'N'; 
     int n1 = 1;   
     int n2 = 2;   


         switch (c);
     {
         case 'N':
         if (n1 == 1) c = 'W';
         else if (n1 == -1) c = 'E';
         else if (n1 == 2) c = 'S';
         break;

         case 'W':
         if (n1 == 1) c = 'S';
         else if (n1 == -1) c = 'N';
         else if (n1 == 2) c = 'E';
         break;

         case 'S':
         if (n1 == 1) c = 'E';
         else if (n1 == -1) c = 'W';
         else if (n1 == 2) c = 'N';
         break;

         case 'E':
         if (n1 == 1) c = 'N';
         else if (n1 == -1) c = 'S';
         else if (n1 == 2) c = 'W';
         break;
     }

     switch (c)
     {
         case 'N':
         if (n2 == 1) c = 'W';
         else if (n2 == -1) c = 'E';
         else if (n2 == 2) c = 'S';
         break;

         case 'W':
         if (n2 == 1) c = 'S';
         else if (n2 == -1) c = 'N';
         else if (n2 == 2) c = 'E';
         break;

         case 'S':
         if (n2 == 1) c = 'E';
         else if (n2 == -1) c = 'W';
         else if (n2 == 2) c = 'N';
         break;

         case 'E':
         if (n2 == 1) c = 'N';
         else if (n2 == -1) c = 'S';
         else if (n2 == 2) c = 'W';
         break;
     }

     Console.WriteLine(c);  
     
     
     
     
     //case 12

    int n = 2;
    double v = 10.0;
    double r = 0, d = 0, l = 0, s = 0;

         switch (n)
         {
             case 1:
                 r = v;
             break;

             case 2:
                 r = v/2;
             break;

             case 3:
                 r = v / (2 * 3.14);
             break;

             case 4:
             r = Math.Sqrt(v / 3.14);
             break;
          
         }
         d = 2 * r;
         l = 2 * 3.14 * r;
         s = 3.14 * r * r;

         Console.WriteLine($"R = {r}, D = {d}, L = {l}, S = {s}");
         
         
         //case 13
         
         int n = 2;
         double v = 1;
         double a = 0, c = 0, h = 0, s = 0;

         switch (n)
         {
             case 1:
                 a = v;
                 break;

             case 2:
                 a = v / Math.Sqrt(2);
                 break;

             case 3:
                 a = v * Math.Sqrt(2);
                 break;

             case 4:
                 a = Math.Sqrt(2 * v);
                 break;
          
         }
         c = a * a;
         h = c / 2;
         s = (c / h) * 2;

         Console.WriteLine($"{s} + {c} = {h}");
         
     
         //case 14

           int n = 2;
             double v = 1;
             double a = 0, r1 = 0, r2 = 0, s = 0;
             switch (n)
             {
                 case 1:
                     a = v;
                     break;
                 case 2:
                    a = 2 * Math.Cbrt(3) * v;
                     break;
                 case 3:
                     a = v / 2;
                     break;
                 case 4:
                     s = v;
                     break;
             }

             a = Math.Sqrt((4 * s) / Math.Sqrt(3));
             r1 = a * Math.Sqrt(3) / 6;
             r2 = 2 * r1;
             s = a * a * Math.Sqrt(3) / 4;
             Console.WriteLine($"{a} + {r1} + {r2} = {s}");
             
             
             //case 15
             int n = 9; 
             int m = 4;  

             string v = "";
             string s= "";

             switch (n)
             {
                 case 6: v= "six"; break;
                 case 7: v= "seven"; break;
                 case 8: v= "eight"; break;
                 case 9: v= "nine"; break;
                 case 10:v = "ten"; break;
                 case 11:v = "jack"; break;
                 case 12:v = "queen"; break;
                 case 13:v = "king"; break;
                 case 14:v = "tuz"; break;
             }

             switch (m)
             {
                 case 1: s= "spades"; break;
                 case 2: s= "clubs"; break;
                 case 3: s= "diamonds"; break;
                 case 4: s= "hearts"; break;
             }

             Console.WriteLine($"{v}  {s}");
             //case 16
             int age = 32; // Аз 20 то 69

             int tens = age / 10;
             int ones = age % 10;

             string t = "";
             string o = "";

             switch (tens)
             {
                 case 2: t = "twenty"; break;
                 case 3: t = "thirty"; break;
                 case 4: t = "forty"; break;
                 case 5: t = "fifty"; break;
                 case 6: t = "sixty"; break;
             }

             switch (ones)
             {
                 case 1: o = "-one"; break;
                 case 2: o = "-two"; break;
                 case 3: o = "-three"; break;
                 case 4: o = "-four"; break;
                 case 5: o = "-five"; break;
                 case 6: o = "-six"; break;
                 case 7: o = "-seven"; break;
                 case 8: o = "-eight"; break;
                 case 9: o = "-nine"; break;
             }

             Console.WriteLine($"{t}{o} years");
             //case 17
             
             //case 18
             
             //case 19
             
             
             
             
             
             
             
             
             
     */        
             
         }
         
         
         
         
         
       
    
    


