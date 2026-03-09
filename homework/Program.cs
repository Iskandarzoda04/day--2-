//task1
//int EvenCount(int n)
//{
//    int cnt=0;
//    for(int i=n; i>0; i/=10)
//    {
//        if(i%10 % 2 == 0)
//        {
//            cnt++;
//        }
//    }
//    return cnt;
//}
//int OddCount(int n)
//{
//    int cnt=0;
//    for(int i=n; i>0; i/=10)
//    {
//        if( i%10 % 2!=0)
//        {
//            cnt++;
//        }
//    }
//    return cnt;
//}
//int DigitCount(int n)
//{
//    int cnt=0;
//    for(int i=n; i>0; i/=10)
//    {
//        cnt++;
//    }
//    return cnt;
//}
//
//int SumDigit(int n)
//{
//    int sum=0;
//    for(int i=n; i>0; i/=10)
//    {
//        sum +=i%10;
//    }
//    return sum;
//}
//
//
//int n = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine($"Even:{EvenCount(n)}");
//Console.WriteLine($"Odd:{OddCount(n)}");
//Console.WriteLine($"Digit:{DigitCount(n)}");
//Console.WriteLine($"Sum:{SumDigit(n)}");



//task2
//int Add(int a, int b)
//{
//  return a+b;
//}
//
//int Subtract(int a, int b)
//{
//    return a-b;
//}
//
//int Multiply(int a, int b)
//{
//    return a*b;
//}
//int Division(int a, int b)
//{
//    return a/b;
//}
//int a = Convert.ToInt32(Console.ReadLine());
//int b = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine($"Add:{Add( a,b)}");
//Console.WriteLine($"Subtract:{Subtract ( a,b)}");
//Console.WriteLine($"Multiply:{Multiply ( a,b)}");
//Console.WriteLine($"Division:{Division ( a,b)}");

//task4
//int Pow(int x, int y)
//{
//    int result = 1;
//
//    for (int i = 0; i < y; i++)
//    {
//        result = result * x;
//    }
//
//    return result;
//}
//int x = Convert.ToInt32(Console.ReadLine());
//int y = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine(Pow(x,y));


//task5
//void Swap(ref int a, ref int b)
//{
//    int temp = a;
//    a = b;
//    b = temp;
//}
//System.Console.Write($"x = ");
//int x = Convert.ToInt32(Console.ReadLine());
//System.Console.Write($"y = ");
//int y = Convert.ToInt32(Console.ReadLine());
//
//Swap(ref x, ref y);
//
// Console.WriteLine($"x = {y} y = {x}");


//task6
// int  Divisors(int x)
//    {
//      
//        for (int i = 1; i <= x; i++)
//        {
//            if (x % i == 0)
//            {
//              Console.WriteLine(i);
//            }
//        }
//        return x;
//    }
//    int x = Convert.ToInt32(Console.ReadLine());
//
//       Console.WriteLine(Divisors(x));
//


// 8
//     int MinNumber(int a, int b, int c, int d)
// {
//     int min =a;
// 
//     if(b<min) min=b;
//     if(c<min) min=c;
//     if(d<min) min=d;
// 
//     return min;
// }
//  int a = Convert.ToInt32(Console.ReadLine());
//  int b = Convert.ToInt32(Console.ReadLine());
//  int c = Convert.ToInt32(Console.ReadLine());
//  int d = Convert.ToInt32(Console.ReadLine());
// 
//  Console.WriteLine(MinNumber(a, b, c, d));
   
//9
//int Min(int val1, int val2)
//{
//    if(val1<val2) return val1;
//
//    else return val2;
//}
//int val1 = Convert.ToInt32(Console.ReadLine());
//int val2 = Convert.ToInt32(Console.ReadLine());
//
//Console.WriteLine(Min(val1, val2));
 
 //10
 // int Max(int val1, int val2)
 // {
 //     if(val1<val2) return val2;
 // 
 //     else return val1;
 // }
 // int val1 = Convert.ToInt32(Console.ReadLine());
 // int val2 = Convert.ToInt32(Console.ReadLine());
 // 
 // Console.WriteLine(Max(val1, val2));







        

   

  


   
