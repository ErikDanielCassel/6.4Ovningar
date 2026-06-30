Console.Write("How many liters of fuel do you have: ");
int fuel = int.Parse(Console.ReadLine());

if  (fuel < 10)
{
    Console.WriteLine("You should fill up with " + (50 - fuel) + " liters of fuel");
    Console.WriteLine("It will cost: " + (14.50 * (50 - fuel)) + " Crowns");
}
else
{
    Console.WriteLine("Keep on driving!");
}