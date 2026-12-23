using System.Globalization;

var dateFormat = "dd/MM/yyyy";

Console.Write("Application date (DD/MM/YYYY): ");
var applicationDate = DateTime.ParseExact((Console.ReadLine() ?? "").Trim(), dateFormat, CultureInfo.InvariantCulture);

Console.Write("Full name: ");
var fullNameInput = Console.ReadLine() ?? "";

Console.Write("National ID: ");
var nationalId = (Console.ReadLine() ?? "").Trim();

Console.Write("Email: ");
var emailInput = Console.ReadLine() ?? "";

Console.Write("Date of birth (DD/MM/YYYY): ");
var dateOfBirth = DateTime.ParseExact((Console.ReadLine() ?? "").Trim(), dateFormat, CultureInfo.InvariantCulture);

Console.Write("Employment start date (DD/MM/YYYY): ");
var employmentStartDate = DateTime.ParseExact((Console.ReadLine() ?? "").Trim(), dateFormat, CultureInfo.InvariantCulture);

Console.Write("Monthly net income: ");
var monthlyNetIncome = decimal.Parse(Console.ReadLine() ?? "", CultureInfo.InvariantCulture);

Console.Write("Monthly living expenses: ");
var monthlyLivingExpenses = decimal.Parse(Console.ReadLine() ?? "", CultureInfo.InvariantCulture);

Console.Write("Existing monthly debt payments: ");
var existingMonthlyDebtPayments = decimal.Parse(Console.ReadLine() ?? "", CultureInfo.InvariantCulture);

Console.Write("Requested amount: ");
var requestedAmount = decimal.Parse(Console.ReadLine() ?? "", CultureInfo.InvariantCulture);

Console.Write("Duration in months: ");
var durationInMonths = int.Parse(Console.ReadLine() ?? "", CultureInfo.InvariantCulture);

Console.Write("Annual interest rate (18 means 18%): ");
var annualInterestRate = decimal.Parse(Console.ReadLine() ?? "", CultureInfo.InvariantCulture);

var isNationalIdValid = nationalId.Length == 14;
for (var i = 0; i < nationalId.Length && isNationalIdValid; i++)
{
    if (!char.IsDigit(nationalId[i]))
    {
        isNationalIdValid = false;
    }
}

var isValid = true;
var errorMessage = "";

if (!isNationalIdValid)
{
    isValid = false;
    errorMessage = "Error: National identification number must contain exactly 14 digits.";
}
else if (dateOfBirth > applicationDate)
{
    isValid = false;
    errorMessage = "Error: Date of birth cannot be in the future.";
}
else if (employmentStartDate > applicationDate)
{
    isValid = false;
    errorMessage = "Error: Employment start date cannot be in the future.";
}
else if (employmentStartDate < dateOfBirth)
{
    isValid = false;
    errorMessage = "Error: Employment start date cannot be earlier than the date of birth.";
}
else if (monthlyNetIncome <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly net income must be greater than zero.";
}
else if (monthlyLivingExpenses < 0)
{
    isValid = false;
    errorMessage = "Error: Monthly living expenses cannot be negative.";
}
else if (existingMonthlyDebtPayments < 0)
{
    isValid = false;
    errorMessage = "Error: Existing monthly debt payments cannot be negative.";
}
else if (requestedAmount <= 0)
{
    isValid = false;
    errorMessage = "Error: Requested financing amount must be greater than zero.";
}
else if (durationInMonths <= 0)
{
    isValid = false;
    errorMessage = "Error: Financing duration must be greater than zero.";
}
else if (annualInterestRate < 0)
{
    isValid = false;
    errorMessage = "Error: Annual interest rate cannot be negative.";
}

if (isValid)
{
    var trimmedLowerName = fullNameInput.Trim().ToLower();
    var fullName = "";
    var isStartOfWord = true;
    for (var i = 0; i < trimmedLowerName.Length; i++)
    {
        var letter = trimmedLowerName[i];
        if (letter == ' ')
        {
            if (!isStartOfWord)
            {
                fullName += ' ';
            }
            isStartOfWord = true;
        }
        else if (isStartOfWord)
        {
            fullName += char.ToUpper(letter);
            isStartOfWord = false;
        }
        else
        {
            fullName += letter;
        }
    }

    var email = emailInput.Trim().ToLower();
    var emailProvider = email.Substring(email.IndexOf('@') + 1);

    var nationalIdLastFour = nationalId.Substring(nationalId.Length - 4);
    var maskedNationalId = new string('*', nationalId.Length - 4) + nationalIdLastFour;
    var customerReference = $"LN-{applicationDate:yyyyMMdd}-{nationalIdLastFour}";

    var ageInYears = applicationDate.Year - dateOfBirth.Year;
    if (applicationDate.Month < dateOfBirth.Month || (applicationDate.Month == dateOfBirth.Month && applicationDate.Day < dateOfBirth.Day))
    {
        ageInYears--;
    }

    var employmentMonths = (applicationDate.Year - employmentStartDate.Year) * 12 + applicationDate.Month - employmentStartDate.Month;
    if (applicationDate.Day < employmentStartDate.Day)
    {
        employmentMonths--;
    }

    var monthlyRate = annualInterestRate / 100 / 12;

    decimal reducingInstallment;
    if (annualInterestRate == 0)
    {
        reducingInstallment = Math.Round(requestedAmount / durationInMonths, 2, MidpointRounding.AwayFromZero);
    }
    else
    {
        var growthFactor = 1m;
        for (var month = 1; month <= durationInMonths; month++)
        {
            growthFactor *= 1 + monthlyRate;
        }
        reducingInstallment = Math.Round(requestedAmount * monthlyRate * growthFactor / (growthFactor - 1), 2, MidpointRounding.AwayFromZero);
    }

    var disposableIncome = monthlyNetIncome - monthlyLivingExpenses - existingMonthlyDebtPayments;
    var currentDebtToIncomeRatio = existingMonthlyDebtPayments / monthlyNetIncome * 100;
    var totalMonthlyDebtAfterFinancing = existingMonthlyDebtPayments + reducingInstallment;
    var updatedDebtToIncomeRatio = totalMonthlyDebtAfterFinancing / monthlyNetIncome * 100;
    var remainingMonthlyIncome = monthlyNetIncome - monthlyLivingExpenses - totalMonthlyDebtAfterFinancing;

    var flatTotalInterest = Math.Round(requestedAmount * annualInterestRate / 100 * durationInMonths / 12, 2, MidpointRounding.AwayFromZero);
    var flatInstallment = Math.Round((requestedAmount + flatTotalInterest) / durationInMonths, 2, MidpointRounding.AwayFromZero);
    var flatTotalRepayment = requestedAmount + flatTotalInterest;

    var reducingTotalInterest = 0m;
    var balance = requestedAmount;
    for (var month = 1; month <= durationInMonths; month++)
    {
        var interest = Math.Round(balance * monthlyRate, 2, MidpointRounding.AwayFromZero);
        var principal = reducingInstallment - interest;
        if (month == durationInMonths)
        {
            principal = balance;
        }
        balance -= principal;
        reducingTotalInterest += interest;
    }
    var reducingTotalRepayment = requestedAmount + reducingTotalInterest;

    var installmentDifference = Math.Abs(flatInstallment - reducingInstallment);
    var interestDifference = Math.Abs(flatTotalInterest - reducingTotalInterest);
    var repaymentDifference = Math.Abs(flatTotalRepayment - reducingTotalRepayment);

    var lowerCostPlan = "Both plans cost the same";
    if (flatTotalRepayment < reducingTotalRepayment)
    {
        lowerCostPlan = "Flat Interest";
    }
    else if (reducingTotalRepayment < flatTotalRepayment)
    {
        lowerCostPlan = "Reducing Balance";
    }

    var rejectionReasons = "";

    if (ageInYears < 21 || ageInYears > 60)
    {
        rejectionReasons += "- Customer age must be between 21 and 60 years.\n";
    }
    if (monthlyNetIncome < 5000)
    {
        rejectionReasons += "- Monthly net income must be at least 5,000.00 EGP.\n";
    }
    if (employmentMonths < 6)
    {
        rejectionReasons += "- Employment duration must be at least 6 completed months.\n";
    }
    if (durationInMonths < 6 || durationInMonths > 60)
    {
        rejectionReasons += "- Financing duration must be between 6 and 60 months.\n";
    }
    if (requestedAmount > 500000)
    {
        rejectionReasons += "- Requested financing amount must not exceed 500,000.00 EGP.\n";
    }
    if (updatedDebtToIncomeRatio > 40)
    {
        rejectionReasons += "- Updated debt-to-income ratio must not exceed 40.00%.\n";
    }
    if (remainingMonthlyIncome < 2000)
    {
        rejectionReasons += "- Remaining monthly income must be at least 2,000.00 EGP.\n";
    }

    var isApproved = rejectionReasons == "";
    var applicationDecision = isApproved ? "APPROVED" : "REJECTED";

    var riskLevel = "Unacceptable Risk";
    if (updatedDebtToIncomeRatio <= 20)
    {
        riskLevel = "Low Risk";
    }
    else if (updatedDebtToIncomeRatio <= 30)
    {
        riskLevel = "Medium Risk";
    }
    else if (updatedDebtToIncomeRatio <= 40)
    {
        riskLevel = "High Risk";
    }



    var doubleLine = new string('=', 94);
    var singleLine = new string('-', 94);

    Console.WriteLine(doubleLine);
    Console.WriteLine("SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
    Console.WriteLine(doubleLine);
    Console.WriteLine($"Customer Reference: {customerReference}");
    Console.WriteLine($"Application Date: {applicationDate.ToString(dateFormat)}");
    Console.WriteLine(singleLine);
    Console.WriteLine("CUSTOMER PROFILE");
    Console.WriteLine($"Full Name: {fullName}");
    Console.WriteLine($"National ID: {maskedNationalId}");
    Console.WriteLine($"Email: {email}");
    Console.WriteLine($"Email Provider: {emailProvider}");
    Console.WriteLine($"Date of Birth: {dateOfBirth.ToString(dateFormat)}");
    Console.WriteLine($"Age: {ageInYears} years");
    Console.WriteLine($"Employment Start Date: {employmentStartDate.ToString(dateFormat)}");
    Console.WriteLine($"Employment Duration: {employmentMonths} months");
    Console.WriteLine(singleLine);
    Console.WriteLine("REQUESTED FINANCING");
    Console.WriteLine($"Financing Amount: {requestedAmount:N2} EGP");
    Console.WriteLine($"Financing Duration: {durationInMonths} months");
    Console.WriteLine($"Annual Interest Rate: {annualInterestRate:N2}%");
    Console.WriteLine(singleLine);
    Console.WriteLine("FINANCIAL POSITION");
    Console.WriteLine($"Monthly Net Income: {monthlyNetIncome:N2} EGP");
    Console.WriteLine($"Monthly Living Expenses: {monthlyLivingExpenses:N2} EGP");
    Console.WriteLine($"Existing Monthly Debt Payments: {existingMonthlyDebtPayments:N2} EGP");
    Console.WriteLine($"Disposable Income Before Financing: {disposableIncome:N2} EGP");
    Console.WriteLine($"Current Debt-to-Income Ratio: {currentDebtToIncomeRatio:N2}%");
    Console.WriteLine($"Total Monthly Debt After Financing: {totalMonthlyDebtAfterFinancing:N2} EGP");
    Console.WriteLine($"Updated Debt-to-Income Ratio: {updatedDebtToIncomeRatio:N2}%");
    Console.WriteLine($"Remaining Monthly Income: {remainingMonthlyIncome:N2} EGP");
    Console.WriteLine(singleLine);
    Console.WriteLine("FINANCING PLANS COMPARISON");
    Console.WriteLine($"Monthly Installment: Flat {flatInstallment:N2} EGP, Reducing {reducingInstallment:N2} EGP, Difference {installmentDifference:N2} EGP");
    Console.WriteLine($"Total Interest: Flat {flatTotalInterest:N2} EGP, Reducing {reducingTotalInterest:N2} EGP, Difference {interestDifference:N2} EGP");
    Console.WriteLine($"Total Repayment: Flat {flatTotalRepayment:N2} EGP, Reducing {reducingTotalRepayment:N2} EGP, Difference {repaymentDifference:N2} EGP");
    Console.WriteLine($"Lower Total Cost: {lowerCostPlan}");
    Console.WriteLine(singleLine);
    Console.WriteLine("RISK AND ELIGIBILITY");
    Console.WriteLine($"Risk Classification: {riskLevel}");
    Console.WriteLine($"Application Decision: {applicationDecision}");
    if (!isApproved)
    {
        Console.WriteLine("Rejection Reasons:");
        Console.Write(rejectionReasons);
    }
    else
    {
        Console.WriteLine($"First Payment Date: {applicationDate.AddMonths(1).ToString(dateFormat)}");
        Console.WriteLine($"Final Payment Date: {applicationDate.AddMonths(durationInMonths).ToString(dateFormat)}");
        Console.WriteLine(singleLine);
        Console.WriteLine("MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");
        Console.WriteLine("No. | Due Date | Opening Balance | Payment | Interest | Principal | Closing Balance");

        var openingBalance = requestedAmount;
        for (var month = 1; month <= durationInMonths; month++)
        {
            var dueDate = applicationDate.AddMonths(month);
            var monthInterest = Math.Round(openingBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
            var payment = reducingInstallment;
            if (month == durationInMonths)
            {
                payment = openingBalance + monthInterest;
            }
            var monthPrincipal = payment - monthInterest;
            var closingBalance = openingBalance - monthPrincipal;

            Console.WriteLine($"{month} | {dueDate.ToString(dateFormat)} | {openingBalance:N2} | {payment:N2} | {monthInterest:N2} | {monthPrincipal:N2} | {closingBalance:N2}");

            openingBalance = closingBalance;
        }
    }
    Console.WriteLine(doubleLine);
}
else
{
    Console.WriteLine(errorMessage);
}