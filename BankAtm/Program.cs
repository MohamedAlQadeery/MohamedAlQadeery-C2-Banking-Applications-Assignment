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

    var openingBalance = 15000m;
    var balance = openingBalance;

    var isRunning = true;

    var minimumWithdrawal = 100m;
    var maximumWithdrawal = 5000m;
    var dailyWithdrawalLimit = 10000m;
    var totalWithdrawnToday = 0m;

    var notes200Count = 20;
    var notes100Count = 30;

    var maximumDepositAmount = 20000m;
    var totalDeposited = 0m;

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
            Console.Write("Amount to withdraw: ");
            var amountText = Console.ReadLine();

            if (!decimal.TryParse(amountText, out var amount))
            {
                Console.WriteLine("Rejected please enter a valid number.");
            }
            else if (amount < minimumWithdrawal)
            {
                Console.WriteLine($"Rejected the minimum withdrawal is {minimumWithdrawal:N2} EGP.");
            }
            else if (amount > maximumWithdrawal)
            {
                Console.WriteLine($"Rejected the maximum per withdrawal is {maximumWithdrawal:N2} EGP.");
            }
            else if (amount % 100 != 0)
            {
                Console.WriteLine("Rejected the amount must be a multiple of 100.");
            }
            else if (amount > balance)
            {
                Console.WriteLine($"Rejected not enough balance. Your balance is {balance:N2} EGP.");
            }
            else if (amount > dailyWithdrawalLimit - totalWithdrawnToday)
            {
                Console.WriteLine($"Rejected daily limit reached. You can still withdraw {dailyWithdrawalLimit - totalWithdrawnToday:N2} EGP today.");
            }
            else
            {
                var notes200ToGive = Math.Min((int)(amount / 200), notes200Count);
                var remainingAmount = amount - notes200ToGive * 200;
                var notes100ToGive = (int)(remainingAmount / 100);

                if (notes100ToGive > notes100Count)
                {
                    var cashInAtm = notes200Count * 200 + notes100Count * 100;
                    Console.WriteLine($"Rejected the ATM cannot give this exact amount. Only {cashInAtm:N2} EGP is left in the ATM.");
                }
                else
                {
                    notes200Count -= notes200ToGive;
                    notes100Count -= notes100ToGive;
                    balance -= amount;
                    totalWithdrawnToday += amount;

                    Console.WriteLine($"Take: {notes200ToGive} x 200, {notes100ToGive} x 100");
                    Console.WriteLine($"New balance: {balance:N2} EGP");
                }
            }
        }
        else if (input == "3")
        {
            Console.Write("How many banknotes do you want to deposit? ");
            var countText = Console.ReadLine();

            if (!int.TryParse(countText, out var announcedNotesCount) || announcedNotesCount <= 0)
            {
                Console.WriteLine("Rejected please enter a valid number of banknotes. No deposit was made.");
            }
            else
            {
                var depositAmount = 0m;
                var accepted200Count = 0;
                var accepted100Count = 0;
                var noteNumber = 1;
                var isDepositStopped = false;

                while (noteNumber <= announcedNotesCount && !isDepositStopped)
                {
                    Console.Write($"Banknote {noteNumber}: ");
                    var noteText = Console.ReadLine();

                    if (decimal.TryParse(noteText, out var noteValue) && (noteValue == 100 || noteValue == 200))
                    {
                        if (depositAmount + noteValue > maximumDepositAmount)
                        {
                            Console.WriteLine($"Not accepted one deposit cannot pass {maximumDepositAmount:N2} EGP. No more banknotes are taken.");
                            isDepositStopped = true;
                        }
                        else
                        {
                            depositAmount += noteValue;
                            if (noteValue == 200)
                            {
                                accepted200Count++;
                            }
                            else
                            {
                                accepted100Count++;
                            }
                            Console.WriteLine("Accepted.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Rejected only 100 and 200 EGP banknotes are accepted.");
                    }

                    noteNumber++;
                }

                if (depositAmount == 0)
                {
                    Console.WriteLine("No deposit was made.");
                }
                else
                {
                    balance += depositAmount;
                    totalDeposited += depositAmount;
                    notes200Count += accepted200Count;
                    notes100Count += accepted100Count;

                    Console.WriteLine($"Deposited: {depositAmount:N2} EGP");
                    Console.WriteLine($"New balance: {balance:N2} EGP");
                }
            }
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

    var balanceStatus = "Unchanged";
    if (balance > openingBalance)
    {
        balanceStatus = "Increased";
    }
    else if (balance < openingBalance)
    {
        balanceStatus = "Decreased";
    }

    Console.WriteLine("===== SESSION SUMMARY =====");
    Console.WriteLine($"Opening balance: {openingBalance:N2} EGP");
    Console.WriteLine($"Total withdrawn: {totalWithdrawnToday:N2} EGP");
    Console.WriteLine($"Total deposited: {totalDeposited:N2} EGP");
    Console.WriteLine($"Final balance: {balance:N2} EGP");
    Console.WriteLine($"Balance status: {balanceStatus}");



}
