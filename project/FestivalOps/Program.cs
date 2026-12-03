using System.Globalization;
using System.Text;
using FestivalOps.Controllers;
using FestivalOps.Repositories;
using FestivalOps.Services;
using FestivalOps.Views;

// Entry point. It only builds the layers, connects them and starts the menu,
// so every other responsibility stays in its own layer.

// Connection string comes from DatabaseConfig so both the Console and
// Windows Forms apps use the same SQL Server instance (or FESTIVAL_DB env var).
string connectionString = DatabaseConfig.GetConnectionString();
// Read and print numbers the same way on every PC: 18.50 is always
// eighteen and a half, even on Windows set to Vietnamese number format.
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Show and type accented names (e.g. Vietnamese) correctly in the console.
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// Data access layer -> business layer -> controller, plus the view for console I/O.
var repository = new PersonRepository(connectionString);
var service = new PersonService(repository);
var controller = new PersonController(service, new ConsoleView());
controller.Run();
