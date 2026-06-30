Console.Write("What is you age: ");
int age = int.Parse(Console.ReadLine());
if (age < 65 && age >= 15)
{
    Console.WriteLine("the trip cost 20kr");
}
else
{
    Console.WriteLine("the trip cost 10kr");
}