Console.WriteLine("== Tiny Calculator ==");
int a = 0, b = 0;
string input, oppInput = "";
bool errorBool = true, oppBool = true;

// Operator einlesen

while (oppBool)
{
    oppInput = ReadWithColor("Operator [+, -, *, /, %, ^]: ");
    if (oppInput == "+" || oppInput == "-" ||
        oppInput == "*" || oppInput == "/" ||
        oppInput == "%" || oppInput == "^") break;
    WriteError(oppInput);
}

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
    if (!int.TryParse(input, out b) || (oppInput == "/" && b == 0)) { WriteError(input); errorBool = true; }
}
switch (oppInput)
{
    case "+":
        Console.WriteLine($"{a} + {b} = {a + b}");
        break;
    case "-":
        Console.WriteLine($"{a} - {b} = {a - b}");
        break;
    case "*":
        Console.WriteLine($"{a} * {b} = {a * b}");
        break;
    case "/":
        Console.WriteLine($"{a} / {b} = {a / b}");
        break;
    case "%":
        Console.WriteLine($"{a} % {b} = {a % b}");
        break;
    case "^":
        Console.WriteLine($"{a} ^ {b} = {Math.Pow(a, b)}");
        break;
}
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