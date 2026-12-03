using System.Text;
using FestivalOps.Models;
using FestivalOps.Repositories;

namespace FestivalOps.Services;

/// <summary>
/// Business layer: enforces the festival's rules before anything reaches the
/// database, then passes the work to the repository. The controller talks
/// only to this class, never to the repository or SQL Server directly.
/// </summary>
public class PersonService
{
    /// <summary>Business rule: a performer has exactly 2 genres.</summary>
    public const int GenresRequired = 2;

    /// <summary>Business rule: a vendor has exactly 3 product categories.</summary>
    public const int CategoriesRequired = 3;

    private readonly PersonRepository _repository;

    /// <summary>Creates the service on top of the data access layer.</summary>
    public PersonService(PersonRepository repository) => _repository = repository;

    // ----- Reading: passed straight to the repository -----

    /// <summary>All records.</summary>
    public List<Person> GetAll() => _repository.GetAll();

    /// <summary>Records of one role only.</summary>
    public List<Person> GetByRole(Role role) => _repository.GetByRole(role);

    /// <summary>One record by ID, or null if it does not exist.</summary>
    public Person? GetById(int id) => _repository.GetById(id);

    /// <summary>Extension feature: records whose name or email contains the text.</summary>
    public List<Person> Search(string text) => _repository.Search(text);

    // ----- Writing: every rule is checked again just before saving -----

    /// <summary>Validates and saves a new record; its PersonId is set afterwards.</summary>
    public void Add(Person person)
    {
        Validate(person);
        _repository.Add(person);
    }

    /// <summary>Validates and saves changes to an existing record.</summary>
    public void Update(Person person)
    {
        Validate(person);
        _repository.Update(person);
    }

    /// <summary>Deletes a record; returns false if the ID does not exist.</summary>
    public bool Delete(int id) => _repository.Delete(id);

    // ----- Business rules -----
    // Each rule throws an ArgumentException whose message is shown to the user.
    // The controller also calls them while the user is typing, so a single
    // field can be asked again at once instead of rejecting the whole record.

    /// <summary>Runs every rule that applies to this person's role.</summary>
    public void Validate(Person person)
    {
        CheckEmailIsFree(person);
        switch (person)
        {
            case Performer performer: CheckGenres(performer); break;
            case Crew crew: CheckWeeklyHours(crew); break;
            case Vendor vendor: CheckCategories(vendor); break;
        }
    }

    /// <summary>Rule: an email belongs to one person only (their own record is ignored when editing).</summary>
    public void CheckEmailIsFree(Person person)
    {
        if (_repository.EmailExists(person.Email, person.PersonId))
            throw new ArgumentException($"{person.Email} is already used by another person.");
    }

    /// <summary>Rule: FullTime crew work 25-40 hours a week and PartTime crew 1-24.</summary>
    public void CheckWeeklyHours(Crew crew)
    {
        (int min, int max) = crew.EmploymentType == EmploymentType.FullTime ? (25, 40) : (1, 24);
        if (crew.WeeklyHours < min || crew.WeeklyHours > max)
            throw new ArgumentException($"{crew.EmploymentType} crew must work {min}-{max} hours a week.");
    }

    /// <summary>Rule: a performer has exactly GenresRequired different genres.</summary>
    public void CheckGenres(Performer performer) =>
        CheckCount(performer.Genres.Count, GenresRequired, "genres");

    /// <summary>Rule: a vendor has exactly CategoriesRequired different product categories.</summary>
    public void CheckCategories(Vendor vendor) =>
        CheckCount(vendor.Categories.Count, CategoriesRequired, "product categories");

    // Shared by the two count rules above.
    private static void CheckCount(int actual, int required, string what)
    {
        if (actual != required)
            throw new ArgumentException($"Enter exactly {required} different {what} (you entered {actual}).");
    }

    // ----- Extension features -----

    /// <summary>
    /// Extension feature: number of people and estimated cost for each role.
    /// It calls the polymorphic EstimatedCost(), so every subclass applies its
    /// own formula without this method needing to know which role it is.
    /// </summary>
    public List<(Role Role, int People, decimal Cost)> CostReport() =>
        _repository.GetAll()
            .GroupBy(person => person.Role)
            .OrderBy(group => group.Key)
            .Select(group => (group.Key, group.Count(), group.Sum(person => person.EstimatedCost())))
            .ToList();

    /// <summary>Extension feature: writes every record to a CSV file for Excel. Returns how many were written.</summary>
    public int ExportCsv(string path)
    {
        List<Person> people = _repository.GetAll();
        var lines = new List<string> { "PersonID,Name,Telephone,Email,Role,Details" };
        foreach (Person p in people)
            lines.Add(string.Join(",", p.PersonId, Csv(p.Name), Csv(p.Telephone), Csv(p.Email), p.Role, Csv(p.Details())));
        // UTF-8 with a byte-order mark, so Excel shows accented names correctly.
        File.WriteAllLines(path, lines, Encoding.UTF8);
        return people.Count;
    }

    // Wraps a CSV field in quotes and doubles any quotes inside it, so commas
    // in the text stay inside one cell.
    private static string Csv(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}
