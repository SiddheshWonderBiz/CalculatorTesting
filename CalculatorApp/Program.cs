using CalculatorLib;

Console.WriteLine("=== Calculator ===");
var calc = new Calculator();

Console.WriteLine("2 + 3 = " + calc.Add(2, 3));
Console.WriteLine("10 - 4 = " + calc.Subtract(10, 4));
Console.WriteLine("3 * 5 = " + calc.Multiply(3, 5));
Console.WriteLine("8 / 2 = " + calc.Divide(8, 2));
