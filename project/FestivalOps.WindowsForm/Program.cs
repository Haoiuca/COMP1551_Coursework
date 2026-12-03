using System.Globalization;
using FestivalOps.Repositories;
using FestivalOps.Services;

namespace FestivalOps.WindowsForm;

/// <summary>
/// Entry point (composition root) for the Windows Forms desktop UI.
/// Just like the Console Program.cs, it only wires up the three layers and
/// opens the main form so the views never create database objects directly.
/// </summary>
internal static class Program
{
    /// <summary>Starts the Windows Forms application on a single-threaded apartment (STA).</summary>
    [STAThread]
    private static void Main()
    {
        // Use invariant culture for numbers so decimals like 18.50 and 2500.00
        // parse and display identically on every PC, even with Vietnamese locale.
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        // Apply standard .NET Windows Forms DPI, font and visual-style defaults.
        ApplicationConfiguration.Initialize();

        // Build the Data Access layer -> Business layer -> Presentation (WinForms) layer.
        string connectionString = DatabaseConfig.GetConnectionString();
        var repository = new PersonRepository(connectionString);
        var service = new PersonService(repository);

        // Launch the main split-screen management form, passing only the business service.
        Application.Run(new FormPerson(service));
    }
}
