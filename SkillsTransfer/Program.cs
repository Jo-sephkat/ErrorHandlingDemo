//Calculator Application
using System;
using System.Linq.Expressions;

Console.WriteLine("Welcome to the Calculator Application!");


while (true)
{
    try
    {
        Console.Write("Enter first number: ");
        var firstNum = double.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        var secondNum = double.Parse(Console.ReadLine());

        Console.Write("Enter operation (+, -, *, /): ");
        var operation = Console.ReadLine();

        var result = 0.0;
        switch (operation)
        {
            case "+":
                {
                    result = firstNum + secondNum;
                    break;
                }
            case "-":
                {
                    result = firstNum - secondNum;
                    break;
                }
            case "*":
                {
                    result = firstNum * secondNum;
                    break;
                }
            case "/":
                {
                    if (secondNum == 0)
                    {
                        throw new DivideByZeroException("Cannot divide by zero.");
                    }


                    result = firstNum / secondNum;
                    break;
                }
            default:
                {
                    throw new InvalidOperationException("");
                }
        }
        Console.WriteLine($"Result: {result}");
    }
    catch (FormatException ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    catch (DivideByZeroException ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"\"Invalid operation. Please enter +, -, *, or /.\": {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An unexpected error occurred: {ex.Message}");
    }

    Console.WriteLine("Do you want to perform another calculation? (y/n): ");
    var continueCalc = Console.ReadLine();
    if (continueCalc?.ToLower() != "y")
    {
        break;
    }
}
Console.WriteLine("Thank you for using the Calculator Application. Goodbye!");