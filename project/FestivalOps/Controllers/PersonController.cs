using FestivalOps.Models;
using FestivalOps.Services;
using FestivalOps.Views;

namespace FestivalOps.Controllers;

/// <summary>
/// Controller: runs the main menu, turns each choice into calls to the
/// business layer (PersonService) and passes the results to the view
/// (ConsoleView). It contains no SQL and does no console input/output itself.
/// </summary>
public class PersonController
{
    // The two objects the controller coordinates. Both are passed in from
    // Program.cs, so the controller never creates its own database access.
    private readonly PersonService _service;
    private readonly ConsoleView _view;

    /// <summary>Connects the controller to the business layer and the view.</summary>
    public PersonController(PersonService service, ConsoleView view)
    {
        _service = service;
        _view = view;
    }

    /// <summary>Shows the main menu and runs the chosen action until the user picks Exit.</summary>
    public void Run()
    {
        while (true)
        {
            // The view only returns a valid number from 0 to 8.
            int choice = _view.MainMenu();
            if (choice == 0)
            {
                _view.ShowMessage("Goodbye.");
                return;
            }

            // Any problem ends the current action with a message, never the program.
            try
            {
                switch (choice)
                {
                    // Core features required by the brief. Viewing actions ask the
                    // service for the records and hand them straight to the view.
                    case 1: AddRecord(); break;
                    case 2: _view.ShowPeople(_service.GetAll()); break;
                    case 3: _view.ShowPeople(_service.GetByRole(_view.AskRole())); break;
                    case 4: EditRecord(); break;
                    case 5: DeleteRecord(); break;

                    // Extension features: search, cost report and CSV export.
                    case 6: _view.ShowPeople(_service.Search(_view.AskText("Name or email contains"))); break;
                    case 7: _view.ShowCostReport(_service.CostReport()); break;
                    case 8: ExportCsv(); break;
                }
            }
            catch (ArgumentException ex)
            {
                // A business rule rejected the record, so nothing was saved.
                _view.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                // For example SQL Server is not running, or the CSV file is open in Excel.
                _view.ShowError($"The action could not be completed: {ex.Message}");
            }
        }
    }

    /// <summary>Menu 1: asks for the role, then each field, then saves the new record.</summary>
    private void AddRecord()
    {
        // Create the subclass for the chosen role; from here on it is handled as a Person.
        Person person = _view.AskRole() switch
        {
            Role.Performer => new Performer(),
            Role.Crew => new Crew(),
            _ => new Vendor(),
        };

        // Ask for every field, re-asking any value that is rejected.
        FillFields(person, editing: false);

        // Save through the business layer, which checks all the rules once more.
        _service.Add(person);
        _view.ShowMessage($"Saved {person}.");
    }

    /// <summary>Menu 4: finds a record by ID, lets the user change any field, then saves it.</summary>
    private void EditRecord()
    {
        // FindById has already shown a message if the ID does not exist.
        Person? person = FindById("edit");
        if (person == null) return;

        // Same questions as Add, but each one shows the current value.
        _view.ShowMessage("Press Enter to keep the value in [brackets]. The role cannot be changed.");
        FillFields(person, editing: true);

        // Save the changes; the service validates the whole record again first.
        _service.Update(person);
        _view.ShowMessage($"Updated {person}.");
    }

    /// <summary>Menu 5: finds a record by ID and deletes it only after the user confirms.</summary>
    private void DeleteRecord()
    {
        Person? person = FindById("delete");
        if (person == null) return;

        // Nothing is deleted unless the user answers y.
        if (!_view.Confirm($"Delete {person}?"))
        {
            _view.ShowMessage("Delete cancelled. Nothing was changed.");
            return;
        }

        // Delete returns false if the record disappeared in the meantime.
        bool deleted = _service.Delete(person.PersonId);
        _view.ShowMessage(deleted ? $"Deleted {person}." : "That record no longer exists.");
    }

    /// <summary>Menu 8: saves all records to festival_export.csv in the program's folder.</summary>
    private void ExportCsv()
    {
        // Show the full path so the user can find the file afterwards.
        string path = Path.GetFullPath("festival_export.csv");
        int count = _service.ExportCsv(path);
        _view.ShowMessage($"Exported {count} record(s) to {path}");
    }

    /// <summary>
    /// Asks for a PersonID and shows that record. A missing ID is handled
    /// gracefully: a message is shown and null is returned.
    /// </summary>
    private Person? FindById(string action)
    {
        int id = _view.AskInt($"PersonID to {action}");
        Person? person = _service.GetById(id);

        // Show the record so the user can check it is the right one.
        if (person == null)
            _view.ShowError($"No record has PersonID {id}.");
        else
            _view.ShowPeople([person]);
        return person;
    }

    /// <summary>
    /// Asks for every field of a person, for both Add and Edit. When editing,
    /// the current value is shown and kept on Enter. Each field is asked again
    /// until the model (format checks) and the service (business rules) accept it.
    /// </summary>
    private void FillFields(Person person, bool editing)
    {
        // Fields shared by all roles. Assigning to a property runs the model's
        // validation, e.g. the Telephone setter rejects "abc".
        Retry(() => person.Name = _view.AskText("Name", editing ? person.Name : null));
        Retry(() => person.Telephone = _view.AskText("Telephone", editing ? person.Telephone : null));

        // Values that a later rule might reject are saved first, so pressing
        // Enter after a rejected attempt brings back the original, not the rejected one.
        string? oldEmail = editing ? person.Email : null;
        Retry(() =>
        {
            // Format is checked by the model, uniqueness by the service.
            person.Email = _view.AskText("Email", oldEmail);
            _service.CheckEmailIsFree(person);
        });

        // Role-specific fields: pattern matching gives access to each subclass's properties.
        switch (person)
        {
            case Performer performer:
                Retry(() => performer.Fee = _view.AskDecimal("Fee", editing ? performer.Fee : null));
                // Genres are typed as one comma-separated line, then counted by the service.
                IReadOnlyList<string>? oldGenres = editing ? performer.Genres : null;
                Retry(() =>
                {
                    performer.SetGenres(_view.AskList(
                        $"Genres (exactly {PersonService.GenresRequired}, comma-separated)", oldGenres));
                    _service.CheckGenres(performer);
                });
                break;

            case Crew crew:
                Retry(() => crew.HourlyRate = _view.AskDecimal("Hourly rate", editing ? crew.HourlyRate : null));
                // The employment type is asked before the hours, because it decides their allowed range.
                crew.EmploymentType = _view.AskEmploymentType(editing ? crew.EmploymentType : null);
                int? oldHours = editing ? crew.WeeklyHours : null;
                Retry(() =>
                {
                    crew.WeeklyHours = _view.AskInt("Weekly hours (FullTime 25-40, PartTime 1-24)", oldHours);
                    _service.CheckWeeklyHours(crew);
                });
                break;

            case Vendor vendor:
                Retry(() => vendor.BusinessName = _view.AskText("Business name", editing ? vendor.BusinessName : null));
                // Categories work like genres: one comma-separated line, counted by the service.
                IReadOnlyList<string>? oldCategories = editing ? vendor.Categories : null;
                Retry(() =>
                {
                    vendor.SetCategories(_view.AskList(
                        $"Product categories (exactly {PersonService.CategoriesRequired}, comma-separated)", oldCategories));
                    _service.CheckCategories(vendor);
                });
                break;
        }
    }

    /// <summary>Runs one input step until it succeeds, showing the reason each time it is rejected.</summary>
    private void Retry(Action step)
    {
        while (true)
        {
            try
            {
                // Success: the value was accepted, so move on to the next field.
                step();
                return;
            }
            catch (ArgumentException ex)
            {
                // Rejected by the model or a business rule: explain why and ask again.
                _view.ShowError(ex.Message);
            }
        }
    }
}
