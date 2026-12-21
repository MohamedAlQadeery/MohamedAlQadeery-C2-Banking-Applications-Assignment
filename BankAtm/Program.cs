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

    var balance = 15000m;
    var isRunning = true;

    while (isRunning)
    {
        Console.WriteLine("1. Check Balance  2. Withdraw Cash  3. Deposit Cash  4. Exit");
        Console.Write("Choose: ");
        var input = Console.ReadLine();

        if (input == "1")
        {
            Console.WriteLine($"Your balance: {balance:N2} EGP");
        }
        else if (input == "2")
        {
            Console.WriteLine("Withdraw");   
        }
        else if (input == "3")                  
        {
            Console.WriteLine("Deposit");     
        }
        else if (input == "4")
        {
            isRunning = false;
            Console.WriteLine("Thank you, goodbye.");                    
        }
        else
        {
            Console.WriteLine("Invalid choice. Please choose 1 to 4.");
        }   
    }
}
