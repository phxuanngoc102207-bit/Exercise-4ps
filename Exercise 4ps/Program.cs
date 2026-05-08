using System;
class Program
{
    static void Main()
    {
        //1.
        Console.Write("Enter first number: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Enter second number: ");
        double b = double.Parse(Console.ReadLine());
        Console.Write("Enter an operator (+, -, *, x, /): ");
        string op = Console.ReadLine();
        double result = 0;
        switch (op)
        {
            case "+":
                result = a + b;
                break;

            case "-":
                result = a - b;
                break;

            case "*":
            case "x":
                result = a * b;
                break;

            case "/":
                if (b != 0)
                    result = a / b;
                else
                {
                    Console.WriteLine("Cannot divide by zero!");
                    return;
                }
                break;

            default:
                Console.WriteLine("Invalid operator!");
                return;
        }

        Console.WriteLine($"Result: {a} {op} {b} = {result}");

        //2.
        for (int y = -5; y <= 5; y++)
        {
            int x = y * y + 2 * y + 1;
            Console.WriteLine($"y = {y}, x = {x}");
        }

        //3.
        Console.Write("Enter distance (in kilometers): ");
        double distance = double.Parse(Console.ReadLine());

        Console.Write("Enter hours: ");
        int hours = int.Parse(Console.ReadLine());

        Console.Write("Enter minutes: ");
        int minutes = int.Parse(Console.ReadLine());

        Console.Write("Enter seconds: ");
        int seconds = int.Parse(Console.ReadLine());

        // Tổng thời gian (giờ)
        double totalHours = hours + (minutes / 60.0) + (seconds / 3600.0);

        // Tốc độ km/h
        double speedKmh = distance / totalHours;

        // Tốc độ miles/h
        double speedMph = speedKmh * 0.621371;

        Console.WriteLine("Speed in km/h = " + speedKmh);
        Console.WriteLine("Speed in miles/h = " + speedMph);

        //4.
        Console.Write("Enter the radius of the sphere: ");
        double r = double.Parse(Console.ReadLine());

        double surface = 4 * Math.PI * r * r;
        double volume = (4.0 / 3.0) * Math.PI * r * r * r;

        Console.WriteLine($"Surface = {surface}");
        Console.WriteLine($"Volume = {volume}");

        //5. 
        Console.Write("Enter a character: ");
        char ch = Console.ReadLine()[0];
        if ("aeiouAEIOU".Contains(ch))
        {
            Console.WriteLine("It is a vowel.");
        }
        else if (char.IsDigit(ch))
        {
            Console.WriteLine("It is a digit.");
        }
        else
        {
            Console.WriteLine("It is another symbol.");
        }
    }
}


