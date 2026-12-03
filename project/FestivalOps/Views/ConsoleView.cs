using FestivalOps.Models;

namespace FestivalOps.Views;

/// <summary>
/// View layer: the only class that reads from or writes to the console. It
/// shows menus and results and keeps asking until it gets the right type of
/// value (a number, some text). It knows nothing about SQL or business rules.
/// </summary>
public class ConsoleView
{
    /// <summary>Shows the main menu and returns a valid choice from 0 to 8.</summary>
    public int MainMenu()
    {
        // Options 1-5 are the core features, 6-8 the extension features.
        Console.WriteLine();
        Console.WriteLine("========== Festival Operations ==========");
        Console.WriteLine(" 1. Add a new record");
        Console.WriteLine(" 2. View all records");
        Console.WriteLine(" 3. View records by role");
        Console.WriteLine(" 4. Edit a record");
        Console.WriteLine(" 5. Delete a record");
        Console.WriteLine(" 6. Search by name or email");
        Console.WriteLine(" 7. Cost report by role");
        Console.WriteLine(" 8. Export all records to CSV");
        Console.WriteLine(" 0. Exit");
        // Keeps asking until a number from 0 to 8 is typed, so the menu cannot crash.
        return AskChoice("Choose an option", 0, 8);
    }

    /// <summary>Asks which role to work with.</summary>
    public Role AskRole()
    {
        Console.WriteLine("Roles: 1. Performer   2. Crew   3. Vendor");
        // Menu numbers 1-3 map to the enum values 0-2.
        return (Role)(AskChoice("Choose a role", 1, 3) - 1);
    }

    /// <summary>Asks for FullTime or PartTime. When editing, Enter keeps the current type.</summary>
    public EmploymentType AskEmploymentType(EmploymentType? current)
    {
        Console.WriteLine("Employment types: 1. FullTime   2. PartTime");
        while (true)
        {
            string? input = Prompt("Choose a type (1-2)", current?.ToString());
            if (input == null) return current!.Value; // Enter pressed: keep the current type
            if (input == "1") return EmploymentType.FullTime;
            if (input == "2") return EmploymentType.PartTime;
            ShowError("Please enter 1 or 2.");
        }
    }

    /// <summary>Asks for text. When editing, Enter keeps the current value; otherwise text is required.</summary>
    public string AskText(string label, string? current = null) => Prompt(label, current) ?? current!;

    /// <summary>Asks for a whole number until one is entered.</summary>
    public int AskInt(string label, int? current = null)
    {
        while (true)
        {
            string? input = Prompt(label, current?.ToString());
            if (input == null) return current!.Value;
            // TryParse returns false for text such as "abc" instead of throwing an error.
            if (int.TryParse(input, out int value)) return value;
            ShowError("Please enter a whole number, e.g. 38.");
        }
    }

    /// <summary>Asks for a decimal number, such as an amount of money, until one is entered.</summary>
    public decimal AskDecimal(string label, decimal? current = null)
    {
        while (true)
        {
            // Money is shown with two decimals, e.g. [2500.00].
            string? input = Prompt(label, current?.ToString("0.00"));
            if (input == null) return current!.Value;
            // decimal keeps money exact; double would round values like 0.1.
            if (decimal.TryParse(input, out decimal value)) return value;
            ShowError("Please enter a number, e.g. 2500 or 18.50.");
        }
    }

    /// <summary>Asks for a comma-separated list such as "Rock, Indie" and returns the items.</summary>
    public List<string> AskList(string label, IReadOnlyList<string>? current = null)
    {
        // When editing, the current items are shown as one line, e.g. [Indie, Rock].
        string? input = Prompt(label, current == null ? null : string.Join(", ", current));
        if (input == null) return current!.ToList();
        // Split on commas, trim spaces and drop empty items such as in "Rock,,".
        return input.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList();
    }

    /// <summary>Asks a yes/no question until the answer is y or n.</summary>
    public bool Confirm(string question)
    {
        while (true)
        {
            Console.Write($"{question} (y/n): ");
            // Lower-case the answer so Y, YES and yes are all accepted.
            string answer = ReadLine().ToLowerInvariant();
            if (answer is "y" or "yes") return true;
            if (answer is "n" or "no") return false;
            ShowError("Please answer y or n.");
        }
    }

    /// <summary>
    /// Prints records as a table, with each record's details on the line below.
    /// Details() is polymorphic: the same call prints a fee for a performer,
    /// pay for a crew member and a stall name for a vendor.
    /// </summary>
    public void ShowPeople(IReadOnlyCollection<Person> people)
    {
        if (people.Count == 0)
        {
            Console.WriteLine("No records found.");
            return;
        }
        // Header row. A negative width such as -24 left-aligns the text in 24 characters.
        Console.WriteLine($"{"ID",-5}{"Name",-24}{"Telephone",-18}{"Email",-32}Role");
        Console.WriteLine(new string('-', 88));
        foreach (Person person in people)
        {
            // First line: the common fields, in fixed-width columns.
            Console.WriteLine($"{person.PersonId,-5}{Fit(person.Name, 24)}{Fit(person.Telephone, 18)}{Fit(person.Email, 32)}{person.Role}");
            // Second line: the role-specific details from the overridden Details() method.
            Console.WriteLine($"     {person.Details()}");
        }
        Console.WriteLine($"{people.Count} record(s).");
    }

    /// <summary>Prints the cost report, one row per role plus a total.</summary>
    public void ShowCostReport(List<(Role Role, int People, decimal Cost)> rows)
    {
        Console.WriteLine($"{"Role",-12}{"People",8}{"Estimated cost",18}");
        Console.WriteLine(new string('-', 38));
        // N2 formats money with thousands separators and two decimals, e.g. 6,600.00.
        foreach ((Role role, int people, decimal cost) in rows)
            Console.WriteLine($"{role,-12}{people,8}{cost,18:N2}");
        Console.WriteLine($"{"Total",-12}{rows.Sum(r => r.People),8}{rows.Sum(r => r.Cost),18:N2}");
        Console.WriteLine("Performer = fee; Crew = hourly rate x weekly hours; vendors are not paid.");
    }

    /// <summary>Prints a normal message.</summary>
    public void ShowMessage(string message) => Console.WriteLine(message);

    /// <summary>Prints an error message in red.</summary>
    public void ShowError(string message)
    {
        // Red makes errors stand out; ResetColor returns to normal text afterwards.
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Error: {message}");
        Console.ResetColor();
    }

    /// <summary>Asks for a menu number between min and max until a valid one is entered.</summary>
    private int AskChoice(string label, int min, int max)
    {
        while (true)
        {
            Console.Write($"{label} ({min}-{max}): ");
            // Accept the input only if it is a number AND inside the allowed range.
            if (int.TryParse(ReadLine(), out int choice) && choice >= min && choice <= max)
                return choice;
            ShowError($"Please enter a number from {min} to {max}.");
        }
    }

    /// <summary>
    /// Shared prompt behind the Ask methods. Shows "label: " or, when editing,
    /// "label [current]: ". Returns the typed text, or null when Enter was
    /// pressed to keep the current value. Empty input is refused when there is
    /// no current value to keep.
    /// </summary>
    private string? Prompt(string label, string? current)
    {
        while (true)
        {
            Console.Write(current == null ? $"{label}: " : $"{label} [{current}]: ");
            string input = ReadLine();
            // Something was typed: hand it back to be parsed and checked.
            if (input.Length > 0) return input;
            // Nothing typed while editing: null means "keep the current value".
            if (current != null) return null;
            // Nothing typed while adding: required fields cannot be skipped.
            ShowError("This field cannot be empty.");
        }
    }

    // Pads or cuts text to an exact width so the table columns line up.
    private static string Fit(string text, int width) =>
        text.Length < width ? text.PadRight(width) : text[..(width - 2)] + "~ ";

    // Reads one line of input. If input has ended (Ctrl+Z, or the end of a file
    // piped into the program) the program closes instead of looping forever.
    private static string ReadLine()
    {
        string? line = Console.ReadLine();
        if (line == null) Environment.Exit(0);
        return line.Trim();
    }
}
