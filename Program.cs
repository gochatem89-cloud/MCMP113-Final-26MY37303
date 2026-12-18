// MCMP113 Final Project - Mini Bank Account
// Student: Goch Atem Dau Deng (26MY37303)
// Course: MCMP113 Introduction to Basic Algorithms and Programming (2026-2027 Fall)

double balance = 0.0;
double[] transactions = new double[100]; // positive = deposit, negative = withdrawal
int transactionCount = 0;
int choice;

do
{
    ShowMainMenu();
    choice = ReadInt("Your choice: ", 0, 5); // 0 = Exit

    switch (choice)
    {
        case 1:
            balance = SectionDeposit(balance, transactions, ref transactionCount);
            break;
        case 2:
            balance = SectionWithdraw(balance, transactions, ref transactionCount);
            break;
        case 3:
            SectionBalance(balance);
            break;
        case 4:
            SectionTransactionHistorySubmenu(transactions, transactionCount);
            break;
        case 5:
            SectionInterestCalculator(balance);
            break;
        case 0:
            Console.WriteLine("Goodbye!");
            break;
    }
} while (choice != 0);

// ==================== MENUS ====================

static void ShowMainMenu()
{
    Console.WriteLine();
    Console.WriteLine("===== MINI BANK ACCOUNT =====");
    Console.WriteLine("1) Deposit Money");
    Console.WriteLine("2) Withdraw Money");
    Console.WriteLine("3) Check Balance");
    Console.WriteLine("4) Transaction History (submenu)");
    Console.WriteLine("5) Interest Calculator");
    Console.WriteLine("0) Exit");
}

// ==================== SECTION 1: DEPOSIT ====================

static double SectionDeposit(double currentBalance, double[] history, ref int count)
{
    Console.WriteLine();
    Console.WriteLine("--- Deposit Money ---");
    double amount = ReadPositiveDouble("Enter deposit amount: ");
    double newBalance = currentBalance + amount;

    RecordTransaction(history, ref count, amount);
    Console.WriteLine($"Deposited: {amount:F2}");
    Console.WriteLine($"New balance: {newBalance:F2}");
    return newBalance;
}

// ==================== SECTION 2: WITHDRAW ====================

static double SectionWithdraw(double currentBalance, double[] history, ref int count)
{
    Console.WriteLine();
    Console.WriteLine("--- Withdraw Money ---");

    if (currentBalance <= 0)
    {
        Console.WriteLine("Your balance is 0.00. Deposit money before withdrawing.");
        return currentBalance;
    }

    double amount = ReadPositiveDouble("Enter withdrawal amount: ");

    if (amount > currentBalance)
    {
        Console.WriteLine($"Insufficient funds. Current balance is {currentBalance:F2}.");
        return currentBalance;
    }

    double newBalance = currentBalance - amount;
    RecordTransaction(history, ref count, -amount);
    Console.WriteLine($"Withdrew: {amount:F2}");
    Console.WriteLine($"New balance: {newBalance:F2}");
    return newBalance;
}

// ==================== SECTION 3: CHECK BALANCE ====================

static void SectionBalance(double currentBalance)
{
    Console.WriteLine();
    Console.WriteLine("--- Account Balance ---");
    Console.WriteLine($"Current balance: {currentBalance:F2}");
}

// ==================== SECTION 4: TRANSACTION HISTORY SUBMENU (M2) ====================

static void SectionTransactionHistorySubmenu(double[] history, int count)
{
    int subChoice;

    do
    {
        Console.WriteLine();
        Console.WriteLine("--- Transaction History ---");
        Console.WriteLine("1) View Last 10 Transactions");
        Console.WriteLine("2) View Total Deposits & Withdrawals");
        Console.WriteLine("3) View Largest Transaction");
        Console.WriteLine("0) Back to main menu");

        subChoice = ReadInt("Your choice: ", 0, 3);

        switch (subChoice)
        {
            case 1:
                PrintLastTenTransactions(history, count);
                break;
            case 2:
                PrintTotals(history, count);
                break;
            case 3:
                PrintLargestTransaction(history, count);
                break;
            case 0:
                Console.WriteLine("Returning to main menu...");
                break;
        }
    } while (subChoice != 0);
}

static void PrintLastTenTransactions(double[] history, int count)
{
    if (count == 0)
    {
        Console.WriteLine("No transactions yet.");
        return;
    }

    int start = count > 10 ? count - 10 : 0;
    Console.WriteLine($"Showing last {count - start} transaction(s):");

    for (int i = start; i < count; i++)
    {
        if (history[i] >= 0)
            Console.WriteLine($"  #{i + 1}: Deposit    +{history[i]:F2}");
        else
            Console.WriteLine($"  #{i + 1}: Withdrawal  {history[i]:F2}");
    }
}

static void PrintTotals(double[] history, int count)
{
    if (count == 0)
    {
        Console.WriteLine("No transactions yet.");
        return;
    }

    double totalDeposits = CalculateTotalDeposits(history, count);
    double totalWithdrawals = CalculateTotalWithdrawals(history, count);

    Console.WriteLine($"Total deposits:    +{totalDeposits:F2}");
    Console.WriteLine($"Total withdrawals: -{totalWithdrawals:F2}");
}

static void PrintLargestTransaction(double[] history, int count)
{
    if (count == 0)
    {
        Console.WriteLine("No transactions yet.");
        return;
    }

    double largest = FindLargestTransaction(history, count);
    string type = largest >= 0 ? "Deposit" : "Withdrawal";
    Console.WriteLine($"Largest transaction: {type} of {Math.Abs(largest):F2}");
}

// ==================== SECTION 5: INTEREST CALCULATOR ====================

static void SectionInterestCalculator(double currentBalance)
{
    Console.WriteLine();
    Console.WriteLine("--- Interest Calculator ---");
    double principal = ReadPositiveDouble("Enter principal amount: ");
    double rate = ReadPositiveDouble("Enter annual interest rate (%): ");
    int years = ReadInt("Enter number of years (1 to 50): ", 1, 50);

    double interest = CalculateSimpleInterest(principal, rate, years);
    double total = principal + interest;

    Console.WriteLine($"Simple interest earned: {interest:F2}");
    Console.WriteLine($"Final amount: {total:F2}");
    Console.WriteLine($"(Your current account balance is {currentBalance:F2})");
}

// ==================== ARRAY & CALCULATION HELPERS (M4, M5) ====================

static void RecordTransaction(double[] history, ref int count, double amount)
{
    if (count < history.Length)
    {
        history[count] = amount;
        count++;
    }
}

static double CalculateTotalDeposits(double[] history, int count)
{
    double total = 0;
    for (int i = 0; i < count; i++)
    {
        if (history[i] > 0)
            total += history[i];
    }
    return total;
}

static double CalculateTotalWithdrawals(double[] history, int count)
{
    double total = 0;
    for (int i = 0; i < count; i++)
    {
        if (history[i] < 0)
            total += Math.Abs(history[i]);
    }
    return total;
}

static double FindLargestTransaction(double[] history, int count)
{
    double largest = history[0];
    for (int i = 1; i < count; i++)
    {
        if (Math.Abs(history[i]) > Math.Abs(largest))
            largest = history[i];
    }
    return largest;
}

static double CalculateSimpleInterest(double principal, double ratePercent, int years)
{
    return principal * (ratePercent / 100.0) * years;
}

// ==================== INPUT HELPERS (M3) ====================

static int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        string text = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(text) && int.TryParse(text, out int value) && value >= min && value <= max)
            return value;

        Console.WriteLine($"Please enter a whole number from {min} to {max}.");
    }
}

static double ReadPositiveDouble(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string text = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(text) && double.TryParse(text, out double value) && value > 0)
            return value;

        Console.WriteLine("Please enter a valid number greater than 0 (for example: 250.50).");
    }
}