namespace FestivalOps.Models;

/// <summary>
/// A food or merchandise stall. Inherits the common fields from Person and
/// adds the stall's business name and product categories.
/// </summary>
public class Vendor : Person
{
    private string _businessName = "";

    // Private list, read-only to other classes, replaced only via SetCategories.
    private readonly List<string> _categories = new();

    /// <summary>Always Vendor for this class.</summary>
    public override Role Role => Role.Vendor;

    /// <summary>Name of the stall or business, e.g. "Pho Corner".</summary>
    public string BusinessName
    {
        get => _businessName;
        set => _businessName = RequireText(value, "Business name", 100);
    }

    /// <summary>Product category names. Returns a copy, so callers cannot change the private list.</summary>
    public IReadOnlyList<string> Categories => _categories.ToList();

    /// <summary>Replaces the categories after cleaning them (the count rule is checked in PersonService).</summary>
    public void SetCategories(IEnumerable<string> categories)
    {
        List<string> cleaned = CleanNames(categories, "Category");
        _categories.Clear();
        _categories.AddRange(cleaned);
    }

    /// <summary>Overrides Person.Details(): stall name and categories.</summary>
    public override string Details() => $"Stall: {BusinessName} | Categories: {string.Join(", ", _categories)}";

    // EstimatedCost() is not overridden: vendors are not paid by the festival,
    // so the inherited default of 0 from Person applies.
}
