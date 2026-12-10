Console.WriteLine("== Tiny Calculator ==");
int a = 0, b = 0;
string input;
bool errorBool = true;

// Operand 1 einlesen
while (errorBool)
{
    // Eingabe
    input = ReadWithColor("Operand 1: ");

    // auf Fehler prüfen
    errorBool = false;
    if (!int.TryParse(input, out a)) { WriteError(input); errorBool = true; }
}
// Operand 2 einlesen
errorBool = true;
while (errorBool)
{
    input = ReadWithColor("Operand 2: ");

    // auf Fehler prüfen
    errorBool = false;
    if (!int.TryParse(input, out b)) { WriteError(input); errorBool = true; }
    if (b == 0)
    {
        Console.WriteLine("Bitte keine 0 eingeben!");
        errorBool = true;
    }
}

// add
Console.WriteLine($"{a} + {b} = {a + b}");

// subtract
Console.WriteLine($"{a} - {b} = {a - b}");

// divide
Console.WriteLine($"{a} / {b} = {a / b}");

// multiply
Console.WriteLine($"{a} * {b} = {a * b}");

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