var correctPin = "1234";
var attemptsLeft = 3;
var isAuthenticated = false;

while (attemptsLeft > 0 && !isAuthenticated)
{
    Console.WriteLine("Please enter your PIN:");
    var enteredPin = Console.ReadLine();
    if(enteredPin == correctPin)
    {
        isAuthenticated = true;
    }
    else
    {
        attemptsLeft--;
        Console.WriteLine($"Incorrect PIN. You have {attemptsLeft} attempts left.");
    }
}

if (!isAuthenticated)
{
    Console.WriteLine("Access denied. You have exhausted all attempts.");
}
else
{
    Console.WriteLine("Access granted. Welcome!");
}
