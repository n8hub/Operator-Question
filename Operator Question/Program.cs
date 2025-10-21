using System;   

class Program
{
    public static void Main()
    {
        Console.WriteLine("Enter in 2 integers and we will run them through operators");
        Console.WriteLine("Please enter in your first integer: ");
        int number1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Please enter in your second integer: ");
        int number2 = Convert.ToInt32(Console.ReadLine());
        add(number1, number2);
        subtract(number1, number2);
        multiply(number1, number2);
        divide(number1, number2);
    }
    static void add(int number1, int number2)
    {
        int sum = number1 + number2;
        Console.WriteLine("The sum of your two integers is: " + sum);
    }
    
    static void subtract(int number1, int number2)
    {
        int difference = number1 - number2;
        Console.WriteLine("The difference of your two integers is: " + difference);

    }
    static void multiply(int number1, int number2)
    {
        int product = number1 * number2;
        Console.WriteLine("The product of your two integers is: " + product);
    }
    static void divide(int number1, int number2)
    {
        if (number2 != 0)
        {
            int quotient = number1 / number2;
            Console.WriteLine("The quotient of your two integers is: " + quotient);
        }
        else
        {
            Console.WriteLine("Error: Division by zero is not allowed.");
        }
    }

}