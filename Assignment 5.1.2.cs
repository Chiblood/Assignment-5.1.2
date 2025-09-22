/* Assignement 5.1.2
2. Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.

Test Data :
Enter a number: 1234

Expected Output :
The sum of the digits of the number 1234 is : 10
*/
namespace Assignment_5._1._2;
public class Program
{
    public static void Main()
    {
        Console.WriteLine("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());
        int sum = SumOfDigits(number);
        Console.WriteLine($"The sum of the digits of the number {number} is : {sum}");
    }

    public static int SumOfDigits(int num) // time O(n), memory O(1)
    {
        int sum = 0;
        while (num != 0)
        {
            sum += num % 10;
            num /= 10;
        }
        return sum;
    }
}