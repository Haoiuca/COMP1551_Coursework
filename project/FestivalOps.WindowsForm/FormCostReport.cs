using FestivalOps.Models;
using FestivalOps.Services;

namespace FestivalOps.WindowsForm;

/// <summary>
/// Secondary Windows Form showing headcount and estimated festival cost per role.
/// Calls PersonService.CostReport() in the business layer, which relies on the
/// polymorphic Person.EstimatedCost() method overridden by Performer and Crew.
/// </summary>
public partial class FormCostReport : Form
{
    // Business layer dependency injected from FormPerson; nullable only so the
    // Visual Studio Form Designer can open this dialog at design time.
    private readonly PersonService? _service;

    /// <summary>Parameterless constructor required by the Visual Studio Form Designer.</summary>
    public FormCostReport() : this(null)
    {
    }

    /// <summary>Creates the cost report dialog wired to the business layer.</summary>
    public FormCostReport(PersonService? service)
    {
        // Store the business service and build all Designer controls.
        _service = service;
        InitializeComponent();
    }

    /// <summary>Sets up the report grid columns and loads the summary when opened.</summary>
    private void FormCostReport_Load(object? sender, EventArgs e)
    {
        // Guard against querying SQL Server while designing the form in Visual Studio.
        if (DesignMode || _service == null) return;

        // Define formatted columns once, then fetch live totals from the business layer.
        InitializeReportColumns();
        LoadReport();
    }

    /// <summary>Defines explicit grid columns with right-aligned numbers and currency formatting.</summary>
    private void InitializeReportColumns()
    {
        // Turn off automatic columns so we control titles, alignment and money formatting.
        dataGridViewReport.AutoGenerateColumns = false;
        dataGridViewReport.Columns.Clear();

        // Column 1: role name (Performer, Crew or Vendor).
        dataGridViewReport.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Role",
            HeaderText = "Role",
            DataPropertyName = nameof(CostReportRow.Role),
            FillWeight = 110
        });

        // Column 2: number of people in this role (right-aligned for easy scanning).
        var peopleColumn = new DataGridViewTextBoxColumn
        {
            Name = "People",
            HeaderText = "People",
            DataPropertyName = nameof(CostReportRow.People),
            FillWeight = 80
        };
        peopleColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewReport.Columns.Add(peopleColumn);

        // Column 3: polymorphic estimated cost sum formatted with N2 (e.g. 6,500.00).
        var costColumn = new DataGridViewTextBoxColumn
        {
            Name = "EstimatedCost",
            HeaderText = "Estimated Cost",
            DataPropertyName = nameof(CostReportRow.EstimatedCost),
            FillWeight = 130
        };
        costColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        costColumn.DefaultCellStyle.Format = "N2";
        dataGridViewReport.Columns.Add(costColumn);
    }

    /// <summary>Fetches cost totals from PersonService and updates the grid and grand-total labels.</summary>
    private void LoadReport()
    {
        if (_service == null) return;

        try
        {
            // PersonService.CostReport() calls Person.EstimatedCost() polymorphically on each record.
            List<(Role Role, int People, decimal Cost)> summary = _service.CostReport();

            // Convert tuples into a bindable record list for the DataGridView.
            List<CostReportRow> rows = summary
                .Select(r => new CostReportRow(r.Role.ToString(), r.People, r.Cost))
                .ToList();

            // Clear DataSource first so Refresh always repaints cleanly.
            dataGridViewReport.DataSource = null;
            dataGridViewReport.DataSource = rows;
            dataGridViewReport.ClearSelection();

            // Compute and display grand totals across every role.
            int totalPeople = summary.Sum(r => r.People);
            decimal totalCost = summary.Sum(r => r.Cost);
            labelTotalPeople.Text = $"Total People: {totalPeople}";
            labelTotalCost.Text = $"Total Estimated Cost: {totalCost:N2}";
        }
        catch (Exception ex)
        {
            // Database errors are reported cleanly instead of crashing the dialog.
            MessageBox.Show($"Could not load cost report:\n{ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Reloads the report from the database so recent changes are reflected.</summary>
    private void buttonRefresh_Click(object? sender, EventArgs e)
    {
        LoadReport();
    }

    /// <summary>Closes the dialog and returns control to FormPerson.</summary>
    private void buttonClose_Click(object? sender, EventArgs e)
    {
        Close();
    }

    /// <summary>Read-only row view model bound to dataGridViewReport.</summary>
    private sealed record CostReportRow(string Role, int People, decimal EstimatedCost);
}
