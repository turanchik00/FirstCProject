//1)
//class Program{
//    static void Main(string[] args){
//       int x = 0;
//       int k = 0;
//       int M = 100;

//       for (int i = 1; i <= M; i++){

//           if (i % 15 == 0){
//                  x++;
//                   k = i + i;
//           }
//       }
//           int sum = k / x;
//           Console.WriteLine(sum);
//    }
//}


//2)
//class Program
//{
//    static void Main()
//    {
//        int m = 100;
//        bool b = false;


//        for (int n = 30; n < m; n++)
//        {
//            if (n % 21 == 0)
//            {
//                b = true;
//            }
//            else
//            {
//                b = false;  
//            }
//        }

//    }
//}


//3)
//class Program
//{
//    static void Main()
//    {
//        int s = 0;
//        int m = 234;

//        for (int i = 9; i < m; i++)
//        {
//            s = s + i;
//        }

//        Console.WriteLine(s);

//    }
//}


//4)
//class Program
//{
//    static void Main()
//    {
//        int s = 1;
//        int[] a = { 2, 8, 10, 16, 21, 56 };

//        for (int i = 0; i < a.Length; i++)
//        {
//            if (a[i] % 2 == 0)
//            {
//                s = s * a[i];
//            }
//        }

//        Console.WriteLine(s);

//    }
//}


//5)
//class Program
//{
//    static void Main()
//    {
//        int sum = 0;
//        int[] a = { 2, 5, 10, 13, 21, 56 };

//        for (int i = 0; i < a.Length; i++)
//        {
//            if (a[i] % 2 == 0)
//            {
//                sum = sum + a[i];
//            }
//        }

//        Console.WriteLine(sum);
//    }
//}


//6)
//class Program
//{
//    static void Main()
//    {
//        int x = 5;
//        int fac = 1;

//        for (int i = 1; i <= x; i++)
//        {
//            fac = fac * i;
//        }

//        Console.WriteLine(fac);
//    }
//}


//7)
//class Program         ---Xeta var
//{
//    static void Main()
//    {
//        int number = 123;
//        int reqem = 1;
//        string[] abc = number.ToString().ToArray();
//        for (int i = number % 10; ;)
//        {
//            if (i > 0)
//            {
//                reqem = i * reqem;
//            }
//        }
//        Console.WriteLine(reqem);
//    }
//}


//9)
//using System;

//class Program
//{
//    static void Main()
//    {
//        int m = 5; 
//        int a = 0;
//        int b = 1;

//        for (int i = 0; i <= m; i++)
//        {
//            if (a <= m)
//            {
//                Console.Write(a + " ");

//                int cem = a + b;
//                a = b;
//                b = cem;
//            }
//        }
//    }
//}


//10)
//class Program
//{
//    static void Main()
//    {
//        int eded = 1234;
//        int ters = 0;

//        Console.WriteLine("Ilkin eded : " + eded);
//        for (; eded > 0;)
//        {
//            int qaliq = eded % 10;         
//            ters = (ters * 10) + qaliq;
//            eded = eded / 10;
//        }

//        if (ters > 0)
//        {
//            Console.WriteLine("Ters eded : " + ters);
//        }
//    }
//}


//11)
class Program
{
    static void Main()
    {
        int[] a = { 4, 7, 10, 15, 20, 22, 31 };
        int say = a.Length;
        double median;

        if (say % 2 != 0)
        {
            median = a[say / 2];
        }
        else
        {
            median = (a[(say / 2) - 1] + a[say / 2]) / 2.0;
        }

        Console.WriteLine("Hesablanmış Median: " + median);
    }
}