class Calculator
{
    static void Main(string[] args)
    {
        int num3 = 0;
        
        Console.WriteLine("Hello guys this is project calculator");
        Console.WriteLine("Enter first number");
        int num1 = int.TryParse(Console.ReadLine(), out int parsedNum1) ? parsedNum1 : 0;
        Console.WriteLine("Enter operator (+, -, *, /, %)");
        string op = Console.ReadLine()!;
        while (op != "+" && op != "-" && op != "*" && op != "/" && op != "%")
        {
            Console.WriteLine("Invalid operator, please enter a valid operator (+, -, *, /, %)");
            Console.WriteLine("Enter operator (+, -, *, /, %)");
            op = Console.ReadLine()!;
        }
        Console.WriteLine("Enter second number");
        int num2 = int.TryParse(Console.ReadLine(), out int parsedNum2) ? parsedNum2 : 0;
        if(op == "+")
        {
            Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
            num3 = num1 + num2;
        }
        else if(op == "-")
        {
            Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
            num3 = num1 - num2;
        }
        else if(op == "*")
        {
            Console.WriteLine($"{num1}*{num2} = {num1 * num2}");
            num3 = num1 * num2;
        }
        else if(op == "/")
        {
            Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
            num3 = num1 / num2;
        }
        else if(op == "%")
        {
            Console.WriteLine($"{num1} % {num2} = {num1 % num2}");
            num3 = num1 % num2;
        }
        else
        {
            Console.WriteLine("Invalid operator");
        }

        Console.WriteLine("Do you want to continue? (y/n)");
        string answer = Console.ReadLine()!;
        if (answer.ToLower() == "y")
        {
            Main(args);
        }
        else
        {
            Console.WriteLine("Thank you for using the calculator");
        }
            //"";
    }
}