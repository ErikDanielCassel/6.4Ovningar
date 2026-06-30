//User input
Console.Write("First double: ");
double firstDouble = double.Parse(Console.ReadLine());

Console.Write("+ - * /: ");
string mathSymbol = Console.ReadLine();

Console.Write("Second double: ");
double secondDouble = double.Parse(Console.ReadLine());

//decide operation
if (mathSymbol == "+")
{
    Console.WriteLine(firstDouble + secondDouble);
}
else if (mathSymbol == "-")
{
    Console.WriteLine(firstDouble - secondDouble);
}
else if (mathSymbol == "/")
{
    Console.WriteLine(firstDouble / secondDouble);
}
else if (mathSymbol == "*")
{
    Console.WriteLine(firstDouble * secondDouble);
}
else
{
    Console.WriteLine("Incorrect input");
}