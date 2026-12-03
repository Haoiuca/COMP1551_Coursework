using System.Globalization;
using FestivalOps.Models;
using FestivalOps.Services;

namespace FestivalOps.WindowsForm;

/// <summary>
/// Windows Forms presentation view for managing festival people (Performers,
/// Crew and Vendors). Follows the 3-tier architecture strictly: it contains no
/// SQL and talks only to PersonService in the business layer.
/// </summary>
public partial class FormPerson : Form
{
    // Business layer dependency injected from Program.cs. It is nullable only
    // so the Visual Studio Form Designer can create FormPerson at design time.
    private readonly PersonService? _service;

    // Tracks which PersonID is currently loaded for editing, or null in Add mode.
    private int? _selectedPersonId;

    // Stops programmatic dropdown resets from triggering redundant database queries.
    private bool _suppressFilterEvent;

    /// <summary>Parameterless constructor required by the Visual Studio Form Designer.</summary>
    public FormPerson() : this(null)
    {
    }

    /// <summary>Creates the main form wired to the business layer.</summary>
    public FormPerson(PersonService? service)
    {
        // Keep the injected service, then build all Designer-created controls.
        _service = service;
        InitializeComponent();
    }

    /// <summary>
    /// Runs once when the form opens. Populates dropdowns, defines grid columns
    /// and loads existing records from the database (skipped in Visual Studio Designer).
    /// </summary>
    private void FormPerson_Load(object? sender, EventArgs e)
    {
        // Never query SQL Server while editing the form layout in Visual Studio Designer.
        if (DesignMode || _service == null) return;

        // Prepare dropdowns and grid columns before loading live database rows.
        InitializeDropdowns();
        InitializePeopleGridColumns();
        ResetFormToAddMode();
        ReloadCurrentView();
    }

    /// <summary>Fills the Role, EmploymentType and Role Filter combo boxes.</summary>
    private void InitializeDropdowns()
    {
        // Bind the Role and EmploymentType enums directly so SelectedItem is strongly typed.
        comboBoxRole.DataSource = Enum.GetValues<Role>();
        comboBoxEmploymentType.DataSource = Enum.GetValues<EmploymentType>();

        // Suppress the filter event while building the filter list so we do not query twice.
        _suppressFilterEvent = true;
        comboBoxFilterRole.Items.Clear();
        comboBoxFilterRole.Items.Add("All Roles");
        foreach (Role role in Enum.GetValues<Role>())
            comboBoxFilterRole.Items.Add(role.ToString());
        comboBoxFilterRole.SelectedIndex = 0;
        _suppressFilterEvent = false;

        // Display only the role-specific panel that matches the initial Role dropdown item.
        UpdateRolePanelVisibility();
    }

    /// <summary>Configures the DataGridView columns explicitly so polymorphic Details() can be displayed.</summary>
    private void InitializePeopleGridColumns()
    {
        // Disable auto-generated columns so headers, order and widths stay predictable.
        dataGridViewPeople.AutoGenerateColumns = false;
        dataGridViewPeople.Columns.Clear();

        // FillWeight controls each column's relative share of the grid width when resized.
        // Column 1: database primary key (PersonID).
        dataGridViewPeople.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "PersonId",
            HeaderText = "ID",
            DataPropertyName = nameof(PersonGridRow.PersonId),
            FillWeight = 35
        });
        // Column 2: full name shared by all roles.
        dataGridViewPeople.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Name",
            HeaderText = "Name",
            DataPropertyName = nameof(PersonGridRow.Name),
            FillWeight = 115
        });
        // Column 3: contact telephone number.
        dataGridViewPeople.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Telephone",
            HeaderText = "Telephone",
            DataPropertyName = nameof(PersonGridRow.Telephone),
            FillWeight = 95
        });
        // Column 4: unique email address.
        dataGridViewPeople.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Email",
            HeaderText = "Email",
            DataPropertyName = nameof(PersonGridRow.Email),
            FillWeight = 145
        });
        // Column 5: role name (Performer, Crew or Vendor).
        dataGridViewPeople.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Role",
            HeaderText = "Role",
            DataPropertyName = nameof(PersonGridRow.Role),
            FillWeight = 70
        });
        // Column 6: polymorphic summary produced by each subclass's Details() override.
        dataGridViewPeople.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Details",
            HeaderText = "Role Details",
            DataPropertyName = nameof(PersonGridRow.Details),
            FillWeight = 220
        });
    }

    // ----- Button & Control Event Handlers -----

    /// <summary>Switches the visible role-specific panel whenever the user changes Role.</summary>
    private void comboBoxRole_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // Only one of panelPerformer, panelCrew or panelVendor is shown at a time.
        UpdateRolePanelVisibility();
    }

    /// <summary>Creates a new Performer, Crew or Vendor record and saves it via PersonService.</summary>
    private void buttonAdd_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;

        try
        {
            // Create the matching subclass for the selected Role; from here on it is handled as a Person.
            Role chosenRole = GetSelectedRole();
            Person person = chosenRole switch
            {
                Role.Performer => new Performer(),
                Role.Crew => new Crew(),
                _ => new Vendor()
            };

            // Copy UI values into the model; stop early if a number field could not be parsed.
            if (!TryPopulatePersonFromInputs(person)) return;

            // Business layer enforces unique email, genre/category counts and crew hour ranges.
            _service.Add(person);
            MessageBox.Show($"Saved {person}.", "Record Added",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Clear inputs for the next entry and refresh the grid from SQL Server.
            ResetFormToAddMode();
            ReloadCurrentView();
        }
        catch (ArgumentException ex)
        {
            // Model encapsulation or a business rule rejected an input; keep typed values so user can fix them.
            ShowValidationWarning(ex.Message);
        }
        catch (Exception ex)
        {
            // Database offline or unexpected I/O failure: report gracefully without crashing.
            ShowUnexpectedError(ex);
        }
    }

    /// <summary>Saves edits to the currently selected record via PersonService.</summary>
    private void buttonUpdate_Click(object? sender, EventArgs e)
    {
        if (_service == null || _selectedPersonId == null) return;

        try
        {
            // Reload the latest record from the database first; handles missing ID gracefully.
            Person? person = _service.GetById(_selectedPersonId.Value);
            if (person == null)
            {
                ShowValidationWarning($"No record has PersonID {_selectedPersonId.Value}. It may have been deleted.");
                ResetFormToAddMode();
                ReloadCurrentView();
                return;
            }

            // Apply edited UI fields through the model's validating property setters.
            if (!TryPopulatePersonFromInputs(person)) return;

            // Business layer re-validates every rule before updating SQL Server in a transaction.
            _service.Update(person);
            MessageBox.Show($"Updated {person}.", "Record Updated",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Return to Add mode and refresh the grid so updated details appear immediately.
            ResetFormToAddMode();
            ReloadCurrentView();
        }
        catch (ArgumentException ex)
        {
            // Show why the edit was rejected without losing the user's changes in the boxes.
            ShowValidationWarning(ex.Message);
        }
        catch (Exception ex)
        {
            ShowUnexpectedError(ex);
        }
    }

    /// <summary>Deletes the currently selected record after asking the user for confirmation.</summary>
    private void buttonDelete_Click(object? sender, EventArgs e)
    {
        if (_service == null || _selectedPersonId == null) return;

        try
        {
            // Look up the record first so we can show its friendly label and handle missing IDs.
            Person? person = _service.GetById(_selectedPersonId.Value);
            if (person == null)
            {
                ShowValidationWarning($"No record has PersonID {_selectedPersonId.Value}.");
                ResetFormToAddMode();
                ReloadCurrentView();
                return;
            }

            // Brief requirement: nothing is deleted unless the user explicitly confirms.
            DialogResult answer = MessageBox.Show(
                $"Delete {person}?\n\nThis action permanently removes the record from SQL Server.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                // User chose No: leave the database and form unchanged.
                labelStatus.Text = "Delete cancelled. Nothing was changed.";
                return;
            }

            // Delete returns false if the record was already removed elsewhere.
            bool deleted = _service.Delete(person.PersonId);
            MessageBox.Show(
                deleted ? $"Deleted {person}." : "That record no longer exists.",
                "Delete Record",
                MessageBoxButtons.OK,
                deleted ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            ResetFormToAddMode();
            ReloadCurrentView();
        }
        catch (Exception ex)
        {
            ShowUnexpectedError(ex);
        }
    }

    /// <summary>Clears all fields and returns the form to Add mode.</summary>
    private void buttonClear_Click(object? sender, EventArgs e)
    {
        ResetFormToAddMode();
        labelStatus.Text = "Form cleared. Ready to add a new record.";
    }

    /// <summary>Loads the clicked grid row into the left form for editing or deleting.</summary>
    private void dataGridViewPeople_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        // Ignore clicks on the column header row (RowIndex == -1) or when not connected.
        if (e.RowIndex < 0 || _service == null) return;

        // Read the bound view model row to get the clicked record's PersonID.
        if (dataGridViewPeople.Rows[e.RowIndex].DataBoundItem is not PersonGridRow row) return;

        try
        {
            // Fetch the full subclass instance (Performer, Crew or Vendor) from the service.
            Person? person = _service.GetById(row.PersonId);
            if (person == null)
            {
                ShowValidationWarning($"No record has PersonID {row.PersonId}. Refreshing list.");
                ReloadCurrentView();
                return;
            }

            LoadPersonIntoForm(person);
        }
        catch (Exception ex)
        {
            ShowUnexpectedError(ex);
        }
    }

    /// <summary>Filters the grid when the user chooses All Roles, Performer, Crew or Vendor.</summary>
    private void comboBoxFilterRole_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // Skip reloads triggered internally while resetting controls.
        if (_suppressFilterEvent) return;

        // Clear any previous search text so the role filter applies to the full dataset.
        textBoxSearch.Clear();
        ReloadCurrentView();
    }

    /// <summary>Runs partial-match search on name or email.</summary>
    private void buttonSearch_Click(object? sender, EventArgs e)
    {
        PerformSearch();
    }

    /// <summary>Lets the user press Enter inside the Search box to search immediately.</summary>
    private void textBoxSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        // Suppress the default Windows beep on single-line TextBox Enter.
        e.SuppressKeyPress = true;
        PerformSearch();
    }

    /// <summary>Clears role filter and search box and shows all records.</summary>
    private void buttonReset_Click(object? sender, EventArgs e)
    {
        // Reset filter dropdown to "All Roles" without double-querying the database.
        _suppressFilterEvent = true;
        comboBoxFilterRole.SelectedIndex = 0;
        _suppressFilterEvent = false;
        textBoxSearch.Clear();
        ReloadCurrentView();
    }

    /// <summary>Opens the second form (FormCostReport) showing polymorphic cost totals per role.</summary>
    private void buttonCostReport_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;

        // Open modally so the user sees the report over the main form and returns cleanly.
        using var reportForm = new FormCostReport(_service);
        reportForm.ShowDialog(this);
    }

    /// <summary>Exports all records to a CSV file chosen by the user via SaveFileDialog.</summary>
    private void buttonExportCsv_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;

        // Let the user choose where to save the Excel-compatible UTF-8 CSV file.
        using var dialog = new SaveFileDialog
        {
            Title = "Export Festival Records to CSV",
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            FileName = "festival_export.csv",
            DefaultExt = "csv"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            // Delegate CSV creation to the business layer (same ExportCsv method as Console).
            int count = _service.ExportCsv(dialog.FileName);
            MessageBox.Show(
                $"Exported {count} record(s) to:\n{dialog.FileName}",
                "Export Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            labelStatus.Text = $"Exported {count} record(s) to CSV.";
        }
        catch (Exception ex)
        {
            // For example, the target CSV file is currently open in Excel.
            ShowUnexpectedError(ex);
        }
    }

    // ----- Helper Methods -----

    /// <summary>Reloads the grid according to the active Search box or Role Filter.</summary>
    private void ReloadCurrentView()
    {
        if (_service == null) return;

        try
        {
            string search = textBoxSearch.Text.Trim();
            List<Person> people;
            string contextLabel;

            if (search.Length > 0)
            {
                // Extension feature: partial match on name or email.
                people = _service.Search(search);
                contextLabel = $"matching \"{search}\"";
            }
            else if (comboBoxFilterRole.SelectedIndex > 0 &&
                     Enum.TryParse<Role>(comboBoxFilterRole.SelectedItem?.ToString(), out Role role))
            {
                // Core feature: view records filtered by one role.
                people = _service.GetByRole(role);
                contextLabel = $"in role {role}";
            }
            else
            {
                // Core feature: view all records.
                people = _service.GetAll();
                contextLabel = "total";
            }

            BindPeopleToGrid(people, contextLabel);
        }
        catch (Exception ex)
        {
            // Keep the window usable even if SQL Server is not started yet.
            ShowUnexpectedError(ex);
            labelStatus.Text = "Could not load records from SQL Server.";
        }
    }

    /// <summary>Searches by name or email, or reloads all records when the search box is empty.</summary>
    private void PerformSearch()
    {
        // Reset filter dropdown visually to All Roles when running a free-text search.
        if (textBoxSearch.Text.Trim().Length > 0 && comboBoxFilterRole.SelectedIndex != 0)
        {
            _suppressFilterEvent = true;
            comboBoxFilterRole.SelectedIndex = 0;
            _suppressFilterEvent = false;
        }
        ReloadCurrentView();
    }

    /// <summary>Projects domain objects into flat grid rows calling polymorphic Person.Details().</summary>
    private void BindPeopleToGrid(IReadOnlyCollection<Person> people, string contextLabel)
    {
        // Polymorphism in action: person.Details() automatically runs Performer.Details(),
        // Crew.Details() or Vendor.Details() depending on the runtime subclass.
        List<PersonGridRow> rows = people
            .Select(p => new PersonGridRow(
                p.PersonId,
                p.Name,
                p.Telephone,
                p.Email,
                p.Role.ToString(),
                p.Details()))
            .ToList();

        // Reset DataSource before rebinding so the grid refreshes cleanly.
        dataGridViewPeople.DataSource = null;
        dataGridViewPeople.DataSource = rows;
        dataGridViewPeople.ClearSelection();

        // Update the status bar with the live record count.
        labelStatus.Text = rows.Count == 0
            ? $"No records found ({contextLabel})."
            : $"Showing {rows.Count} record(s) ({contextLabel}). Click a row to edit or delete.";
    }

    /// <summary>Copies an existing Person's fields into the form controls and enters Edit mode.</summary>
    private void LoadPersonIntoForm(Person person)
    {
        // Remember which record is being edited so Update/Delete target the right ID.
        _selectedPersonId = person.PersonId;

        // Populate fields inherited from the abstract Person base class.
        textBoxName.Text = person.Name;
        textBoxTelephone.Text = person.Telephone;
        textBoxEmail.Text = person.Email;
        comboBoxRole.SelectedItem = person.Role;

        // Clear all role panels first so no stale text remains from a previously clicked role.
        ClearRoleSpecificInputs();
        UpdateRolePanelVisibility();

        // Pattern matching accesses each subclass's role-specific properties cleanly.
        switch (person)
        {
            case Performer performer:
                // Format money with two decimals and invariant dot separator.
                textBoxFee.Text = performer.Fee.ToString("0.00", CultureInfo.InvariantCulture);
                textBoxGenres.Text = string.Join(", ", performer.Genres);
                break;

            case Crew crew:
                textBoxHourlyRate.Text = crew.HourlyRate.ToString("0.00", CultureInfo.InvariantCulture);
                comboBoxEmploymentType.SelectedItem = crew.EmploymentType;
                textBoxWeeklyHours.Text = crew.WeeklyHours.ToString(CultureInfo.InvariantCulture);
                break;

            case Vendor vendor:
                textBoxBusinessName.Text = vendor.BusinessName;
                textBoxCategories.Text = string.Join(", ", vendor.Categories);
                break;
        }

        // Lock Role in Edit mode (system rule: role cannot be changed once created).
        comboBoxRole.Enabled = false;
        buttonAdd.Enabled = false;
        buttonUpdate.Enabled = true;
        buttonDelete.Enabled = true;
        labelMode.Text = $"Mode: Editing Person #{person.PersonId} ({person.Role} — role locked)";
        labelStatus.Text = $"Loaded {person} for editing.";
    }

    /// <summary>Resets all inputs, unlocks Role selection and switches back to Add mode.</summary>
    private void ResetFormToAddMode()
    {
        // Clearing _selectedPersonId tells the form we are creating a brand-new person.
        _selectedPersonId = null;

        textBoxName.Clear();
        textBoxTelephone.Clear();
        textBoxEmail.Clear();
        ClearRoleSpecificInputs();

        // Reset Role dropdown to the first role (Performer) and re-enable it.
        if (comboBoxRole.Items.Count > 0)
            comboBoxRole.SelectedIndex = 0;

        comboBoxRole.Enabled = true;
        buttonAdd.Enabled = true;
        buttonUpdate.Enabled = false;
        buttonDelete.Enabled = false;
        labelMode.Text = "Mode: Adding New Record";

        UpdateRolePanelVisibility();
        dataGridViewPeople.ClearSelection();
    }

    /// <summary>Clears every text box inside the Performer, Crew and Vendor panels.</summary>
    private void ClearRoleSpecificInputs()
    {
        // Performer inputs.
        textBoxFee.Clear();
        textBoxGenres.Clear();

        // Crew inputs.
        textBoxHourlyRate.Clear();
        if (comboBoxEmploymentType.Items.Count > 0)
            comboBoxEmploymentType.SelectedIndex = 0;
        textBoxWeeklyHours.Clear();

        // Vendor inputs.
        textBoxBusinessName.Clear();
        textBoxCategories.Clear();
    }

    /// <summary>Shows only the role-specific panel that matches comboBoxRole.</summary>
    private void UpdateRolePanelVisibility()
    {
        // All three panels share the same location inside groupBoxRoleDetails;
        // only the active role's panel is visible.
        Role selectedRole = GetSelectedRole();
        panelPerformer.Visible = selectedRole == Role.Performer;
        panelCrew.Visible = selectedRole == Role.Crew;
        panelVendor.Visible = selectedRole == Role.Vendor;
    }

    /// <summary>Reads all UI controls into the given Person subclass; returns false if number parsing fails.</summary>
    private bool TryPopulatePersonFromInputs(Person person)
    {
        // Assigning to model properties runs Person's encapsulated validation rules
        // (non-empty text, phone regex and valid email format).
        person.Name = textBoxName.Text;
        person.Telephone = textBoxTelephone.Text;
        person.Email = textBoxEmail.Text;

        // Parse and assign subclass-specific fields; TryParse prevents crashes on bad text.
        switch (person)
        {
            case Performer performer:
                if (!TryParseDecimal(textBoxFee, "Performance fee", out decimal fee))
                    return false;
                performer.Fee = fee;
                performer.SetGenres(SplitCommaList(textBoxGenres.Text));
                break;

            case Crew crew:
                if (!TryParseDecimal(textBoxHourlyRate, "Hourly rate", out decimal rate))
                    return false;
                if (!TryParseInt(textBoxWeeklyHours, "Weekly hours", out int hours))
                    return false;
                crew.HourlyRate = rate;
                crew.EmploymentType = comboBoxEmploymentType.SelectedItem is EmploymentType type
                    ? type
                    : EmploymentType.FullTime;
                crew.WeeklyHours = hours;
                break;

            case Vendor vendor:
                vendor.BusinessName = textBoxBusinessName.Text;
                vendor.SetCategories(SplitCommaList(textBoxCategories.Text));
                break;
        }

        return true;
    }

    /// <summary>Safely parses a decimal input using InvariantCulture and focuses the field on error.</summary>
    private bool TryParseDecimal(TextBox box, string fieldName, out decimal value)
    {
        // decimal avoids binary floating-point rounding errors for money values.
        string text = box.Text.Trim();
        if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value))
            return true;

        // Highlight the invalid field so the user can correct it immediately.
        ShowValidationWarning($"{fieldName} must be a valid number, e.g. 2500 or 18.50.");
        box.Focus();
        box.SelectAll();
        return false;
    }

    /// <summary>Safely parses an integer input using InvariantCulture and focuses the field on error.</summary>
    private bool TryParseInt(TextBox box, string fieldName, out int value)
    {
        string text = box.Text.Trim();
        if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            return true;

        ShowValidationWarning($"{fieldName} must be a whole number, e.g. 38.");
        box.Focus();
        box.SelectAll();
        return false;
    }

    /// <summary>Splits a comma-separated field into trimmed, non-empty names (same logic as ConsoleView).</summary>
    private static List<string> SplitCommaList(string text) =>
        text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList();

    /// <summary>Returns the currently selected Role enum value, defaulting to Performer.</summary>
    private Role GetSelectedRole() =>
        comboBoxRole.SelectedItem is Role role ? role : Role.Performer;

    /// <summary>Shows a friendly warning dialog for invalid input or violated business rules.</summary>
    private static void ShowValidationWarning(string message) =>
        MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    /// <summary>Shows a friendly error dialog when SQL Server or file I/O fails.</summary>
    private static void ShowUnexpectedError(Exception ex) =>
        MessageBox.Show($"The action could not be completed:\n{ex.Message}", "Error",
            MessageBoxButtons.OK, MessageBoxIcon.Error);

    /// <summary>Flat read-only view model bound to dataGridViewPeople so Details() displays cleanly.</summary>
    private sealed record PersonGridRow(
        int PersonId,
        string Name,
        string Telephone,
        string Email,
        string Role,
        string Details);
}
