namespace FestivalOps.Models;

/// <summary>An artist or DJ. Inherits the common fields from Person and adds a fee and genres.</summary>
public class Performer : Person
{
    private decimal _fee;

    // The genre list is private. Other classes can read it but can only
    // replace it through SetGenres, which checks every name first.
    private readonly List<string> _genres = new();

    /// <summary>Always Performer for this class.</summary>
    public override Role Role => Role.Performer;

    /// <summary>Fee paid to the performer; cannot be negative.</summary>
    public decimal Fee
    {
        get => _fee;
        set => _fee = value is >= 0 and <= MaxMoney
            ? value
            : throw new ArgumentException($"Fee must be between 0 and {MaxMoney:N2}.");
    }

    /// <summary>Genre names. Returns a copy, so callers cannot change the private list.</summary>
    public IReadOnlyList<string> Genres => _genres.ToList();

    /// <summary>Replaces the genres after cleaning them (the count rule is checked in PersonService).</summary>
    public void SetGenres(IEnumerable<string> genres)
    {
        List<string> cleaned = CleanNames(genres, "Genre");
        _genres.Clear();
        _genres.AddRange(cleaned);
    }

    /// <summary>Overrides Person.Details(): fee and genres.</summary>
    public override string Details() => $"Fee {Fee:N2} | Genres: {string.Join(", ", _genres)}";

    /// <summary>Overrides Person.EstimatedCost(): a performer costs their fee.</summary>
    public override decimal EstimatedCost() => Fee;
}
