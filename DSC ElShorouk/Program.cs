#region Q1
/*Console.Write("Enter the value of R: ");
double R = Double.Parse(Console.ReadLine());
double PI = 3.141592653;
double area =PI * R * R;
Console.WriteLine($"The area of the circle is: {area}");*/
#endregion
#region Q2
/*Console.Write("Enter the first number: ");
int x= int.Parse(Console.ReadLine());
Console.Write("Enter the second number: ");
int y= int.Parse(Console.ReadLine());
int sum = x+y;
Console.WriteLine($"{x}+{y}={sum}");
int mul = x*y;
Console.WriteLine($"{x}*{y}={mul}");
int sub = x-y;
Console.WriteLine($"{x}-{y}={sub}");*/
#endregion
#region Q3
/*Console.Write("Enter the value of a:");
int a = int.Parse(Console.ReadLine());
Console.Write("Enter the value of b:");
int b = int.Parse(Console.ReadLine());
 if (b == 0)
    Console.WriteLine("Invalid");
else if (a % b == 0)
    Console.WriteLine("Multiples");
else
   Console.WriteLine("Not Multiples");*/
#endregion
#region Q4
/*Console.Write("Enter the value of A: ");
int A = int.Parse(Console.ReadLine());
Console.Write("Enter the value of B: ");
int B = int.Parse(Console.ReadLine());
Console.Write("Enter the value of C: ");
int C = int.Parse(Console.ReadLine());
int max;
int min;
if (A > B && A > C)
    max = A;
else if (B > A && B > C)
max = B;
else
    max = C;
if (A < B && A < C)
    min = A;
else if (B < A && B < C)
    min = B;
else
    min = C;
Console.WriteLine($"{min}  {max}");*/
#endregion
#region Q5
/*Console.Write("Input: ");
 char x = char.Parse(Console.ReadLine());
int ascii = (int)x;
Console.WriteLine(Outpaut:);
if (ascii >= 48 && ascii <= 57)
{ 
    Console.WriteLine("Is Digit");
}
else
{
    Console.WriteLine("Alpha");
    if (ascii >= 65 && ascii <= 90)
    {
        Console.WriteLine("Is Capital");
    }
    else if (ascii >= 97 && ascii <= 122)
    {
        Console.WriteLine("Is Small");
    }
}*/
#endregion
#region Q6
/*Console.Write("Enter the first number: ");
int A=int.Parse(Console.ReadLine());
Console.Write("Enter the second number: ");
int B=int.Parse(Console.ReadLine());
Console.Write("Enter the third number: ");
int C=int.Parse(Console.ReadLine());
Console.Write("Enter the operation: ");
char S = char.Parse(Console.ReadLine());
char Q = '=';
if (S == '+')
{
   Console.WriteLine($"Input:  {A}{S}{B}{Q}{C}");
    if(A+B==C)
    {
        Console.WriteLine("Output: Yes");
    }
    else
    {
        Console.WriteLine("Output: No");
    }
}
else if (S == '-')
{
    Console.WriteLine($"Input: {A}{S}{B}{Q}{C}");
    if (A - B == C)
    {
        Console.WriteLine("Output: Yes");
    }
    else
    {
        Console.WriteLine("Output: No");
    }
}
else if (S == '*')
{
    Console.WriteLine($"Input: {A}{S}{B}{Q}{C}");
    if (A * B == C)
    {
        Console.WriteLine("Output: Yes");
    }
    else
    {
        Console.WriteLine("Output: No");
    }
}*/
#endregion
#region Q7
/*Console.Write("Enter the first number: ");
int A = int.Parse(Console.ReadLine());
Console.Write("Enter the second number: ");
int B = int.Parse(Console.ReadLine());
Console.Write("Enter the third number: ");
int C = int.Parse(Console.ReadLine());
Console.Write("Enter the fourth number: ");
int D = int.Parse(Console.ReadLine());
int multiplication = A * B * C * D;
Console.WriteLine($"The last 2 digits are: {multiplication % 100}");*/
#endregion
#region Q8
/*Console.Write("Enter the fist number: ");
int A = int.Parse(Console.ReadLine());
Console.Write("Enter the second number: ");
int B = int.Parse(Console.ReadLine());
Console.Write("Enter the third number: ");
int C = int.Parse(Console.ReadLine());
Console.Write("Enter the fourth number: ");
int D = int.Parse(Console.ReadLine());
int mul=1;
for (int i=1; i<=B;i++)
{
    mul *= A;
}
int mul1 = 1;
for (int i = 1; i <= D; i++)
{
    mul1 *=C;
}
if (mul > mul1)
    Console.WriteLine("Yes");
else
    Console.WriteLine("No");*/
#endregion
#region Q9
/*Console.Write("Enter the number: ");
int z = int.Parse(Console.ReadLine());
Console.WriteLine($"The number is: {z}");*/
#endregion
#region Q10
/*string s = Console.ReadLine();
string digits = "";
for (int i = 0; i < s.Length; i++)
{
int ascii = (int)s[i];
if (ascii >= 48 && ascii <= 57)
{
    digits += s[i];
}
}
int result = int.Parse(digits);
Console.WriteLine($"The number is: {result}");*/
#endregion
#region Q11
/*Console.Write("Enter the Word: ");
string word = Console.ReadLine();
int start=int.Parse(Console.ReadLine());
int length=int.Parse(Console.ReadLine());
string result = "";
for (int i = start; i < start + length&&i<word.Length; i++)
{
    result += word[i];
}
Console.WriteLine(result);*/
#endregion
#region Q12
/*Console.Write("Enter the first word: ");
string word1 = Console.ReadLine();
Console.Write("Enter the second word: ");
string word2 = Console.ReadLine();
string word3 = word1 + word2;
Console.WriteLine(word3);*/
#endregion
#region Q13
/*Console.Write("Enter the principal: ");
double principal = double.Parse(Console.ReadLine());
Console.Write("Enter the rate: ");
double rate = double.Parse(Console.ReadLine());
Console.Write("Enter the time: ");
double time = double.Parse(Console.ReadLine());
double Interest = (principal * rate * time) / 100;
Console.WriteLine($"The Interest is: {Interest}");*/
#endregion
#region Q14
/*Console.Write("Enter the temperature: ");
double t = double.Parse(Console.ReadLine());
if (t < 10)
    Console.WriteLine("Just Cold");
else if (t > 30)
    Console.WriteLine("Just Hot");
else 
    Console.WriteLine("Just Good");*/
#endregion
#region Q15
/*Console.Write("Enter the number: ");
int n = int.Parse(Console.ReadLine());
if (n % 3 == 0 && n % 4 == 0)
    Console.WriteLine("Yes");
else
    Console.WriteLine("No");*/
#endregion
#region Q16
/*Console.Write("Enter the number: ");
int x = int.Parse(Console.ReadLine());
if (x == 0)
     Console.WriteLine("Zero");
else if (x % 2 == 0)
    Console.WriteLine("Even");
else
    Console.WriteLine("Odd");*/
#endregion
#region Q17
/*Console.Write("Enter the character: ");
string s = Console.ReadLine();
switch (s)
{
     case "a":
     case "e":
     case "i":
     case "o":
     case "u":
     case "A":
     case "E":
     case "I":
     case "O":
     case "U":
         Console.WriteLine("Vowel");
          break;
     default:
         Console.WriteLine("Consonant");
          break;
}*/
#endregion
Console.ReadKey();
