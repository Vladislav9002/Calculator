namespace ConsoleApp1;

class Program
{
    static void Main()
    {
        double a, b;
        Console.WriteLine("Enter a number: ");
        a = double.Parse(Console.ReadLine());
        
        Console.WriteLine("Enter b number: ");
        b = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter an operation: ");
        string c = Console.ReadLine();

        switch (c)
        {
            case "+":
                double result1 = a + b;
                Console.WriteLine("Result is: " + result1);
                break;
            case "-":
                double result2 = a - b;
                Console.WriteLine("Result is: " + result2);
                break;
            case "*":
                double result3 = a * b;
                Console.WriteLine("Result is: " + result3);
                break;
            case "/":
                double result4 = a / b;
                Console.WriteLine("Result is: " + result4);
                break;
            default:
                Console.WriteLine("Invalid input");
                break;
        }
    }
}