using System.ComponentModel;
using System.Numerics;

internal class Program
{
    #region Q1
    //public static void Sum(int n1, int n2)
    //{
    //    int sum = n1 + n2;
    //    Console.WriteLine($"The sum is: {sum}");
    //}
    #endregion
    #region Q2
    //public static void ToN(int n)
    //{ 
    //    for (int i = 1; i <= n; i++)
    //    {
    //        Console.Write(i + " ");

    //    }
    //}
    #endregion
    #region Q3
    //public static void Swap(ref int n1, ref int n2)
    //{
    //    int temp = n1;
    //    n1 = n2;
    //    n2 = temp;
    //    Console.WriteLine($"The first number is: {n1}");
    //    Console.WriteLine($"The second number is: {n2}");
    //}
    #endregion
    #region Q4
    //public static (int max, int min) MaxMin(int n)
    //{
    //    int[] x = new int[n];
    //    for (int i = 0; i < x.Length; i++)
    //    {
    //        Console.Write("Enter a number: ");
    //        x[i] = int.Parse(Console.ReadLine());
    //    }
    //    int max = x[0];
    //    for (int i = 1; i < x.Length; i++)
    //    {
    //        if (x[i] > max)
    //        {
    //            max = x[i];
    //        }
    //    }
    //    Console.WriteLine($"The maximum number is: {max}");
    //    int min = x[0];
    //    for (int j = 1; j < x.Length; j++)
    //    {
    //        if (x[j] < min)
    //        {
    //            min = x[j];
    //        }
    //    }
    //    Console.WriteLine($"The minimum number is: {min}");
    //    return (max, min);
    //}
    #endregion
    #region Q5
    //public static bool IsPrime()
    //{
    //    Console.Write("Enter a number: ");
    //    int n = int.Parse(Console.ReadLine());
    //    if (n <= 1) return false;
    //    for (int i = 2; i < n; i++)
    //    {
    //        if (n % i == 0)
    //        {
    //            return false;
    //        }
    //    }
    //    return true;
    //}
    #endregion
    #region Q6
    //public static int Fact(int n)
    //{
    //    int rsult = 1;
    //    for (int i = 1; i <= n; i++)
    //    {
    //        rsult *= i;
    //    }
    //    return rsult;
    //}
    #endregion
    #region Q7
    ////First Solution
    //public static void Sumofdigits()
    //{
    //    Console.Write("Enter number: ");
    //    int n = int.Parse(Console.ReadLine());
    //    int sum = 0;
    //    string digits = n.ToString();
    //    for (int i = 0; i < digits.Length; i++)
    //    {
    //        sum += int.Parse(digits[i].ToString());
    //    }
    //    Console.WriteLine($"The sum of digits is: {sum}");
    //    Console.WriteLine($"Explain: {digits[0]} + {digits[1]}= {sum}");
    //}
    ////Second Solution
    //public static void Sumofdigits2()
    //{
    //    Console.Write("Enter number: ");
    //    int x = int.Parse(Console.ReadLine());
    //    int sum = 0;
    //    while (x > 0)
    //    {
    //        sum += x % 10;
    //        x /= 10;
    //    }
    //    Console.WriteLine($"The sum of digits is: {sum}");
    //}
    #endregion
    #region Q8
    //public static void Pallindrome()
    //{
    //    Console.Write("Enter a number: ");
    //    int n = int.Parse(Console.ReadLine());
    //    string digits = n.ToString();
    //    digits= digits.Trim('0');
    //    string reversed = string.Empty;
    //    for (int i = digits.Length - 1; i >= 0; i--)
    //    {
    //        reversed += digits[i];
    //    }
    //    if (digits == reversed)
    //    {
    //        Console.WriteLine($"The number {n} is a pallindrome");
    //    }
    //    else
    //    {
    //        Console.WriteLine($"The number {n} is not a pallindrome");
    //    }
    //}
    #endregion
    #region Q9
    //public static void ShiftingZeros()
    //{
    //    Console.Write("Enter the size of the array: ");
    //    int n = int.Parse(Console.ReadLine());
    //    List<int> list = new List<int>();
    //    for (int i = 0; i < n; i++)
    //    {
    //        Console.Write($"Enter the {i + 1} element: ");
    //        list.Add(int.Parse(Console.ReadLine()));
    //    }
    //    List<int>result = new List<int>();
    //    foreach(int num in list)
    //    {
    //        if(num != 0)
    //        {
    //            result.Add(num);
    //        }
    //    }
    //    int nofZeros = list.Count - result.Count;
    //    for (int i = 0; i < nofZeros; i++)
    //    {
    //        result.Add(0);
    //    }
    //    Console.WriteLine(string.Join(" ", result));
    //}
    #endregion
    #region Q10
    //public static void Matrix()
    //{
    //    Console.Write("Enter the number of Rows: ");
    //    int rows = int.Parse(Console.ReadLine());
    //    Console.Write("Enter the number of Columns: ");
    //    int cols = int.Parse(Console.ReadLine());
    //    int[,] matrix = new int[rows, cols];
    //    for (int i = 0; i < rows; i++)
    //    {
    //        for (int j = 0; j < cols; j++)
    //        {
    //            Console.Write($"Enter the element at row {i + 1} and column {j + 1}: ");
    //            matrix[i, j] = int.Parse(Console.ReadLine());
    //        }
    //    }
    //    Console.WriteLine("Matrix:");
    //    for (int i = 0; i < rows; i++)
    //    {
    //        for (int j = 0; j < cols; j++)
    //        {
    //            Console.Write(matrix[i, j] + " ");
    //        }
    //        Console.WriteLine();
    //    }
    //    Console.Write("Enter the first row to swap: ");
    //    int x = int.Parse(Console.ReadLine());
    //    Console.Write("Enter the second row to swap: ");
    //    int y = int.Parse(Console.ReadLine());
    //        for (int i = 0; i < matrix.GetLength(0); i++)
    //        {
    //            int temp = matrix[x-1, i];
    //            matrix[x-1, i] = matrix[y-1, i];
    //            matrix[y - 1, i] = temp;
    //        }
    //        for (int i = 0; i < matrix.GetLength(0); i++)
    //        {
    //            for (int j = 0; j < matrix.GetLength(1); j++)
    //            {
    //                Console.Write(matrix[i, j] + " ");
    //            }
    //            Console.WriteLine();
    //        }
    //    Console.Write("Enter the first column to swap: ");
    //    int a = int.Parse(Console.ReadLine());
    //    Console.Write("Enter the second column to swap: ");
    //    int b = int.Parse(Console.ReadLine());
    //    for (int i = 0; i < matrix.GetLength(1); i++)
    //    {
    //        int temp = matrix[i, a-1];
    //        matrix[i, a-1] = matrix[i, b-1];
    //        matrix[i, b - 1] = temp;
    //    }
    //    for (int i = 0; i < rows; i++)
    //    {
    //        for (int j = 0; j < cols; j++)
    //        {
    //            Console.Write(matrix[i, j] + " ");
    //        }
    //        Console.WriteLine();
    //    }
    //}
    #endregion
    #region Q11
    //public static void HarryPotter()
    //{
    //    Console.Write("Enter the Binary Code: ");
    //    string BinaryCode = Console.ReadLine();
    //    int number = Convert.ToInt32(BinaryCode, 2);
    //    if(number % 2 == 0)
    //    {
    //        Console.WriteLine("Avadakedavra");
    //    }
    //    else
    //    {
    //        {
    //            Console.WriteLine("ExpectoPatronum");
    //        }
    //    }
    //}
    #endregion
    static void Main(string[] args)
    {
        #region Essay
        // Pass by Value doesn't effect the original Value outside the method,Only effects the value inside the method
        // Pass by Reference effects the original value outside the method
        // like this Ex:
        /*
         void ChangeByvalue(int x)
         {
             x = 20;
         }
        void ChangeByref(ref int x)
        {
            x = 20;
        }
        In main
        int a = 10;
        Console.WriteLine(a); // Output 10
        ChangeByvalue(a); // a still 10
        Console.WriteLine(a); // Output 10
        ChangeByref(ref a); // a now 20
        Console.WriteLine(a); // Output 20
         */
        #endregion     
        #region Q2
        //ToN(10);
        #endregion
        #region Q3
        //int x = 2;
        //int y = 3;
        //Console.WriteLine("--- Before Swap ---");
        //Console.WriteLine($"The first number is: {x}");
        //Console.WriteLine($"The second number is: {y}");
        //Console.WriteLine("--- After Swap ---");
        //Swap(ref x, ref y);
        #endregion
        #region Q4
        //MaxMin(5);
        #endregion
        #region Q5
        //Console.WriteLine(IsPrime());
        #endregion
        #region Q6
        //Console.WriteLine(Fact(5));
        #endregion
        #region Q7
        //Sumofdigits();
        //Sumofdigits2();
        #endregion
        #region Q8
        //Pallindrome();
        #endregion
        #region Q9
        //ShiftingZeros();
        #endregion
        #region Q10
        //Matrix();
        #endregion
        #region Q11
        //HarryPotter();
        #endregion
        Console.ReadKey();
    }
}