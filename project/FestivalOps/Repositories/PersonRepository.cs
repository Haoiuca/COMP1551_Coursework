using FestivalOps.Models;
using Microsoft.Data.SqlClient;

namespace FestivalOps.Repositories;

/// <summary>
/// Data access layer: the only class that talks to SQL Server, so all SQL in
/// the application lives here. Every value is sent as a parameter (@name),
/// never pasted into the SQL text, which prevents SQL injection.
/// </summary>
public class PersonRepository
{
    // One SELECT shared by every read method. The LEFT JOINs pick up whichever
    // role table matches each person (the other two give NULLs), and
    // STRING_AGG folds the genre or category link rows into one
    // comma-separated column, so one query loads complete records.
    private const string SelectPeople = """
        SELECT p.PersonID, p.Name, p.Telephone, p.Email, p.Role,
               pf.Fee, c.HourlyRate, c.EmploymentType, c.WeeklyHours, v.BusinessName,
               (SELECT STRING_AGG(g.GenreName, ',') WITHIN GROUP (ORDER BY g.GenreName)
                  FROM PerformerGenre pg JOIN Genre g ON g.GenreID = pg.GenreID
                 WHERE pg.PersonID = p.PersonID) AS Genres,
               (SELECT STRING_AGG(pc.CategoryName, ',') WITHIN GROUP (ORDER BY pc.CategoryName)
                  FROM VendorCategory vc JOIN ProductCategory pc ON pc.CategoryID = vc.CategoryID
                 WHERE vc.PersonID = p.PersonID) AS Categories
          FROM Person p
          LEFT JOIN Performer pf ON pf.PersonID = p.PersonID
          LEFT JOIN Crew c       ON c.PersonID = p.PersonID
          LEFT JOIN Vendor v     ON v.PersonID = p.PersonID
        """;

    // Server, database and login details, as set in Program.cs.
    private readonly string _connectionString;

    /// <summary>Creates the repository with the SQL Server connection string from Program.cs.</summary>
    public PersonRepository(string connectionString) => _connectionString = connectionString;

    /// <summary>All records, lowest PersonID first.</summary>
    public List<Person> GetAll() => Query("ORDER BY p.PersonID");

    /// <summary>Only the records with the given role.</summary>
    public List<Person> GetByRole(Role role) =>
        Query("WHERE p.Role = @role ORDER BY p.PersonID", ("@role", role.ToString()));

    /// <summary>One record, or null when no person has that ID.</summary>
    public Person? GetById(int id) =>
        Query("WHERE p.PersonID = @id", ("@id", id)).FirstOrDefault();

    // In LIKE, % matches any characters, so "%ngu%" finds "Linh Nguyen".
    /// <summary>Extension feature: records whose name or email contains the text, ignoring case.</summary>
    public List<Person> Search(string text) =>
        Query("WHERE p.Name LIKE @text OR p.Email LIKE @text ORDER BY p.PersonID", ("@text", $"%{text}%"));

    /// <summary>True when someone other than excludeId already uses this email.</summary>
    public bool EmailExists(string email, int excludeId)
    {
        // COUNT(*) gives how many other people use the email. "PersonID <> @id"
        // skips the record being edited; a new record has ID 0, which skips nobody.
        using SqlConnection conn = Open();
        using SqlCommand cmd = Command(conn, null,
            "SELECT COUNT(*) FROM Person WHERE Email = @email AND PersonID <> @id",
            ("@email", email), ("@id", excludeId));
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    /// <summary>
    /// Saves a new person. The Person row and the role rows are written in one
    /// transaction: if any statement fails, disposing the transaction without
    /// Commit() rolls everything back, so no half-saved record is left behind.
    /// </summary>
    public void Add(Person person)
    {
        // "using" closes the connection and transaction automatically at the end.
        using SqlConnection conn = Open();
        using SqlTransaction tx = conn.BeginTransaction();

        // Step 1: the common fields go into the Person table. OUTPUT INSERTED.PersonID
        // returns the ID that SQL Server just generated (IDENTITY column).
        using (SqlCommand cmd = Command(conn, tx,
            "INSERT INTO Person (Name, Telephone, Email, Role) OUTPUT INSERTED.PersonID VALUES (@name, @phone, @email, @role)",
            ("@name", person.Name), ("@phone", person.Telephone),
            ("@email", person.Email), ("@role", person.Role.ToString())))
        {
            person.PersonId = (int)cmd.ExecuteScalar()!;
        }

        // Step 2: the role table row and the genre or category links.
        SaveRoleData(conn, tx, person);

        // Step 3: make both steps permanent together.
        tx.Commit();
    }

    /// <summary>Saves changes to an existing person in one transaction. The role itself never changes.</summary>
    public void Update(Person person)
    {
        using SqlConnection conn = Open();
        using SqlTransaction tx = conn.BeginTransaction();

        // Step 1: update the common fields of this PersonID only.
        Run(conn, tx, "UPDATE Person SET Name = @name, Telephone = @phone, Email = @email WHERE PersonID = @id",
            ("@name", person.Name), ("@phone", person.Telephone),
            ("@email", person.Email), ("@id", person.PersonId));

        // Step 2: update the role table row and replace the links.
        SaveRoleData(conn, tx, person);

        // Step 3: make both steps permanent together.
        tx.Commit();
    }

    /// <summary>
    /// Deletes a person. ON DELETE CASCADE in the schema also removes their role
    /// row and link rows. Returns false when no row had that ID.
    /// </summary>
    public bool Delete(int id)
    {
        using SqlConnection conn = Open();
        return Run(conn, null, "DELETE FROM Person WHERE PersonID = @id", ("@id", id)) > 0;
    }

    /// <summary>
    /// Writes the role table row and the link rows for any role. Each role row
    /// is first UPDATEd; if no row was changed (@@ROWCOUNT = 0) it is a new
    /// person, so the row is INSERTed instead. Add and Update share this method.
    /// </summary>
    private static void SaveRoleData(SqlConnection conn, SqlTransaction tx, Person person)
    {
        // The role table shares the Person table's key (see databasescheme.sql).
        int id = person.PersonId;
        // Pattern matching selects the subclass so its own properties can be saved.
        switch (person)
        {
            case Performer performer:
                Run(conn, tx, """
                    UPDATE Performer SET Fee = @fee WHERE PersonID = @id;
                    IF @@ROWCOUNT = 0 INSERT INTO Performer (PersonID, Fee) VALUES (@id, @fee);
                    """,
                    ("@id", id), ("@fee", performer.Fee));
                // Replace the genre links: remove the old ones, then link each genre,
                // adding it to the Genre lookup table first if it is new.
                Run(conn, tx, "DELETE FROM PerformerGenre WHERE PersonID = @id", ("@id", id));
                foreach (string genre in performer.Genres)
                {
                    Run(conn, tx, "IF NOT EXISTS (SELECT 1 FROM Genre WHERE GenreName = @name) INSERT INTO Genre (GenreName) VALUES (@name)",
                        ("@name", genre));
                    Run(conn, tx, "INSERT INTO PerformerGenre (PersonID, GenreID) SELECT @id, GenreID FROM Genre WHERE GenreName = @name",
                        ("@id", id), ("@name", genre));
                }
                break;

            case Crew crew:
                // Crew have no link table: one row holds all their extra fields.
                // The enum is stored as its name ('FullTime' / 'PartTime'), which the CHECK constraint allows.
                Run(conn, tx, """
                    UPDATE Crew SET HourlyRate = @rate, EmploymentType = @type, WeeklyHours = @hours WHERE PersonID = @id;
                    IF @@ROWCOUNT = 0
                        INSERT INTO Crew (PersonID, HourlyRate, EmploymentType, WeeklyHours) VALUES (@id, @rate, @type, @hours);
                    """,
                    ("@id", id), ("@rate", crew.HourlyRate),
                    ("@type", crew.EmploymentType.ToString()), ("@hours", crew.WeeklyHours));
                break;

            case Vendor vendor:
                Run(conn, tx, """
                    UPDATE Vendor SET BusinessName = @business WHERE PersonID = @id;
                    IF @@ROWCOUNT = 0 INSERT INTO Vendor (PersonID, BusinessName) VALUES (@id, @business);
                    """,
                    ("@id", id), ("@business", vendor.BusinessName));
                // Same approach as the genres above, for product categories.
                Run(conn, tx, "DELETE FROM VendorCategory WHERE PersonID = @id", ("@id", id));
                foreach (string category in vendor.Categories)
                {
                    Run(conn, tx, "IF NOT EXISTS (SELECT 1 FROM ProductCategory WHERE CategoryName = @name) INSERT INTO ProductCategory (CategoryName) VALUES (@name)",
                        ("@name", category));
                    Run(conn, tx, "INSERT INTO VendorCategory (PersonID, CategoryID) SELECT @id, CategoryID FROM ProductCategory WHERE CategoryName = @name",
                        ("@id", id), ("@name", category));
                }
                break;
        }
    }

    /// <summary>Runs SelectPeople with a WHERE / ORDER BY clause and turns each row into an object.</summary>
    private List<Person> Query(string clause, params (string Name, object Value)[] parameters)
    {
        // The clause is always written in this class, never typed by the user;
        // user values only ever arrive as parameters.
        using SqlConnection conn = Open();
        using SqlCommand cmd = Command(conn, null, $"{SelectPeople} {clause}", parameters);
        using SqlDataReader reader = cmd.ExecuteReader();

        // Read the result one row at a time, turning each row into an object.
        var people = new List<Person>();
        while (reader.Read())
            people.Add(ReadPerson(reader));
        return people;
    }

    /// <summary>
    /// Builds the right subclass for one row, chosen by its Role column, then
    /// fills the common fields. Going through the properties means data read
    /// from the database is checked in the same way as typed input.
    /// </summary>
    private static Person ReadPerson(SqlDataReader row)
    {
        // The Role column ('Performer', 'Crew' or 'Vendor') becomes the Role enum
        // and decides which subclass to create. row["Column"] reads a value by name.
        Person person;
        switch (Enum.Parse<Role>((string)row["Role"]))
        {
            case Role.Performer:
                var performer = new Performer { Fee = (decimal)row["Fee"] };
                performer.SetGenres(SplitList(row["Genres"]));
                person = performer;
                break;

            case Role.Crew:
                person = new Crew
                {
                    HourlyRate = (decimal)row["HourlyRate"],
                    EmploymentType = Enum.Parse<EmploymentType>((string)row["EmploymentType"]),
                    WeeklyHours = (int)row["WeeklyHours"],
                };
                break;

            default: // Role.Vendor
                var vendor = new Vendor { BusinessName = (string)row["BusinessName"] };
                vendor.SetCategories(SplitList(row["Categories"]));
                person = vendor;
                break;
        }

        // Common fields, the same for every role.
        person.PersonId = (int)row["PersonID"];
        person.Name = (string)row["Name"];
        person.Telephone = (string)row["Telephone"];
        person.Email = (string)row["Email"];
        return person;
    }

    /// <summary>Splits a STRING_AGG value such as "Indie,Rock" into names; NULL (DBNull) means none.</summary>
    private static string[] SplitList(object value) =>
        value is string text ? text.Split(',') : [];

    /// <summary>Opens a connection. SqlClient reuses pooled connections, so this is cheap.</summary>
    private SqlConnection Open()
    {
        var conn = new SqlConnection(_connectionString);
        conn.Open();
        return conn;
    }

    /// <summary>Creates a command and attaches each value as a parameter.</summary>
    private static SqlCommand Command(SqlConnection conn, SqlTransaction? tx, string sql,
        params (string Name, object Value)[] parameters)
    {
        // tx is null for single statements and set when the command is part of a transaction.
        var cmd = new SqlCommand(sql, conn, tx);

        // Each (name, value) pair fills one @placeholder in the SQL. SQL Server
        // treats the value purely as data, so it cannot change the statement.
        foreach ((string name, object value) in parameters)
            cmd.Parameters.AddWithValue(name, value);
        return cmd;
    }

    /// <summary>Runs an INSERT, UPDATE or DELETE and returns how many rows it changed.</summary>
    private static int Run(SqlConnection conn, SqlTransaction? tx, string sql,
        params (string Name, object Value)[] parameters)
    {
        using SqlCommand cmd = Command(conn, tx, sql, parameters);
        return cmd.ExecuteNonQuery();
    }
}
