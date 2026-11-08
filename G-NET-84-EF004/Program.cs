using G_NET_84_EF004.Data;
namespace G_NET_84_EF04;
using System.Globalization;
using System.Net.Mail;
using G_NET_84_EF04.Entities;
using G_NET_84_EF04.Enums;
using Microsoft.EntityFrameworkCore;

internal class Program
{
    static void Main()
    {
        using var context = new AppDbContext();
        bool running = true;

        while (running)
        {
            Console.Clear();
            ShowMenu();
            string? choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1": AddCustomer(context); break;
                case "2": OpenAccount(context); break;
                case "3": UpdateAccountStatus(context); break;
                case "4": RemoveAccountFromCustomer(context); break;
                case "5": ListCustomers(context); break;
                case "0":
                    running = false;
                    Console.WriteLine();
                    PrintInfo("Closing connection... Goodbye!");
                    break;
                default:
                    PrintError("Invalid choice. Please enter a number from the menu.");
                    break;
            }

            if (running) Pause();
        }
    }

    #region Menu

    static void ShowMenu()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("    National Bank - Management");
        Console.WriteLine("========================================");
        Console.WriteLine("  1) Add a new Customer");
        Console.WriteLine("  2) Open a new Account for a Customer");
        Console.WriteLine("  3) Update Account Status (Active / Closed)");
        Console.WriteLine("  4) Remove an Account from a Customer");
        Console.WriteLine("  5) List all Customers (with accounts)");
        Console.WriteLine("  0) Exit");
        Console.WriteLine("----------------------------------------");
        Console.Write("  Enter choice: ");
    }

    static void ComingSoon() => PrintInfo("This option will be added in the next step.");

    #endregion

    #region Question 1: Add a new Customer
    static void AddCustomer(AppDbContext context)
    {
        Console.WriteLine("--- Add New Customer ---");

        string fullName = ReadRequired("Full Name      : ", 100);

        string nationalId = ReadDigits("National ID    : ", 8, 20);
        if (context.Customers.Any(c => c.NationalId == nationalId))
        {
            PrintError("A customer with this National ID already exists.");
            return;
        }

        DateTime dateOfBirth = ReadDate("Date of Birth  : (yyyy-MM-dd) ");
        string email = ReadEmail("Email          : ");
        string phone = ReadDigits("Phone          : ", 8, 15);
        string address = ReadRequired("Address        : ", 200);

        Console.WriteLine("Customer Type:");
        Console.WriteLine("    1) Individual");
        Console.WriteLine("    2) Business");
        int typeChoice = ReadIntInRange("  Choice: ", 1, 2);
        CustomerType customerType = typeChoice == 1 ? CustomerType.Individual : CustomerType.Business;

        var customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dateOfBirth,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = customerType
        };

        try
        {
            context.Customers.Add(customer);
            context.SaveChanges();
            Console.WriteLine();
            PrintSuccess($"Customer created successfully. CustomerId = {customer.Id}");
        }
        catch (DbUpdateException)
        {
            context.Entry(customer).State = EntityState.Detached;
            PrintError("Could not save the customer. Please check the data and try again.");
        }
    }

    #endregion

    #region Question 2: Open a new Account for a Customer
    static void OpenAccount(AppDbContext context)
    {
        Console.WriteLine("--- Open New Account ---");

        string accountNumber = ReadRequired("Account Number : ", 20);

        Console.WriteLine("Account Type:");
        Console.WriteLine("    1) Savings");
        Console.WriteLine("    2) Current");
        Console.WriteLine("    3) Business");
        int typeChoice = ReadIntInRange("  Choice: ", 1, 3);
        AccountType accountType = typeChoice switch
        {
            1 => AccountType.Savings,
            2 => AccountType.Current,
            _ => AccountType.Business
        };

        string branchCode = ReadRequired("Branch Code    : ", 20);
        int customerId = ReadIntInRange("Customer Id    : ", 1, int.MaxValue);

        Console.WriteLine("Ownership Role:");
        Console.WriteLine("    1) Primary");
        Console.WriteLine("    2) CoHolder");
        int roleChoice = ReadIntInRange("  Choice: ", 1, 2);
        OwnershipType ownershipType = roleChoice == 1 ? OwnershipType.Primary : OwnershipType.CoHolder;

        PrintInfo($"Validating branch '{branchCode}' and customer #{customerId}...");

        var branch = context.Branches.FirstOrDefault(b => b.Code == branchCode);
        if (branch is null)
        {
            PrintError($"Branch '{branchCode}' does not exist.");
            return;
        }

        var customer = context.Customers.Find(customerId);
        if (customer is null)
        {
            PrintError($"Customer #{customerId} does not exist.");
            return;
        }

        var account = context.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);

        if (account is null)
        {
            if (ownershipType != OwnershipType.Primary)
            {
                PrintError("A new account must start with a Primary owner.");
                return;
            }

            account = new Account
            {
                AccountNumber = accountNumber,
                CurrentBalance = 0,
                AccountType = accountType,
                OpeningDate = DateTime.Today,
                BranchCode = branch.Code
            };
            context.Accounts.Add(account);
        }
        else
        {
            if (account.BranchCode != branch.Code)
            {
                PrintError($"Account '{accountNumber}' belongs to branch '{account.BranchCode}'.");
                return;
            }

            if (ownershipType == OwnershipType.Primary)
            {
                PrintError($"Account '{accountNumber}' already exists with a Primary owner. Choose CoHolder to add a joint owner.");
                return;
            }

            bool alreadyLinked = context.CustomerAccounts
                .Any(ca => ca.CustomerId == customer.Id && ca.AccountNumber == account.AccountNumber);
            if (alreadyLinked)
            {
                PrintError($"Customer #{customer.Id} is already linked to account '{accountNumber}'.");
                return;
            }
        }

        context.CustomerAccounts.Add(new CustomerAccount
        {
            CustomerId = customer.Id,
            AccountNumber = account.AccountNumber,
            OwnershipType = ownershipType,
            OwnershipStartDate = DateTime.Today,
            AccountStatus = AccountStatus.Active
        });

        try
        {
            context.SaveChanges();
            PrintSuccess($"Account '{accountNumber}' created and linked to customer {customer.Id} as {ownershipType} owner.");
        }
        catch (DbUpdateException)
        {
            context.ChangeTracker.Clear();
            PrintError("Could not save the account. Please try again.");
        }
    }

    #endregion

    #region Question 3: Update Account Status

    static void UpdateAccountStatus(AppDbContext context)
    {
        Console.WriteLine("--- Update Account Status ---");

        string accountNumber = ReadRequired("Account Number : ", 20);
        int customerId = ReadIntInRange("Customer Id    : ", 1, int.MaxValue);

        var link = context.CustomerAccounts
            .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

        if (link is null)
        {
            PrintError($"Customer #{customerId} is not linked to account '{accountNumber}'.");
            return;
        }

        Console.WriteLine("New Status:");
        Console.WriteLine("    1) Active");
        Console.WriteLine("    2) Closed");
        int choice = ReadIntInRange("  Choice: ", 1, 2);
        AccountStatus newStatus = choice == 1 ? AccountStatus.Active : AccountStatus.Closed;

        if (link.AccountStatus == newStatus)
        {
            PrintInfo($"The status is already {newStatus}. Nothing to change.");
            return;
        }

        link.AccountStatus = newStatus;

        try
        {
            context.SaveChanges();
            PrintSuccess($"Status updated to {newStatus}.");
        }
        catch (DbUpdateException)
        {
            context.ChangeTracker.Clear();
            PrintError("Could not update the status. Please try again.");
        }
    }

    #endregion

    #region Question 4: Remove an Account from a Customer
    static void RemoveAccountFromCustomer(AppDbContext context)
    {
        Console.WriteLine("--- Remove Account From Customer ---");

        string accountNumber = ReadRequired("Account Number : ", 20);
        int customerId = ReadIntInRange("Customer Id    : ", 1, int.MaxValue);

        var link = context.CustomerAccounts
            .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

        if (link is null)
        {
            PrintError($"Customer #{customerId} is not linked to account '{accountNumber}'.");
            return;
        }

        context.CustomerAccounts.Remove(link);

        bool isLastOwner = !context.CustomerAccounts
            .Any(ca => ca.AccountNumber == accountNumber && ca.CustomerId != customerId);

        bool accountRemoved = false;
        bool accountKept = false;

        if (isLastOwner)
        {
            bool hasTransactions = context.Transactions.Any(t => t.AccountNumber == accountNumber);

            if (hasTransactions)
            {
                accountKept = true;
            }
            else
            {
                var account = context.Accounts.Find(accountNumber);
                if (account is not null)
                {
                    context.Accounts.Remove(account);
                    accountRemoved = true;
                }
            }
        }

        try
        {
            context.SaveChanges();
            Console.WriteLine();
            PrintSuccess("  Ownership link deleted.");

            if (accountRemoved)
                PrintInfo($"      That was the last owner - account '{accountNumber}' was also removed.");
            else if (accountKept)
                PrintInfo($"      That was the last owner, but account '{accountNumber}' was kept because it has transactions.");
        }
        catch (DbUpdateException)
        {
            context.ChangeTracker.Clear();
            PrintError("Could not remove the account link. Please try again.");
        }
    }

    #endregion

    #region Question 5: List all Customers (with accounts)
    static void ListCustomers(AppDbContext context)
    {
        Console.WriteLine("--- All Customers ---");
        Console.WriteLine();

        var customers = context.Customers
            .AsNoTracking()
            .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                    .ThenInclude(a => a.Branch)
            .OrderBy(c => c.Id)
            .ToList();

        if (customers.Count == 0)
        {
            PrintInfo("  (no customers yet)");
            return;
        }

        foreach (var customer in customers)
        {
            Console.WriteLine($"  #{customer.Id} {customer.FullName} ({customer.CustomerType})");

            if (customer.CustomerAccounts.Count == 0)
            {
                Console.WriteLine("      (no accounts)");
                continue;
            }

            foreach (var link in customer.CustomerAccounts)
            {
                var account = link.Account;
                string balance = account.CurrentBalance.ToString("N2", CultureInfo.InvariantCulture);

                Console.WriteLine(
                    $"      {account.AccountNumber,-10} {account.AccountType,-9} " +
                    $"Balance: {balance,12}   {link.OwnershipType,-9} {link.AccountStatus,-7} @ {account.Branch.Name}");
            }
        }
    }

    #endregion

    #region Input helpers (never crash, ask again)

    static string ReadRequired(string prompt, int maxLength)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();

            if (input.Length == 0) PrintError("This field is required.");
            else if (input.Length > maxLength) PrintError($"Maximum length is {maxLength} characters.");
            else return input;
        }
    }

    static string ReadDigits(string prompt, int minLength, int maxLength)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();

            if (input.Length < minLength || input.Length > maxLength || !input.All(char.IsDigit))
                PrintError($"Digits only, between {minLength} and {maxLength} digits.");
            else
                return input;
        }
    }

    static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();

            if (!DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime date))
                PrintError("Invalid date. Use the format yyyy-MM-dd (example: 2000-01-25).");
            else if (date > DateTime.Today || date < new DateTime(1900, 1, 1))
                PrintError("Date of birth must be in the past (and after 1900).");
            else
                return date;
        }
    }

    static string ReadEmail(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();

            bool valid = input.Length <= 150
                         && MailAddress.TryCreate(input, out var addr)
                         && addr.Address == input
                         && input.Contains('.');

            if (valid) return input;
            PrintError("Invalid email address (example: name@example.com).");
        }
    }

    static int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;

            PrintError($"Please enter a number between {min} and {max}.");
        }
    }

    #endregion

    #region Output helpers

    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey(true);
    }

    static void PrintSuccess(string message) => PrintColored(message, ConsoleColor.Green);
    static void PrintError(string message) => PrintColored(message, ConsoleColor.Red);
    static void PrintInfo(string message) => PrintColored(message, ConsoleColor.Cyan);

    static void PrintColored(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    #endregion

}