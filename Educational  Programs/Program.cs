using System.Text;

Console.OutputEncoding = Encoding.UTF8;                         // эта херня чтоб кирилица работала
Console.InputEncoding = Encoding.UTF8;

string? name;
int? age;
double? number;
string? cite;

Console.Write("Введите своё имя: ");
name = Console.ReadLine();

Console.Write("Введите свой возраст: ");
age = int.Parse(Console.ReadLine() ?? string.Empty);            // по хорошему тут бы ебнуть TruParse, но в задании 
                                                                // но в задании не сказано, опять же
Console.Write("Введите своё любимое число: ");
number = double.Parse(Console.ReadLine() ?? string.Empty);

Console.Write("Введите свой город: ");
cite = Console.ReadLine();

Console.Clear();

Console.WriteLine(@"=====================");   //смысла выводить вебратим строкой только рамку никакой,
Console.WriteLine($"Имя: {name}");             //так бы я все ей сделал. зачем болше комманд, когда можно меньше комманд
Console.WriteLine($"Возврат: {age}");
Console.WriteLine($"Число: {number}");
Console.WriteLine($"Город: {cite}");
Console.WriteLine(@"=====================");

Console.ReadKey();