using G_NET_84_EF004.Data;
namespace G_NET_84_EF04;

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
                case "1": ComingSoon(); break;
                case "2": ComingSoon(); break;
                case "3": ComingSoon(); break;
                case "4": ComingSoon(); break;
                case "5": ComingSoon(); break;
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