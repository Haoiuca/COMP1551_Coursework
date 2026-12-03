namespace FestivalOps.Models;

/// <summary>Contract types for crew members.</summary>
public enum EmploymentType { FullTime, PartTime }

/// <summary>
/// Stage, sound, lighting, security or volunteer staff. Inherits the common
/// fields from Person and adds pay and working-hours details.
/// </summary>
public class Crew : Person
{
    private decimal _hourlyRate;
    private int _weeklyHours;

    /// <summary>Always Crew for this class.</summary>
    public override Role Role => Role.Crew;

    /// <summary>Pay per hour; must be above 0.</summary>
    public decimal HourlyRate
    {
        get => _hourlyRate;
        set => _hourlyRate = value is > 0 and <= MaxMoney
            ? value
            : throw new ArgumentException($"Hourly rate must be above 0 and at most {MaxMoney:N2}.");
    }

    /// <summary>FullTime or PartTime; decides which weekly hours are allowed.</summary>
    public EmploymentType EmploymentType { get; set; }

    /// <summary>
    /// Hours worked per week; must be positive. The allowed range depends on
    /// the employment type, so that business rule is checked in PersonService.
    /// </summary>
    public int WeeklyHours
    {
        get => _weeklyHours;
        set => _weeklyHours = value > 0
            ? value
            : throw new ArgumentException("Weekly hours must be above 0.");
    }

    /// <summary>Overrides Person.Details(): rate, contract type and hours.</summary>
    public override string Details() => $"Rate {HourlyRate:N2}/h | {EmploymentType} | {WeeklyHours} h/week";

    /// <summary>Overrides Person.EstimatedCost(): one week of pay, rate x weekly hours.</summary>
    public override decimal EstimatedCost() => HourlyRate * WeeklyHours;
}
