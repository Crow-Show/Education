using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

const double AddFactor = 2;
const double MultiplyFactor = 1.5;
const double Divide = 3;

Console.Write("Введите значение A: ");
double? one = double.Parse(Console.ReadLine() ?? string.Empty);

Console.Write("Введите значение B: ");
double? two = double.Parse(Console.ReadLine() ?? string.Empty);

Console.Write("Введите значение C: ");
double? three = double.Parse(Console.ReadLine() ?? string.Empty);

Console.Clear();

double? result1 = (one + two) * AddFactor;
double? result2 = two * MultiplyFactor;
double? result3 = (one + two + three) / Divide;
double? result4 = (two - one) * (three + AddFactor);

Console.WriteLine($@"=====================
Вводные значения:
A: {one}
B: {two}
C: {three}

Результат вычислений:
1: {result1}
2: {result2}
3: {result3}
4: {result4}
=====================");

Console.ReadKey();