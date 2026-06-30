using static System.Net.WebRequestMethods;

const string username = "peter";

const string password = "abc123";

Console.Write("Write your username: ");
string inputUsername = Console.ReadLine();
Console.Write("Write your password: ");
string inputPassword = Console.ReadLine();

if (inputUsername == username && inputPassword == password)
{
    Console.WriteLine("Hello Peter! You have successfully logged in.");
}
else
{
    Console.WriteLine("Login attempt failed.");
}