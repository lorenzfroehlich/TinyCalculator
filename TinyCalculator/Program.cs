using System.Transactions;

Console.WriteLine("== Tiny Calculator ==");
string input;

// Operanden einlesen
Console.Write("Operand 1: ");
Console.ForegroundColor = ConsoleColor.Green;
input = Console.ReadLine()!;
Console.ResetColor();
// auf Fehler prüfen
if (!int.TryParse(input, out int a)) { WriteError(input); return; }

Console.Write("Operand 2: ");
Console.ForegroundColor = ConsoleColor.Green;
input = Console.ReadLine()!;
Console.ResetColor();
// auf Fehler prüfen
if (!int.TryParse(input, out int b)) { WriteError(input); return; }


Console.WriteLine($"{a} + {b} = {a + b}");

void WriteError(object text)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("Invalider Input! ");
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\"{text}\"");
    Console.ResetColor();
}