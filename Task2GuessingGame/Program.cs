// guessing game - task 2
// using TryParse so it doesnt crash on bad input

int secretNumber = 42;      // hardcoded secret number
int attempts = 0;           // counts valid guesses only
bool isGuessed = false;     // loop runs while this is false

Console.WriteLine("=== Number Guessing Game ===");
Console.WriteLine("I have a secret number. Try to guess it!");
Console.WriteLine("");

do
{
    Console.Write("Enter your guess: ");
    string? input = Console.ReadLine();

    // check if input is actually a number
    if (int.TryParse(input, out int guess))
    {
        // valid number entered - count it
        attempts++;

        if (guess > secretNumber)
        {
            Console.WriteLine("Too high! Try again.");
        }
        else if (guess < secretNumber)
        {
            Console.WriteLine("Too low! Try again.");
        }
        else
        {
            // correct guess!
            isGuessed = true;
            Console.WriteLine($"Congratulations! You found the secret number!");
            Console.WriteLine($"You got it in {attempts} attempts.");
        }
    }
    else
    {
        // user typed letters or symbols
        Console.WriteLine("Invalid input! Please enter a number.");
    }

    Console.WriteLine("");

} while (isGuessed == false);