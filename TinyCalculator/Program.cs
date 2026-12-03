using System.Transactions;

Console.WriteLine("== Tiny Calculator ==");

// Operanden einlesen
Console.Write("Operand 1: "); int.TryParse(Console.ReadLine(), out int a);
Console.Write("Operand 2: "); int.TryParse(Console.ReadLine(), out int b);

Console.WriteLine($"{a} + {b} = {a + b}");
