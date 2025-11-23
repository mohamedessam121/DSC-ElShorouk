internal class Program
{
    static void Main(string[] args)
    {
        #region Q1
        //Console.Write("Enter the Number: ");
        //int x = int.Parse(Console.ReadLine());
        //Console.WriteLine($"\nMultiplication Table of {x}");
        ////By For Loop
        //for (int i = 1; i <= 12; i++)
        //{
        //    Console.WriteLine($"{x} * {i} = {x * i}");
        //}
        //By While Loop
        //int j = 1;
        //while (j <= 12)
        //{
        //    Console.WriteLine($"{x} * {j} = {x * j}");
        //    j++;
        //}
        ////By Do While Loop
        //do
        //{
        //    Console.WriteLine($"{x} * {j} = {x * j}");
        //    j++;
        //} while (j <= 12);
        #endregion
        #region Q2
        // Console.Write("Enter the Number: ");
        // int x = int.Parse(Console.ReadLine());
        // int sum = 0;
        // //By For Loop
        // for (int i = 1; i <= x; i++)
        // {
        //     sum += i;
        // }
        // Console.WriteLine($"\nSum = {sum}");
        //// By While Loop
        //int j = 1;
        //while (j <= x)
        //{
        //    sum += j;
        //    j++;
        //}
        //Console.WriteLine($"\nSum = {sum}");
        ////By Do While Loop
        //do
        //{
        //    sum += j;
        //    j++;
        //} while (j <= x);
        //Console.WriteLine($"\nSum = {sum}");
        #endregion
        #region Q3
        //Console.Write("Enter the Number of inputs: ");
        //int n = int.Parse(Console.ReadLine());
        //int[] x = new int[n];
        //for (int i = 0; i < n; i++)
        //{
        //    Console.Write($"Enter the {i + 1} Number: ");
        //    x[i] = int.Parse(Console.ReadLine());
        //}
        //int evenCount = 0;
        //int oddCount = 0;
        //for (int j = 0; j < n; j++)
        //{
        //    if (x[j]>0)
        //    {
        //        if (x[j] % 2 == 0)
        //        {
        //            evenCount++;
        //        }
        //        else
        //        {
        //            oddCount++;
        //        }
        //    }

        //}
        //Console.WriteLine($"\nEven Count = {evenCount}\nOdd Count = {oddCount}");
        #endregion
        #region Q4
        //int[] x = new int[10];
        //int sum = 0;
        //for (int i = 0; i < x.Length; i++)
        //{
        //    Console.Write($"Enter the {i + 1} Number: ");
        //    x[i] = int.Parse(Console.ReadLine());
        //    if (x[i] == 999)
        //    {
        //        Console.WriteLine("Stop signal received. Ending  input");
        //        break;
        //    }
        //    else if (x[i] < 0)
        //    {
        //        Console.WriteLine("Negative numbers are skipped");
        //        continue;
        //    }
        //    sum += x[i];
        //}
        //Console.WriteLine($"\nSum of valid numbers(non-negative and  not 999) = {sum}");
        #endregion
        #region Bouns
        //Console.Write("Enter the size of array: ");
        //int n = int.Parse(Console.ReadLine());
        //int[] nums = new int[n];
        //for (int i = 0; i < n; i++)
        //{
        //    Console.Write($"Enter the {i + 1} Number: ");
        //    nums[i] = int.Parse(Console.ReadLine());
        //}
        //Console.Write("Enter the Target: ");
        //int target = int.Parse(Console.ReadLine());
        //int[] output = new int[2];
        //bool found = false;
        //for (int i = 0; i < n; i++)
        //{
        //    for (int j = i; j < n; j++)
        //    {
        //        if (nums[i] + nums[j] == target)
        //        {
        //            output = new int[] { i, j };
        //            Console.WriteLine($"\n [{output[0]},{output[1]}]");
        //            found = true;
        //            break;
        //        }
        //    }

        //}
        //if (!found)
        //{
        //    Console.WriteLine("\nNo solution found");
        //}
        #endregion
        Console.ReadKey();
    }
}