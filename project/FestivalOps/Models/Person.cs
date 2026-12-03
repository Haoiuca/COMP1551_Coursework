using System.Net.Mail;
using System.Text.RegularExpressions;

namespace FestivalOps.Models;

/// <summary>The three groups of people the festival manages.</summary>
public enum Role { Performer, Crew, Vendor }

/// <summary>
/// Abstract base class for everyone the festival manages (abstraction).
/// It holds the fields every role shares and keeps them valid with private
/// fields behind validating properties (encapsulation). Performer, Crew and
/// Vendor inherit from it (inheritance) and override its abstract and
/// virtual members, so code holding a Person gets the right behaviour for
/// each role (polymorphism).
/// </summary>
public abstract class Person
{
    /// <summary>Largest amount the DECIMAL(12,2) money columns can store.</summary>
    protected const decimal MaxMoney = 9_999_999_999.99m;

    // Digits with at most one space or dash between them and an optional
    // leading '+': 7 to 15 digits in total, e.g. 0901 234 567.
    private static readonly Regex PhonePattern = new(@"^\+?\d(?:[ -]?\d){6,14}$");

    // Private backing fields: other classes can only change them through the
    // properties below, which reject invalid values.
    private string _name = "";
    private string _telephone = "";
    private string _email = "";

    /// <summary>Primary key from the database; 0 for a record not saved yet.</summary>
    public int PersonId { get; set; }

    /// <summary>Full name: required, at most 100 characters.</summary>
    public string Name
    {
        get => _name;
        set => _name = RequireText(value, "Name", 100);
    }

    /// <summary>Phone number with 7 to 15 digits.</summary>
    public string Telephone
    {
        get => _telephone;
        set
        {
            string phone = RequireText(value, "Telephone", 20);
            if (!PhonePattern.IsMatch(phone))
                throw new ArgumentException("Telephone must have 7-15 digits, e.g. 0901 234 567 or +84 901 234 567.");
            _telephone = phone;
        }
    }

    /// <summary>Email address in the form name@domain.</summary>
    public string Email
    {
        get => _email;
        set
        {
            string email = RequireText(value, "Email", 100);
            // MailAddress is .NET's built-in email parser. Comparing its result
            // with the input rejects forms like "Ann <ann@x.com>".
            if (!MailAddress.TryCreate(email, out MailAddress? parsed) || parsed.Address != email)
                throw new ArgumentException("Email must look like name@example.com.");
            _email = email;
        }
    }

    /// <summary>Which group this person belongs to; each subclass returns its own.</summary>
    public abstract Role Role { get; }

    /// <summary>Role-specific fields as one line of text, e.g. a performer's fee and genres.</summary>
    public abstract string Details();

    /// <summary>
    /// Estimated cost of this person to the festival. Virtual with a default of
    /// 0 because vendors are not paid; Performer and Crew override it.
    /// </summary>
    public virtual decimal EstimatedCost() => 0m;

    /// <summary>Short label for messages, e.g. "#3 Minh Tran (Crew)".</summary>
    public override string ToString() => $"#{PersonId} {Name} ({Role})";

    /// <summary>
    /// Shared check for text fields: trims the value and rejects empty or
    /// over-long text. Protected so the subclasses can reuse it.
    /// </summary>
    protected static string RequireText(string? value, string field, int maxLength)
    {
        string text = value?.Trim() ?? "";
        if (text.Length == 0)
            throw new ArgumentException($"{field} cannot be empty.");
        if (text.Length > maxLength)
            throw new ArgumentException($"{field} must be at most {maxLength} characters.");
        return text;
    }

    /// <summary>
    /// Cleans a list of names (genres or categories): checks each one and drops
    /// repeats, ignoring case, so "Rock, rock" counts as one genre.
    /// </summary>
    protected static List<string> CleanNames(IEnumerable<string> names, string field) =>
        names.Select(name => RequireText(name, field, 50))
             .Distinct(StringComparer.OrdinalIgnoreCase)
             .ToList();
}
