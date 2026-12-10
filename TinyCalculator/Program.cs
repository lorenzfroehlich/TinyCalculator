using System.Transactions;

Console.WriteLine("== Tiny Calculator ==");
string input;

// Operanden einlesen
input = ReadWithColor("Operand 1: ");

// auf Fehler prüfen
if (!int.TryParse(input, out int a)) { WriteError(input); return; }

// Operanden einlesen
input = ReadWithColor("Operand 2: ");

// auf Fehler prüfen
if (!int.TryParse(input, out int b)) { WriteError(input); return; }

// Opperand +
Console.WriteLine($"{a} + {b} = {a + b}");

// Opperand -
Console.WriteLine($"{a} - {b} = {a - b}");

// Opperand *
Console.WriteLine($"{a} * {b} = {a * b}");

// Opperand /
Console.WriteLine($"{a} / {b} = {a / b}");

// power
Console.WriteLine($"{a} ^ {b} = {Math.Pow(a,b)}");
// modulo
Console.WriteLine($"{a} % {b} = {a % b}");
void WriteError(object text)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("Invalider Input! ");
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\"{text}\"");
    Console.ResetColor();
}
string ReadWithColor(string text)
{
    Console.Write(text);
    Console.ForegroundColor = ConsoleColor.Green;
    string output = Console.ReadLine()!;
    Console.ResetColor();
    return output;
}