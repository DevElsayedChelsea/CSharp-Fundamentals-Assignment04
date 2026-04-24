using System.Diagnostics.Metrics;
using static System.Net.WebRequestMethods;

namespace AssignmentSession04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1 - Write a program that allows the user to insert an integer then print all numbers between 1 to that number.
            // Example
            // Input: 5
            // Output: 1, 2, 3, 4, 5

            Console.Write("Enter Number: ");
            int.TryParse(Console.ReadLine(), out int Num);

            for (int i = 1; i <= Num; i++)
            {
                Console.WriteLine(i);
            }


            #endregion

            #region 2 - Write a program that allows the user to insert an integer thenprint a multiplication table up to 12.
            // Example
            // Input: 5
            // Outputs: 5 10 15 20 25 30 35 40 45 50 55 60

            Console.Write("Enter Number: ");
            int.TryParse(Console.ReadLine(), out int Num);

            for (int i = 1; i <= 12; i++)
            {
                Console.WriteLine(Num * i);
            }

            #endregion

            #region 3 - Write a program that allows to user to insert number then print all even numbers between 1 to this number
            // Example:
            // Input: 15
            // Output: 2 4 6 8 10 12 14


            Console.Write("Enter Number: ");
            int.TryParse(Console.ReadLine(), out int Num);

            for (int i = 1; i <= Num; i++)
            {

                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }

            }



            #endregion

            #region 4 - Write a program that takes two integers then prints the power.
            // Example:
            // Input: 4 3
            // Output: 64
            // Hint: how to calculate 4 ^ 3 = 4 * 4 * 4 = 64


            Console.Write("Enter Base Number: ");
            int.TryParse(Console.ReadLine(), out int Num);

            Console.Write("Enter Power: ");
            int.TryParse(Console.ReadLine(), out int Power);

            int Resualt = 1;

            for (int i = 1; i <= Power; i++)
            {
                Resualt = Resualt * Num;
            }

            Console.WriteLine(Resualt);

            #endregion

            #region 5- Write a program to enter marks of five subjects and calculate total, average and percentage.
            // Example
            // Input: -Enter Marks of five subjects: 95 76 58 90 89
            // Output: Total marks = 408
            // Average Marks = 81
            // Percentage = 81


            Console.Write("Enter Marks of five subjects: ");
            int.TryParse(Console.ReadLine(), out int Num);
            int.TryParse(Console.ReadLine(), out int Num02);
            int.TryParse(Console.ReadLine(), out int Num03);
            int.TryParse(Console.ReadLine(), out int Num04);
            int.TryParse(Console.ReadLine(), out int Num05);

            // Total 
            int Total = Num + Num02 + Num03 + Num04 + Num05;

            // Average 
            int Average = Total / 5;

            // percentage
            int Percentage = Average;


            Console.WriteLine($"Total Marks = {Total}");
            Console.WriteLine($"Average Marks = {Average}");
            Console.WriteLine($"Percentage Marks = {Percentage}");




            #endregion

            #region 6 - Write a program to allow the user to enter a string and print the REVERSE of it.

            Console.Write("Enter a String: ");
            string Input = Console.ReadLine() ?? string.Empty;

            string Reversed = "";

            for (int i = Input.Length - 1; i >= 0; i--)
            {
                Reversed += Input[i];
            }

            Console.WriteLine($"Reverse String = {Reversed}");


            #endregion

            #region 7 - Write a program to allow the user to enter int and print the REVERSED of it.

            Console.Write("Enter A Number: ");
            int.TryParse(Console.ReadLine(), out int Num);

            int Reversed = 0;

            while (Num != 0)
            {
                int Digit = Num % 10;
                Reversed = Reversed * 10 + Digit;
                Num /= 10;
            }

            Console.WriteLine($"Reversed Number: {Reversed}");

            #endregion
        }
    }
}
