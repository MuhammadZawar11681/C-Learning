// my first project - personal profile
// i learned about string and int from google

Console.WriteLine("=== Personal Profile Generator ===");
Console.WriteLine("");

// getting the name from user
Console.Write("Whats your full name? ");
string fullName = Console.ReadLine() ?? string.Empty;

// age input
Console.Write("How old are you? ");
int age = int.Parse(Console.ReadLine() ?? "0");

// favorite number
Console.Write("Enter a favorite number: ");
int favNumber = int.Parse(Console.ReadLine() ?? "0");

// i multiply age and favNumber like the task said
int magicResult = age * favNumber;

// printing everything using $ string interpolation
Console.WriteLine("");
Console.WriteLine("---- Your Profile ----");
Console.WriteLine($"Name    : {fullName}");
Console.WriteLine($"Age     : {age}");
Console.WriteLine($"Fav Num : {favNumber}");
Console.WriteLine($"Age x Fav Number = {magicResult}");
Console.WriteLine("----------------------");