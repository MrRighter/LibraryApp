using LibraryApp.Database;
using Npgsql;

namespace LibraryApp.Forms;

public partial class AuthorEditForm : Form {
    public int? AuthorId { get; private set; }

    public AuthorEditForm(int? authorId = null) {
        InitializeComponent();
        AuthorId = authorId;

        btnSave.Click += BtnSave_Click;
        btnCancel.Click += (s, e) => this.Close();

        if (authorId.HasValue) {
            this.Text = "Редактировать автора";
            LoadAuthorData(authorId.Value);
        }
        else {
            this.Text = "Добавить автора";
        }
    }

    private void LoadAuthorData(int authorId) {
        using var conn = DatabaseHelper.GetConnection();
        using var cmd = new NpgsqlCommand("SELECT last_name, first_name, birth_year FROM authors WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", authorId);

        using var reader = cmd.ExecuteReader();
        if (reader.Read()) {
            txtLastName.Text = reader.GetString(0);
            txtFirstName.Text = reader.GetString(1);
            txtBirthYear.Text = reader.IsDBNull(2) ? "" : reader.GetInt32(2).ToString();
        }
    }

    private void BtnSave_Click(object sender, EventArgs e) {
        if (string.IsNullOrWhiteSpace(txtLastName.Text)) {
            MessageBox.Show("Введите фамилию автора.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtLastName.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(txtFirstName.Text)) {
            MessageBox.Show("Введите имя автора.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtFirstName.Focus();
            return;
        }

        try {
            int? birthYear = int.TryParse(txtBirthYear.Text.Trim(), out var y) ? y : null;

            using var conn = DatabaseHelper.GetConnection();

            if (AuthorId == null) {
                const string insertSql = @"
                    INSERT INTO authors (last_name, first_name, birth_year)
                    VALUES (@lastName, @firstName, @birthYear)";

                using var cmd = new NpgsqlCommand(insertSql, conn);
                cmd.Parameters.AddWithValue("lastName", txtLastName.Text.Trim());
                cmd.Parameters.AddWithValue("firstName", txtFirstName.Text.Trim());
                cmd.Parameters.AddWithValue("birthYear", (object?)birthYear ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
            else {
                const string updateSql = @"
                    UPDATE authors
                    SET last_name = @lastName, first_name = @firstName, birth_year = @birthYear
                    WHERE id = @id";

                using var cmd = new NpgsqlCommand(updateSql, conn);
                cmd.Parameters.AddWithValue("id", AuthorId.Value);
                cmd.Parameters.AddWithValue("lastName", txtLastName.Text.Trim());
                cmd.Parameters.AddWithValue("firstName", txtFirstName.Text.Trim());
                cmd.Parameters.AddWithValue("birthYear", (object?)birthYear ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex) {
            MessageBox.Show(DatabaseHelper.GetFriendlyError(ex), "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
