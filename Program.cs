using System;
using System.Reflection.Metadata;
//part1
#region problem01
//try
//{
//    Console.WriteLine("enter number1 : ");
//    int number1 = int.Parse(Console.ReadLine());
//    Console.WriteLine("enter number2");
//    int number2 = int.Parse(Console.ReadLine());
//    int result = number1 / number2;
//    Console.WriteLine("result = " + result);
//}
//catch (DivideByZeroException)
//{
//    Console.WriteLine("erorr");
//}
//finally
//{ 
//    Console.WriteLine("operation complete");
//}
////Question01
////finally : بتنفذ دايما ايا كان نجح ولا فشل 
#endregion
#region problem03
//int? n = null;
//int ValueOrDefault = n ?? 0;
//Console.WriteLine("Value using ?? = " + ValueOrDefault);
//Console.WriteLine("Hasvalue = " + n.HasValue);
//try
//{
//    Console.WriteLine("value = " + n.HasValue);
//}
//catch(InvalidOperationException)
//{ 
//    Console.WriteLine("error");
//}
////Question03
////لما تستخدم value وهي null بترجع exception 
#endregion
#region problem04
//int[] n = new int[5];
//try
//{
//    Console.WriteLine(n[6]);
//}
//catch (IndexOutOfRangeException)
//{ 
//    Console.WriteLine("error");
//}
////Question04
//// لازم علشان منوقعش البرنامج  
#endregion
#region problem05
//int[,] n = new int[3, 3];
//for (int i = 0; i < n.GetLength(0); i++)
//{
//    for (int j = 0; j < n.GetLength(1); j++)
//    {
//        Console.WriteLine($"enter n[{i} , {j}] : ");
//        n[i, j] = int.Parse( Console.ReadLine() );
//    }
//}
//for (int i = 0; i < n.GetLength(0); i++)
//{ 
//    int rowsum =0;
//    for (int j = 0; j < n.GetLength(1); j++)
//    rowsum += n[i, j];
//    Console.WriteLine($"sum of {i} = {rowsum}");
//}
//for (int j = 0; j < n.GetLength(1); j++)
//{ 
//    int columnsum = 0;
//    for(int i = 0;i < n.GetLength(0); i++)
//        columnsum += n[i,j];
//    Console.WriteLine($"sum of {j} = {columnsum}");
//}
////question05
////getlength(0) = الصفوف
////getlength(1) = الاعمده 
#endregion
#region Problem06
//int[][] jugged = new int[3][];
//jugged[0] = new int[2];
//jugged[1] = new int[3];
//jugged[2] = new int[4];
//for (int i = 0; i < jugged.Length; i++)
//{
//    for (int j = 0; j < jugged[i].Length; j++)
//    {
//        Console.WriteLine($"enter [{i}] , [{j}]: ");
//        jugged[i][j] = int.Parse(Console.ReadLine());
//    }
//}
//for (int i = 0; i < jugged.Length; i++)
//{
//    Console.WriteLine($"Row {i} : ");
//    for (int j = 0; j < jugged[i].Length; j++)
//    {
//        Console.WriteLine(jugged[i][j]);
//    }
//}
////QUESTION06
////Jagged: كل صف Array لوحده في الذاكرة 
////Rectangular: Block واحد ثابت 
#endregion
#region problem07
//#nullable enable
//string? name = null;
//Console.WriteLine("enter your name or leave it : ");
//string input = Console.ReadLine();
//if (!string.IsNullOrEmpty(input))
//    name = input;
//Console.WriteLine($"name length: {name!.Length}");
////question06
//// الغرض منه هو تقليل ال exception قبل ما البرنامج يشتغل 
#endregion
#region problem08
//object x = 10;
//try
//{
//    int y = (int)x;
//    Console.WriteLine(y);
//}
//catch (InvalidOperationException)
//{
//    Console.WriteLine("erorr");
//}
////quesstion08
////مكلف في الاداء علشان بيعمل memory allocation والاحسن نتجنبهم 
#endregion
#region problem09
//class program
//{
//    static void SumAndMultiply(int a, int b, out int sum, out int product)
//    {
//        sum = a + b;
//        product = a * b;
//    }
//    static void Main()
//    {
//        int m, n;
//        SumAndMultiply(15, 6, out m, out n);
//        Console.WriteLine($"sum = {m}");
//        Console.WriteLine($"sum = {n}");
//    }
//}
////question09
////علشان المتغير يكون مضمون قبل الاستخدام 
#endregion
#region problem10
//class program
//{
//    static void Print(string text, int times = 5)
//    {
//        for (int i = 0; i < times; i++)
//        { 
//            Console.WriteLine(text);
//        } 
//    }
//    static void Main()

//        {
//        Print("mazen"); //optional parameter 
//        Print(text: "hello" , times: 4); // named parameter
//        }
//}
////question10
//// علشان الكومبيلر ميلغبطش القيم 
#endregion
#region problem11
//int[]? n = null;
//int? length = n?.Length;          // ?. : بتعمل check تلقائي على ال null علشان ميحصلش exception
//Console.WriteLine(length ?? 0);
////question11
//// بتمنعه من غير ما تعمل if 
#endregion
#region problem12
//Console.WriteLine("enter day: ");
//string day = Console.ReadLine();
//int daynumber = day switch          // ونقدر نستعمل enum برضو
//{
//    "monday" => 1,
//    "tuesday" => 2,
//    "wendesday" => 3,
//    "thursday" => 4,
//    "friday" => 5,
//    "saturday" => 6,
//    "sunday" => 7,

//};
//Console.WriteLine(daynumber);
////question12
//// مفضله لو عنك قيم ثابته 
#endregion
#region problem13
//class program
//{
//    static int SumArray(params int[] numbers)
//    {
//        int sum = 0;
//        foreach (int number in numbers)
//        {
//            sum += number;
//        }
//        return sum;
//    }
//    static void Main()
//    {
//        int result1 = SumArray(1, 2, 3, 4);
//        Console.WriteLine(result1);

//        int[] arr = { 5, 6, 7, 8 };
//        int result2 = SumArray(arr);
//        Console.WriteLine(result2);
//    }
//}
////question13
////1- لازم يكون اخر parametera
////2- ينفع params واحد بس
////3- params بيتحول داخليا ل array 
#endregion
//part2
#region program01
//Console.WriteLine("enter positive number: ");
//int n =int.Parse(Console.ReadLine());

//for (int i = 1; i <= n; i++)
//{ 
//    Console.WriteLine(i);
//    if (i < 0)
//        Console.WriteLine(" ");
//} 
#endregion
#region program02
//Console.WriteLine("enter an integer: ");
//int x = int.Parse(Console.ReadLine());
//for (int i = 0; i <= 12; i++)
//{ 
//    Console.WriteLine(x * i);
//    if (i < 12)
//        Console.WriteLine(" ");
//} 
#endregion
#region program03
//Console.WriteLine("enter number: ");
//int n = int.Parse(Console.ReadLine());
//for (int i = 2; i <= n; i+=2)
//{
//    Console.WriteLine(i);
//    if (i + 2 <= n)
//        Console.WriteLine(" ");
//}  
#endregion
#region program04
//Console.WriteLine("enter first number: ");
//int basenum = int.Parse(Console.ReadLine());
//Console.WriteLine("enter second number: ");
//int power = int.Parse(Console.ReadLine());
//int result = 1;
//for (int i = 1; i <= power; i++)
//{

//    result *= basenum;
//}
//Console.WriteLine(result); 
#endregion
#region program05
//Console.WriteLine("enter string: ");
//string x = Console.ReadLine();

//string reversed = "";
//for (int i = x.Length - 1; i >= 0; i--)
//{
//    reversed += x[i];
//}
//Console.WriteLine(reversed); 
#endregion
#region program06
//Console.WriteLine("enter an integer: ");
//int n = int.Parse(Console.ReadLine());
//int reversed = 0;
//while (n > 0)
//{
//    int degit = n % 10;
//    reversed = reversed * 10 + degit;
//    n = n / 10;
//}

//Console.WriteLine(reversed); 
#endregion
#region program07
//Console.WriteLine("Enter array size: ");
//int n = int.Parse(Console.ReadLine());

//int[] arr = new int[n];

//for (int i = 0; i < n; i++)
//{
//    arr[i] = int.Parse(Console.ReadLine());
//}

//int maxDistance = 0;

//for (int i = 0; i < n; i++)
//{
//    for (int j = i + 1; j < n; j++)
//    {
//        if (arr[i] == arr[j])
//        {
//            int distance = j - i - 1;
//            if (distance > maxDistance)
//                maxDistance = distance;
//        }
//    }
//} 
//Console.WriteLine(maxDistance);
#endregion
#region program08
//Console.WriteLine("enter sentence: ");
//string x = Console.ReadLine();
//string[] words = x.Split(' ');
//Array.Reverse(words);
//Console.WriteLine(string.Join(" ", words)); 
#endregion








